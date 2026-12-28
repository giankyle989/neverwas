using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Neverwas.Study
{
    // Single-camera, linear SDR Passage renderer. The exposure, bloom and
    // vignette run live. ACES and the hall's fixed grade can be tabulated once.
    sealed class FinishPass : ScriptableRenderPass
    {
        const int Size=48;
        const GraphicsFormat TableFormat=GraphicsFormat.R16G16B16A16_SFloat;
        readonly Material finish,glow;
        readonly Bloom studyBloom;
        readonly ComputeShader bake;
        readonly RTHandle table;
        bool baked;
        public bool Ready => baked && table.rt.IsCreated();
        public bool replacing;

        public static bool Supported(ComputeShader bake) =>
            SystemInfo.supportsComputeShaders && SystemInfo.supports3DRenderTextures &&
            SystemInfo.IsFormatSupported(TableFormat,GraphicsFormatUsage.LoadStore) && bake.IsSupported(0);

        public FinishPass(Shader shader, Shader bloom,ComputeShader bake,Bloom studyBloom)
        {
            renderPassEvent=RenderPassEvent.BeforeRenderingPostProcessing;
            requiresIntermediateTexture=true;
            finish=CoreUtils.CreateEngineMaterial(shader);
            glow=CoreUtils.CreateEngineMaterial(bloom);
            this.bake=bake;
            this.studyBloom=studyBloom;
            table=RTHandles.Alloc(Size,Size,Size,colorFormat:TableFormat,dimension:TextureDimension.Tex3D,enableRandomWrite:true,
                filterMode:FilterMode.Bilinear,wrapMode:TextureWrapMode.Clamp,name:"Passage ACES");
            finish.SetVector("_TableUV",new Vector4((Size-1f)/Size,.5f/Size,0,0));
        }

        public void Dispose()
        {
            table.Release();
            CoreUtils.Destroy(finish);
            CoreUtils.Destroy(glow);
        }

        sealed class Bake
        {
            public TextureHandle source,target;
            public FinishPass owner;
            public int sourceSize;
        }

        void BakeTable(RenderGraph graph,TextureHandle source,TextureHandle target,int sourceSize)
        {
            using var builder=graph.AddComputePass<Bake>("Passage bake ACES",out var data);
            data.owner=this;
            data.source=source;
            data.target=target;
            data.sourceSize=sourceSize;
            builder.UseTexture(source);
            builder.UseTexture(target,AccessFlags.WriteAll);
            builder.SetRenderFunc(static (Bake job,ComputeGraphContext context)=>
            {
                var shader=job.owner.bake;
                context.cmd.SetComputeFloatParam(shader,"_Size",Size);
                context.cmd.SetComputeFloatParam(shader,"_SourceSizeLut",job.sourceSize);
                context.cmd.SetComputeTextureParam(shader,0,"_Original",job.source);
                context.cmd.SetComputeTextureParam(shader,0,"_Grade",job.target);
                context.cmd.DispatchCompute(shader,0,Size/4,Size/4,Size/4);
                job.owner.baked=true;
            });
        }

        sealed class Draw
        {
            public TextureHandle source,target,halo,lut;
            public Material material;
            public int pass;
        }

        static void Blit(RenderGraph graph,string name,TextureHandle source,TextureHandle target,
            Material material,int pass,TextureHandle halo=default,TextureHandle lut=default)
        {
            using var builder=graph.AddRasterRenderPass<Draw>(name,out var data);
            data.source=source;
            data.target=target;
            data.material=material;
            data.pass=pass;
            data.halo=halo;
            data.lut=lut;
            builder.UseTexture(source);
            if(halo.IsValid()) builder.UseTexture(halo);
            if(lut.IsValid()) builder.UseTexture(lut);
            builder.SetRenderAttachment(target,0,AccessFlags.WriteAll);
            builder.SetRenderFunc(static (Draw draw,RasterGraphContext context)=>
            {
                if(draw.lut.IsValid())
                {
                    draw.material.SetTexture("_Grade",draw.lut);
                    if(draw.halo.IsValid()) draw.material.SetTexture("_Glow",draw.halo);
                    else draw.material.SetTexture("_Glow",Texture2D.blackTexture);
                }
                bool flip=context.GetTextureUVOrigin(draw.source)!=context.GetTextureUVOrigin(draw.target);
                var uv=flip ? new Vector4(1,-1,0,1) : new Vector4(1,1,0,0);
                Blitter.BlitTexture(context.cmd,draw.source,uv,draw.material,draw.pass);
            });
        }

        // Keep 11's quarter-resolution bright pass and smallest mip. Two
        // consecutive 2:1 dual reductions become four bilinear samples.
        TextureHandle BloomPyramid(RenderGraph graph,TextureHandle source,Bloom bloom)
        {
            float threshold=Mathf.GammaToLinearSpace(bloom.threshold.value);
            finish.SetVector("_Bright",new Vector4(threshold,threshold*.5f,bloom.clamp.value,0));
            var desc=graph.GetTextureDesc(source);
            int width=desc.width>>2, height=desc.height>>2;
            int levels=Mathf.Clamp(Mathf.FloorToInt(Mathf.Log(Mathf.Max(1,Mathf.Max(width,height)),2))-1,1,bloom.maxIterations.value);
            desc.name="Passage glow";
            desc.filterMode=FilterMode.Bilinear;
            desc.clearBuffer=false;
            // The final bilinear lookup reads the eighth-size level. Compensate
            // for the omitted quarter-size expansion by matching blur variance
            // across the remaining two expansions (one for the speed preset).
            float scatter=.3f+bloom.scatter.value+(levels==4?.029f:.146f);
            glow.SetVector("_Params2",new Vector4(0,0,scatter,scatter*.5f));
            TextureHandle Step(TextureHandle input,int mip,Material material,int pass)
            {
                desc.width=Mathf.Max(1,width>>mip);
                desc.height=Mathf.Max(1,height>>mip);
                var target=graph.CreateTexture(desc);
                Blit(graph,"Passage glow",input,target,material,pass);
                return target;
            }
            var bright=Step(source,0,finish,0);
            if(levels<3) return bright;
            var small=Step(bright,2,finish,3);
            if(levels==4) small=Step(Step(small,3,glow,5),2,glow,6);
            return Step(small,1,glow,6);
        }

        public override void RecordRenderGraph(RenderGraph graph,ContextContainer frame)
        {
            var resources=frame.Get<UniversalResourceData>();
            var post=frame.Get<UniversalPostProcessingData>();
            var lut=graph.ImportTexture(table);
            if(!replacing)
            {
                // Let URP draw the first frame and use its 11 LUT as the source.
                BakeTable(graph,resources.internalColorLut,lut,post.lutSize);
                return;
            }

            var stack=VolumeManager.instance.stack;
            var bloom=stack.GetComponent<Bloom>();
            var source=resources.activeColorTexture;
            // Disabling our component exposes the pipeline's default bloom.
            // NoBloom must skip that fallback too.
            var halo=studyBloom.active && bloom.IsActive()?BloomPyramid(graph,source,bloom):default;
            float exposure=stack.GetComponent<ColorAdjustments>().postExposure.value;
            float vignette=stack.GetComponent<Vignette>().intensity.value;
            finish.SetVector("_Finish",new Vector4(Mathf.Pow(2,exposure),3*vignette,bloom.intensity.value,0));
            var desc=graph.GetTextureDesc(source);
            desc.name="Passage graded";
            desc.clearBuffer=false;
            var camera=frame.Get<UniversalCameraData>().camera;
            bool scaled=desc.width!=camera.pixelWidth || desc.height!=camera.pixelHeight;
            // The scaled presets retain URP's FXAA and FSR passes. Native stores
            // luma alongside sRGB in the same four bytes as the old HDR buffer.
            post.isEnabled=scaled;
            if(!scaled) desc.format=GraphicsFormat.R8G8B8A8_SRGB;
            var graded=graph.CreateTexture(desc);
            Blit(graph,"Passage grade",source,graded,finish,1,halo,lut);
            if(scaled) resources.cameraColor=graded;
            else
            {
                Blit(graph,"Passage FXAA",graded,resources.backBufferColor,finish,2);
                resources.SwitchActiveTexturesToBackbuffer();
            }
        }
    }
}

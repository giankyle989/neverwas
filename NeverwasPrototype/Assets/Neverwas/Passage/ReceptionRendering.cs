using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        const float EfficientShadowDistance=6.5f, OptimizedShadowDistance=10;
        float StudyShadowDistance => Efficient ? EfficientShadowDistance : OptimizedShadowDistance;
        UniversalRenderPipelineAsset pipeline;
        UniversalRenderer primedRenderer;
        DepthPrimingMode priorPriming;
        bool Primed => primedRenderer!=null && primedRenderer.depthPrimingMode==DepthPrimingMode.Forced;
        ScreenSpaceAmbientOcclusion occlusion;
        Bloom studyBloom;
        FilmGrain studyGrain;
        int renderHeight, priorSync, priorCap;
        bool priorOcclusion, priorProbes, priorBackground;
        float priorScale, priorDistance;
        UpscalingFilterSelection priorFilter;
        FinishPass finishPass;
        bool referencePost12;
        UniversalAdditionalCameraData studyCamera;
        bool StudyPost
        {
            get => studyCamera.renderPostProcessing;
            set => studyCamera.renderPostProcessing=value;
        }
        bool PostFast12 => Fast12 && isActiveAndEnabled && !referencePost12 && finishPass!=null && StudyPost;

        void SetReferencePost12(bool value) => referencePost12=value;

        // The render graph receives only this camera's overrides. Keep URP's
        // own stack available for F2, diagnostics, and the first LUT bake.
        void BeginFinishCamera(ScriptableRenderContext context,Camera camera)
        {
            if(camera!=eye || !PostFast12) return;
            studyCamera.scriptableRenderer.EnqueuePass(finishPass);
            if(!finishPass.Ready) return;
            finishPass.replacing=true;
            StudyPost=false;
        }

        void EndFinishCamera(ScriptableRenderContext context,Camera camera)
        {
            if(camera!=eye || !finishPass.replacing) return;
            finishPass.replacing=false;
            if(studyCamera) StudyPost=true;
        }

        // The presets stay fixed during a run. A 720p output needs a higher
        // fraction of its pixels to keep small faces and lapels legible.
        float StudyScale(int index)
        {
            if(!performanceStudy || index<2) return 1;
            float t=Mathf.InverseLerp(720,1080,Screen.height);
            return index==2 ? Mathf.Lerp(.85f,.75f,t) : Mathf.Lerp(2f/3f,.5f,t);
        }

        string UpscalingLabel => pipeline.renderScale==1 ? "Native" :
            pipeline.upscalingFilter==UpscalingFilterSelection.FSR ? "FSR upscale" : "Linear upscale";

        // Prime depth once before the expensive crowd and gallery shaders.
        // Only the live renderer is changed. Keep the project renderer data intact.
        void SetDepthPriming(bool enabled)
        {
            if(enabled)
            {
                if(primedRenderer!=null) return;
                primedRenderer=(UniversalRenderer)eye.GetUniversalAdditionalCameraData().scriptableRenderer;
                priorPriming=primedRenderer.depthPrimingMode;
                primedRenderer.depthPrimingMode=DepthPrimingMode.Forced;
            }
            else if(primedRenderer!=null)
            {
                primedRenderer.depthPrimingMode=priorPriming;
                primedRenderer=null;
            }
        }

        void OnEnable()
        {
            if(!performanceStudy) return;
            priorSync=QualitySettings.vSyncCount;
            priorCap=Application.targetFrameRate;
            priorProbes=QualitySettings.realtimeReflectionProbes;
            priorBackground=Application.runInBackground;
            pipeline=UniversalRenderPipeline.asset;
            priorScale=pipeline.renderScale;
            priorDistance=pipeline.shadowDistance;
            priorFilter=pipeline.upscalingFilter;
            // The PC asset has a single renderer. Only touch its SSAO feature.
            var renderer=pipeline.rendererDataList[0];
            foreach(var feature in renderer.rendererFeatures)
                if(feature is ScreenSpaceAmbientOcclusion ssao)
                {
                    occlusion=ssao;
                    priorOcclusion=ssao.isActive;
                    break;
                }

            if(!studyBloom) return; // Start configures the first view.
            QualitySettings.vSyncCount=0;
            Application.targetFrameRate=-1;
            QualitySettings.realtimeReflectionProbes=true;
            if(testing) Application.runInBackground=true;
            ApplyRenderPreset();
            if(Efficient) SetCrowdLighting(true);
        }

        void ApplyRenderPreset()
        {
            if(!pipeline) return;
            renderHeight=Screen.height;
            float scale=StudyScale(detailIndex);
            pipeline.renderScale=scale;
            pipeline.upscalingFilter=scale==1 ? priorFilter :
                FSRUtils.IsSupported() ? UpscalingFilterSelection.FSR : UpscalingFilterSelection.Linear;
            pipeline.shadowDistance=Optimized ? StudyShadowDistance : priorDistance;
            if(occlusion) occlusion.SetActive(!Optimized && priorOcclusion);
            if(galleryStudy) SetDepthPriming(GalleryFast);
            ConfigureStudyCamera(Optimized);
            SetGalleryDetail(Optimized);
            if(efficiencyStudy) SetGalleryLighting(Efficient);
        }

        void ConfigureStudyCamera(bool fast)
        {
            var camera=studyCamera;
            if(finishStudy && fast && finishPass==null && pipeline && isActiveAndEnabled)
            {
                var renderer=(UniversalRendererData)pipeline.rendererDataList[0];
                var shader=Resources.Load<Shader>("PassageFinish");
                var bake=Resources.Load<ComputeShader>("PassageGrade");
                if(shader && shader.isSupported && renderer.postProcessData && renderer.postProcessData.shaders.bloomPS &&
                    bake && FinishPass.Supported(bake))
                {
                    finishPass=new FinishPass(shader,renderer.postProcessData.shaders.bloomPS,bake,studyBloom);
                    RenderPipelineManager.beginCameraRendering+=BeginFinishCamera;
                    RenderPipelineManager.endCameraRendering+=EndFinishCamera;
                }
                else Debug.LogWarning("Passage 12 post shader unavailable. Using 11 post.");
            }
            // No gallery material samples either copy. The depth attachment
            // still handles occlusion, and shoe contacts remain in the scene.
            camera.requiresColorOption=camera.requiresDepthOption=
                fast ? CameraOverrideOption.Off : CameraOverrideOption.UsePipelineSettings;
            camera.antialiasing=fast ? AntialiasingMode.FastApproximateAntialiasing :
                AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            studyBloom.filter.value=BloomFilterMode.Dual;
            studyBloom.downscale.value=BloomDownscaleMode.Quarter;
            if(studyGrain) studyGrain.active=!(fast && Efficient);
            // Keep the same light spread on the brass in both full-size views.
            // Avoid spreading a low-resolution halo across adjacent pendants.
            studyBloom.maxIterations.value=detailIndex==3 ? 3 : 4;
            studyBloom.filter.overrideState=studyBloom.downscale.overrideState=
                studyBloom.maxIterations.overrideState=fast;
        }

        void OnDisable()
        {
            if(!performanceStudy) return;
            try
            {
                if(autoRunning) StopAuto("Application closed.");
                else if(benchmarking && eye && actor) CancelBenchmark();
                autoPath=null;
            }
            finally { RestoreRenderer(); }
        }

        void RestoreRenderer()
        {
            if(finishPass!=null)
            {
                RenderPipelineManager.beginCameraRendering-=BeginFinishCamera;
                RenderPipelineManager.endCameraRendering-=EndFinishCamera;
                EndFinishCamera(default,eye);
                finishPass.Dispose();
                finishPass=null;
            }
            SetDepthPriming(false);
            if(occlusion) occlusion.SetActive(priorOcclusion);
            if(pipeline)
            {
                pipeline.renderScale=priorScale;
                pipeline.shadowDistance=priorDistance;
                pipeline.upscalingFilter=priorFilter;
                pipeline=null;
            }
            QualitySettings.vSyncCount=priorSync;
            Application.targetFrameRate=priorCap;
            QualitySettings.realtimeReflectionProbes=priorProbes;
            Application.runInBackground=priorBackground;
            if(eye && studyBloom) ConfigureStudyCamera(false);
            SetGalleryDetail(false);
            if(Efficient) SetCrowdLighting(false);
            if(efficiencyStudy) SetGalleryLighting(false);
        }
    }
}

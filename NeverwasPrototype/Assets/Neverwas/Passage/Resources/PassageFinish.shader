Shader "Hidden/Neverwas/PassageFinish"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        ZTest Always ZWrite Off Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
        #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
        TEXTURE2D(_Glow);
        TEXTURE3D(_Grade);
        float4 _Finish, _Bright, _TableUV;

        float3 FourCorners(float2 uv, float2 d)
        {
            float2 e=float2(-d.x,d.y);
            return SAMPLE_TEXTURE2D(_BlitTexture,sampler_LinearClamp,uv+d).rgb
                 + SAMPLE_TEXTURE2D(_BlitTexture,sampler_LinearClamp,uv-d).rgb
                 + SAMPLE_TEXTURE2D(_BlitTexture,sampler_LinearClamp,uv+e).rgb
                 + SAMPLE_TEXTURE2D(_BlitTexture,sampler_LinearClamp,uv-e).rgb;
        }
        ENDHLSL

        Pass
        {
            Name "Bright areas"
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Bright
            float4 Bright(Varyings input) : SV_Target
            {
                // At 4:1, URP's 13 HQ taps reduce to half a bilinear
                // center and half the separable [1 3 3 1]/8 kernel.
                float2 uv=input.texcoord;
                float3 c=.5*SAMPLE_TEXTURE2D(_BlitTexture,sampler_LinearClamp,uv).rgb
                         +.125*FourCorners(uv,.75*_BlitTexture_TexelSize.xy);
                c=min(c,_Bright.z);
                float peak=Max3(c.r,c.g,c.b);
                float soft=clamp(peak-_Bright.x+_Bright.y,0,2*_Bright.y);
                soft=soft*soft/(4*_Bright.y+1e-4);
                return float4(c*(max(peak-_Bright.x,soft)/max(peak,1e-4)),1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Finish"
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Finish
            float4 Finish(Varyings input) : SV_Target
            {
                float2 uv=input.texcoord;
                float3 hdr=SAMPLE_TEXTURE2D(_BlitTexture,sampler_PointClamp,uv).rgb;
                hdr+=SAMPLE_TEXTURE2D(_Glow,sampler_LinearClamp,uv).rgb*_Finish.z;
                // Centered black vignette. URP smoothness .2 gives exponent 1.
                float2 d=(uv-.5)*_Finish.y;
                hdr*=saturate(1-dot(d,d))*_Finish.x;
                float3 code=saturate(log2(1+hdr*16)/8);
                float3 rgb=SAMPLE_TEXTURE3D_LOD(_Grade,sampler_LinearClamp,code*_TableUV.x+_TableUV.y,0).rgb;
                // Match the six, six and five mantissa bits of 11's R11G11B10
                // intermediate before FXAA, including the native sRGB path.
                rgb=asfloat(asuint(rgb)&uint3(0xfffe0000u,0xfffe0000u,0xfffc0000u));
                return float4(rgb,dot(rgb,float3(.299,.587,.114)));
            }
            ENDHLSL
        }

        Pass
        {
            Name "FXAA"
            HLSLPROGRAM
            #pragma target 5.0
            #pragma vertex Vert
            #pragma fragment Resolve
            // URP quality 12. Two gathers fetch six neighboring lumas.
            #define FXAA_PC 1
            #define FXAA_GREEN_AS_LUMA 0
            #define FXAA_QUALITY__PRESET 12
            #define FXAA_HLSL_5 1
            #define FXAA_GATHER4_ALPHA 1
            #define FxaaTexAlpha4(t,p) t.tex.GatherAlpha(t.smpl,p)
            #define FxaaTexOffAlpha4(t,p,o) t.tex.GatherAlpha(t.smpl,p,o)
            #include "Packages/com.unity.render-pipelines.universal/Shaders/PostProcessing/FXAA3_11.hlsl"
            float4 Resolve(Varyings input) : SV_Target
            {
                float2 uv=input.texcoord;
                float4 color=SAMPLE_TEXTURE2D(_BlitTexture,sampler_PointClamp,uv);
                FxaaTex source={sampler_LinearClamp,_BlitTexture};
                float3 result=FxaaPixelShader(uv,color,0,source,source,source,_BlitTexture_TexelSize.xy,
                    0,0,0,.65,.15,.03,0,0,0,0,0).rgb;
                return float4(result,1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Reduce glow"
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Reduce
            float4 Reduce(Varyings input) : SV_Target
            {
                return float4(.25*FourCorners(input.texcoord,_BlitTexture_TexelSize.xy),1);
            }
            ENDHLSL
        }
    }
}

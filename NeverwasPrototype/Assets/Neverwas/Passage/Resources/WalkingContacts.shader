Shader "Neverwas/Walking contacts"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            ZWrite Off
            ZTest LEqual
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            // One transform per guest, matching Passage.ScaleCount.
            float4x4 _ShoeMatrices[150];
            struct Vertex { float3 p:POSITION; float2 slot:TEXCOORD0; half4 color:COLOR; };
            struct Pixel { float4 p:SV_POSITION; half4 color:COLOR; };
            Pixel Vert(Vertex v)
            {
                Pixel o;
                float3 world=mul(_ShoeMatrices[(uint)v.slot.x],float4(v.p,1)).xyz;
                o.p=TransformWorldToHClip(world);
                o.color=v.color;
                return o;
            }
            half4 Frag(Pixel i):SV_Target { return i.color; }
            ENDHLSL
        }
    }
}

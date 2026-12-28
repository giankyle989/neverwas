Shader "Neverwas/Cabin lettering"
{
    Properties
    {
        _MainTex("Font",2D)="white"{}
        _Pinline("Gilt line",Float)=0
    }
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
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float _Pinline;
            struct Vertex { float4 p:POSITION; float2 uv:TEXCOORD0; half4 color:COLOR; };
            struct Pixel { float4 p:SV_POSITION; float2 uv:TEXCOORD0; half4 color:COLOR; };
            Pixel Vert(Vertex v)
            {
                Pixel o;
                o.p=TransformObjectToHClip(v.p.xyz);
                o.uv=v.uv;
                o.color=v.color;
                return o;
            }
            half4 Frag(Pixel i):SV_Target
            {
                if (_Pinline>0)
                {
                    // Millimetres on the enamel. Filter both edges together
                    // so the 1.2 mm stripe remains continuous below a pixel.
                    float2 corner=abs((i.uv-.5)*float2(338,146))-float2(156,60);
                    float d=length(max(0,corner))-5.4;
                    float footprint=max(fwidth(d),.001);
                    float coverage=saturate(.5+(d+.6)/footprint)-saturate(.5+(d-.6)/footprint);
                    return half4(.57,.32,.12,coverage);
                }
                return half4(i.color.rgb,i.color.a*SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv).a);
            }
            ENDHLSL
        }
    }
}

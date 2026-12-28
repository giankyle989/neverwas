Shader "Neverwas/Portlight"
{
    Properties
    {
        [HideInInspector]_Cull("Cull",Float)=2
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Input { float4 positionOS:POSITION; };
            struct Varying { float4 positionCS:SV_POSITION; float3 world:TEXCOORD0; float2 pane:TEXCOORD1; };
            Varying Vert(Input i)
            {
                Varying o;
                o.world=TransformObjectToWorld(i.positionOS.xyz);
                o.positionCS=TransformWorldToHClip(o.world);
                o.pane=i.positionOS.xz;
                return o;
            }
            float Noise(float2 p)
            {
                float3 q=frac(p.xyx*.1031);
                q+=dot(q,q.yzx+33.33);
                return frac((q.x+q.y)*q.z);
            }
            half4 Frag(Varying i):SV_Target
            {
                float3 ray=normalize(i.world-_WorldSpaceCameraPos);
                float h=ray.y+.008;
                float2 sky=ray.zy*180;
                float seed=Noise(floor(sky));
                float star=step(.993,seed)*saturate(1-length(frac(sky)-.5)*4);
                float horizon=exp(-abs(h)*11);
                float3 night=lerp(float3(.004,.011,.035),float3(.07,.155,.241),horizon);
                night+=star*smoothstep(.04,.15,h)*float3(.7,.89,1);
                float2 surface=ray.xz/max(.002,-h);
                float ripple=sin(surface.y*19+sin(surface.x*33))+sin(surface.x*59+surface.y*11);
                float3 sea=float3(.004,.019,.032)+float3(.05,.118,.18)*
                    (.14+.38*horizon+.39*smoothstep(.85,1.9,ripple));
                float3 c=lerp(sea,night,smoothstep(-.004,.004,h));
                float edge=smoothstep(.275,.5,length(i.pane));
                float fleck=Noise(floor(i.pane*344));
                float mist=saturate(.06+edge*.37+.11*fleck);
                c=lerp(c,float3(.105,.21,.31),mist);
                c+=float3(.19,.135,.07)*pow(1-abs(ray.x),4);
                return half4(c,1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
    }
}

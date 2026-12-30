Shader "Neverwas/LetterLight"
{
    Properties {
        _Tint ("Pigment", Color) = (1,1,1,1)
        _Finish ("Surface", Float) = 0
        _FacePart ("Facial region", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "LetterPerformance.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
                float _Finish;
                float _FacePart;
            CBUFFER_END
            float3 _LetterCenter;

            float falloff(float2 offset, float2 size)
            {
                float2 q = offset / size;
                return exp2(-dot(q,q)*1.7);
            }

            float hash(float2 q)
            {
                float3 v = frac(q.xyx * float3(.1031,.1030,.0973));
                v += dot(v,v.yzx + 33.33);
                return frac((v.x + v.y) * v.z);
            }

            float noise2(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f*f*(3-2*f);
                return lerp(lerp(hash(i), hash(i+float2(1,0)), f.x),
                            lerp(hash(i+float2(0,1)), hash(i+1), f.x), f.y);
            }

            // Project the arched windows onto the plaster in room coordinates.
            float sash(float3 p)
            {
                float u = abs(frac((p.z-.67*(p.x+2.5)-.096)/1.776+.5)-.5)*1.776;
                float y = p.y+.26*(p.x+2.5);
                float arch = length(float2(u/.725,max(0,y-2.565)/.47));
                float glass = (1-smoothstep(.84,1.08,arch))*smoothstep(1.08,1.26,y);
                float bars = min(abs(y-1.84),abs(y-2.565));
                return glass*lerp(.26,1,smoothstep(.0,.13,min(bars,u)));
            }

            struct Varyings { float4 pos:SV_POSITION; float3 world:TEXCOORD0; float3 normal:TEXCOORD1; };
            Varyings Vert(float3 p:POSITION, float3 n:NORMAL)
            {
                Varyings v;
                v.world = PerformClerk(TransformObjectToWorld(p),_FacePart);
                v.normal = TransformObjectToWorldNormal(n);
                v.pos = TransformWorldToHClip(v.world);
                return v;
            }

            // Analytic pools of light keep the tiny brass fittings legible in both quality presets.
            half4 Frag(Varyings v):SV_Target
            {
                float3 p = v.world;
                float3 n = normalize(v.normal);
                float3 view = normalize(_WorldSpaceCameraPos - p);
                float3 lamp = float3(-.64, 1.435, .24) - p;
                float3 sky = float3(-2.47, 2.25, -.56) - p;
                float3 l = normalize(lamp), w = normalize(sky);
                float fall = 1.65 / (.55 + 1.65*dot(lamp,lamp));
                float3 amber = float3(1.4, .70, .32)*fall;
                float3 blue = float3(.36, .76, 1.20) * (5 / (2 + dot(sky,sky)));
                float3 light = float3(.105,.143,.19) + n.y*.06;
                light += amber*saturate(dot(n,l)*.8 + .22) + blue*saturate(dot(n,w)*.88 + .15);
                light += float3(.24,.14,.085)*saturate(dot(n,normalize(float3(1,1,.35))));
                float pane = sash(p);
                float wallLight = saturate((p.z-1.85)*2.3)*saturate(-n.z+.2);
                light += float3(.64,.88,1.04)*pane*wallLight;
                // Soft daylight on the public floor, reflected light above the lamp.
                light += float3(.36,.50,.64)*pane*saturate(-p.z)*saturate(n.y);
                light += float3(.22,.115,.04)*saturate(-n.y)*saturate(1.4-abs(p.x+.64));
                float rim = pow(1-saturate(dot(n,view)),3);
                light += float3(.7,.94,1.16)*rim*saturate(dot(n,w))*1.6;
                float3 c = _Tint.rgb;
                float2 surface = abs(n.x) > .6 ? p.zy : (abs(n.y) > .6 ? p.xz : p.xy);
                bool wood = _Finish == 1 || _Finish == 9;
                if (wood)
                {
                    float2 q = _Finish == 9 ? surface.yx : surface;
                    float warp = noise2(q*float2(4,17))-.5;
                    float grain = 325*q.y + 4.5*warp + 1.8*sin(6*q.x+16*q.y);
                    float streaks = noise2(q*float2(1.8,88)+warp*.2);
                    float fibers = (.095*sin(grain)+.045*sin(2.4*grain))*saturate(1-fwidth(grain)*.22);
                    c *= .89+.18*streaks+.16*warp+fibers*.55;
                }
                if (_Finish == 7) // uneven lime plaster
                {
                    float cloud = .56*noise2(surface*3.6)+.29*noise2(surface*13)+.15*noise2(surface*60);
                    c *= .83+.38*cloud;
                    c *= 1-.27*saturate((p.y-2.83)*2.4);
                }
                if (_Finish == 8)
                    c *= .88+.18*noise2(surface*380)+.08*noise2(surface*11);
                float spec = _Finish == 2 ? .85 : (wood ? .065 : (_Finish == 8 ? .045 : .012));
                float3 shine = amber*pow(saturate(dot(n,normalize(l+view))),32)
                             + blue*pow(saturate(dot(n,normalize(w+view))),24);
                float edge = pow(1-saturate(dot(view,n)),3);
                c = c*light + spec*(shine + edge*.26);
                if (_Finish == 2)
                {
                    float3 reflected = reflect(-view,n);
                    float glint = exp2(-abs(reflected.y-.16)*9);
                    c += _Tint.rgb*(.14+.65*glint+.4*rim);
                }
                if (_Finish == 3) c = _Tint.rgb*1.42;
                if (_Finish == 4) // seeded frosted lights
                {
                    float frost = noise2(p.zy*165);
                    float haze = noise2(p.zy*float2(3,1.8));
                    float glow = smoothstep(1.22,2.64,p.y+.14*haze);
                    c = _Tint.rgb*(.52 + .18*haze + .38*glow + .055*frost);
                    c += float3(.28,.12,.025)*glow;
                }
                if (_Finish == 5) c = _Tint.rgb*(.6 + .4*light);
                if (_Finish == 6)
                {
                    float streak = pow(saturate(dot(n,normalize(float3(-.44,.54,-1)))),34);
                    c = _Tint.rgb*(.32+1.76*saturate(-n.y+.19)+.42*rim) + .38*streak;
                    c += float3(.024,.15,.065)*falloff(p.xy-float2(-.64,1.45),float2(.17,.055));
                }
                // Soft contact shadows at the writing surface and in the sorting bays.
                if (abs(p.y-.992)<.0048 && n.y>.9)
                {
                    float shadow = .88*falloff(p.xz-float2(-.64,.24),float2(.19,.18));
                    shadow += .86*falloff(p.xz-float2(-1.33,.20),float2(.42,.26));
                    shadow += .80*falloff(p.xz-float2(.98,.08),float2(.43,.28));
                    shadow += .65*falloff(p.xz-float2(1.46,.43),float2(.16,.16));
                    shadow += .46*falloff(p.xz-float2(.32,.46),float2(.38,.14));
                    shadow += .70*falloff(p.xz-float2(1.45,.06),float2(.21,.13));
                    shadow += .84*falloff(float2(abs(p.x)-1.99,p.z-.29),float2(.30,.24));
                    float2 hand = float2(abs(p.x-.32)-.185,p.z-.47);
                    shadow += .56*falloff(hand,float2(.064,.109));
                    shadow += .8*falloff(p.xz-_LetterCenter.xz,float2(.165,.098))*saturate((1.18-_LetterCenter.y)*5.6);
                    c *= 1-min(.84,shadow);
                }
                if (p.z>1.91 && p.z<2.48 && abs(p.x-1.71)<.755 && p.y>1.13 && p.y<2.61 && _Finish!=2)
                {
                    float lip=frac((p.y-1.12)/.295);
                    c *= .42+.58*smoothstep(.02,.27,lip)*smoothstep(0,.29,1-lip);
                }
                if (p.z>2.61 && p.y>1.2)
                    c *= 1-.58*falloff(p.xy-float2(-.87,2.41),float2(.44,.45));
                if (p.z>2.60)
                    c *= .53+.47*smoothstep(.0,.28,max(abs(p.x-1.71)-.72,p.y-2.78));
                if (p.z<-.12 && p.z>-.3 && p.y<.91 && n.z<-.99)
                    c *= .28+.46*smoothstep(.0,.19,.91-p.y);
                if (p.y<.02)
                    c *= .46+.54*smoothstep(0,.49,abs(p.z-.22)-.35);
                float wall = min(2.57-abs(p.x),min(2.65-p.z,p.z+3.55));
                c *= .72 + .28*saturate(min(p.y,wall+.06)*4);
                float2 uv = v.pos.xy/_ScaledScreenParams.xy-.5;
                c *= 1-.78*dot(uv,uv);
                c = ClerkLids(c, p, _FacePart);
                // A small amber halo is visible only on rays that reach the shade.
                float toLamp = dot(lamp,view);
                float3 radial = lamp - view*toLamp;
                float haze = exp2(-dot(radial,radial)*11)*smoothstep(.06,.4,toLamp);
                float ahead = dot(_WorldSpaceCameraPos - float3(-.64,1.435,.24),view);
                c += half3(.094,.042,.009)*haze*smoothstep(0,.3,ahead);
                // Compress the lamp highlights and retain the cream stationery.
                if (_Finish!=3 && _Finish!=4)
                    c = c*(1.12+c*.16)/(1+c*.77);
                return half4(c,1);
            }
            ENDHLSL
        }
    }
}

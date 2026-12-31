Shader "Neverwas/LetterLight"
{
    Properties {
        _OfficeSurfaces ("Office material atlas", 2D) = "white" {}
        _ClerkSurfaces ("Clerk material atlas", 2D) = "white" {}
        _Tint ("Pigment", Color) = (1,1,1,1)
        _BakedPigment ("Office vertex pigment", Float) = 0
        _Finish ("Surface", Float) = 0
        _FacePart ("Facial region", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" }
        HLSLINCLUDE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "LetterPerformance.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
                float _Finish;
                float _BakedPigment;
                float _FacePart;
            CBUFFER_END
            float3 _LetterCenter;
            struct Varyings { float4 pos:SV_POSITION; float3 world:TEXCOORD0; float3 normal:TEXCOORD1;
                float3 rest:TEXCOORD2; float2 detail:TEXCOORD3; };
            Varyings Vert(float3 p:POSITION, float3 n:NORMAL, float2 xz:TEXCOORD0,
                          float2 depth:TEXCOORD1, float2 detail:TEXCOORD2)
            {
                Varyings v;
                v.world = PerformClerk(TransformObjectToWorld(p),_FacePart);
                v.normal = TransformObjectToWorldNormal(n);
                if (_FacePart == 2 || _FacePart == 3)
                {
                    float3x3 face = (float3x3)_ClerkFaceFrame;
                    float3 local = mul(v.normal,face);
                    v.normal = mul(face,mul((float3x3)_ClerkEyeRotation,local));
                }
                v.rest = float3(xz,depth.x);
                v.detail = detail;
                v.pos = TransformWorldToHClip(v.world);
                return v;
            }
        ENDHLSL

        // Keep the blink and the other skinned silhouettes identical in all passes.
        Pass
        {
            Tags { "LightMode"="DepthNormalsOnly" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Normals
            half4 Normals(Varyings v):SV_Target { return half4(normalize(v.normal),0); }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Shadow
            #pragma fragment Depth
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float4 Shadow(float3 p:POSITION, float3 n:NORMAL):SV_POSITION
            {
                Varyings v = Vert(p,n,0,0,0);
                float3 world = ApplyShadowBias(v.world, v.normal, _LightDirection);
                return ApplyShadowClamping(TransformWorldToHClip(world));
            }
            half4 Depth():SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"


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

            #include "ClerkSurfaces.hlsl"
            #include "OfficeSurfaces.hlsl"

            // Project the arched windows onto the plaster in room coordinates.
            float sash(float3 p)
            {
                float u = abs(frac((p.z-.67*(p.x+2.5)-.096)/1.776+.5)-.5)*1.776;
                float y = p.y+.26*(p.x+2.5);
                float arch = length(float2(u/.725,max(0,y-2.565)/.47));
                float glass = (1-smoothstep(.84,1.08,arch))*smoothstep(1.08,1.26,y);
                float bars = min(abs(y-1.84),abs(y-2.565));
                return glass*lerp(.06,1,smoothstep(.016,.083,min(bars,u)));
            }

            // Analytic pools of light keep the tiny brass fittings legible in both quality presets.
            half4 Frag(Varyings v):SV_Target
            {
                float3 p = v.world;
                float3 n = normalize(v.normal);
                float3 view = normalize(_WorldSpaceCameraPos - p);
                float3 lamp = float3(-.64, 1.435, .24) - p;
                float3 l = normalize(lamp);
                float3 w = normalize(float3(-1,.55,-.68));
                float3 h = normalize(w+view);
                float facing = saturate(dot(n,view));
                float rim = pow(1-facing,3);
                float2 uv = GetNormalizedScreenSpaceUV(v.pos);
                float ao = GetScreenSpaceAmbientOcclusion(uv).indirectAmbientOcclusion;
                float sun = MainLightRealtimeShadow(TransformWorldToShadowCoord(p));
                // The far plaster also receives broad diffuse light through the frosted panes.
                if (_Finish == 7) sun = lerp(.45,1,sun);
                float pane = sash(p);
                float3 amber = float3(1.0,.55,.28) / (.38 + 4*dot(lamp,lamp));
                float3 sky = float3(1.04,1.09,1.13) * (.22+.78*sun);
                float3 light = float3(.094,.093,.113) + n.y*.04;
                light += amber * saturate(dot(n,l)*.82+.18);
                light += sky * saturate(dot(n,w)*.88+.12);
                light += float3(.23,.145,.085)*saturate(dot(n,normalize(float3(1,.42,.18))));
                light += float3(1.36,1.29,1.13)*pane*sun*saturate((p.z-1.84)*2.4)*saturate(-n.z+.25);
                light += float3(.67,.72,.80)*pane*saturate(-p.z)*saturate(n.y);
                light += float3(.54,.65,.8)*rim*saturate(dot(n,w));
                // Daylight from the window reaches the notices behind the player.
                light += float3(.32,.29,.25)*smoothstep(2.8,3.43,-p.z)*saturate(.6+.45*n.z);
                float3 c = _BakedPigment > .5 ? v.rest : _Tint.rgb;
                float2 surface = abs(n.x) > .6 ? p.zy : (abs(n.y) > .6 ? p.xz : p.xy);
                bool wood = _Finish == 1 || _Finish == 9;
                float spec = .012;
                float3 reflected = reflect(-view,n);
                float window = pow(saturate(dot(h,n)),36);
                float glass = ReflectedPane(reflected,p);
                if (_Finish == 8)
                {
                    float pores = lerp(noise2(surface*326),.5,saturate(length(fwidth(surface))*118));
                    float dye = OfficeSample(float2(1,1),surface*2.33).g;
                    c *= .11+.68*pores+1.46*dye;
                    spec = .024+.05*pores;
                }
                float3 shine = amber*pow(saturate(dot(n,normalize(l+view))),28) + sky*window;
                // Broad warm light from the side window catches the groom,
                // cheekbones and raised folds of the uniform.
                if ((_Finish >= 10 && _Finish <= 15) || _FacePart > 0)
                {
                    float key = saturate(dot(n,normalize(float3(-1,.47,-.32))));
                    light += float3(.54,.42,.29)*key*(.65+.35*sun);
                }
                float3 pigment = c;
                c = c*light + spec*(shine + rim*.21);
                if (_Finish == 10 || _Finish == 11 || _Finish == 15)
                    c = Cloth(v.rest,n,h,rim,light,pigment,_Finish);
                if (_Finish == 12)
                    c = Hair(v,n,h,sky,light,pigment);
                if (_Finish == 13)
                {
                    float2 nail = v.detail;
                    float edge = abs(nail.x-.5)*2;
                    float tip = smoothstep(.915,.99,nail.y+.043*edge*edge);
                    float root = 1-smoothstep(.04,.21,nail.y);
                    float gloss = pow(saturate(dot(n,h)),61);
                    c = lerp(pigment*float3(.95,.87,.94),float3(.80,.58,.49),tip*.51);
                    c *= (light+.085)*(1-.34*root-.28*edge*edge);
                    float crescent = Bell(nail.y-.14+.21*edge*edge,.09);
                    c += .042*crescent*(1-edge);
                    float reflection = Bell(nail.x-.36,.092)*Bell(nail.y-.56,.33);
                    c += sky*(.13*gloss+.03*window+.078*reflection);
                }
                if (_Finish == 14) c += .25*shine;
                if (_FacePart == 1)
                    c = Skin(v.rest,v.detail,p,n,h,sky,light,pigment);
                if (_FacePart == 2 || _FacePart == 3)
                    c = Eye(p,c,_FacePart,window);
                if (_FacePart == 4) c = Brow(ClerkFacePoint(p),light,pigment);
                // The mouth seam sits in occlusion under the upper lip.
                if (_FacePart == 5) c = pigment*(.23+.13*light);
                if (wood) c = Walnut(surface,p,n,light,shine,rim,glass,pigment);
                if (_Finish == 7) c = Wall(surface,p,light,pigment);
                if (_Finish == 0 && _FacePart == 0)
                    c = Stationery(surface,p,light,shine,pigment,rim);
                if (_Finish == 16)
                    c = SealingWax(TransformWorldToObject(p).xz,light,shine,pigment,rim);
                if (_Finish == 17)
                    c = LetterPaper(TransformWorldToObject(p).xz,light,pigment);
                if (_Finish == 2)
                {
                    c = Metal(surface,n,reflected,glass,rim,shine,sky,pigment,light);
                    // The tray plaque and gold signage need a readable diffuse floor.
                    if ((abs(p.x-.932)<.12 && abs(p.z+.122)<.012 && abs(p.y-1.037)<.03)
                        || (abs(p.x-1.71)<.76 && abs(p.y-2.704)<.075 && p.z>1.90))
                        c += .38*pigment;
                }
                if (_Finish == 3) c = pigment*(_FacePart == 3 ? .86 : 1.42);
                if (_Finish == 4) // seeded frosted lights
                {
                    float frost = noise2(p.zy*165);
                    float haze = noise2(p.zy*float2(3,1.8));
                    float glow = smoothstep(1.22,2.64,p.y+.14*haze);
                    c = pigment*(.52 + .18*haze + .38*glow + .055*frost);
                    float rain = noise2(p.zy*float2(290,16));
                    c *= (.91+.15*rain)*(.76+.5*glow);
                    c += float3(.44,.28,.14)*glow;
                }
                if (_Finish == 5) c = pigment*(.6 + .4*light);
                if (_Finish == 6)
                {
                    // Smooth elliptical cross section of the opaline shade.
                    float height = saturate((p.y-1.431)/.137);
                    float endCap = smoothstep(.167,.219,abs(p.x+.64));
                    float3 curved = normalize(float3(0,height,(p.z-.24)/.126));
                    float3 shell = normalize(lerp(curved,n,endCap));
                    float3 ray = reflect(-view,shell);
                    float sheen = Bell(ray.y-.54,.064)*Bell(p.x+.73,.10)*smoothstep(-.49,.24,-ray.x);
                    float spill = Bell(p.y-1.431,.052);
                    float ripple = noise2(p.xy*float2(8,97));
                    c = pigment*(.10+.66*spill+.26*height*height+.08*ripple);
                    c += float3(.68,.88,.93)*(.13*ReflectedPane(ray,p)+.21*sheen);
                    c += float3(.13,.16,.037)*Bell(p.y-1.436,.006);
                }
                // Oblique daylight grazes the counter and falls off beyond the lamp.
                if (_FacePart == 0 && _Finish < 10 && _Finish != 3 && _Finish != 4)
                {
                    float wash = falloff(p.xy-float2(-1.04,1.09),float2(1.17,.69));
                    float pool = wash*Bell(p.z-.16,1.02)*saturate(.38+n.y-.44*n.z);
                    c *= 1+float3(.89,.75,.54)*pool;
                    float back = smoothstep(1.91,2.35,p.z);
                    float vignette = saturate(.34+.46*pane+.2*sun);
                    c *= lerp(1,.43+.69*vignette,back);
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
                    shadow += .38*falloff(hand,float2(.068,.078));
                    shadow += .57*falloff(hand+float2(0,.049),float2(.052,.026));
                    shadow += .8*falloff(p.xz-_LetterCenter.xz,float2(.165,.098))*saturate((1.18-_LetterCenter.y)*5.6);
                    c *= 1-min(.84,shadow);
                }
                if (p.z>1.91 && p.z<2.48 && abs(p.x-1.71)<.755 && p.y>1.13 && p.y<2.61 && _Finish!=2)
                {
                    float lip=frac((p.y-1.12)/.295);
                    c *= .42+.58*smoothstep(.02,.27,lip)*smoothstep(0,.29,1-lip);
                }
                if (p.z>2.61 && p.y>1.2)
                    c *= 1-.38*falloff(p.xy-float2(-.87,2.41),float2(.44,.45));
                if (p.z>2.60)
                    c *= .53+.47*smoothstep(.0,.28,max(abs(p.x-1.71)-.72,p.y-2.78));
                if (p.z<-.12 && p.z>-.3 && p.y<.91 && n.z<-.99)
                    c *= .28+.46*smoothstep(.0,.19,.91-p.y);
                if (p.y<.02)
                    c *= .46+.54*smoothstep(0,.49,abs(p.z-.22)-.35);
                float wall = min(2.57-abs(p.x),min(2.65-p.z,p.z+3.55));
                c *= .72 + .28*saturate(min(p.y,wall+.06)*4);
                // Keep daylight bounce, especially around eyelids and small brass fittings.
                float contact = lerp(1,ao,_FacePart > 0 ? .6 : .86);
                c *= contact*lerp(1,contact,.36);
                uv -= .5;
                c *= 1-.87*dot(uv,uv);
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

Shader "Neverwas/Reception gallery"
{
    Properties
    {
        _BaseMap("Surface",2D)="white"{}
        _BaseColor("Colour",Color)=(1,1,1,1)
        _BumpMap("Normal",2D)="bump"{}
        _BumpScale("Strength",Float)=.36
        _Smoothness("Smoothness",Float)=.5
        _Metallic("Metallic",Float)=0
        [HDR]_EmissionColor("Opal",Color)=(0,0,0,0)
        [HideInInspector]_GalleryRed("Red",3D)=""{}
        [HideInInspector]_GalleryGreen("Green",3D)=""{}
        [HideInInspector]_GalleryBlue("Blue",3D)=""{}
        [HideInInspector]_PlaneRed("Floor and ceiling red",2D)="black"{}
        [HideInInspector]_PlaneGreen("Floor and ceiling green",2D)="black"{}
        [HideInInspector]_PlaneBlue("Floor and ceiling blue",2D)="black"{}
        [HideInInspector]_FloorEven("Even downlights",2D)="black"{}
        [HideInInspector]_FloorOdd("Odd downlights",2D)="black"{}
        [HideInInspector]_Cull("Cull",Float)=2
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_local _ GALLERY_TEXTURED
            #pragma multi_compile_local _ PASSAGE_TUNED PASSAGE_GALLERY PASSAGE_FINISH
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_ATLAS
            // URP 17.7 fog helpers need the vertex input definitions before Lighting.
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            // Use the original gallery lights on both the complete
            // mesh and the aisle's prefiltered triangle lists.
            #if defined(PASSAGE_FINISH)
                #define PASSAGE_GALLERY 1
            #endif
            #if defined(PASSAGE_GALLERY)
                #define PASSAGE_TUNED 1
                #define GALLERY_PLANES 1
            #endif
            #include "../GalleryLighting.hlsl"

            #if defined(GALLERY_DOWNLIGHTS) && defined(GALLERY_TEXTURED)
                #define FLOOR_LIGHTS 1
                TEXTURE2D(_FloorEven);
                TEXTURE2D(_FloorOdd);

                // The camera culls and sorts the lights. Build the inverse
                // mapping once per vertex on the few textured floor tiles.
                // Each bay holds the URP index plus one. Zero means culled.
                uint FloorIndices()
                {
                    uint slots=0;
                    [unroll] for(uint i=0;i<6;i++)
                    {
                        uint bay=(uint)round((_AdditionalLightsPosition[i].z+3.5)*.2);
                        if(i<URP_FP_PROBES_BEGIN) slots|=(i+1u)<<(4u*bay);
                    }
                    return slots;
                }

                half3 FloorLight(uint slot, float4 lamp, float3 world, half3 n, half3 view,
                    BRDFData brdf, half fade)
                {
                    half energy=max(0,dot(lamp.xyz,n));
                    #if defined(ADDITIONAL_LIGHT_CALCULATE_SHADOWS)
                    UNITY_BRANCH if(slot>0 && fade<1 && lamp.w>0 && energy>0)
                    {
                        uint index=slot-1u;
                        half4 params=GetAdditionalLightShadowParams(index);
                        UNITY_BRANCH if(params.w>=0)
                        {
                            float4 coord=mul(_AdditionalLightsWorldToShadow[(int)params.w],float4(world,1));
                            coord.xyz/=coord.w;
                            half shadow=SampleShadowmapFilteredLowQuality(
                                TEXTURE2D_SHADOW_ARGS(_AdditionalLightsShadowmapTexture,sampler_LinearClampCompare),
                                coord,GetAdditionalLightShadowSamplingData(index));
                            energy*=1-(1-shadow)*params.x*lamp.w*(1-fade);
                        }
                    }
                    #endif
                    half3 key=lamp.xyz*rsqrt(max(1e-12,dot(lamp.xyz,lamp.xyz)));
                    return energy*(brdf.diffuse+brdf.specular*DirectBRDFSpecular(brdf,n,key,view));
                }
            #endif

            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor, _EmissionColor;
                half _BumpScale, _Metallic, _Smoothness;
            CBUFFER_END

            struct Vertex
            {
                float4 pos:POSITION;
                float3 normal:NORMAL;
                float4 tangent:TANGENT;
                float2 uv:TEXCOORD0;
            };
            struct Pixel
            {
                float4 pos:SV_POSITION;
                float3 world:TEXCOORD0;
                half3 normal:TEXCOORD1;
                half4 tangent:TEXCOORD2;
                float2 uv:TEXCOORD3;
                #if defined(FLOOR_LIGHTS)
                nointerpolation uint slots:TEXCOORD4;
                #endif
            };
            Pixel Vert(Vertex v)
            {
                Pixel o;
                o.world=TransformObjectToWorld(v.pos.xyz);
                o.pos=TransformWorldToHClip(o.world);
                o.normal=TransformObjectToWorldNormal(v.normal);
                o.tangent=half4(TransformObjectToWorldDir(v.tangent.xyz),v.tangent.w*GetOddNegativeScale());
                o.uv=TRANSFORM_TEX(v.uv,_BaseMap);
                #if defined(FLOOR_LIGHTS)
                o.slots=0;
                UNITY_BRANCH if(o.world.y<.001) o.slots=FloorIndices();
                #endif
                return o;
            }

            half4 Frag(Pixel i):SV_Target
            {
                half3 base=_BaseColor.rgb;
                half3 n=normalize(i.normal);
                #if defined(GALLERY_TEXTURED)
                    base*=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb;
                    half3 bump=UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap,sampler_BumpMap,i.uv),_BumpScale);
                    half3 t=normalize(i.tangent.xyz);
                    n=normalize(n*bump.z+t*bump.x+cross(n,t)*(i.tangent.w*bump.y));
                #endif
                half3 view=GetWorldSpaceNormalizeViewDir(i.world);
                BRDFData brdf;
                half alpha=1;
                InitializeBRDFData(base,_Metallic,0,_Smoothness,alpha,brdf);
                half3 key;
                half3 points=GalleryDiffuse(i.world,n,key);
                half3 lit=_EmissionColor.rgb+(SampleSH(n)+points)*brdf.diffuse;
                // A single view-dependent highlight for the fixed lights.
                half3 sheen=brdf.specular*DirectBRDFSpecular(brdf,n,key,view);
                lit+=points*sheen*saturate(4*dot(key,n));
                InputData inputData=(InputData)0;
                inputData.positionWS=i.world;
                inputData.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.pos);
                #if defined(PASSAGE_TUNED) && USE_CLUSTER_LIGHT_LOOP && CLUSTER_HAS_REFLECTION_PROBES
                half3 environment=HallReflection(reflect(-view,n),i.world,brdf.perceptualRoughness);
                #else
                half3 environment=GlossyEnvironmentReflection(reflect(-view,n),i.world,
                    brdf.perceptualRoughness,1,inputData.normalizedScreenSpaceUV);
                #endif
                lit+=environment*EnvironmentBRDFSpecular(brdf,Pow4(1-saturate(dot(n,view))));

                #if defined(_ADDITIONAL_LIGHTS)
                // All six spots face down from below the ceiling coffers.
                UNITY_BRANCH if(i.world.y<2.78)
                {
                    #if defined(PASSAGE_TUNED)
                    #if defined(FLOOR_LIGHTS)
                    UNITY_BRANCH if(i.world.y<.0001 && i.normal.y>.999)
                    {
                        float2 uv=(i.world.xz*10+60.5)/float2(121,301);
                        float4 evenLamp=SAMPLE_TEXTURE2D_LOD(_FloorEven,sampler_LinearClamp,uv,0);
                        float4 oddLamp=SAMPLE_TEXTURE2D_LOD(_FloorOdd,sampler_LinearClamp,uv,0);
                        uint even=(uint)clamp(floor((i.world.z+8.5)*.1)*2,0,4);
                        uint odd=(uint)clamp(floor((i.world.z+3.5)*.1)*2+1,1,5);
                        half fade=GetAdditionalLightShadowFade(i.world);
                        half3 a=FloorLight((i.slots>>(even*4u))&15u,evenLamp,i.world,n,view,brdf,fade);
                        half3 b=FloorLight((i.slots>>(odd*4u))&15u,oddLamp,i.world,n,view,brdf,fade);
                        lit+=(a+b)*_AdditionalLightsColor[0].rgb;
                    }
                    else
                    #endif
                    {
                        inputData.normalWS=n;
                        inputData.viewDirectionWS=view;
                        lit+=GallerySpots(inputData,brdf,true);
                    }
                    #else
                    uint count=GetAdditionalLightsCount();
                    LIGHT_LOOP_BEGIN(count)
                        Light spot=GetAdditionalLight(lightIndex,i.world,half4(1,1,1,1));
                        lit+=LightingPhysicallyBased(brdf,spot,n,view);
                    LIGHT_LOOP_END
                    #endif
                }
                #endif
                #if defined(PASSAGE_GALLERY)
                half fog=ComputeFogFactorZ0ToFar(max(0,rcp(i.pos.w)-_ProjectionParams.y));
                #else
                half fog=ComputeFogFactorZ0ToFar(max(0,-TransformWorldToView(i.world).z-_ProjectionParams.y));
                #endif
                return half4(MixFog(lit,fog),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}

#ifndef NEVERWAS_GALLERY_LIGHTING
#define NEVERWAS_GALLERY_LIGHTING

TEXTURE3D(_GalleryRed);
TEXTURE3D(_GalleryGreen);
TEXTURE3D(_GalleryBlue);
SAMPLER(sampler_GalleryRed);

#if defined(GALLERY_PLANES)
TEXTURE2D(_PlaneRed);
TEXTURE2D(_PlaneGreen);
TEXTURE2D(_PlaneBlue);
#endif

// Static point lights only. The URP light list still contains the six
// spotlights, so the guests can cast and receive moving shadows.
half3 GalleryDiffuse(float3 positionWS, half3 normalWS, out half3 dominantDirection)
{
    // ReceptionLighting stores a sample every 20 cm, including both ends.
    float3 uvw=(positionWS*5+float3(30.5,.5,30.5))/float3(61,21,151);
    half4 r,g,b;
    #if defined(GALLERY_PLANES)
    UNITY_BRANCH if(positionWS.y<=.0001 || abs(positionWS.y-3.75)<.0001)
    {
        float row=clamp(positionWS.z*5+30.5,.5,150.5);
        float2 uv=float2(uvw.x,(row+(positionWS.y>1 ? 151 : 0))/302);
        r=SAMPLE_TEXTURE2D_LOD(_PlaneRed,sampler_LinearClamp,uv,0);
        g=SAMPLE_TEXTURE2D_LOD(_PlaneGreen,sampler_LinearClamp,uv,0);
        b=SAMPLE_TEXTURE2D_LOD(_PlaneBlue,sampler_LinearClamp,uv,0);
    }
    else
    #endif
    {
        r=SAMPLE_TEXTURE3D_LOD(_GalleryRed,sampler_GalleryRed,uvw,0);
        g=SAMPLE_TEXTURE3D_LOD(_GalleryGreen,sampler_GalleryRed,uvw,0);
        b=SAMPLE_TEXTURE3D_LOD(_GalleryBlue,sampler_GalleryRed,uvw,0);
    }
    dominantDirection=SafeNormalize(.2126*r.xyz+.7152*g.xyz+.0722*b.xyz);
    half3 directional=half3(dot(normalWS,r.xyz),dot(normalWS,g.xyz),dot(normalWS,b.xyz));
    return max(0,directional)+half3(r.w,g.w,b.w);
}

half3 GalleryDiffuse(float3 positionWS, half3 normalWS)
{
    half3 unused;
    return GalleryDiffuse(positionWS,normalWS,unused);
}

#if defined(PASSAGE_TUNED) && USE_CLUSTER_LIGHT_LOOP && CLUSTER_HAS_REFLECTION_PROBES
// ReceptionHall has one stationary, axis-aligned probe. Read
// its two atlas levels directly, keeping the same box projection,
// edge blend and sky fallback during the initial probe capture.
half3 HallReflection(half3 ray,float3 world,half roughness)
{
    half mip=PerceptualRoughnessToMipmapLevel(roughness);
    float weight=0;
    half3 result=0;
    UNITY_BRANCH if(urp_ReflProbes_Count>0)
    {
        float4 lo=urp_ReflProbes_BoxMin[0],hi=urp_ReflProbes_BoxMax[0];
        float4 probe=urp_ReflProbes_ProbePosition[0];
        weight=CalculateProbeWeight(world,lo,hi);
        half3 projected=BoxProjectedCubemapDirection(ray,world,probe,lo,hi);
        float2 uv=saturate(PackNormalOctQuadEncode(projected)*.5+.5);
        uint last=(uint)abs(probe.w)-1;
        #if defined(PASSAGE_GALLERY) && defined(GALLERY_TEXTURED)
        // The rough cloth and plaster use the coarsest atlas levels. The
        // mahogany lands almost exactly on level four. Keep full trilinear
        // reflections on the brass, enamel and other untextured fittings.
        float4 level=urp_ReflProbes_MipScaleOffset[min((uint)round(mip),last)];
        result=weight*SAMPLE_TEXTURE2D_LOD(urp_ReflProbes_Atlas,sampler_LinearClamp,uv*level.xy+level.zw,0).rgb;
        #else
        uint level=min((uint)mip,last);
        float4 a=urp_ReflProbes_MipScaleOffset[level];
        float4 b=urp_ReflProbes_MipScaleOffset[min(level+1u,last)];
        half3 nearMip=SAMPLE_TEXTURE2D_LOD(urp_ReflProbes_Atlas,sampler_LinearClamp,uv*a.xy+a.zw,0).rgb;
        half3 farMip=SAMPLE_TEXTURE2D_LOD(urp_ReflProbes_Atlas,sampler_LinearClamp,uv*b.xy+b.zw,0).rgb;
        result=weight*lerp(nearMip,farMip,frac(mip));
        #endif
    }
    UNITY_BRANCH if(weight<.99)
    {
        half4 sky=SAMPLE_TEXTURECUBE_LOD(_GlossyEnvironmentCubeMap,sampler_GlossyEnvironmentCubeMap,ray,mip);
        result+=(1-weight)*DecodeHDREnvironment(sky,_GlossyEnvironmentCubeMap_HDR);
    }
    return result;
}
#endif

#if defined(PASSAGE_TUNED)
#if defined(PASSAGE_GALLERY) && USE_CLUSTER_LIGHT_LOOP && !USE_STRUCTURED_BUFFER_FOR_LIGHT_DATA
#define GALLERY_DOWNLIGHTS 1
// The six identical spots in Pendant share a vertical axis, height and
// range. A single depth interval replaces tile and z-bin traversal. Read
// the *visible* light order from URP for each camera, including the probe.
uint DownlightMask(float3 world)
{
    float2 xy=_AdditionalLightsPosition[0].xy-world.xy;
    float4 attenuation=_AdditionalLightsAttenuation[0];
    float cone=xy.y*attenuation.z/min(-.001,attenuation.w);
    float depthSquared=min(rcp(max(.0001,attenuation.x)),cone*cone)-dot(xy,xy);
    #if defined(FINISH_CLOTH)
    float4 front=float4(_AdditionalLightsPosition[0].z,_AdditionalLightsPosition[1].z,
                        _AdditionalLightsPosition[2].z,_AdditionalLightsPosition[3].z)-world.z;
    float2 back=float2(_AdditionalLightsPosition[4].z,_AdditionalLightsPosition[5].z)-world.z;
    uint4 bits=(front*front<=depthSquared+.001) ? uint4(1,2,4,8) : 0;
    bits.xy|=(back*back<=depthSquared+.001) ? uint2(16,32) : 0;
    uint mask=bits.x|bits.y|bits.z|bits.w;
    #else
    uint mask=0;
    [unroll] for(uint i=0;i<6;i++)
    {
        float z=_AdditionalLightsPosition[i].z-world.z;
        if(z*z<=depthSquared+.001) mask|=1u<<i;
    }
    #endif
    return mask & ((1u<<URP_FP_PROBES_BEGIN)-1u);
}
#endif

#if defined(FINISH_CLOTH)
// Both L and V are unit vectors. The squared half-vector cosines used
// by DirectBRDFSpecular follow from three dot products already needed
// by the light and reflection terms. Guard exactly opposing directions.
float SpotHighlight(float nl,float nv,float lv,float2 gloss)
{
    float lh2=.5+.5*lv;
    float sum=max(0,nl+nv);
    float nh2=saturate(sum*sum/max(1e-7,4*lh2));
    float d=nh2*gloss.x+1.00001;
    return gloss.y/(d*d*max(.1,lh2));
}

#if defined(GALLERY_DOWNLIGHTS)
#if defined(ADDITIONAL_LIGHT_CALCULATE_SHADOWS)
float HallShadow(uint index,float3 world,float strength)
{
    half4 params=GetAdditionalLightShadowParams(index);
    float visibility=1;
    UNITY_BRANCH if(params.w>=0 && params.x>0)
    {
        float4 coord=mul(_AdditionalLightsWorldToShadow[(int)params.w],float4(world,1));
        coord.xyz/=coord.w;
        half shadow=SampleShadowmapFilteredLowQuality(
            TEXTURE2D_SHADOW_ARGS(_AdditionalLightsShadowmapTexture,sampler_LinearClampCompare),
            coord,GetAdditionalLightShadowSamplingData(index));
        visibility=1-(1-shadow)*params.x*strength;
    }
    return visibility;
}
#endif

// All downlights share their tint, intensity and attenuation. Accumulate
// the two scalar responses before applying the finish and lamp colours.
float2 SpotResponse(float3 world,float3 n,float3 view,float nv,float2 gloss)
{
    uint mask=DownlightMask(world);
    float2 sum=0;
    float2 xy=_AdditionalLightsPosition[0].xy-world.xy;
    float4 attenuation=_AdditionalLightsAttenuation[0];
    float fade=GetAdditionalLightShadowFade(world);
    [loop] while(mask!=0)
    {
        uint index=FIRST_BIT_LOW(mask);
        mask&=mask-1u;
        float3 delta=float3(xy,_AdditionalLightsPosition[index].z-world.z);
        float facing=dot(delta,n);
        UNITY_BRANCH if(facing>0)
        {
            float d2=max(HALF_MIN,dot(delta,delta));
            float inv=rsqrt(d2);
            float nl=facing*inv;
            float factor=d2*attenuation.x;
            float cone=saturate(xy.y*inv*attenuation.z+attenuation.w);
            float falloff=cone*saturate(1-factor*factor)*inv;
            float energy=nl*falloff*falloff;
            #if defined(ADDITIONAL_LIGHT_CALCULATE_SHADOWS) && !defined(PASSAGE_TUNED_CROWD)
            UNITY_BRANCH if(fade<1 && energy>0)
                energy*=HallShadow(index,world,1-fade);
            #endif
            #if defined(PASSAGE_TUNED_CROWD) || defined(PASSAGE_TUNED_SUIT)
            sum.x+=energy;
            #else
            sum+=energy*float2(1,SpotHighlight(nl,nv,dot(delta,view)*inv,gloss));
            #endif
        }
    }
    return sum;
}

#endif
#endif

// The light buffer contains only the downlights. Match the existing low
// four-tap filter without compiling point shadows and larger kernels into
// the inner loop. Keep URP's actual shadow slices, strength and fade.
half3 GallerySpots(InputData inputData, BRDFData brdf, bool glossy)
{
    #if defined(FINISH_CLOTH) && defined(GALLERY_DOWNLIGHTS)
    // The same lamps illuminate the guests. Only close cloth has highlights,
    // and its gloss varies across the face, jacket, watch chain and shoes.
    float2 gloss=0;
    #if defined(PASSAGE_FINISH_CLOSE)
    gloss=float2(brdf.roughness2MinusOne,brdf.roughness2/brdf.normalizationTerm);
    #endif
    float3 n=inputData.normalWS,view=inputData.viewDirectionWS;
    float2 response=SpotResponse(inputData.positionWS,n,view,dot(n,view),gloss);
    return (response.x*brdf.diffuse+response.y*brdf.specular)*_AdditionalLightsColor[0].rgb;
    #else
    half3 sum=0;
    #if defined(_ADDITIONAL_LIGHTS)
    float3 world=inputData.positionWS;
    half fade=GetAdditionalLightShadowFade(world);
    #if defined(GALLERY_DOWNLIGHTS)
    uint mask=DownlightMask(world);
    [loop] while(mask!=0)
    {
        uint lightIndex=FIRST_BIT_LOW(mask);
        mask&=mask-1u;
    #else
    uint count=GetAdditionalLightsCount();
    LIGHT_LOOP_BEGIN(count)
    #endif
        Light spot=GetAdditionalLight(lightIndex,world);
        half facing=saturate(dot(inputData.normalWS,spot.direction));
        float energy=facing*spot.distanceAttenuation;
        UNITY_BRANCH if(energy>0)
        {
            #if defined(ADDITIONAL_LIGHT_CALCULATE_SHADOWS) && !defined(PASSAGE_TUNED_CROWD)
            UNITY_BRANCH if(fade<1)
            {
                #if USE_CLUSTER_LIGHT_LOOP
                int index=lightIndex;
                #else
                int index=GetPerObjectLightIndex(lightIndex);
                #endif
                half4 params=GetAdditionalLightShadowParams(index);
                params.z=0;
                ShadowSamplingData taps=GetAdditionalLightShadowSamplingData(index);
                taps.softShadowQuality=SOFT_SHADOW_QUALITY_LOW;
                half shadow=AdditionalLightRealtimeShadow(index,world,spot.direction,params,taps);
                energy*=lerp(shadow,1,fade);
            }
            #endif
            half3 response=brdf.diffuse;
            // The matte suit supplies only diffuse. Its zero normalization
            // term cannot enter DirectBRDFSpecular even during constant folding.
            #if !defined(PASSAGE_TUNED_SUIT) && !defined(PASSAGE_TUNED_CROWD)
            if(glossy)
                response+=brdf.specular*DirectBRDFSpecular(brdf,inputData.normalWS,spot.direction,inputData.viewDirectionWS);
            #endif
            sum+=response*(spot.color*energy);
        }
    #if defined(GALLERY_DOWNLIGHTS)
    }
    #else
    LIGHT_LOOP_END
    #endif
    #endif
    return sum;
    #endif
}
#endif
#endif

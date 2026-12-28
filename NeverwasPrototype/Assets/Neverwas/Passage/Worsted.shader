Shader "Neverwas/Passage passenger"
{
    Properties
    {
        _BaseMap("Cloth and skin",2D)="white"{}
        _BumpMap("Normal",2D)="bump"{}
        _BumpScale("Strength",Float)=.88
        [HideInInspector]_Grain("Worsted grain",2D)="gray"{}
        [HideInInspector]_GalleryRed("Red",3D)=""{}
        [HideInInspector]_GalleryGreen("Green",3D)=""{}
        [HideInInspector]_GalleryBlue("Blue",3D)=""{}
        [HideInInspector]_Gaze("Eye offset, closure, alert",Vector)=(0,0,0,0)
        [HideInInspector]_ReceptionCoat("Coat tint and weave",Vector)=(1,1,1,0)
        [HideInInspector]_ReceptionSilk("Tie and square",Vector)=(0,0,0,0)
        [HideInInspector]_ReceptionHair("Hair and beard cut",Vector)=(0,0,0,0)
        [HideInInspector]_ReceptionSkin("Complexion and age",Vector)=(1,1,1,1)
        [HideInInspector]_BaseColor("Color",Color)=(1,1,1,1)
        [HideInInspector]_Cull("Cull",Float)=2
        [HideInInspector]_ZWrite("Depth",Float)=1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Name "UniversalForwardOnly"
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_local _ PASSAGE_MIDDLE PASSAGE_HORIZON PASSAGE_CLOSE PASSAGE_SUIT PASSAGE_CROWD PASSAGE_TUNED_CLOSE PASSAGE_TUNED_SUIT PASSAGE_TUNED_CROWD PASSAGE_GALLERY_CLOSE PASSAGE_GALLERY_SUIT PASSAGE_GALLERY_CROWD PASSAGE_FINISH_CLOSE PASSAGE_FINISH_SUIT PASSAGE_FINISH_CROWD PASSAGE_FINISH_CASTER
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_ATLAS
            #if defined(PASSAGE_FINISH_CLOSE) || defined(PASSAGE_FINISH_SUIT) || defined(PASSAGE_FINISH_CROWD) || defined(PASSAGE_FINISH_CASTER)
                #define FINISH_CLOTH 1
            #endif
            #if defined(PASSAGE_GALLERY_CLOSE) || defined(PASSAGE_FINISH_CLOSE)
                #define PASSAGE_TUNED_CLOSE 1
                #define PASSAGE_GALLERY 1
            #elif defined(PASSAGE_GALLERY_SUIT) || defined(PASSAGE_FINISH_SUIT) || defined(PASSAGE_FINISH_CASTER)
                #define PASSAGE_TUNED_SUIT 1
                #define PASSAGE_GALLERY 1
                #if defined(PASSAGE_FINISH_CASTER)
                    // Inside the shadow fade, retain the far mesh's vertex
                    // colour but light it per pixel with the same matte spots
                    // as the middle mesh. The hall has no directional light.
                    #define PASSAGE_CROWD 1
                #endif
            #elif defined(PASSAGE_GALLERY_CROWD) || defined(PASSAGE_FINISH_CROWD)
                #define PASSAGE_TUNED_CROWD 1
                #define PASSAGE_GALLERY 1
            #endif
            #if defined(PASSAGE_TUNED_CLOSE)
                #define PASSAGE_CLOSE 1
                #define PASSAGE_TUNED 1
            #elif defined(PASSAGE_TUNED_SUIT)
                #define PASSAGE_SUIT 1
                #define PASSAGE_TUNED 1
            #elif defined(PASSAGE_TUNED_CROWD)
                #define PASSAGE_CROWD 1
                #define PASSAGE_TUNED 1
            #endif
            #if defined(PASSAGE_HORIZON) || defined(PASSAGE_CROWD)
                #define PASSAGE_VERTEX_SCAN 1
                #define _ENVIRONMENTREFLECTIONS_OFF 1
            #else
                #define _NORMALMAP 1
            #endif
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #if defined(PASSAGE_CLOSE) || defined(PASSAGE_SUIT) || defined(PASSAGE_CROWD)
                #define PASSAGE_VOLUME 1
                #include "GalleryLighting.hlsl"
            #endif
            #if defined(PASSAGE_CLOSE)
                TEXTURE2D(_Grain);
                SAMPLER(sampler_Grain);
            #endif
            float4 _Gaze;
            float4 _ReceptionCoat, _ReceptionSilk, _ReceptionHair, _ReceptionSkin;

            struct Vertex
            {
                float4 pos:POSITION;
                float3 normal:NORMAL;
                float4 tangent:TANGENT;
                float2 uv:TEXCOORD0;
                float3 rest:TEXCOORD2;
            };
            struct Pixel
            {
                float4 pos:SV_POSITION;
                float3 world:TEXCOORD0;
                float3 normal:TEXCOORD1;
                #if defined(PASSAGE_VERTEX_SCAN)
                half3 scan:TEXCOORD2;
                half4 ambient:TEXCOORD3;
                #else
                float4 tangent:TEXCOORD2;
                float2 uv:TEXCOORD3;
                #if defined(PASSAGE_SUIT)
                half4 ambient:TEXCOORD5;
                #endif
                #endif
                float3 rest:TEXCOORD4;
            };
            Pixel Vert(Vertex v)
            {
                Pixel o;
                o.world=TransformObjectToWorld(v.pos.xyz);
                o.pos=TransformWorldToHClip(o.world);
                o.normal=TransformObjectToWorldNormal(v.normal);
                #if defined(PASSAGE_VERTEX_SCAN)
                // Horizon cells can span UV islands. Interpolate a filtered
                // colour from the scan instead of crossing unrelated patches.
                o.scan=SAMPLE_TEXTURE2D_LOD(_BaseMap,sampler_BaseMap,v.uv,2).rgb;
                #if defined(PASSAGE_CROWD)
                // At the two farthest distances an isolated mip sample can
                // pick up a neighbouring skin island. Keep the back panel
                // and trouser legs in the scan's charcoal range before tint.
                bool legs=v.rest.y>.137 && v.rest.y<.72;
                bool back=v.rest.y>=.72 && v.rest.y<1.44 && v.rest.z<0 && abs(v.rest.x)<.215;
                if(legs || back)
                    o.scan=half3(.82,.94,1.06)*clamp(o.scan.g,.006,.038);
                #endif
                #else
                o.tangent=float4(TransformObjectToWorldDir(v.tangent.xyz),v.tangent.w*GetOddNegativeScale());
                o.uv=v.uv;
                #endif
                #if defined(PASSAGE_VERTEX_SCAN) || defined(PASSAGE_SUIT)
                // Broad wool sheen at grazing angles. Interpolate it and the
                // room's ambient gradient across the small distant triangles.
                half edge=1-saturate(dot(o.normal,GetWorldSpaceNormalizeViewDir(o.world)));
                o.ambient=half4(SampleSH(o.normal),.029+.13*Pow4(edge));
                #if defined(PASSAGE_VOLUME)
                o.ambient.rgb+=GalleryDiffuse(o.world,o.normal);
                #endif
                #if defined(PASSAGE_TUNED_CROWD) && defined(_ADDITIONAL_LIGHTS)
                // Only assigned beyond the shadow fade. Interpolate the
                // six downlights with the volume on these small silhouettes.
                InputData inputData=(InputData)0;
                inputData.positionWS=o.world;
                inputData.normalizedScreenSpaceUV=saturate(ComputeScreenPos(o.pos).xy/max(.001,o.pos.w));
                #if defined(PASSAGE_GALLERY)
                inputData.normalWS=o.normal;
                BRDFData matte=(BRDFData)0;
                matte.diffuse=1;
                o.ambient.rgb+=GallerySpots(inputData,matte,false);
                #else
                uint count=GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light spot=GetAdditionalLight(lightIndex,o.world);
                    o.ambient.rgb+=spot.color*(saturate(dot(o.normal,spot.direction))*spot.distanceAttenuation);
                LIGHT_LOOP_END
                #endif
                #endif
                #endif
                o.rest=v.rest*1000;
                return o;
            }

            float Hash(float2 p)
            {
                float3 a=frac(p.xyx*.1031);
                a+=dot(a,a.yzx+33.33);
                return frac((a.x+a.y)*a.z);
            }
            float Grain(float2 p)
            {
                #if defined(PASSAGE_MIDDLE) || defined(PASSAGE_VERTEX_SCAN) || defined(PASSAGE_SUIT)
                // At this distance pores and individual strands are subpixel.
                // Use their mean and let the compiler drop the noise chains.
                return .5;
                #elif defined(PASSAGE_CLOSE)
                // Keep the smooth falloff across each grain. One bilinear
                // sample picks up all four neighbours in the tiled table.
                float2 f=frac(p);
                float2 uv=(floor(p)+f*f*(3-2*f)+.5)/256;
                return SAMPLE_TEXTURE2D_LOD(_Grain,sampler_Grain,uv,0).r;
                #else
                float2 a=floor(p), f=frac(p);
                f=f*f*(3-2*f);
                return lerp(lerp(Hash(a),Hash(a+float2(1,0)),f.x),
                    lerp(Hash(a+float2(0,1)),Hash(a+1),f.x),f.y);
                #endif
            }
            float Film(float d,float radius) { return 1-smoothstep(radius*.3,radius,abs(d)); }

            // Separate the aperture from the globe. The upper lid sweeps over
            // the pupil, the lower one rises a little, then both meet on an arc.
            void Eye(float2 e,float side,float front,float detail,float pores,
                     inout float3 c,inout float3 n,inout float gloss,inout float3 glow)
            {
                float x=e.x*side;
                float span=saturate(1-x*x/193);
                float fold=sqrt(span)*span;
                float contact=-.52+.065*x-2.1*span;
                float closed=_Gaze.z;
                float top=contact+(1-closed)*(6.58+_Gaze.w-.064*x)*fold;
                float bottom=contact-(1-closed)*(2.6+.15*x)*span;
                float dist=min(top-e.y,e.y-bottom);
                float outer=front*(1-smoothstep(13,17,abs(x)));
                float lid=outer*(1-smoothstep(5.6,8.2,abs(e.y)));
                float slit=smoothstep(-.47,.47,dist)*smoothstep(.1,1,top-bottom);
                float edge=smoothstep(0,3.6,dist);
                float lashes=Film(e.y-top,1.06+.2*pores)*smoothstep(0,.53,span);
                float crease=Film(e.y-top-2.5-1.55*closed,.92)*span;
                float wet=Film(e.y-bottom+.35,.52)*span*(1-closed);
                float3 lidColour=float3(.46,.195,.133)*(.82+.24*pores-.19*crease-.12*closed);
                lidColour*=_ReceptionSkin.rgb;
                lidColour*=1-.85*lashes;
                float2 offset=e-_Gaze.xy-float2(-.29*side,.17);
                float radius=length(offset);
                float angle=atan2(offset.y,offset.x);
                float spoke=Grain(float2(35*angle,.4*radius));
                float3 sclera=lerp(float3(.36,.17,.14),float3(.4,.38,.37),smoothstep(.02,.65,span));
                float3 iris=lerp(float3(.033,.058,.058),float3(.164,.098,.044),
                    saturate(.95-.35*(radius-3)+.5*(spoke-.5)));
                iris*=.5+.8*spoke;
                iris=lerp(iris,float3(.019,.015,.013),smoothstep(4.6,5.86,radius));
                iris=lerp(float3(.006,.004,.003),iris,smoothstep(2.4,2.92,radius));
                float3 eye=lerp(iris,sclera,smoothstep(5.88,6.58,radius));
                eye*=(.61+.39*edge)*(.56+.44*smoothstep(0,5,top-e.y));
                c=lerp(c,lerp(lidColour,eye,slit),lid);
                n=normalize(lerp(n,float3(0,0,1),lid*.94));
                gloss=lerp(gloss,.32+.09*slit,lid);
                // Both eyes reflect the overhead practical, even as the pupils
                // move independently below the reflection.
                float2 lamp=e-float2(-1.7,1.5)-.47*_Gaze.xy;
                float glint=Film(length(lamp),1.15)+.31*Film(length(lamp-float2(1.6,.06)),.7);
                glow+=float3(.95,.9,.78)*lid*detail*(glint*slit*1.21+.084*wet);
            }

            half4 Frag(Pixel i):SV_Target
            {
                // Millimetres in the unsampled rig stay attached through the
                // performance, including across the fragmented UV islands.
                float3 p=i.rest;
                #if defined(PASSAGE_VERTEX_SCAN)
                float3 c=i.scan;
                float3 n=float3(0,0,1);
                #else
                float3 c=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb;
                float3 n=UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap,sampler_BumpMap,i.uv),_BumpScale);
                #endif
                float3 glow=0;
                float gloss=.25;
                float metal=0;
                float luma=dot(c,float3(.23,.68,.09));
                float2 xy=p.xy+float2(.33,.09)*p.z;
                #if defined(PASSAGE_MIDDLE) || defined(PASSAGE_VERTEX_SCAN) || defined(PASSAGE_SUIT)
                float key=0;
                #else
                float key=1-smoothstep(.45,2.0,length(fwidth(xy)));
                #endif
                #if defined(PASSAGE_FINISH_CLOSE)
                // Only the resolved nap and pores need this texture sample.
                float fine=0;
                UNITY_BRANCH if(key>0) fine=Grain(xy*1.56)-.5;
                #else
                float fine=Grain(xy*1.56)-.5;
                #endif
                float width=abs(p.x-6);
                float skin=0;

                // The jacket climbs behind the neck, above the tip of the beard.
                // Follow the slope of the collar in the scan so dark shoulders
                // receive the jacket weave, even on the silver-haired guests.
                bool highCollar=_ReceptionCoat.w>0 && p.z+1.75*(p.y-1538)<128 && c.b>.8*c.r;
                #if defined(PASSAGE_VOLUME)
                // Take the pattern gradients before branching. This lets a
                // coat pixel skip the hair, pores, eyelids and iris samples.
                float2 weave=float2(p.x+.21*p.z-.04*p.y,p.y+.11*p.z);
                float2 weaveWidth=fwidth(weave);
                float diagonal=(p.y+.65*p.x)/15;
                float barWidth=fwidth(diagonal);
                UNITY_BRANCH
                #endif
                if(p.y<1538 || highCollar)
                {
                    float coat=(1-smoothstep(.7,1.25,c.r/max(c.b,.001)))*(1-smoothstep(.10,.26,luma));
                    float leather=smoothstep(.008,.042,c.r-c.b);
                    float square=leather*smoothstep(75,102,-p.x)*step(1280,p.y)*step(82,p.z);
                    // Dry, charcoal worsted. A narrow chalk stripe follows the nap.
                    float stripe=Film(frac((p.x+p.z*.21-p.y*.04)/15)-.5,.048)*key;
                    float twill=sin(xy.x*4.1+xy.y*2.1)*key;
                    c=lerp(c,(luma*1.19+.003)*float3(.91,.96,1.04)*
                        (1+stripe*.46+twill*.064+fine*.21*key),coat);
                    gloss=lerp(gloss,.14,coat);
                    c=lerp(c,float3(.96,.94,.89)*min(.86,luma*3.0+.09),square);
                    if (_ReceptionCoat.w>0 && p.y>137)
                    {
                        #if defined(PASSAGE_HORIZON)
                        c*=lerp(1,_ReceptionCoat.rgb,coat*(1-square));
                        #else
                        // The broader stripes remain legible beyond the fine nap.
                        // Fade them out before sampling drops below two pixels.
                        #if !defined(PASSAGE_VOLUME)
                        float2 weave=float2(p.x+.21*p.z-.04*p.y,p.y+.11*p.z);
                        float2 weaveWidth=fwidth(weave);
                        #endif
                        float2 fade=1-smoothstep(2,9,weaveWidth);
                        #if defined(FINISH_CLOTH)
                        // Each coat has a single pattern. Skip both checks
                        // for a plain coat, including plain trouser legs.
                        float pattern=0;
                        UNITY_BRANCH if(_ReceptionCoat.w==2)
                            pattern=Film(frac(weave.x/19)-.5,.073)*fade.x;
                        else if(_ReceptionCoat.w==3)
                            pattern=max(Film(frac(weave.x/36)-.5,.05)*fade.x,
                                Film(frac(weave.y/41)-.5,.05)*fade.y);
                        #else
                        float chalk=Film(frac(weave.x/19)-.5,.073)*fade.x;
                        float check=max(Film(frac(weave.x/36)-.5,.05)*fade.x,
                            Film(frac(weave.y/41)-.5,.05)*fade.y);
                        float pattern=_ReceptionCoat.w<2 ? 0 : (_ReceptionCoat.w<3 ? chalk : check);
                        #endif
                        c*=lerp(1,_ReceptionCoat.rgb*(1+.76*pattern)/(1+.46*stripe),coat*(1-square));
                        #endif
                        c=lerp(c,c*(.46+2.1*_ReceptionSilk.rgb),square);
                    }
                    // Define the shirt band and knot by their cut. The scan
                    // bleeds tie colour onto the collar at the texture seams.
                    #if defined(PASSAGE_TUNED)
                    UNITY_BRANCH
                    #endif
                    if(p.y>1270 && p.z>48 && width<102)
                    {
                        float h=p.y-1455;
                        float w=abs(p.x-11+.037*max(0,-h));
                        float lapel=min(80,62+h*.335);
                        float cloth=smoothstep(48,80,p.z)*(1-smoothstep(1524,1538,p.y));
                        float shirt=(1-smoothstep(lapel-1,lapel,w))*smoothstep(1340,1350,p.y)*cloth;
                        float facing=smoothstep(lapel-2,lapel-1,w)*(1-smoothstep(lapel+6,lapel+14,w));
                        c=lerp(c,float3(.018,.019,.021)*(.65+.5*coat+.08*twill),facing*cloth);
                        float shade=saturate(.65+luma*.6);
                        float seam=Film(w-lapel+4,.63);
                        c=lerp(c,float3(.82,.85,.86)*shade*(1-.21*seam+.035*twill),shirt);
                        float knot=min(11+h*.59,3+(1509-p.y)*.87);
                        float blade=12+max(0,-h)*.242;
                        float edge=max(knot,min(blade,lapel-1))-w;
                        edge=min(edge,3+(1509-p.y)*.87-w);
                        float tie=smoothstep(-1,1,edge)*smoothstep(111,134,p.z)*step(p.y,1509);
                        c=lerp(c,float3(.019,.018,.016),leather*(1-smoothstep(33,50,w))*(1-smoothstep(1343,1350,p.y)));
                        float2 silk=p.xy*.128;
                        silk.x+=.5*floor(silk.y)+.1*sin(w*.47);
                        float spot=1-smoothstep(.055,.142,length(frac(silk)-.5));
                        float knotShadow=1-.68*Film(h,4)-.25*Film(edge,4);
                        c=lerp(c,float3(.023,.049,.093)*(.64+min(.074,luma)*6)*
                            (1+1.85*spot*key+.075*twill)*knotShadow,tie);
                        if (_ReceptionSilk.w>0)
                        {
                            #if !defined(PASSAGE_VOLUME)
                            float diagonal=(p.y+.65*p.x)/15;
                            float barWidth=fwidth(diagonal);
                            #endif
                            float bar=Film(frac(diagonal)-.5,.125)*(1-smoothstep(.06,.26,barWidth));
                            float motif=_ReceptionSilk.w<2 ? spot*key : (_ReceptionSilk.w<3 ? bar : 0);
                            c=lerp(c,(_ReceptionSilk.rgb+.15*motif)*(.64+min(.074,luma)*6)*
                                (1+.075*twill)*knotShadow,tie);
                        }
                        gloss+=tie*.18;
                        n.xy*=1-.39*max(shirt,tie);
                    }
                    // A dark facing beneath the waistcoat, and horn buttons.
                    if (p.y>952 && p.y<1288 && width<180)
                        c=lerp(c,float3(.016,.017,.019)+min(.17,luma)*float3(.48,.39,.28),leather);
                    // A watch chain drapes from a waistcoat button to the pocket.
                    #if defined(PASSAGE_TUNED)
                    UNITY_BRANCH if(p.x>=4 && p.x<=67 && p.y>1153 && p.y<1202 && p.z>=100)
                    #endif
                    {
                        float u=(p.x-4)/63;
                        float sag=1199-105*u+65*u*u;
                        float chain=Film(p.y-sag,2.6)*step(0,u)*step(u,1)*step(100,p.z);
                        float glint=sin(u*82);
                        c=lerp(c,float3(.78,.51,.21)*(.73+.26*glint),chain);
                        metal=chain*.57;
                        gloss+=chain*.34;
                        glow+=float3(.15,.09,.03)*chain;
                    }
                    if(p.y<137) { c*=float3(.22,.28,.36); gloss=.46; }
                    skin=step(180,width)*smoothstep(.18,.46,c.r)*step(600,p.y)*step(p.y,995);
                    c=lerp(c,c*float3(.77,.81,.86),skin);
                    // Clear the left coat hem when a speaker lifts his hand.
                    float cuffLimit=(_ReceptionCoat.w>0 && p.x<0) ? 230 : 215;
                    #if defined(FINISH_CLOTH)
                    UNITY_BRANCH
                    #endif
                    if (p.y>855 && p.y<1000 && width>cuffLimit)
                    {
                        float wrist=p.x<0?dot(p-float3(-296,927,-8),float3(-.101,-.927,-.362)):
                            dot(p-float3(291,914,61),float3(.012,-.978,.207));
                        float cuff=smoothstep(-15,-12,wrist)*(1-smoothstep(18,19,wrist));
                        c=lerp(c,float3(.53,.266,.184),smoothstep(17,18,wrist)*(1-smoothstep(30,39,wrist)));
                        c=lerp(c,float3(.64,.67,.71)*(1-.32*Film(wrist-15,.8)),cuff);
                        n.xy*=1-.77*cuff;
                        skin*=1-cuff;
                    }
                    c*=lerp(1,_ReceptionSkin.rgb,skin);
                }
                else
                {
                    float2 eye=p.xy-(p.x<9?float2(-21.8,1665.6):float2(40.4,1664.4));
                    float front=smoothstep(135,169,p.z);
                    float faceWidth=abs(p.x-9);
                    skin=smoothstep(.09,.38,c.r);
                    float hair=(1-smoothstep(.045,.22,c.r))*(1-Film(eye.y,11)*front);
                    float temples=smoothstep(48,79,faceWidth)*smoothstep(1550,1608,p.y);
                    float beard=1-smoothstep(1580,1620,p.y);
                    float cap=smoothstep(1650,1688,p.y);
                    // Blend the strand colours, keeping the two grain directions
                    // independent. Interpolating coordinates aliases at the temple.
                    float swathe=p.y-.29*p.z+.0021*(p.z-118)*(p.z-118)-.14*p.x;
                    float forelock=p.y-.08*p.z+.005*(p.x+11)*(p.x+11);
                    float2 drift=float2(1.5*Grain(.068*xy)+.39*Grain(.36*xy),.051*(p.x+p.y+p.z));
                    float fringe=smoothstep(148,202,p.z);
                    float chin=p.x+.29*p.z+.12*(p.y-1590)*sign(p.x-8);
                    float strandA=Grain((float2(swathe,0)+drift)*1.13);
                    float strandB=Grain((float2(forelock,0)+drift)*1.22);
                    float strands=lerp(Grain((float2(chin,0)+drift)*1.52),lerp(strandA,strandB,fringe),cap);
                    float pewter=.16+.26*temples+.41*beard;
                    float lock=Grain((float2(swathe,0)+drift)*float2(.23,.6));
                    float flecks=pewter*smoothstep(.32,.96,strands)*(.31+lock)*key;
                    float3 baseHair=float3(.82,.65,.55)*(.008+.018*lock+.34*luma);
                    if (_ReceptionHair.w>0)
                    {
                        // Retain the upper lip and the parting in the scanned
                        // hair. Trim only below the cheeks, clear of the collar.
                        float jaw=smoothstep(112,155,p.z)*(1-smoothstep(1603,1616,p.y));
                        float moustache=smoothstep(1594,1601,p.y+.005*faceWidth*faceWidth)*
                            (1-smoothstep(28,40,faceWidth));
                        float goatee=1-smoothstep(12,23,faceWidth-.1*(p.y-1555));
                        float cut=_ReceptionHair.w==2 ? 1 : (_ReceptionHair.w==3 ? 1-goatee : 0);
                        float shave=jaw*(1-moustache)*cut;
                        float3 cheek=float3(.51,.226,.158)*(.57+.38*smoothstep(1541,1607,p.y));
                        c=lerp(c,cheek*(.92+.17*strands),shave*hair);
                        skin=lerp(skin,1,shave);
                        hair*=1-shave;
                        if (_ReceptionHair.w==4)
                        {
                            float cheekLine=1584+.011*faceWidth*faceWidth+3*strands;
                            float whiskers=front*(1-smoothstep(cheekLine,cheekLine+4,p.y));
                            hair=max(hair,whiskers);
                            skin*=1-whiskers;
                        }
                        float silver=saturate((_ReceptionSkin.w-.64)*1.17);
                        baseHair=_ReceptionHair.rgb*(.38+.75*lock+min(.49,luma*2.6)+
                            .72*(strands-.5)*key);
                        baseHair+=silver*temples*float3(.065,.066,.064)*lock;
                        flecks*=silver;
                    }
                    c=lerp(c,baseHair+float3(.118,.117,.117)*flecks,hair);
                    n.xy*=1-.73*hair;
                    float flush=(Grain(xy*.19)-.5)*.28+(Grain(xy*.056)-.5)*.16;
                    float pores=key*fine;
                    // A little warmth at the nose and fine creases around the lids.
                    float socket=Film(length(eye*float2(.74,1)),20)*front;
                    float bag=Film(eye.y+8.7-.023*eye.x*eye.x,.98)*Film(eye.x,15)*front;
                    float outer=max(faceWidth-43,0);
                    float crinkle=Film(outer-7,8)*front*(Film(eye.y+outer*.42+3,1.05)+
                        Film(eye.y+outer*.15+1,.8));
                    float y=p.y+.0027*faceWidth*faceWidth+1.2*sin(p.x*.14);
                    float forehead=(Film(y-1694,.93)+.73*Film(y-1702,.88))*front*Film(faceWidth,39);
                    float groove=Film(faceWidth-8-.11*(p.y-1682),1.3)*Film(p.y-1681,10)*front;
                    float smile=Film(faceWidth-17+.56*(p.y-1620),2.3)*Film(p.y-1607,21)*front;
                    float age=.15*socket+(.28*bag+.23*crinkle+.22*forehead+.28*groove+.23*smile)*key;
                    age*=_ReceptionSkin.w;
                    float3 flesh=c*float3(.72+flush,.775,.87)*(1-age+.26*pores);
                    flesh*=lerp(1,_ReceptionSkin.rgb,smoothstep(1540,1580,p.y+.64*max(0,p.z-135)));
                    c=lerp(c,flesh,skin);
                    n.xy+=skin*key*.105*float2(fine,Grain(xy*1.5+53)-.5);
                    gloss=lerp(.24,.39+.16*pores,skin);
                    #if defined(PASSAGE_TUNED)
                    UNITY_BRANCH
                    #endif
                    if (abs(eye.x)<17 && abs(eye.y)<9 && front>0)
                        Eye(eye,sign(p.x-9),front,key,pores,c,n,gloss,glow);
                }

                InputData d=(InputData)0;
                d.positionWS=i.world;
                #if defined(PASSAGE_VERTEX_SCAN)
                d.normalWS=normalize(i.normal);
                #else
                float3 N=normalize(i.normal), T=normalize(i.tangent.xyz);
                float3 B=cross(N,T)*i.tangent.w;
                d.normalWS=normalize(T*n.x+B*n.y+N*n.z);
                #endif
                d.viewDirectionWS=GetWorldSpaceNormalizeViewDir(i.world);
                d.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.pos);
                #if defined(PASSAGE_VERTEX_SCAN) || defined(PASSAGE_SUIT)
                d.bakedGI=i.ambient.rgb;
                #else
                d.bakedGI=SampleSH(d.normalWS);
                #endif
                d.shadowMask=1;
                #ifdef _ADDITIONAL_LIGHTS_VERTEX
                    d.vertexLighting=VertexLighting(i.world,d.normalWS);
                #endif
                SurfaceData s=(SurfaceData)0;
                s.albedo=c;
                s.alpha=1;
                s.metallic=metal;
                s.smoothness=gloss;
                s.occlusion=1;
                s.normalTS=n;
                s.emission=glow+skin*c*float3(.042,.017,.013);
                #if defined(PASSAGE_VERTEX_SCAN) || defined(PASSAGE_SUIT)
                // Use URP's diffuse light loop with the same lamp colours,
                // attenuation and shadows. Fold a broad highlight into the
                // response instead of evaluating a specular lobe per lamp.
                s.albedo=.96*c+.009;
                s.emission+=_GlossyEnvironmentColor.rgb*i.ambient.w;
                #if defined(PASSAGE_TUNED)
                half3 diffuse=d.bakedGI*s.albedo;
                #if defined(PASSAGE_TUNED_SUIT)
                BRDFData matte=(BRDFData)0;
                matte.diffuse=s.albedo;
                diffuse+=GallerySpots(d,matte,false);
                #endif
                half4 lit=half4(diffuse+s.emission,1);
                #else
                half4 lit=UniversalFragmentBlinnPhong(d,s);
                #endif
                #else
                #if defined(PASSAGE_CLOSE)
                // Keep the moving normal map and the tilt of the highlight
                // near the eyes. The gallery's fixed lamps share one broad
                // specular lobe. Shadowed spotlights remain in URP's loop.
                half3 incoming;
                half3 lamps=GalleryDiffuse(i.world,d.normalWS,incoming);
                d.bakedGI+=lamps;
                BRDFData brdf;
                InitializeBRDFData(s,brdf);
                half3 sheen=brdf.specular*DirectBRDFSpecular(brdf,d.normalWS,incoming,d.viewDirectionWS);
                s.emission+=lamps*sheen*saturate(4*dot(incoming,d.normalWS));
                #endif
                #if defined(PASSAGE_TUNED_CLOSE)
                // Reuse the same BRDF for normal-mapped skin, probe reflections
                // and direct light. The gallery has no directional light.
                half3 indirect=GlobalIllumination(brdf,(BRDFData)0,0,d.bakedGI,1,
                    i.world,d.normalWS,d.viewDirectionWS,d.normalizedScreenSpaceUV);
                half4 lit=half4(indirect+GallerySpots(d,brdf,true)+s.emission,1);
                #else
                half4 lit=UniversalFragmentPBR(d,s);
                #endif
                #endif
                #if defined(PASSAGE_GALLERY)
                // The perspective projection puts eye depth in clip W. Its
                // reciprocal arrives in SV_Position, even for the distant
                // silhouettes that otherwise need no per-pixel world position.
                lit.rgb=MixFog(lit.rgb,ComputeFogFactorZ0ToFar(max(0,rcp(i.pos.w)-_ProjectionParams.y)));
                #else
                if (_ReceptionCoat.w>0)
                    lit.rgb=MixFog(lit.rgb,ComputeFogFactorZ0ToFar(max(0,-TransformWorldToView(i.world).z-_ProjectionParams.y)));
                #endif
                return lit;
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}

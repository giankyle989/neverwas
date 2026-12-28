using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        Transform panels;
        public Shader plateShader;
        Material plateInk;
        Material wood, inset, ivory, brass, dark, enamel, lamp, ocean, rug, gold;
        Mesh rim, screw, rosette, cup;

        // Turn a section around local Y. For the plaque, spread the quadrants
        // apart to form straight rails with the same roll through each corner.
        // Section points are (radius, projection) in millimetres.
        static Mesh Moulding(string name, float rise, float run, params (float r,float y)[] section)
        {
            bool round=run==0;
            int steps=round?10:7, count=steps*4;
            var vertices=new Vector3[count*section.Length];
            var normals=new Vector3[vertices.Length];
            var triangles=new int[6*count*(section.Length-1)];
            int t=0;
            for(int k=0;k<count;k++)
            {
                int q=k/steps;
                float a=(q+(k%steps)/(float)(round?steps:steps-1))*PI*.5f;
                Vector3 radius=V(Cos(a),0,-Sin(a));
                Vector3 origin=V(q==0||q==3?rise:-rise,0,q<2?-run:run);
                for(int j=0;j<section.Length;j++)
                {
                    int i=j*count+k;
                    var p=section[j];
                    vertices[i]=(origin+radius*p.r+Vector3.up*p.y)*.001f;
                    var before=section[Max(0,j-1)];
                    var after=section[Min(section.Length-1,j+1)];
                    normals[i]=(radius*(after.y-before.y)-Vector3.up*(after.r-before.r)).normalized;
                    if(j==0) continue;
                    int next=j*count+(k+1)%count;
                    triangles[t++]=i-count; triangles[t++]=next-count; triangles[t++]=i;
                    triangles[t++]=i; triangles[t++]=next-count; triangles[t++]=next;
                }
            }
            return new Mesh { name=name, vertices=vertices, normals=normals, triangles=triangles };
        }

        void Fitting(Mesh shape, Material finish, Vector3 centre, bool vertical=false)
        {
            var part=new GameObject(shape.name,typeof(MeshFilter),typeof(MeshRenderer));
            part.transform.SetParent(panels,false);
            part.transform.SetPositionAndRotation(centre,vertical?Quaternion.identity:Quaternion.Euler(0,0,90));
            part.GetComponent<MeshFilter>().sharedMesh=shape;
            part.GetComponent<MeshRenderer>().sharedMaterial=finish;
        }

        void Hardware()
        {
            rim=Moulding("Rolled lip",64,160,(16,-1),(16,12),(15.7f,14),(14.8f,15.7f),
                (13.4f,16.6f),(11.5f,16.8f),(9.9f,16.4f),(8.4f,15.5f),(8,14),(8,12));
            screw=Moulding("Screw head",0,0,(6,0),(6,.35f),(5.6f,.85f),(4.8f,1.1f),(0,1.25f));
            rosette=Moulding("Lamp rosette",0,0,(92,-2),(92,4),(91,7),(88,9),(85,9),
                (82,7),(80,7),(79,10),(74,13),(70,13),(67,11),(62,12),(47,15),
                (40,19),(36,24),(34,29),(35,31),(34,34),(30,36),(22,36),(14,36));
            cup=Moulding("Globe cup",0,0,(0,-18),(14,-18),(21,-15),(23,-11),(22,-7),
                (21,0),(19,12),(20,20),(26,25),(33,28),(35,32),(33,36),(29,38),
                (34,42),(44,46),(53,53),(59,62),(60,67),(59,69),(62,72),(62,76),(59,79),(51,79));
        }

        GameObject Part(PrimitiveType type, Material m, Vector3 at, Vector3 size)
        {
            var part = GameObject.CreatePrimitive(type);
            Destroy(part.GetComponent<Collider>());
            part.transform.SetParent(panels,false);
            part.transform.position=at;
            part.transform.localScale=size;
            var r = part.GetComponent<Renderer>();
            r.sharedMaterial=m;
            if (m==lamp || m==ocean) r.shadowCastingMode=ShadowCastingMode.Off;
            return part;
        }

        GameObject Box(Material m,float x,float y,float z,float w,float h,float d) =>
            Part(PrimitiveType.Cube,m,V(x,y,z),V(w,h,d));

        void Disc(Material m,float x,float y,float z,float diameter,float depth)
        {
            var disc=Part(PrimitiveType.Cylinder,m,V(x,y,z),V(diameter,depth*.5f,diameter));
            disc.transform.rotation=Quaternion.Euler(0,0,90);
        }

        void Glow(Vector3 at,Color color,float power,float range,bool shadows=false)
        {
            var l = new GameObject("Bounce").AddComponent<Light>();
            l.transform.position=at;
            l.type=LightType.Point;
            l.color=color;
            l.intensity=power;
            l.range=range;
            if (shadows)
            {
                l.shadows=LightShadows.Soft;
                l.shadowCustomResolution=512;
                l.shadowBias=.035f;
                l.shadowNormalBias=.16f;
                l.shadowNearPlane=.05f;
            }
        }

        void Corridor()
        {
            panels = new GameObject("Panelled passage").transform;
            RenderSettings.ambientMode=AmbientMode.Trilight;
            RenderSettings.ambientSkyColor=new Color(.42f,.46f,.55f);
            RenderSettings.ambientEquatorColor=new Color(.33f,.3f,.29f);
            RenderSettings.ambientGroundColor=new Color(.23f,.16f,.125f);
            RenderSettings.fog=true;
            RenderSettings.fogMode=FogMode.ExponentialSquared;
            RenderSettings.fogDensity=.065f;
            RenderSettings.fogColor=new Color(.18f,.23f,.3f);
            wood=finishes[1]; inset=finishes[2]; ivory=finishes[3]; rug=finishes[4];
            brass=finishes[5]; dark=finishes[6]; enamel=finishes[7];
            lamp=finishes[8]; ocean=finishes[9]; gold=finishes[10];

            Hardware();
            for (int i=-2;i<=4;i++) Bay(i*3,i);
            foreach (float end in new[]{-6.2f,13.45f})
            {
                Box(wood,0,1.35f,end,2.7f,2.7f,.14f);
                Box(inset,0,1.12f,end,.97f,2.24f,.19f);
                Box(dark,0,1.55f,end,.62f,.78f,.21f);
                Box(brass,0,1.55f,end,.026f,.78f,.22f);
                Box(brass,0,1.55f,end,.62f,.025f,.22f);
            }
            StaticBatchingUtility.Combine(panels.gameObject);
            QualitySettings.realtimeReflectionProbes = true;
            var probe = new GameObject("Brass reflections").AddComponent<ReflectionProbe>();
            probe.mode=ReflectionProbeMode.Realtime;
            probe.refreshMode=ReflectionProbeRefreshMode.OnAwake;
            probe.timeSlicingMode=ReflectionProbeTimeSlicingMode.NoTimeSlicing;
            probe.transform.position=V(0,1.42f,0);
            probe.size=V(3,3,32);
            probe.resolution=256;
            probe.boxProjection=true;
            probe.intensity=1.18f;
        }

        void Bay(float z,int index)
        {
            Box(inset,0,-.047f,z,2.7f,.08f,3);
            Box(rug,0,-.01f,z,1.67f,.022f,3);
            Box(ivory,0,2.71f,z,2.74f,.1f,3);
            foreach(int s in new[]{-1,1})
            {
                Box(gold,s*.784f,.002f,z,.02f,.002f,3);
                Box(dark,s*.75f,.002f,z,.035f,.002f,3);
                Box(gold,s*.716f,.002f,z,.009f,.002f,3);
                for(int stitch=0;stitch<20;stitch++)
                    Box(gold,s*.748f,.004f,z-1.425f+stitch*.15f,.019f,.002f,.019f).transform.Rotate(0,45,0);
                Box(ivory,s*1.36f,1.72f,z,.09f,1.97f,3);
                Box(wood,s*1.34f,.45f,z,.11f,.9f,3);
                for(int a=-2;a<=2;a++)
                {
                    Box(inset,s*1.287f,.474f,z+a*.6f,.024f,.585f,.49f);
                    Box(wood,s*1.268f,.474f,z+a*.6f,.031f,.516f,.418f);
                }
                Box(wood,s*1.274f,.08f,z,.085f,.16f,3);
                Box(brass,s*1.244f,.16f,z,.035f,.016f,3);
                Box(inset,s*1.268f,.885f,z,.092f,.088f,3);
                Box(wood,s*1.257f,.946f,z,.145f,.052f,3);
                Box(brass,s*1.211f,.913f,z,.02f,.014f,3);
                Box(wood,s*1.287f,2.51f,z,.09f,.22f,3);
                Box(brass,s*1.231f,2.425f,z,.03f,.014f,3);
                Box(inset,s*1.225f,2.553f,z,.085f,.088f,3);
                Box(enamel,s*1.18f,2.625f,z,.18f,.08f,3);
                Box(wood,s*1.29f,1.68f,z+1.45f,.089f,1.47f,.15f);
                Box(inset,s*1.234f,1.7f,z+1.45f,.034f,1.36f,.083f);
            }
            Box(enamel,0,2.61f,z+1.45f,2.35f,.14f,.125f);
            Box(brass,0,2.54f,z+1.45f,2.28f,.016f,.055f);
            Cabin(z,32+index*2);
            foreach (float delta in new[]{-.74f,.74f})
            {
                float c=z+delta;
                Disc(wood,-1.31f,1.62f,c,.693f,.055f);
                Disc(brass,-1.28f,1.62f,c,.649f,.07f);
                Disc(dark,-1.242f,1.62f,c,.527f,.045f);
                Disc(gold,-1.219f,1.62f,c,.481f,.025f);
                Disc(ocean,-1.204f,1.62f,c,.425f,.014f);
                for(int b=0;b<12;b++)
                {
                    float angle=b*PI/6;
                    Disc(gold,-1.24f,1.62f+.292f*Sin(angle),c+.292f*Cos(angle),.026f,.028f);
                }
                Disc(brass,-1.209f,1.62f,c+.252f,.047f,.069f);
                Disc(brass,-1.209f,1.62f,c-.252f,.047f,.069f);
            }
            Part(PrimitiveType.Cylinder,brass,V(0,2.598f,z),V(.408f,.067f,.408f));
            Part(PrimitiveType.Sphere,lamp,V(0,2.545f,z),V(.346f,.243f,.346f));
            Part(PrimitiveType.Cylinder,brass,V(0,2.43f,z),V(.102f,.022f,.102f));
            Glow(V(0,2.28f,z),new Color(1,.795f,.573f),2.35f,4.8f,index==0);
            Glow(V(-1.02f,1.64f,z+.72f),new Color(.28f,.65f,1),1.36f,3.6f);
            Glow(V(.8f,1.84f,z-.91f),new Color(1,.695f,.398f),1.45f,3.4f,index==0);
            float wall=z-.91f;
            Fitting(rosette,brass,V(1.315f,1.79f,wall));
            Disc(brass,1.179f,1.79f,wall,.028f,.214f);
            Disc(gold,1.274f,1.79f,wall,.045f,.012f);
            Disc(gold,1.111f,1.79f,wall,.038f,.01f);
            Fitting(cup,brass,V(1.08f,1.79f,wall),true);
            var globe=Part(PrimitiveType.Sphere,lamp,V(1.08f,1.94f,wall),V(.179f,.234f,.179f));
            var opal=new MaterialPropertyBlock();
            opal.SetColor("_EmissionColor",new Color(3.2f,1.82f,.64f));
            globe.GetComponent<Renderer>().SetPropertyBlock(opal);
        }

        void Cabin(float z,int number)
        {
            Box(wood,1.247f,1.12f,z,.148f,2.24f,1.019f);
            Box(dark,1.165f,1.081f,z,.025f,2.162f,.899f);
            Box(inset,1.15f,1.08f,z,.041f,2.14f,.88f);
            foreach (int s in new[]{-1,1})
            {
                Box(wood,1.17f,1.108f,z+s*.498f,.178f,2.216f,.102f);
                Box(inset,1.076f,1.102f,z+s*.493f,.022f,2.204f,.058f);
                Box(gold,1.063f,1.102f,z+s*.477f,.009f,2.204f,.008f);
                foreach(float h in new[]{.527f,1.514f})
                {
                    Box(wood,1.132f,h,z+s*.187f,.05f,.825f,.325f);
                    Box(inset,1.107f,h,z+s*.187f,.019f,.772f,.273f);
                    foreach (int edge in new[]{-1,1})
                    {
                        Box(inset,1.1f,h,z+s*.187f+edge*.149f,.018f,.808f,.009f);
                        Box(inset,1.1f,h+edge*.402f,z+s*.187f,.018f,.009f,.306f);
                    }
                }
            }
            Box(inset,1.155f,2.206f,z,.197f,.105f,1.162f);
            Box(wood,1.138f,2.282f,z,.244f,.054f,1.22f);
            Box(brass,1.05f,2.174f,z,.024f,.009f,1.12f);
            Box(wood,1.103f,1.51f,z,.063f,.181f,.381f);
            var centre=V(1.0715f,1.51f,z);
            Fitting(rim,brass,centre);
            var plate=Box(dark,1.0645f,1.51f,z,.015f,.146f,.338f);
            var glaze=new MaterialPropertyBlock();
            glaze.SetColor("_BaseColor",new Color(.09f,.13f,.15f));
            glaze.SetFloat("_Smoothness",.55f);
            plate.GetComponent<Renderer>().SetPropertyBlock(glaze);
            foreach(int s in new[]{-1,1})
            {
                float fastener=z+.143f*s;
                Disc(dark,1.057f,1.51f,fastener,.014f,.0006f);
                Fitting(screw,brass,V(1.0568f,1.51f,fastener));
                Box(dark,1.05555f,1.51f,fastener,.00035f,.0013f,.0104f).transform.Rotate(s>0?22:-39,0,0);
                Box(brass,1.094f,.438f,z+s*.431f,.029f,.189f,.021f);
            }
            var letters = new GameObject("Cabin").AddComponent<TextMesh>();
            letters.transform.position=V(1.0565f,1.51f,z);
            letters.transform.rotation=Quaternion.Euler(0,90,0);
            letters.fontSize=100;
            letters.characterSize=.0104f;
            letters.anchor=TextAnchor.MiddleCenter;
            letters.text="C "+number;
            letters.color=new Color(1,.87f,.63f);
            // The default TextMesh material draws over passing characters.
            var label=letters.GetComponent<MeshRenderer>();
            if (!plateInk) plateInk=new Material(plateShader) { mainTexture=label.sharedMaterial.mainTexture };
            label.sharedMaterial=plateInk;
            var line=Part(PrimitiveType.Quad,plateInk,V(1.0568f,1.51f,z),V(.338f,.146f,1));
            line.transform.rotation=letters.transform.rotation;
            var gilt=new MaterialPropertyBlock();
            gilt.SetFloat("_Pinline",1);
            line.GetComponent<Renderer>().SetPropertyBlock(gilt);
            Box(brass,1.113f,1.002f,z-.368f,.056f,.243f,.058f);
            Disc(brass,1.06f,1.039f,z-.368f,.042f,.108f);
            Part(PrimitiveType.Sphere,gold,V(1.011f,1.039f,z-.368f),V(.081f,.073f,.073f));
            Disc(dark,1.08f,.944f,z-.368f,.016f,.016f);
        }
    }
}

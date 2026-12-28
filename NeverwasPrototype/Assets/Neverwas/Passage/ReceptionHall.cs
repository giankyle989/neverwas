using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        // Build once. Each five-metre section can be culled independently.
        // Only the guests need to cast shadows into the pools below the lights.
        readonly Dictionary<Material,List<CombineInstance>> joinery = new();
        readonly List<Mesh> hallMeshes = new();
        readonly List<(MeshFilter filter, Mesh full, Mesh compact)> galleryDetail = new();
        readonly List<(MeshFilter filter, Mesh source, Mesh[] bays)> aisleSurfaces = new();
        const int AisleBays=6;
        int aisleBay=-1;
        Mesh smallCup,smallRosette,smallGlobe;
        uint galleryTriangles;
        Mesh block, globe, drum, bead, bowl;
        static readonly Color OpalLight = new Color(1,.81f,.60f);

        void ReceptionHall()
        {
            panels = new GameObject("Reception gallery").transform;
            panels.SetParent(transform,false);
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.49f,.52f,.62f);
            RenderSettings.ambientEquatorColor = new Color(.39f,.36f,.34f);
            RenderSettings.ambientGroundColor = new Color(.29f,.20f,.15f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = .023f;
            RenderSettings.fogColor = new Color(.18f,.22f,.28f);
            wood=finishes[1]; inset=finishes[2]; ivory=finishes[3]; rug=finishes[4];
            brass=finishes[5]; dark=finishes[6]; enamel=finishes[7];
            lamp=finishes[8]; ocean=finishes[9]; gold=finishes[10];

            Mesh Primitive(PrimitiveType type)
            {
                var template=Part(type,wood,Vector3.zero,Vector3.one);
                var mesh=template.GetComponent<MeshFilter>().sharedMesh;
                Destroy(template);
                return mesh;
            }
            block=Primitive(PrimitiveType.Cube);
            globe=Primitive(PrimitiveType.Sphere);
            drum=Primitive(PrimitiveType.Cylinder);
            Hardware();
            bead=Moulding("Beaded surround",0,0,(505,-14),(505,7),(499,17),(489,21),
                (479,19),(472,12),(464,11),(463,22),(458,28),(450,30),(442,26),(438,19),(438,-14));
            bowl=Moulding("Opaline bowl",0,0,(362,0),(359,26),(345,51),(318,80),
                (276,107),(209,133),(131,152),(53,160),(0,162));
            hallMeshes.AddRange(new[]{rim,screw,rosette,cup,bead,bowl});
            if(performanceStudy)
            {
                // Keep the lips, widest points and recesses of the turned profiles.
                smallCup=SmallFitting(cup,0,1,3,5,6,7,8,10,12,14,16,18,19,20,22);
                smallRosette=SmallFitting(rosette,0,1,3,5,6,8,10,12,13,15,16,18,20);
                smallGlobe=SmallFitting(globe);
                hallMeshes.AddRange(new[]{smallCup,smallRosette,smallGlobe});
            }

            for(int i=0;i<6;i++)
            {
                float z=-3.5f+5*i;
                Parquet(z);
                GallerySide(-1,z);
                GallerySide(1,z);
                Coffers(z);
                Pendant(z);
                FinishSection("Bay "+(i+1));
            }
            Bulkhead(-1);
            Bulkhead(1);
            if(flowStudy) FlowDoors();
            if(evacuation) BuildRelease();
            if(efficiencyStudy) PrepareGalleryLighting();
            if(performanceStudy)
            {
                uint compact=galleryTriangles;
                foreach(var part in galleryDetail)
                    compact-=(part.full.GetIndexCount(0)-part.compact.GetIndexCount(0))/3;
                Debug.Log($"Reception combined gallery triangles: reference {galleryTriangles}, optimized {compact}");
                if(finishStudy)
                {
                    var triangles=new uint[AisleBays];
                    for(int bay=0;bay<AisleBays;bay++)
                    {
                        triangles[bay]=compact;
                        foreach(var part in aisleSurfaces)
                            triangles[bay]-=(part.source.GetIndexCount(0)-part.bays[bay].GetIndexCount(0))/3;
                    }
                    Debug.Log($"Reception combined gallery triangles from aisle: {string.Join(", ",triangles)}");
                    RenderPipelineManager.beginCameraRendering+=SelectAisleMesh;
                }
            }

            QualitySettings.realtimeReflectionProbes=true;
            var probe=new GameObject("Polished brass").AddComponent<ReflectionProbe>();
            probe.transform.SetParent(panels,false);
            probe.transform.position=V(0,1.7f,9);
            probe.mode=ReflectionProbeMode.Realtime;
            probe.refreshMode=ReflectionProbeRefreshMode.OnAwake;
            probe.timeSlicingMode=ReflectionProbeTimeSlicingMode.NoTimeSlicing;
            probe.size=V(12.2f,4.6f,30.2f);
            probe.resolution=256;
            probe.boxProjection=true;
            probe.intensity=1.18f;
        }

        void ReleaseHall()
        {
            if(finishStudy) RenderPipelineManager.beginCameraRendering-=SelectAisleMesh;
            aisleSurfaces.Clear();
            if(efficiencyStudy) ReleaseGalleryLighting();
            if(panels) Destroy(panels.gameObject);
            foreach(var mesh in hallMeshes) Destroy(mesh);
            hallMeshes.Clear();
            galleryDetail.Clear();
            galleryTriangles=0;
        }

        // Round Moulding profiles have 40 vertices per ring. Keep alternate
        // samples and their original normals. The plain opal uses a unit sphere.
        Mesh SmallFitting(Mesh source,params int[] rings)
        {
            const int sides=20;
            bool sphere=source==globe;
            int rows=sphere?11:rings.Length;
            var points=sphere?null:source.vertices;
            var shading=sphere?null:source.normals;
            var vertices=new Vector3[rows*sides];
            var normals=new Vector3[vertices.Length];
            var faces=new List<int>(6*sides*(rows-1));
            for(int j=0;j<rows;j++)
            for(int k=0;k<sides;k++)
            {
                int i=j*sides+k, next=j*sides+(k+1)%sides;
                if(sphere)
                {
                    float a=k*2*PI/sides,b=j*PI/(rows-1);
                    float r=j==0 || j==rows-1 ? 0 : Sin(b);
                    normals[i]=V(Cos(a)*r,-Cos(b),-Sin(a)*r);
                    vertices[i]=normals[i]*.5f;
                }
                else
                {
                    int sample=rings[j]*40+k*2;
                    vertices[i]=points[sample];
                    normals[i]=shading[sample];
                }
                if(j==0) continue;
                if(j>1 || source==rosette)
                {
                    faces.Add(i-sides); faces.Add(next-sides); faces.Add(i);
                }
                if(!sphere || j<rows-1)
                {
                    faces.Add(i); faces.Add(next-sides); faces.Add(next);
                }
            }
            return new Mesh { name=source.name+" compact",vertices=vertices,normals=normals,triangles=faces.ToArray() };
        }

        void SetGalleryDetail(bool optimized)
        {
            SetAisleBay(-1);
            foreach(var part in galleryDetail)
                if(part.filter) part.filter.sharedMesh=optimized ? part.compact : part.full;
        }

        // The camera can turn freely anywhere on the central promenade.
        // For each five-metre span keep a triangle if even one corner of
        // the padded eye volume lies in front of its plane. No occlusion
        // guesses, changes to vertex attributes or changes to draw order.
        void PrepareAisleMesh(MeshFilter filter,Mesh source)
        {
            var points=source.vertices;
            var indices=source.triangles;
            var visible=new List<int>[AisleBays];
            for(int bay=0;bay<AisleBays;bay++) visible[bay]=new List<int>(indices.Length);
            for(int i=0;i<indices.Length;i+=3)
            {
                int a=indices[i], b=indices[i+1], c=indices[i+2];
                var n=Vector3.Cross(points[b]-points[a],points[c]-points[a]);
                float limit=Vector3.Dot(n,points[a]);
                // Support point along n. Add 10 cm around each volume,
                // including the seams and the camera's 3.5 cm near plane.
                float xy=Abs(n.x)*.8f+n.y*(n.y>0 ? 2 : 1.45f);
                float z=n.z>0 ? -.9f : -6.1f;
                for(int bay=0;bay<AisleBays;bay++)
                {
                    if(xy+n.z*(z+bay*5)<limit) continue;
                    var list=visible[bay];
                    list.Add(a); list.Add(b); list.Add(c);
                }
            }
            var bays=new Mesh[AisleBays];
            for(int bay=0;bay<AisleBays;bay++)
            {
                var list=visible[bay];
                if(list.Count==0 || list.Count==indices.Length)
                {
                    bays[bay]=source;
                    continue;
                }
                var mesh=Instantiate(source);
                mesh.name=source.name+" from aisle "+(bay+1);
                mesh.SetTriangles(list,0,false);
                mesh.UploadMeshData(true);
                hallMeshes.Add(mesh);
                bays[bay]=mesh;
            }
            aisleSurfaces.Add((filter,source,bays));
        }

        void SelectAisleMesh(ScriptableRenderContext context,Camera camera)
        {
            // Probes, editor views and cameras outside the walk and tour
            // envelope get all faces. Never override the disabled renderer.
            if(!isActiveAndEnabled || !HallFast12 || HallReference) return;
            int bay=-1;
            if(camera==eye && !camera.orthographic)
            {
                var at=camera.transform.position;
                if(Abs(at.x)<=.7f && at.y>=1.55f && at.y<=1.9f && at.z>=-6 && at.z<24)
                    bay=Min(AisleBays-1,FloorToInt((at.z+6)/5));
            }
            SetAisleBay(bay);
        }

        void SetAisleBay(int bay)
        {
            if(aisleBay==bay) return;
            aisleBay=bay;
            foreach(var part in aisleSurfaces)
                if(part.filter) part.filter.sharedMesh=bay<0 ? part.source : part.bays[bay];
        }

        void SetPiece(Mesh shape,Material finish,Vector3 at,Vector3 size,Quaternion rotation)
        {
            if(!joinery.TryGetValue(finish,out var pieces))
                joinery[finish]=pieces=new List<CombineInstance>();
            pieces.Add(new CombineInstance { mesh=shape,transform=Matrix4x4.TRS(at,rotation,size) });
        }

        void Trim(Material m,float x,float y,float z,float w,float h,float d,float yaw=0) =>
            SetPiece(block,m,V(x,y,z),V(w,h,d),Quaternion.Euler(0,yaw,0));

        void Turn(Mesh shape,Material finish,Vector3 at,float scale,float roll=0) =>
            SetPiece(shape,finish,at,Vector3.one*scale,Quaternion.Euler(0,0,roll));

        void FinishSection(string section,Transform parent=null,bool movable=false)
        {
            Mesh Combine(string name,CombineInstance[] pieces)
            {
                var mesh=new Mesh { name=name };
                mesh.CombineMeshes(pieces);
                if(!finishStudy) mesh.UploadMeshData(true);
                hallMeshes.Add(mesh);
                return mesh;
            }
            foreach(var pair in joinery)
            {
                var pieces=pair.Value.ToArray();
                var mesh=Combine(section+" / "+pair.Key.name,pieces);
                var part=new GameObject(mesh.name,typeof(MeshFilter),typeof(MeshRenderer));
                part.transform.SetParent(parent ? parent : panels,false);
                var filter=part.GetComponent<MeshFilter>();
                filter.sharedMesh=mesh;
                var renderer=part.GetComponent<MeshRenderer>();
                renderer.sharedMaterial=pair.Key;
                renderer.shadowCastingMode=ShadowCastingMode.Off;
                if(!performanceStudy) continue;
                galleryTriangles+=mesh.GetIndexCount(0)/3;
                bool changed=false;
                for(int i=0;i<pieces.Length;i++)
                {
                    var shape=pieces[i].mesh;
                    if(shape==globe) pieces[i].mesh=smallGlobe;
                    else if((shape==cup || shape==rosette) && pieces[i].transform.lossyScale.x<1.5f)
                        pieces[i].mesh=shape==cup ? smallCup : smallRosette;
                    else continue;
                    changed=true;
                }
                var compact=changed ? Combine(mesh.name+" compact",pieces) : mesh;
                if(changed) galleryDetail.Add((filter,mesh,compact));
                if(finishStudy)
                {
                    // Door leaves and the lever rotate in local space.
                    if(!movable) PrepareAisleMesh(filter,compact);
                    if(changed) compact.UploadMeshData(true);
                    mesh.UploadMeshData(true);
                }
            }
            joinery.Clear();
        }

        Transform flowDoors;

        void FlowDoors()
        {
            flowDoors=new GameObject("Queue doorways").transform;
            flowDoors.SetParent(panels,false);
            // Keep a full-length promenade open even when both adjacent
            // queues tighten up. The eye stops one shoulder inside each rail.
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*.925f;
                SetPiece(drum,brass,V(x,.785f,9),V(.044f,14.8f,.044f),Quaternion.Euler(90,0,0));
                for(int i=0;i<=12;i++)
                {
                    if(i==4 || i==8) continue; // The door piers carry the rail.
                    float z=-5.65f+i*(29.3f/12);
                    Trim(inset,x,.38f,z,.043f,.76f,.043f);
                    Trim(brass,x,.036f,z,.095f,.072f,.095f);
                    Trim(brass,x,.728f,z,.063f,.088f,.063f);
                }
            }
            FinishSection("Promenade rails",flowDoors);
            foreach(float z in DoorDepths)
            {
                for(int side=-1;side<=1;side+=2)
                {
                    float centre=side*DoorCentre;
                    for(int i=-1;i<=1;i++)
                    {
                        float x=centre+i*PierSpacing;
                        Trim(inset,x,1.23f,z,.205f,2.46f,.26f);
                        foreach(float y in new[]{.14f,2.32f})
                        {
                            Trim(wood,x,y,z,.265f,.28f,.33f);
                            Trim(brass,x,y,z,.28f,.032f,.34f);
                        }
                        for(int face=-1;face<=1;face+=2)
                        {
                            for(int rib=-1;rib<=1;rib++)
                                Trim(wood,x+.052f*rib,1.23f,z+face*.136f,.032f,1.89f,.026f);
                            Trim(brass,x,1.015f,z+face*.155f,.2f,.021f,.025f);
                        }
                    }
                    Trim(wood,centre,2.57f,z,4.38f,.42f,.27f);
                    Trim(inset,centre,2.79f,z,4.48f,.077f,.39f);
                    Trim(gold,centre,2.737f,z,4.46f,.028f,.34f);
                    Trim(brass,centre,2.38f,z,4.38f,.026f,.31f);
                    for(int face=-1;face<=1;face+=2)
                    for(int span=-1;span<=1;span+=2)
                    {
                        float middle=centre+span*PierSpacing*.5f;
                        Trim(brass,middle,2.565f,z+face*.139f,1.828f,.24f,.022f);
                        Trim(enamel,middle,2.565f,z+face*.154f,1.79f,.208f,.022f);
                        for(int rib=-5;rib<=5;rib++)
                            Trim(inset,middle+rib*.147f,2.565f,z+face*.17f,.023f,.215f,.024f);
                    }
                }
                FinishSection("Doorways "+z,flowDoors);
            }
        }

        Light GalleryLight(Vector3 at,Color tint,float power,float range)
        {
            var light=new GameObject("Gallery light").AddComponent<Light>();
            light.transform.SetParent(panels,false);
            light.transform.position=at;
            light.type=LightType.Point;
            light.color=tint;
            light.range=range;
            light.intensity=power;
            return light;
        }

        void Parquet(float z)
        {
            Trim(inset,0,-.056f,z,12,.08f,5);
            for(int s=-1;s<=1;s+=2)
            {
                for(int row=0;row<4;row++)
                    for(int col=0;col<4;col++)
                        Trim(wood,s*(1.625f+col*1.25f),-.03f,z+(row-1.5f)*1.25f,
                            1.244f,.046f,1.244f,90*((row+col)%2));
                Trim(dark,s*1.13f,-.011f,z,.19f,.016f,5);
                Trim(enamel,s*1.205f,-.005f,z,.023f,.01f,5);
                Trim(enamel,s*1.063f,-.005f,z,.011f,.01f,5);
                Trim(brass,s*1.236f,-.005f,z,.013f,.01f,5);
                for(int n=0;n<20;n++)
                    Trim(enamel,s*1.134f,-.005f,z-2.375f+n*.25f,.064f,.01f,.064f,45);
            }
            for(int i=-1;i<=1;i++) Trim(rug,0,-.01f,z+i*(5f/3f),2.08f,.02f,5f/3f);
        }

        void GallerySide(int s,float z)
        {
            Trim(ivory,s*6,2.35f,z,.12f,2.92f,5);
            Trim(wood,s*5.97f,.51f,z,.18f,1.02f,5);
            Trim(inset,s*5.85f,.102f,z,.16f,.204f,5);
            Trim(brass,s*5.785f,.21f,z,.055f,.022f,5);
            for(int i=-2;i<=2;i++)
            {
                Trim(inset,s*5.875f,.572f,z+i,.06f,.63f,.88f);
                Trim(wood,s*5.851f,.572f,z+i,.049f,.54f,.79f);
            }
            Trim(inset,s*5.872f,.959f,z,.182f,.11f,5);
            Trim(brass,s*5.78f,.978f,z,.022f,.015f,5);
            Trim(wood,s*5.839f,1.039f,z,.29f,.063f,5);
            Trim(wood,s*5.906f,3.27f,z,.21f,.42f,5);
            Trim(gold,s*5.791f,3.1f,z,.03f,.024f,5);
            Trim(inset,s*5.817f,3.34f,z,.245f,.097f,5);
            Trim(enamel,s*5.76f,3.465f,z,.41f,.16f,5);
            Trim(brass,s*5.56f,3.456f,z,.04f,.022f,5);

            // Turned lamps on the pilasters at the seams between bays.
            float pier=z+2.5f;
            Trim(wood,s*5.79f,1.72f,pier,.255f,3.44f,.39f);
            Trim(inset,s*5.65f,1.71f,pier,.051f,2.83f,.314f);
            for(int f=-2;f<=2;f++)
                Trim(wood,s*5.62f,1.71f,pier+f*.057f,.032f,2.76f,.036f);
            foreach(float y in new[]{.155f,3.21f})
            {
                Trim(wood,s*5.73f,y,pier,.387f,.306f,.48f);
                Trim(brass,s*5.72f,y,pier,.43f,.039f,.52f);
            }
            Turn(rosette,brass,V(s*5.606f,1.946f,pier),1.36f,s*90);
            SetPiece(drum,brass,V(s*5.51f,1.946f,pier),V(.037f,.11f,.037f),Quaternion.Euler(0,0,90));
            Turn(cup,gold,V(s*5.41f,1.946f,pier),1.24f);
            SetPiece(globe,lamp,V(s*5.41f,2.137f,pier),V(.221f,.294f,.221f),Quaternion.identity);
            GalleryLight(V(s*5.04f,2.12f,pier),OpalLight,2.2f,3.95f);

            for(int i=-1;i<=1;i++)
            {
                float c=z+1.465f*i;
                Trim(inset,s*5.941f,2.055f,c,.072f,1.944f,1.399f);
                Trim(wood,s*5.903f,2.055f,c,.038f,1.832f,1.298f);
                Trim(s<0?enamel:rug,s*5.891f,2.055f,c,.032f,1.695f,1.169f);
                if(s<0)
                {
                    Disc(dark,-5.859f,1.943f,c,1.037f,.069f);
                    Turn(bead,brass,V(-5.816f,1.943f,c),1,-90);
                    Disc(gold,-5.824f,1.943f,c,.875f,.067f);
                    // Portlight uses local coordinates for mist on the glass.
                    Disc(ocean,-5.781f,1.943f,c,.837f,.025f);
                    for(int k=-1;k<=1;k+=2)
                    {
                        SetPiece(drum,gold,V(-5.783f,1.943f,c+k*.463f),
                            V(.057f,.045f,.057f),Quaternion.Euler(0,0,90));
                    }
                }
                else
                {
                    Turn(bead,brass,V(5.869f,2.16f,c),.636f,90);
                    Turn(rosette,gold,V(5.87f,2.16f,c),1.45f,90);
                    for(int k=0;k<8;k++)
                    {
                        float a=k*PI/4;
                        SetPiece(block,brass,V(5.86f,2.16f+.202f*Cos(a),c+.202f*Sin(a)),
                            V(.021f,.166f,.016f),Quaternion.Euler(k*45,0,0));
                    }
                }
            }
            if(s<0) GalleryLight(V(-5.18f,1.94f,z),new Color(.36f,.69f,1),5.4f,6.4f);
            else GalleryLight(V(3.19f,2.68f,z),new Color(1,.74f,.48f),5.1f,5.8f);

            // Upholstered settees leave the entire playable rectangle clear.
            Trim(inset,s*5.648f,.237f,z,.516f,.32f,3.88f);
            Trim(brass,s*5.643f,.35f,z,.56f,.018f,3.968f);
            for(int n=-1;n<=1;n++)
            {
                Trim(rug,s*5.61f,.441f,z+n*1.28f,.581f,.146f,1.264f);
                Trim(rug,s*5.778f,.708f,z+n*1.28f,.18f,.418f,1.255f);
            }
            for(int k=-1;k<=1;k+=2)
            {
                Trim(wood,s*5.625f,.326f,z+k*1.972f,.602f,.652f,.096f);
                Trim(inset,s*5.614f,.668f,z+k*1.972f,.641f,.062f,.129f);
                Turn(rosette,brass,V(s*5.326f,.563f,z+k*1.972f),.446f,s*90);
            }
        }

        void Coffers(float z)
        {
            for(int i=-1;i<=1;i++)
            {
                float x=i*3.9f;
                Trim(ivory,x,3.81f,z,4.2f,.12f,5);
                for(int s=-1;s<=1;s+=2)
                {
                    Trim(enamel,x+s*1.608f,3.706f,z,.081f,.116f,4.39f);
                    Trim(enamel,x,3.706f,z+s*2.174f,3.15f,.112f,.073f);
                    Trim(gold,x+s*1.608f,3.646f,z,.021f,.016f,4.36f);
                    Trim(gold,x,3.648f,z+s*2.174f,3.2f,.016f,.021f);
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                Trim(enamel,s*1.95f,3.67f,z,.44f,.225f,5);
                Trim(inset,s*1.95f,3.54f,z,.338f,.096f,5);
                Trim(gold,s*1.95f,3.491f,z,.117f,.019f,5);
                Turn(bead,enamel,V(s*3.9f,3.748f,z),1.39f,180);
                Turn(bead,brass,V(s*3.9f,3.75f,z),.68f,180);
                Turn(bowl,lamp,V(s*3.9f,3.732f,z),.86f,180);
                Turn(rosette,gold,V(s*3.9f,3.598f,z),.58f,180);
            }
            Trim(enamel,0,3.631f,z+2.5f,11.73f,.28f,.31f);
            Trim(inset,0,3.469f,z+2.5f,11.66f,.084f,.215f);
            Trim(brass,0,3.428f,z+2.5f,11.6f,.024f,.096f);
        }

        void Pendant(float z)
        {
            Turn(bead,enamel,V(0,3.746f,z),2.16f,180);
            Turn(bead,gold,V(0,3.744f,z),1.44f,180);
            Turn(rosette,brass,V(0,3.745f,z),3.35f,180);
            SetPiece(drum,brass,V(0,3.28f,z),V(.069f,.381f,.069f),Quaternion.identity);
            Turn(cup,gold,V(0,3.34f,z),2.67f,180);
            Turn(cup,brass,V(0,3.21f,z),2.46f);
            Turn(bead,gold,V(0,2.897f,z),.806f,180);
            Turn(bowl,lamp,V(0,2.897f,z),1,180);
            Turn(rosette,brass,V(0,2.745f,z),1.45f,180);
            for(int i=0;i<8;i++)
            {
                float a=45*i+22.5f;
                var arm=Quaternion.Euler(0,a,0);
                var centre=V(0,2.895f,z);
                var end=centre+arm*V(0,0,.692f);
                SetPiece(block,brass,centre+arm*V(0,0,.35f),V(.037f,.04f,.704f),arm);
                var chain=end-centre-V(0,.475f,0);
                SetPiece(drum,gold,end-chain*.5f,V(.015f,chain.magnitude*.5f,.015f),
                    Quaternion.FromToRotation(Vector3.up,chain));
                Turn(cup,brass,end,1.25f);
                SetPiece(globe,lamp,end+V(0,.182f,0),V(.189f,.255f,.189f),Quaternion.identity);
            }
            GalleryLight(V(0,3.137f,z),OpalLight,1.9f,3.9f);
            // Soft cross-light keeps profiles legible between chandeliers.
            GalleryLight(V(-2.68f,2.64f,z+2.13f),new Color(.65f,.81f,1),4.4f,5.94f);
            var down=GalleryLight(V(0,2.78f,z),OpalLight,8.65f,6.8f);
            down.type=LightType.Spot;
            down.transform.rotation=Quaternion.Euler(90,0,0);
            down.spotAngle=148;
            down.innerSpotAngle=104;
            down.shadows=LightShadows.Soft;
            down.shadowCustomResolution=512;
            down.shadowBias=.036f;
            down.shadowNormalBias=.115f;
            down.shadowNearPlane=.16f;
        }

        void Bulkhead(int facing)
        {
            float z=9+facing*15;
            void Rail(Material m,float x,float y,float offset,float w,float h,float depth) =>
                Trim(m,x,y,z-facing*offset,w,h,depth);
            bool passages=evacuation && facing>0;
            if(passages)
            {
                Rail(wood,0,3.1f,0,12,1.4f,.12f);
                Rail(wood,0,1.2f,0,4.32f,2.4f,.12f);
                Rail(inset,0,.119f,.068f,4.32f,.238f,.201f);
                for(int s=-1;s<=1;s+=2)
                {
                    Rail(wood,s*5.165f,1.2f,0,1.67f,2.4f,.12f);
                    Rail(inset,s*5.115f,.119f,.068f,1.57f,.238f,.201f);
                }
            }
            else Rail(wood,0,1.9f,0,12,3.8f,.12f);
            Rail(inset,0,3.32f,.098f,12,.358f,.18f);
            Rail(enamel,0,3.518f,.134f,12,.14f,.286f);
            Rail(gold,0,3.163f,.182f,12,.026f,.06f);
            if(!passages) Rail(inset,0,.119f,.068f,11.8f,.238f,.201f);
            Rail(inset,0,1.735f,.089f,2.764f,2.907f,.102f);
            Rail(wood,0,1.748f,.137f,2.556f,2.774f,.081f);
            Rail(brass,0,.936f,.175f,2.648f,.032f,.046f);
            foreach(int s in new[]{-1,1})
            {
                float x=s*ExitX;
                if(!passages) Rail(dark,x,1.25f,.14f,2.13f,2.5f,.091f);
                for(int side=-1;side<=1;side+=2)
                {
                    if(!passages)
                    {
                        float leaf=x+side*.512f;
                        Rail(wood,leaf,1.223f,.182f,1.009f,2.446f,.087f);
                        Rail(inset,leaf,.542f,.227f,.81f,.771f,.053f);
                        Rail(wood,leaf,.542f,.252f,.71f,.661f,.032f);
                        Rail(brass,leaf,1.759f,.229f,.824f,1.036f,.048f);
                        Rail(dark,leaf,1.759f,.249f,.763f,.98f,.034f);
                        Rail(brass,leaf,1.759f,.269f,.036f,.99f,.023f);
                        Rail(brass,leaf,1.759f,.267f,.766f,.034f,.023f);
                        Rail(brass,x+side*.122f,1.049f,.25f,.091f,.285f,.056f);
                        Turn(globe,gold,V(x+side*.122f,1.082f,z-facing*.302f),.096f);
                    }
                    Rail(inset,x+side*1.129f,1.234f,.202f,.19f,2.468f,.164f);
                    float pillar=x+side*1.556f;
                    Rail(inset,pillar,1.634f,.17f,.417f,3.25f,.336f);
                    for(int f=-2;f<=2;f++) Rail(wood,pillar+.065f*f,1.67f,.343f,.041f,2.617f,.038f);
                    foreach(float y in new[]{.185f,3.147f})
                    {
                        Rail(wood,pillar,y,.217f,.646f,.347f,.42f);
                        Rail(brass,pillar,y,.224f,.671f,.041f,.456f);
                    }
                }
                Rail(wood,x,2.492f,.211f,2.526f,.156f,.232f);
                Rail(gold,x,2.429f,.323f,2.415f,.024f,.028f);
                Rail(enamel,x,2.819f,.106f,2.08f,.411f,.122f);
                for(int f=-3;f<=3;f++) Rail(brass,x+.26f*f,2.819f,.179f,.044f,.443f,.052f);
                GalleryLight(V(x,2.558f,z-facing*1.22f),OpalLight,3.35f,4.1f);
            }
            if(facing>0) GalleryClock();
            else
            {
                Rail(rug,0,1.899f,.198f,2.142f,1.575f,.082f);
                SetPiece(bead,gold,V(0,1.942f,z+.24f),Vector3.one*1.19f,Quaternion.Euler(90,0,0));
                SetPiece(rosette,brass,V(0,1.942f,z+.24f),Vector3.one*3.36f,Quaternion.Euler(90,0,0));
            }
            GalleryLight(V(0,2.21f,z-facing*1.56f),OpalLight,3.3f,4.82f);
            FinishSection(facing>0?"Clock":"Entrance");
        }

        void GalleryClock()
        {
            var forward=Quaternion.Euler(-90,0,0);
            SetPiece(drum,dark,V(0,2.16f,23.809f),V(1.756f,.088f,1.756f),forward);
            SetPiece(bead,brass,V(0,2.16f,23.724f),Vector3.one*1.692f,forward);
            SetPiece(drum,enamel,V(0,2.16f,23.714f),V(1.495f,.02f,1.495f),forward);
            for(int n=0;n<60;n++)
            {
                float a=n*6;
                bool hour=n%5==0;
                var angle=Quaternion.Euler(0,0,-a);
                SetPiece(block,dark,V(0,2.16f,23.683f)+angle*V(0,hour ? .574f : .655f,0),
                    V(hour ? .048f : .011f,hour ? .198f : .041f,.024f),angle);
            }
            void Hand(float a,float length,float width,float z)
            {
                var angle=Quaternion.Euler(0,0,a);
                SetPiece(block,dark,V(0,2.16f,z)+angle*V(0,length*.39f,0),V(width,length,.028f),angle);
            }
            Hand(55,.484f,.063f,23.648f);
            Hand(-48,.674f,.041f,23.61f);
            SetPiece(rosette,brass,V(0,2.16f,23.604f),Vector3.one*.74f,forward);
        }
    }
}

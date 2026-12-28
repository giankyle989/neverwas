using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Stopwatch=System.Diagnostics.Stopwatch;
using static UnityEngine.Mathf;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        const int TourSeconds=20;
        const int TourRate=24;
        static readonly int[] Densities={0,12,36,72};
        static readonly int[] ScaleDensities={0,12,36,72,150};
        static bool PerformanceResolution => (Screen.width==1280 && Screen.height==720) ||
            (Screen.width==1920 && Screen.height==1080);
        bool ScaleApplied => Approximately(UniversalRenderPipeline.asset.renderScale,StudyScale(detailIndex));

        void SetupReceptionProbe()
        {
#if !UNITY_EDITOR
            var mode=Environment.GetEnvironmentVariable("NW_PASSAGE");
            string prefix=finishStudy?"finish-":galleryStudy?"gallery-":enduranceStudy?"endurance-":flowStudy?"flow-":efficiencyStudy?"efficiency-":performanceStudy?"performance-":menuStudy?"menu-":scaleStudy?"scale-":"reception-";
            bool extra=menuStudy ? mode==prefix+"portable" || (efficiencyStudy && mode==prefix+"profile")
                || (flowStudy && (mode==prefix+"long" || mode==prefix+"movie"))
                || (enduranceStudy && mode==prefix+"stress")
                : mode==prefix+"movie" || (scaleStudy && mode=="scale-quick");
            if(mode!=prefix+"check" && mode!=prefix+"timing" && !extra) return;
            testing=clean=true;
            Application.runInBackground=true;
            QualitySettings.vSyncCount=0;
            Application.targetFrameRate=-1;
            StartCoroutine(InspectReception(mode.Substring(prefix.Length)));
#endif
        }

        // The moving route closes on its starting camera. Only the camera
        // loops in a long trial. Guest travel uses the uninterrupted clock.
        void FlowTour(float t)
        {
            float side=Ease(.45f,4.5f,t)-Ease(4.9f,6.8f,t);
            float door=Ease(5.4f,7,t)-Ease(7.2f,9.3f,t);
            float turn=Ease(9.1f,12.9f,t)+Ease(15.7f,19.95f,t);
            float z=-4+4.45f*Ease(0,4.5f,t)+8.9f*Ease(5.2f,11,t)-13.35f*Ease(11,20,t);
            var pos=V(-.54f*side,1.61f+.009f*Sin((z+4)*9)+.22f*door,z);
            eye.fieldOfView=57-21*side;
            eye.transform.SetPositionAndRotation(pos,Quaternion.Euler(5-5*side+4*door,-38*side+35*door-180*turn,0));
        }

        void Tour(float t)
        {
            time=t;
            if(Moving)
            {
                FlowTour(Repeat(t,TourSeconds));
                PoseReception();
                return;
            }
            float side=Ease(.45f,4.65f,t)-Ease(5.85f,7.38f,t);
            float walker=Ease(8.7f,11.6f,t)-Ease(11.7f,13.3f,t);
            float turn=Ease(15.15f,19.64f,t);
            float coast=Clamp(t-3,0,1.55f);
            float resume=Clamp(t-6,0,1.3f);
            float brake=Clamp(t-15.6f,0,1.95f);
            float z=-4+1.21f*(Min(3,t)+coast-coast*coast/3.1f)
                +1.36f*(resume*resume/2.6f+Max(0,t-7.3f)-brake*brake/3.9f-Max(0,t-17.55f));
            var pos=V(-.88f*side,1.61f+.009f*Sin(z*9),z);
            eye.fieldOfView=57-21*side-7*walker;
            eye.transform.SetPositionAndRotation(pos,Quaternion.Euler(5-5*side, -40*side+35*walker-180*turn,0));
            PoseReception();
        }

        static void RequireReception(bool ok,string label)
        {
            if(ok) return;
            Application.Quit(1);
            throw new InvalidOperationException("FAILED Reception "+label);
        }

        IEnumerator InspectReception(string mode)
        {
            var folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../Artifacts",
                finishStudy?"passage12":galleryStudy?"passage11":enduranceStudy?"passage10":flowStudy?"passage09":efficiencyStudy?"passage08":performanceStudy?"passage07":menuStudy?"passage06":scaleStudy?"passage05":"passage04",mode));
            Directory.CreateDirectory(folder);
            var frame=new WaitForEndOfFrame();
            for(int i=0;i<12;i++) yield return frame;
            Debug.Log($"RECEPTION {mode} {Screen.width}x{Screen.height}, {SystemInfo.graphicsDeviceName}, " +
                $"scale {UniversalRenderPipeline.asset.renderScale}, vSync {QualitySettings.vSyncCount}, fps cap {Application.targetFrameRate}");
            if(scaleStudy) RequireReception(guestCount==150 && lightGuests,"launch density and detail");
            if(finishStudy) CheckFinishRenderer("Native");
            if(menuStudy)
            {
                int initial=galleryStudy?1:2;
                RequireReception(menuOpen && !holdPose && detailIndex==initial && (!performanceStudy || ScaleApplied),
                    "open in "+DetailNames[initial]);
                if(mode=="portable" || mode=="profile" || mode=="long" || mode=="stress")
                {
                    int intervals=mode=="stress"?StressIntervals:mode=="long"?LongIntervals:1;
                    yield return CheckPortable(frame,folder,mode=="profile",intervals);
                    Application.Quit();
                    yield break;
                }
                if(mode=="check") yield return CheckMenu(frame,folder);
                SetMenu(false);
                for(int index=0;index<DetailNames.Length;index++)
                {
                    if(mode=="movie" && index!=1) continue;
                    SetDetail(index);
                    RequireReception(detailIndex==index && lightGuests==(performanceStudy || index!=0) &&
                        (!performanceStudy || ScaleApplied) &&
                        !menuOpen && !holdPose && !Frozen && clean,"comparison state");
                    if(mode=="timing")
                    {
                        bool resolution=performanceStudy?PerformanceResolution:
                            Screen.width==1920 && Screen.height==1080 && UniversalRenderPipeline.asset.renderScale==1;
                        RequireReception(resolution &&
                            QualitySettings.vSyncCount==0 && Application.targetFrameRate==-1,"timing settings");
                        yield return MeasureReception(ScaleCount,frame,folder);
                    }
                    else yield return CaptureReception(mode,frame,Path.Combine(folder,ProbeDetail));
                }
            }
            else if(mode=="timing" || mode=="quick")
            {
                var counts=scaleStudy?(mode=="quick"?new[]{150}:new[]{72,150}):Densities;
                bool lightFirst=mode=="quick";
                foreach(int n in counts)
                {
                    if(scaleStudy) SelectDetail(lightFirst);
                    yield return MeasureReception(n,frame,folder);
                    if(!scaleStudy) continue;
                    SelectDetail(!lightFirst);
                    yield return MeasureReception(n,frame,folder);
                }
            }
            else if(scaleStudy)
            {
                SelectDetail(false);
                yield return CaptureReception(mode,frame,Path.Combine(folder,"original"));
                SelectDetail(true);
                yield return CaptureReception(mode,frame,Path.Combine(folder,"light"));
            }
            else yield return CaptureReception(mode,frame,folder);
            Application.Quit();
        }

        void SelectDetail(bool light)
        {
            if(lightGuests!=light) ToggleDetail();
            RequireReception(lightGuests==light,"select detail");
        }

        static void SaveReceptionFrame(string folder,string name,bool lossless=false)
        {
            var shot=ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(folder,name+(lossless?".png":".jpg")),
                lossless?shot.EncodeToPNG():shot.EncodeToJPG(96));
            Destroy(shot);
        }

        IEnumerator CheckMenu(WaitForEndOfFrame frame,string folder)
        {
            // Input is disabled during probes. Drive the same live simulation and
            // frame counter as Update, then restore clean capture before the tour.
            clean=false;
            var camera=eye.transform;
            var start=camera.position;
            var facing=camera.rotation;
            float until=Time.realtimeSinceStartup+1.5f;
            while(Time.realtimeSinceStartup<until)
            {
                SampleMenu(Time.unscaledDeltaTime);
                Tick(Min(.08f,Time.unscaledDeltaTime),false,false,Vector2.up,Vector2.right);
                yield return frame;
            }
            RequireReception(time>0 && camera.position==start && camera.rotation==facing,"live menu look and move");
            SaveReceptionFrame(folder,"menu");
            float instant=time, fov=eye.fieldOfView;
            CloseUp();
            yield return frame;
            RequireReception(menuOpen && holdPose && guests[0].near,"close face");
            SaveReceptionFrame(folder,"hold");
            clean=true;

            var close=camera.position;
            var direction=camera.rotation;
            float held=time, zoom=eye.fieldOfView;
            var head=guests[0].head.rotation;
            var walker=guests[10].pivot.position;
            for(int index=0;index<DetailNames.Length;index++)
            {
                SetDetail(index);
                Tick(.08f,false,false,Vector2.up,Vector2.right);
                RequireReception(detailIndex==index && holdPose && time==held && eye.fieldOfView<57,"held switch");
                // Reference uses the original conversation layout. Returning to
                // any moving preset must recover the same face and stride.
                if(!flowStudy || Moving)
                    RequireReception(eye.fieldOfView==zoom && camera.position==close && camera.rotation==direction &&
                        guests[10].pivot.position==walker && Quaternion.Angle(head,guests[0].head.rotation)<.1f,
                        "held comparison");
                if(performanceStudy)
                {
                    RequireReception(ScaleApplied && lightGuests && guests[0].near,"held profile");
                    if(finishStudy) CheckFinishRenderer(DetailNames[index]);
                    StartBenchmark();
                    if(efficiencyStudy) StartProfile();
                    if(flowStudy) StartLong();
                    if(enduranceStudy) StartStress();
                    RequireReception(!benchmarking,"benchmark blocked during hold");
                }
                foreach(var g in guests)
                    RequireReception(g.skin.sharedMesh==DetailMesh(index,g.near,g.far,g.remote),"held mesh selection");
                if(!performanceStudy && index>0)
                    RequireReception(DetailMesh(index,true).vertexCount<DetailMesh(index-1,true).vertexCount &&
                        DetailMesh(index,false).vertexCount<DetailMesh(index-1,false).vertexCount,"mesh reduction");
            }
            SetMenu(false);
            Tick(.08f,false,false,Vector2.up,Vector2.right);
            RequireReception(holdPose && time==held && camera.position==close && camera.rotation==direction,"hidden hold");
            SetHold(false);
            RequireReception(!holdPose && time==instant && eye.fieldOfView==fov &&
                camera.position==start && camera.rotation==facing,"restore view");
            Tick(.08f,false,false,Vector2.up,Vector2.right);
            RequireReception(time>instant && camera.position!=start && camera.rotation!=facing,"resume walk");
            SetDensity(0);
            ToggleDetail();
            RequireReception(guestCount==0 && detailIndex==0,"empty room cycle");
            SetMenu(true);
            if(flowStudy)
            {
                StartLong();
                RequireReception(benchmarking==enduranceStudy,"long benchmark follows moving reference");
                if(enduranceStudy)
                {
                    yield return frame;
                    RequireReception(detailIndex==0 && Moving && ScaleApplied,"moving reference benchmark");
                    CancelBenchmark();
                    RequireReception(!benchmarking && benchmarkFile==null && guestCount==0 && detailIndex==0,
                        "reference long cancellation");
                }
            }
            StartBenchmark();
            yield return frame;
            RequireReception(benchmarking && guestCount==ScaleCount,"start benchmark");
            CancelBenchmark();
            RequireReception(!benchmarking && menuOpen && guestCount==0 && detailIndex==0 && time==0,
                "benchmark cancellation");
            if(performanceStudy)
            {
                SetDensity(12);
                SetDetail(3);
                SetMenu(false);
                Tick(.8f,false,false,Vector2.up,Vector2.right);
                SetMenu(true);
                var view=new Pose(camera.position,camera.rotation);
                walker=guests[10].pivot.position;
                instant=time;
                StartBenchmark();
                yield return frame;
                RequireReception(benchmarking && detailIndex==0 && ScaleApplied,"reference benchmark");
                CheckGuestCount(ScaleCount);
                CancelBenchmark();
                RequireReception(!benchmarking && benchmarkFile==null && menuOpen && detailIndex==3 &&
                    ScaleApplied && time==instant && camera.position==view.position && camera.rotation==view.rotation &&
                    guests[10].pivot.position==walker,"benchmark restores walk and scale");
                CheckGuestCount(12);
                if(efficiencyStudy)
                {
                    StartProfile();
                    yield return frame;
                    RequireReception(benchmarking && detailIndex==1 && ScaleApplied,"native profile");
                    CancelBenchmark();
                    RequireReception(!benchmarking && benchmarkFile==null && menuOpen && detailIndex==3 &&
                        ScaleApplied && time==instant && camera.position==view.position && camera.rotation==view.rotation &&
                        guests[10].pivot.position==walker,"profile restores walk and scale");
                    CheckGuestCount(12);
                }
                if(flowStudy)
                {
                    StartLong();
                    yield return frame;
                    RequireReception(benchmarking && detailIndex==3 && ScaleApplied,"long selected preset");
                    CheckGuestCount(ScaleCount);
                    CancelBenchmark();
                    RequireReception(!benchmarking && benchmarkFile==null && menuOpen && detailIndex==3 &&
                        ScaleApplied && time==instant && camera.position==view.position && camera.rotation==view.rotation &&
                        guests[10].pivot.position==walker,"long cancellation restores walk and scale");
                    CheckGuestCount(12);
                }
                if(enduranceStudy)
                {
                    StartStress();
                    yield return frame;
                    RequireReception(benchmarking && detailIndex==3 && ScaleApplied,"stress selected preset");
                    CheckGuestCount(ScaleCount);
                    CancelBenchmark();
                    RequireReception(!benchmarking && benchmarkFile==null && menuOpen && detailIndex==3 &&
                        ScaleApplied && time==instant && camera.position==view.position && camera.rotation==view.rotation &&
                        guests[10].pivot.position==walker,"stress cancellation restores walk and scale");
                    CheckGuestCount(12);
                }
            }
            SetDensity(ScaleCount);
            Debug.Log("RECEPTION menu, held switches, mesh selection, return to walk, empty cycle and benchmark cancellation PASS");
        }

        void CheckGuestCount(int count)
        {
            var skins=GetComponentsInChildren<SkinnedMeshRenderer>();
            RequireReception(guestCount==count && skins.Length==count,"active guests");
            if(performanceStudy)
                foreach(var skin in skins) RequireReception(skin.enabled && skin.sharedMesh,"active guest mesh");
        }

        // Only the player probes run these checks. Wait until after the
        // initial grade bake, then verify the active path after each trial.
        void CheckFinishRenderer(string name)
        {
            bool fast=name!="Reference";
            bool crowd=fast && name!="Crowd11";
            bool hall=fast && name!="Hall11";
            bool post=fast && name!="Post11" && name!="NoPost";
            RequireReception(Fast12==fast && CrowdFast12==crowd && HallFast12==hall &&
                referenceCrowd12==(name=="Crowd11") && referenceHall12==(name=="Hall11") &&
                referencePost12==(name=="Post11"),"finish switches for "+name);
            if(finishPass!=null || SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Direct3D11)
                RequireReception(finishPass!=null && finishPass.Ready && PostFast12==post,
                    "finish post for "+name);
            foreach(var material in galleryFinishes.Values)
                RequireReception(material.IsKeywordEnabled(hall?"PASSAGE_FINISH":"PASSAGE_GALLERY"),
                    "hall lighting for "+name);
            RequireReception(contactBatch && contactBatch.enabled==(crowd && guestCount>0),"shoe contacts for "+name);
            for(int i=0;i<guestCount;i++)
            {
                var g=guests[i];
                RequireReception(g.contactLayer.forceRenderingOff==crowd,"shoe contact layer for "+name);
                if(g.near) RequireReception(g.skin.sharedMaterial.IsKeywordEnabled(
                    crowd?"PASSAGE_FINISH_CLOSE":"PASSAGE_GALLERY_CLOSE"),"close guest for "+name);
            }
        }

        IEnumerator CaptureReception(string mode,WaitForEndOfFrame frame,string folder)
        {
            Directory.CreateDirectory(folder);
            void Capture(string name)
            {
                SaveReceptionFrame(folder,name);
                if(scaleStudy && mode=="check") LogGeometry(name);
            }
            if(mode=="movie")
            {
                SetDensity(scaleStudy?150:72);
                for(int f=0;f<TourSeconds*TourRate;f++)
                {
                    Tour(f/(float)TourRate);
                    yield return frame;
                    Capture(f.ToString("D4"));
                }
                Debug.Log($"RECEPTION {DetailTag}{TourSeconds*TourRate} offline frames at {TourRate} fps");
            }
            else
            {
                foreach(int n in scaleStudy?ScaleDensities:Densities)
                {
                    SetDensity(n);
                    Tour(0);
                    yield return frame;
                    Capture("wide"+n);
                    RequireReception(room.clip==(n==0?hull:receptionRoom),"ambience");
                    CheckGuestCount(n);
                }
                foreach(float sec in new[]{2,4.6f,5.45f,7.5f,10.85f,11.5f,12.7f,14,17.3f,19.9f})
                {
                    Tour(sec);
                    yield return frame;
                    Capture("tour"+RoundToInt(sec*100).ToString("D4"));
                }
                if(Moving) ExerciseFlow(folder);
                else ExerciseReception();
                Debug.Log($"RECEPTION {DetailTag}switches, pause, mute, replay and collision PASS");
            }
        }

        void ExerciseFlow(string folder)
        {
            Begin();
            var start=new Vector3[guestCount];
            var previous=new Vector3[guestCount];
            var distance=new float[guestCount];
            for(int i=0;i<guestCount;i++) previous[i]=start[i]=guests[i].pivot.position;
            float clearance=float.MaxValue;
            // Observe every pivot, including guests behind the camera. Sample
            // the seam twice to catch a reset of guest travel on camera wrap.
            for(int f=0;f<=TourSeconds*TourRate+1;f++)
            {
                Tour(f/(float)TourRate);
                var p=eye.transform.position;
                p.y=0;
                for(int i=0;i<guestCount;i++)
                {
                    var at=guests[i].pivot.position;
                    float delta=Vector3.Distance(previous[i],at);
                    RequireReception(delta<.2f,"continuous travel");
                    distance[i]+=delta;
                    previous[i]=at;
                    clearance=Min(clearance,Vector3.Distance(p,at));
                }
            }
            RequireReception(clearance>=Clearance-.01f,"tour clearance");
            using(var output=new StreamWriter(Path.Combine(folder,"travel.csv")))
            {
                output.WriteLine("Guest,TravelMetres");
                for(int i=0;i<guestCount;i++)
                {
                    RequireReception(distance[i]>1,"guest travel");
                    output.WriteLine(FormattableString.Invariant($"{i},{distance[i]:F4}"));
                }
            }
            float instant=time;
            paused=silent=true;
            PauseSound();
            Tick(.35f,false,false,Vector2.up,Vector2.right);
            SetDensity(0);
            RequireReception(time==instant && guestCount==ScaleCount && room.mute,"flow pause");
            paused=silent=false;
            PauseSound();
            Begin();
            RequireReception(!room.mute && time==0 && eye.transform.position==V(0,1.61f,-4),"flow reset");
            for(int i=0;i<guestCount;i++) RequireReception(start[i]==guests[i].pivot.position,"guest reset");
            for(int k=0;k<70;k++) Tick(.04f,false,false,Vector2.up,default);
            RequireReception(eye.transform.position.z>.5f,"clear flow walk");
            Debug.Log($"RECEPTION {DetailTag}travel PASS {guestCount} walkers, camera clearance {clearance:F4} m");
        }

        string ProbeDetail => menuStudy?DetailNames[detailIndex].ToLowerInvariant():lightGuests?"light":"original";
        string DetailTag => scaleStudy?ProbeDetail+"-":"";

        static bool InReceptionView(Guest g,Plane[] planes)
        {
            var box=new Bounds(g.pivot.position+V(0,.95f,0),V(.8f,1.9f,.8f));
            return GeometryUtility.TestPlanesAABB(planes,box);
        }

        // Read the selected meshes only during offline checks. These counts
        // include occluded guests. Count active caster triangles once per
        // guest in view, before per-light culling or repeat draws.
        void LogGeometry(string name)
        {
            int visible=0,near=0,far=0,remote=0,vertices=0,triangles=0,casters=0;
            for(int i=0;i<guestCount;i++)
            {
                var g=guests[i];
                if(!InReceptionView(g,receptionPlanes)) continue;
                visible++;
                if(g.near) near++;
                if(g.far) far++;
                if(g.remote) remote++;
                var mesh=g.skin.sharedMesh;
                vertices+=mesh.vertexCount;
                if(galleryStudy) g.skin.GetSharedMaterials(guestMaterials);
                for(int part=0;part<mesh.subMeshCount;part++)
                {
                    int count=(int)mesh.GetIndexCount(part)/3;
                    if(!galleryStudy || guestMaterials[part].GetShaderPassEnabled("UniversalForwardOnly"))
                        triangles+=count;
                    if(galleryStudy && !g.shadowOff && guestMaterials[part].GetShaderPassEnabled("ShadowCaster"))
                        casters+=count;
                }
            }
            string tiers=performanceStudy?$"mid={visible-near-far} far={far} scale={UniversalRenderPipeline.asset.renderScale} ":"";
            if(efficiencyStudy) tiers+=$"remoteWithinFar={remote} ";
            Debug.Log($"RECEPTION {DetailTag}{name} active={guestCount} inFrustum={visible} near={near} " + tiers +
                $"frustumVertices={vertices} frustumTriangles={triangles}"+
                (galleryStudy?$" frustumCasterTriangles={casters}":""));
        }

        void ExerciseReception()
        {
            int full=scaleStudy?150:72;
            bool light=lightGuests;
            int detail=detailIndex;
            Begin();
            var original=guests[0].head.rotation;
            foreach(int n in new[]{12,72,0,36,0,full}) SetDensity(n);
            RequireReception(GetComponentsInChildren<SkinnedMeshRenderer>(true).Length==full,"bounded pool");
            var target=guests[1].pivot.position;
            var approach=V(target.x,1.61f,target.z-1.32f);
            if(scaleStudy)
            {
                eye.transform.position=approach;
                Tick(.5f,false,false,default,Vector2.right);
                float instant=time;
                var standing=eye.transform.position;
                var walker=guests[10].pivot.position;
                var facing=eye.transform.rotation;
                // The 09 reference has a different floor plan. CheckMenu
                // exercises switching between it and the moving presets.
                for(int i=0;!flowStudy && i<4;i++)
                {
                    bool previous=lightGuests;
                    ToggleDetail();
                    bool changed=menuStudy?detailIndex==(detail+i+1)%DetailNames.Length:lightGuests!=previous;
                    RequireReception(changed && time==instant && guestCount==full &&
                        eye.transform.position==standing && eye.transform.rotation==facing &&
                        guests[10].pivot.position==walker,"detail changed in place");
                }
                RequireReception(GetComponentsInChildren<SkinnedMeshRenderer>(true).Length==full,"detail pool");
                Tick(0,false,false,default,Vector2.left);
            }
            RequireReception(guests[1].near,"near listener");
            var expressive=guests[1].skin.sharedMesh;
            Tick(0,false,false,default,Vector2.right*(180/1.65f));
            RequireReception(!guests[1].near && guests[1].skin.sharedMesh!=expressive,"listener behind viewer");
            Tick(0,false,false,default,Vector2.left*(180/1.65f));
            RequireReception(guests[1].near && guests[1].skin.sharedMesh==expressive &&
                guests[1].skin.GetBlendShapeWeight(faceStart)>0,"listener restored");
            eye.transform.position=approach;
            for(int k=0;k<32;k++) Tick(.03f,false,false,Vector2.up,default);
            RequireReception(Abs(target.z-eye.transform.position.z-Clearance)<.01f,"blocked walk");
            var stopped=eye.transform.position;
            float at=time;
            paused=true;
            silent=true;
            PauseSound();
            Tick(.35f,false,false,Vector2.up,Vector2.right);
            SetDensity(0);
            if(scaleStudy) ToggleDetail();
            RequireReception(time==at && eye.transform.position==stopped && guestCount==full &&
                lightGuests==light && detailIndex==detail && room.mute,"pause");
            paused=silent=false;
            PauseSound();
            Begin();
            RequireReception(!room.mute && time==0 && eye.transform.position==V(0,1.61f,-4) &&
                Quaternion.Angle(original,guests[0].head.rotation)<.1f,"reset");
            for(int k=0;k<70;k++) Tick(.04f,false,false,Vector2.up,default);
            RequireReception(eye.transform.position.z>.5f,"clear walk");
            // The oncoming walker closes the gap beside guest 17 at tick 88.
            Begin();
            float minimum=float.PositiveInfinity;
            for(int k=0;k<100;k++)
            {
                Tick(.08f,false,false,Vector2.up,k==0?Vector2.right*4:Vector2.zero);
                var player=eye.transform.position;
                player.y=0;
                foreach(var guest in guests)
                    minimum=Min(minimum,Vector3.Distance(player,guest.pivot.position));
            }
            Debug.Log($"RECEPTION {DetailTag}crossing minimum {minimum:F4} m");
            RequireReception(minimum>=.64f,"walker passing standing guest");
        }

        sealed class TrialInterval
        {
            public readonly List<double> samples=new List<double>(16384);
            public long tourTicks;
            public double seconds;
            public int sum,peak,peakNear,walkers;
            public IntervalPower power;
        }

        IEnumerator MeasureReception(int count,WaitForEndOfFrame frame,string folder,
            Action<int,double,double,int,double,string,int,IntervalPower,double> result=null,string diagnostic=null,
            int intervals=1,string[] progress=null)
        {
            SetDensity(count);
            CheckGuestCount(count);
            if(performanceStudy && testing)
                RequireReception(ScaleApplied && QualitySettings.vSyncCount==0 && Application.targetFrameRate==-1,
                    "uncapped trial at selected scale");
            var rows=new TrialInterval[intervals];
            for(int i=0;i<rows.Length;i++) rows[i]=new TrialInterval();
            var origins=flowStudy?new Vector3[count]:null;
            var costs=efficiencyStudy?new FrameCosts(intervals,folder!=null):null;
            var clock=Stopwatch.StartNew();
            while(clock.Elapsed.TotalSeconds<2)
            {
                Tour((float)clock.Elapsed.TotalSeconds);
                yield return frame;
                costs?.Capture(false);
            }
            // Count the guest envelope in the camera frustum, excluding
            // shadow-only draws. Other guests may occlude it.
            var power=enduranceStudy?PowerReading.Read():default;
            clock.Restart();
            var previous=TimeSpan.Zero;
            for(int n=0;n<rows.Length;n++)
            {
                var row=rows[n];
                if(progress!=null) benchmarkProgress=progress[n];
                if(enduranceStudy) row.power.Sample(power);
                int nextSample=1;
                var start=previous;
                bool counted=false;
                while((previous-start).TotalSeconds<TourSeconds)
                {
                    // Measure just the camera and pose update on the main thread.
                    // The wall clock below still includes all rendering and waits.
                    float instant=(float)previous.TotalSeconds;
                    long before=finishStudy?Stopwatch.GetTimestamp():0;
                    Tour(instant);
                    if(finishStudy) row.tourTicks+=Stopwatch.GetTimestamp()-before;
                    // Count actual displacement over the first second, even
                    // for pivots behind the eye and the standing reference.
                    if(flowStudy && !counted)
                    {
                        if(previous==start)
                            for(int i=0;i<count;i++) origins[i]=guests[i].pivot.position;
                        else if((previous-start).TotalSeconds>=1)
                        {
                            for(int i=0;i<count;i++)
                                if(Vector3.Distance(origins[i],guests[i].pivot.position)>.01f) row.walkers++;
                            counted=true;
                        }
                    }
                    int visible=0,near=0;
                    for(int i=0;i<guestCount;i++)
                    {
                        var g=guests[i];
                        if(!InReceptionView(g,receptionPlanes)) continue;
                        visible++;
                        if(g.near) near++;
                    }
                    row.sum+=visible;
                    row.peak=Max(row.peak,visible);
                    row.peakNear=Max(row.peakNear,near);
                    yield return frame;
                    costs?.Capture(true);
                    // Crossing a boundary counts the entire frame in this
                    // interval. Carry the same clock into the next frame.
                    var now=clock.Elapsed;
                    row.samples.Add((now-previous).TotalMilliseconds);
                    previous=now;
                    // Share each boundary reading between consecutive rows.
                    // The stopwatch keeps running during every OS query.
                    double elapsed=(now-start).TotalSeconds;
                    if(enduranceStudy && (elapsed>=nextSample || elapsed>=TourSeconds))
                    {
                        power=PowerReading.Read();
                        row.power.Sample(power);
                        nextSample=(int)elapsed+1;
                    }
                }
                costs?.EndInterval();
                row.seconds=(previous-start).TotalSeconds;
            }
            if(performanceStudy && testing)
            {
                CheckGuestCount(count);
                RequireReception(ScaleApplied,"timed scale");
            }
            string label=diagnostic?.ToLowerInvariant() ?? ProbeDetail;
            string tag=scaleStudy?label+"-":"";
            if(folder!=null)
            {
                using(var file=new StreamWriter(Path.Combine(folder,$"ms-{tag}{count}.txt")))
                    foreach(var row in rows)
                    foreach(double ms in row.samples)
                        file.WriteLine(ms.ToString("F5",System.Globalization.CultureInfo.InvariantCulture));
                costs?.Export(Path.Combine(folder,$"costs-{tag}{count}.csv"));
            }
            for(int i=0;i<rows.Length;i++)
            {
                var row=rows[i];
                var samples=row.samples;
                double elapsed=row.seconds;
                int frames=samples.Count;
                double tourMs=row.tourTicks*1000.0/Stopwatch.Frequency/frames;
                samples.Sort();
                double p95=samples[CeilToInt(frames*.95f)-1],worst=samples[frames-1];
                int missed=0;
                foreach(double ms in samples) if(ms>16.67) missed++;
                string detail=scaleStudy?$"detail={label} ":"";
                if(finishStudy) detail+=FormattableString.Invariant($"avgTourMs={tourMs:F6} ");
                if(performanceStudy) detail+=$"scale={UniversalRenderPipeline.asset.renderScale} worst={worst:F3}ms ";
                if(flowStudy)
                {
                    detail+=$"walkers={row.walkers} interval={i+1} ";
                    if(testing) RequireReception(row.walkers==(Moving?count:6),"observed walkers");
                }
                Debug.Log($"RECEPTION {detail}active={count} inFrustumMean={row.sum/(float)frames:F2} inFrustumPeak={row.peak} " +
                    $"nearInFrustumPeak={row.peakNear} warmup=2s frames={frames} elapsed={elapsed:F5}s fps={frames/elapsed:F2} " +
                    $"p95={p95:F3}ms over16.67ms={missed} ({100f*missed/frames:F2}%)");
                result?.Invoke(frames,elapsed,p95,missed,worst,costs?.Summary(i,galleryStudy),row.walkers,row.power,tourMs);
            }
        }
    }
}

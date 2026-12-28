using System;
using System.Collections;
using System.IO;
using Neverwas.Simulation;
using UnityEngine;
using Stopwatch=System.Diagnostics.Stopwatch;
using static UnityEngine.Mathf;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        void SetupEvacuationProbe()
        {
#if NW_EVACUATION && !UNITY_EDITOR
            string mode=Environment.GetEnvironmentVariable("NW_PASSAGE");
            if(mode!="evacuation-check" && mode!="evacuation-movie") return;
            testing=true;
            Application.runInBackground=true;
            StartCoroutine(InspectEvacuation(mode=="evacuation-movie"));
#endif
        }

        IEnumerator InspectEvacuation(bool movie)
        {
            string root=Environment.GetEnvironmentVariable("NW_EVACUATION_ROOT");
            if(string.IsNullOrEmpty(root)) root=Path.Combine(Application.dataPath,"../../../Artifacts/evacuation01");
            string folder=Path.GetFullPath(Path.Combine(root,movie?"movie":"check"));
            Directory.CreateDirectory(folder);
            var frame=new WaitForEndOfFrame();
            for(int i=0;i<12;i++) yield return frame;
            RequireReception(!rescueStarted && !autoRunning && !menuOpen && guestCount==EvacuationAttempt.Count &&
                !rescue.Open && rescue.Seconds==0 && detailIndex==1 && pipeline.renderScale==1,"evacuation launch");
            CheckFinishRenderer("Native");
            CheckGuestCount(guestCount);
            Debug.Log($"EVACUATION {Screen.width}x{Screen.height} {SystemInfo.graphicsDeviceName} " +
                $"scale={pipeline.renderScale} vSync={QualitySettings.vSyncCount} cap={Application.targetFrameRate} {folder}");
            if(movie) yield return EvacuationMovie(frame,folder);
            else yield return EvacuationCheck(frame,folder);
            Debug.Log("EVACUATION complete");
            Application.Quit();
        }

        // Keep controls, clock and attempt identical to live play. Specific
        // camera angles make the two Native comparison frames reproducible.
        void Watch(double seconds,float heading,float down)
        {
            EvacuationStep(seconds,Vector2.zero,new Vector2(heading-yaw,pitch-down)/1.65f);
        }

        IEnumerator EvacuationCheck(WaitForEndOfFrame frame,string folder)
        {
            void Capture(string name) => SaveReceptionFrame(folder,name);
            Capture("opening");
            EvacuationKey(KeyCode.Return);
            EvacuationKey(KeyCode.E);
            RequireReception(!rescue.Open && rescueStarted,"out of reach");
            FlowTour(0);
            PoseReception();
            yield return frame;
            Capture("wide");

            // Time just the moving, populated approach with HUD at Native.
            // No screenshots, logging or report writes between these samples.
            for(int i=0;i<20;i++)
            {
                EvacuationStep(1d/60,Vector2.up,Vector2.zero);
                yield return frame;
            }
            int frames=0;
            double elapsed=0;
            var watch=Stopwatch.StartNew();
            while(elapsed<5)
            {
                double now=watch.Elapsed.TotalSeconds;
                EvacuationStep(now-elapsed,Vector2.up,Vector2.zero);
                elapsed=now;
                yield return frame;
                frames++;
            }
            watch.Stop();
            double wall=watch.Elapsed.TotalSeconds;
            Debug.Log(FormattableString.Invariant($"EVACUATION Native approach frames={frames} wall={wall:F4}s fps={frames/wall:F2}"));
            EvacuationKey(KeyCode.R);
            Watch(4.6,0,0);
            FlowTour(4.6f);
            PoseReception();
            focusGuest=PointedGuest();
            yield return frame;
            CheckFinishRenderer("Native");
            Capture("face");

            foreach(int at in new[]{-1,10,40,62})
            {
                EvacuationKey(KeyCode.R);
                RequireReception(!rescue.Open && rescue.Seconds==0 && !rescuePaused && !inReach && rememberedGuest<0 &&
                    eye.transform.position==V(0,1.61f,-4),"fresh retry");
                CheckGuestCount(guestCount);
                if(at<0)
                {
                    EvacuationKey(KeyCode.Tab);
                    Watch(2,0,0);
                    RequireReception(confirmDeparture && rescue.Seconds==0,"wait warning");
                    yield return frame;
                    Capture("warning");
                    EvacuationKey(KeyCode.Escape);
                    RequireReception(!Frozen,"cancel wait");
                    EvacuationKey(KeyCode.Tab);
                }
                else
                {
                    EvacuationStep(10,Vector2.up,Vector2.zero);
                    Watch(at-10,35,16);
                    RequireReception(inReach && !rescue.Open,"approach");
                    yield return frame;
                    Capture(at==10?"held":"held"+at);
                    EvacuationKey(KeyCode.E);
                    Watch(.38,35,16);
                    EvacuationKey(KeyCode.E);
                    RequireReception(rescue.OpenedAt==at,"single release");
                    yield return frame;
                    Capture(at==10?"release":"release"+at);
                    Watch(4,20,5);
                    yield return frame;
                    Capture(at==10?"flow":"flow"+at);
                    if(at==10)
                    {
                        EvacuationStep(5,Vector2.up,new Vector2(-yaw/1.65f,0));
                        Watch(10,43,7);
                        yield return frame;
                        Capture("boarding");
                    }
                }
                EvacuationKey(KeyCode.Tab);
                RequireReception(rescue.Finished && rescue.OpenedAt==at,"departure");
                string run=at<0?"unaided":at==10?"early":at==40?"mid":"late";
                yield return frame;
                Capture(run+"-results");
                PrepareManifest();
                FilterManifest(3);
                yield return frame;
                Capture(run+"-changed");
                WriteEvacuationReport(folder,run,at<0 || at==62?0:at==10?60:42);
            }
            EvacuationKey(KeyCode.R);
            RequireReception(rescue.Seconds==0 && !rescue.Open && manifestIDs==null,"reset after late release");
            yield return frame;
            Capture("retry");
        }

        void WriteEvacuationReport(string folder,string run,int expectedStarboard)
        {
            int changed=0;
            using(var output=new StreamWriter(Path.Combine(folder,run+".csv")))
            {
                output.WriteLine("number,name,side,exit_seconds,boarded_seconds,fate,reason,changed");
                for(int i=0;i<guestCount;i++)
                {
                    bool different=rescue.Saved(i)!=control.Saved(i);
                    if(different)
                    {
                        RequireReception(manifestIDs[3][changed]==i,"changed passenger");
                        changed++;
                    }
                    string side=rescue.Side(i)==0?"port":"starboard",fate=rescue.Saved(i)?"saved":"lost";
                    output.WriteLine(FormattableString.Invariant(
                        $"{i+1:000},{rescue.Name(i)},{side},{rescue.ExitedAt(i):F3},{rescue.BoardedAt(i):F3},{fate},{rescue.Reason(i)},{different}"));
                }
            }
            RequireReception(rescue.Boarded(0)==60 && rescue.Boarded(1)==expectedStarboard &&
                changed==expectedStarboard && manifestIDs[3].Length==changed,"account for "+run);
            Debug.Log($"EVACUATION {run} port={rescue.Boarded(0)} starboard={rescue.Boarded(1)} changed={changed}");
        }

        IEnumerator EvacuationMovie(WaitForEndOfFrame frame,string folder)
        {
            for(int f=0;f<27*TourRate;f++)
            {
                float t=f/(float)TourRate;
                if(f==TourRate) EvacuationKey(KeyCode.Return);
                // Press F on the previous frame's actual reticle hit.
                if(t>=2.75f && t<4 && rememberedGuest<0 && focusGuest>=0 && rescue.Side(focusGuest)==1)
                {
                    RememberPassenger();
                    RequireReception(rememberedGuest==focusGuest,"remember passenger");
                    Debug.Log($"EVACUATION frame {f} remembered {rememberedGuest+1:000} {rescue.Name(rememberedGuest)}");
                }
                if(f==4*TourRate) RequireReception(rememberedGuest>=0,"starboard passenger in view");
                if(f==13*TourRate) EvacuationKey(KeyCode.E);
                if(f==23*TourRate) EvacuationKey(KeyCode.Tab);
                if(f==25*TourRate)
                {
                    FilterManifest(3);
                    RequireReception(rescue.Saved(rememberedGuest) && !control.Saved(rememberedGuest) &&
                        manifestIDs[3][manifestRow]==rememberedGuest,"remembered passenger selected in Changed");
                }
                // Cut to the reverse angle after boarding, looking back down the empty aisle.
                if(t>=21 && t<23) Watch((f==21*TourRate?36:0)+1d/TourRate,180,4);
                else if(t>=1 && t<21)
                {
                    // Walk straight while glancing along the queue. Pause at
                    // the lamp, then follow the release towards the doors.
                    float glance=Ease(1.7f,3,t)-Ease(4,5.7f,t);
                    float lever=Ease(9.6f,11.7f,t)-Ease(13.7f,15.2f,t);
                    float turn=Ease(18.3f,20.5f,t);
                    float heading=38*glance+35*lever+45*turn;
                    float down=4+13*lever+3*turn;
                    bool walk=t<11 || (t>=15 && t<20);
                    var forward=new Vector2(-Sin(heading*Deg2Rad),Cos(heading*Deg2Rad));
                    var look=new Vector2(heading-yaw,pitch-down)/1.65f;
                    EvacuationStep(1d/TourRate,walk?forward:Vector2.zero,look);
                }
                yield return frame;
                SaveReceptionFrame(folder,f.ToString("D4"));
            }
            RequireReception(rescue.Finished && rescue.Boarded(1)==60 && manifestIDs[3].Length==60,"movie result");
        }
    }
}

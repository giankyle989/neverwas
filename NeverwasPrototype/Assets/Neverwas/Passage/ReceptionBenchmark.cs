using System;
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using static System.FormattableString;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        Coroutine benchmark;
        bool benchmarking => benchmark!=null;
        string benchmarkSummary="", benchmarkProgress, benchmarkFile;
        Action restoreBenchmark;
        GUIStyle benchmarkStyle;
        static readonly string[] ProfileNames={"Native","NoCrowd","NoShadows","NoPost"};
        static readonly string[] GalleryProfiles={"Native","Unprimed","NoCrowd","Empty10",
            "NoShadows","NoPost","NoHall","NoBloom","ReferenceHall","ReferenceCrowd"};
        static readonly string[] FinishProfiles={"Native","Unprimed","NoCrowd","NoShadows",
            "NoPost","NoHall","NoBloom","Hall11","Post11","Crowd11"};
        string[] Profiles => finishStudy?FinishProfiles:galleryStudy?GalleryProfiles:ProfileNames;
        const int LongIntervals=6, StressIntervals=30;

        void StartBenchmark() => RunBenchmark(null);
        void StartProfile()
        {
            if(efficiencyStudy) RunBenchmark(null,true);
        }

        void StartLong()
        {
            if(Moving) RunBenchmark(null,false,LongIntervals);
        }

        void StartStress()
        {
            if(enduranceStudy) RunBenchmark(null,false,StressIntervals);
        }

        // All switches are explicit for every row. Empty10 pairs F2 with
        // F3 NoCrowd. Other rows change one feature of F3 Native.
        void ConfigureProfile(UniversalAdditionalCameraData camera,string name)
        {
            camera.renderShadows=name!="NoShadows";
            if(finishStudy) StudyPost=name!="NoPost";
            else camera.renderPostProcessing=name!="NoPost";
            if(!galleryStudy) return;
            SetDepthPriming(GalleryFast && name!="Unprimed");
            SetHallReference(name=="ReferenceHall");
            SetHallVisible(name!="NoHall");
            studyBloom.active=name!="NoBloom";
            referenceCrowd=name=="ReferenceCrowd";
            if(finishStudy)
            {
                SetReferenceHall12(name=="Hall11");
                SetReferencePost12(name=="Post11");
                SetReferenceCrowd12(name=="Crowd11");
            }
        }

        void RunBenchmark(string sampleFolder,bool profile=false,int intervals=1)
        {
            if(!menuStudy || !menuOpen || Frozen || holdPose || benchmarking) return;
            int count=guestCount, detail=detailIndex;
            float instant=time, heading=yaw, tilt=pitch, fov=eye.fieldOfView;
            var camera=eye.transform;
            var position=camera.position;
            var rotation=camera.rotation;
            var data=profile?eye.GetUniversalAdditionalCameraData():null;
            bool shadows=data && data.renderShadows, post=data && (finishStudy?StudyPost:data.renderPostProcessing);
            bool hall=HallVisible, bloom=studyBloom && studyBloom.active, crowd=referenceCrowd;
            bool hall11=referenceHall12,post11=referencePost12,crowd11=referenceCrowd12;
            if(performanceStudy) SaveViewBands();
            // Keep the menu open underneath the progress display. The cursor
            // stays free and no gameplay or menu FPS samples run during a trial.
            restoreBenchmark=()=>
            {
                SetDetail(detail);
                if(enduranceStudy && !ScaleApplied) ApplyRenderPreset();
                if(data)
                {
                    data.renderShadows=shadows;
                    if(finishStudy)
                    {
                        StudyPost=post;
                        SetReferenceHall12(hall11);
                        SetReferencePost12(post11);
                        SetReferenceCrowd12(crowd11);
                    }
                    else data.renderPostProcessing=post;
                    if(galleryStudy)
                    {
                        SetDepthPriming(GalleryFast && isActiveAndEnabled);
                        SetHallReference(false);
                        SetHallVisible(hall);
                        studyBloom.active=bloom;
                        referenceCrowd=crowd;
                    }
                }
                SetDensity(count);
                time=instant;
                yaw=heading;
                pitch=tilt;
                eye.fieldOfView=fov;
                camera.SetPositionAndRotation(position,rotation);
                RestoreViewBands();
                ResetSample();
            };
            benchmarkFile=null;
            var route=BenchmarkRoute(sampleFolder,data,intervals);
            benchmark=StartCoroutine(autoRunning?WatchAutoTrial(route):route);
        }

        IEnumerator WatchAutoTrial(IEnumerator trial)
        {
            // Let RunBenchmark assign the handle before a setup failure can end the trial.
            benchmarkProgress="Preparing trial     Esc for manual";
            yield return null;
            while(true)
            {
                try
                {
                    if(!trial.MoveNext()) yield break;
                }
                catch(Exception error)
                {
                    Debug.LogException(error);
                    EndBenchmark("Trial interrupted. No file saved.");
                    yield break;
                }
                yield return trial.Current;
            }
        }

        void CancelBenchmark()
        {
            if(!benchmarking) return;
            StopCoroutine(benchmark);
            EndBenchmark("Benchmark cancelled. No file saved.");
        }

        void EndBenchmark(string summary,bool captured=false)
        {
            benchmark=null;
            if(autoRunning && !captured) autoError=summary;
            restoreBenchmark();
            restoreBenchmark=null;
            benchmarkSummary=summary;
            Debug.Log("RECEPTION benchmark " + summary);
        }

        void DrawBenchmark()
        {
            if(benchmarkProgress==null || Event.current.type!=EventType.Repaint) return;
            int size=Mathf.Clamp(Screen.width/64,13,26);
            var box=new Rect((Screen.width-size*35)/2f,16,size*35,size*2);
            benchmarkStyle??=new GUIStyle {alignment=TextAnchor.MiddleCenter};
            benchmarkStyle.fontSize=size;
            benchmarkStyle.normal.textColor=new Color32(250,246,234,255);
            GUI.color=new Color32(10,22,36,249);
            GUI.DrawTexture(box,Texture2D.whiteTexture);
            GUI.color=Color.white;
            GUI.Label(box,benchmarkProgress,benchmarkStyle);
        }

        IEnumerator BenchmarkRoute(string sampleFolder,UniversalAdditionalCameraData profileCamera,int intervals)
        {
            int width=Screen.width, height=Screen.height;
            var window=Screen.fullScreenMode;
            string gpu=SystemInfo.graphicsDeviceName.Replace("\"","\"\"");
            var frame=new WaitForEndOfFrame();
            var csv=new StringBuilder("GPU,API,Width,Height,RenderScale,Guests,Preset,Frames,Seconds,AverageFPS,P95ms,FramesOver16.67ms");
            if(performanceStudy) csv.Append(",WorstMs");
            if(efficiencyStudy) csv.Append(FrameCosts.Header);
            if(galleryStudy) csv.Append(FrameCosts.RejectedHeader);
            if(flowStudy) csv.Append(",Walkers,Interval");
            if(enduranceStudy) csv.Append(IntervalPower.Header);
            if(finishStudy) csv.Append(",AvgTourMs");
            string header=autoRunning?csv.ToString():null;
            if(autoRunning) csv.Clear();
            else csv.Append('\n');
            bool profile=profileCamera;
            bool sustained=intervals>1, stress=intervals==StressIntervals;
            var names=sustained?new[]{DetailNames[detailIndex]}:profile?Profiles:DetailNames;
            var results=new string[names.Length*intervals];
            int totalFrames=0,totalMisses=0,minimumWalkers=ScaleCount;
            double seconds=0,maximumP95=0,maximumMs=0;
            for(int i=0;i<names.Length;i++)
            {
                string name=names[i];
                int preset=sustained?detailIndex:!profile?i:name=="Empty10"?0:1;
                SetDetail(preset);
                if(profile) ConfigureProfile(profileCamera,name);
                int count=profile && (name=="NoCrowd" || name=="Empty10")?0:ScaleCount;
                float scale=UniversalRenderPipeline.asset.renderScale;
                string mode=profile?"Profile":"Benchmark", key=sustained?(stress?"T":"L"):profile?"G":"B";
                string cancel=autoRunning?"Esc for manual":key+" or Esc to cancel";
                benchmarkProgress=sustained?$"120 s     {name}     {cancel}":
                    $"{mode}   {i+1} / {results.Length}     {name}     {cancel}";
                string[] progress=null;
                if(enduranceStudy && sustained)
                {
                    progress=new string[intervals];
                    benchmarkProgress=$"Warming up     {name}     {cancel}";
                    for(int n=0;n<intervals;n++)
                        progress[n]=$"{name}     {n+1} / {intervals} × 20 s     {cancel}";
                }
                int interval=0;
                var trial=MeasureReception(count,frame,sampleFolder,(frames,elapsed,p95,missed,worst,costs,walkers,power,tourMs)=>
                {
                    double fps=frames/elapsed;
                    totalFrames+=frames;
                    totalMisses+=missed;
                    seconds+=elapsed;
                    maximumP95=Math.Max(maximumP95,p95);
                    maximumMs=Math.Max(maximumMs,worst);
                    minimumWalkers=Math.Min(minimumWalkers,walkers);
                    int row=i+interval++;
                    string label=sustained?interval.ToString():name=="ReferenceCrowd"?"Crowd10":name=="ReferenceHall"?"Hall10":name;
                    results[row]=Invariant($"{label} {fps:F1}/{p95:F1}");
                    if(performanceStudy) results[row]+=Invariant($"/{missed}");
                    csv.Append(Invariant($"\"{gpu}\",{SystemInfo.graphicsDeviceType},{width},{height},{scale},{guestCount},{name},{frames},{elapsed:F5},{fps:F2},{p95:F3},{missed}"));
                    if(performanceStudy) csv.Append(Invariant($",{worst:F3}"));
                    if(efficiencyStudy) csv.Append(costs);
                    if(flowStudy) csv.Append(Invariant($",{walkers},{interval}"));
                    if(enduranceStudy) csv.Append(power.Columns);
                    if(finishStudy) csv.Append(Invariant($",{tourMs:F6}"));
                    if(autoRunning)
                    {
                        autoReport.Add(autoStage,width,height,name,interval,header,csv.ToString());
                        csv.Clear();
                    }
                    else csv.AppendLine();
                },profile?name:null,intervals,progress);
                // Drive the same iterator in this one coroutine so cancellation
                // stops both the timer and camera before restoring the view.
                while(trial.MoveNext())
                {
                    yield return trial.Current;
                    if(Screen.width!=width || Screen.height!=height || (enduranceStudy && Screen.fullScreenMode!=window))
                    {
                        EndBenchmark("Window resized. Run the benchmark again.");
                        yield break;
                    }
                    if(flowStudy && (detailIndex!=preset || guestCount!=count || !ScaleApplied ||
                        QualitySettings.vSyncCount!=0 || Application.targetFrameRate!=-1))
                    {
                        EndBenchmark("Trial settings changed. No file saved.");
                        yield break;
                    }
                }
                if(finishStudy && testing) CheckFinishRenderer(name);
                if(profile && testing)
                {
                    RequireReception(detailIndex==preset && scale==1 && guestCount==count &&
                        profileCamera.renderShadows==(name!="NoShadows") &&
                        (finishStudy?StudyPost:profileCamera.renderPostProcessing)==(name!="NoPost"),
                        "native profile settings for "+name);
                    if(galleryStudy)
                        RequireReception(HallVisible==(name!="NoHall") && studyBloom.active==(name!="NoBloom") &&
                            Primed==(name!="Unprimed" && name!="Empty10") && HallReference==(name=="ReferenceHall") &&
                            referenceCrowd==(name=="ReferenceCrowd") && GalleryFast==(name!="Empty10"),
                            "gallery switches for "+name);
                    if(galleryStudy && sampleFolder!=null && (finishStudy || name=="Native" || name=="Unprimed"))
                    {
                        // Reset hysteresis and leave the clock stopped at the
                        // same entry view after each timed row. No overlay.
                        benchmarkProgress=null;
                        SetDensity(count);
                        Tour(0);
                        yield return frame;
                        SaveReceptionFrame(sampleFolder,name,true);
                    }
                }
            }
            if(autoRunning)
            {
                EndBenchmark($"Stage {autoStage} measured.",true);
                yield break;
            }
            string version=enduranceStudy?(finishStudy?"12":galleryStudy?"11":"10")+(stress?"-Stress":sustained?"-Long":profile?"-Profile":""):
                flowStudy?(sustained?"09-Long":profile?"09-Profile":"09"):
                profile?"08-Profile":efficiencyStudy?"08":performanceStudy?"07":"06";
            string file=Invariant($"Passage-{version}-{DateTime.Now:yyyyMMdd-HHmmss}.csv");
            bool compact=galleryStudy && profile;
            string saved="Could not save CSV. See player log.";
            if(WriteBenchmark(Path.GetDirectoryName(Application.dataPath),file,csv))
                saved=(compact?"Beside EXE    ":"Saved beside Passage.exe\n")+file;
            else if(WriteBenchmark(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),file,csv))
                saved=(compact?"Documents    ":"Saved in Documents\n")+file;
            if(enduranceStudy && sustained)
            {
                EndBenchmark(Invariant($"{names[0]}   {intervals} × 20 s   {totalFrames/seconds:F1} FPS   Min walkers {minimumWalkers}\n")+
                    Invariant($"{totalMisses} / {totalFrames} over 16.67 ms   Worst {maximumMs:F2} ms\n")+
                    Invariant($"Highest interval p95   {maximumP95:F2} ms\n")+saved);
                yield break;
            }
            string metrics=performanceStudy?"Avg FPS / p95 ms / frames >16.67 ms":"Average FPS / p95 ms";
            string heading=sustained?names[0]+"  6 × 20 s":$"{width} × {height}";
            string summary=$"{heading}    {metrics}\n";
            string gap=compact?"\t":"    ";
            for(int i=0;i<results.Length;i+=2) summary+=$"{results[i]}{gap}{results[i+1]}\n";
            EndBenchmark(summary+saved);
        }

        bool WriteBenchmark(string folder,string name,StringBuilder csv)
        {
            if(string.IsNullOrEmpty(folder)) return false;
            try
            {
                string path=Path.Combine(folder,name);
                File.WriteAllText(path,csv.ToString());
                benchmarkFile=path;
                Debug.Log("RECEPTION benchmark CSV " + path);
                return true;
            }
            catch(Exception error) when(error is IOException || error is UnauthorizedAccessException ||
                error is System.Security.SecurityException)
            {
                Debug.LogWarning("Benchmark CSV: " + error.Message);
                return false;
            }
        }

        IEnumerator CheckPortable(WaitForEndOfFrame frame,string folder,bool profile,int intervals)
        {
            RequireReception(performanceStudy?PerformanceResolution:Screen.width==1280 && Screen.height==720,"portable window");
            clean=false;
            // Only the automated probe exports raw frame durations alongside the screenshot.
            bool stress=intervals==StressIntervals;
            if(stress) SetDetail(1);
            int selected=detailIndex;
            RunBenchmark(performanceStudy?folder:null,profile,intervals);
            RequireReception(benchmarking,"portable benchmark start");
            while(benchmarking) yield return frame;
            int rows=intervals>1?intervals:profile?Profiles.Length:DetailNames.Length;
            RequireReception(menuOpen && detailIndex==selected && guestCount==ScaleCount && time==0 &&
                File.Exists(benchmarkFile) && File.ReadAllLines(benchmarkFile).Length==rows+1,
                "portable benchmark result");
            if(performanceStudy)
            {
                RequireReception(ScaleApplied && eye.transform.position==V(0,1.61f,-4) &&
                    eye.transform.rotation==Quaternion.identity && eye.fieldOfView==57,"portable view restored");
                CheckGuestCount(ScaleCount);
            }
            if(profile)
            {
                var data=eye.GetUniversalAdditionalCameraData();
                RequireReception(data.renderShadows && (finishStudy?StudyPost:data.renderPostProcessing),"profile effects restored");
                if(galleryStudy) RequireReception(HallVisible && studyBloom.active && !referenceCrowd &&
                    !HallReference && Primed==GalleryFast,"gallery effects restored");
                if(finishStudy) RequireReception(!referenceHall12 && !referencePost12 && !referenceCrowd12,
                    "finish effects restored");
            }
            yield return frame;
            SaveReceptionFrame(folder,"result");
            Debug.Log(stress?"RECEPTION stress export PASS":intervals>1?"RECEPTION long PASS":
                profile?"RECEPTION profile PASS":"RECEPTION portable benchmark PASS");
        }
    }
}

using System;
using System.IO;
using UnityEngine;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        AutoReport autoReport;
        bool autoRunning, autoHadFocus, stageStarted;
        int autoStage, stableFrames;
        double settleUntil;
        string autoTitle, autoError, autoPath;
        int entryWidth, entryHeight;
        FullScreenMode entryMode, stageMode;
        int StageWidth => autoStage==2 ? 1280 : 1920;
        int StageHeight => autoStage==2 ? 720 : 1080;
        static string GameFolder => Path.GetDirectoryName(Application.dataPath);
        static string Documents => Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("kernel32.dll")]
        static extern uint SetThreadExecutionState(uint flags);
        uint previousExecutionState;
#endif

        void StartAuto()
        {
            if(autoRunning || benchmarking || !galleryStudy || testing) return;
            autoRunning=true;
            autoHadFocus=Application.isFocused;
            Application.runInBackground=true;
            entryWidth=Screen.width;
            entryHeight=Screen.height;
            entryMode=Screen.fullScreenMode;
            autoError=autoPath=null;
            autoReport=new AutoReport(finishStudy);
            if(!Application.isEditor) autoReport.Prepare(GameFolder,Documents);
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            // Request the display and system stay awake only for this run.
            const uint continuous=0x80000000, system=1, display=2;
            previousExecutionState=SetThreadExecutionState(continuous | system | display);
            if(previousExecutionState==0) Debug.LogWarning("RECEPTION auto could not request wakefulness");
#endif
            PrepareStage(1);
        }

        void PrepareStage(int stage)
        {
            autoStage=stage;
            stageStarted=false;
            stableFrames=0;
            string test=stage<=2 ? "Native   /   10 min" : stage==3 ? "Preset comparison" : "Diagnostics";
            string title=finishStudy?"PASSAGE 12":"PASSAGE";
            autoTitle=$"{title}    /    {stage} of 4      {StageWidth} × {StageHeight}      {test}";
            stageMode=stage!=2 && Display.main.systemWidth==1920 && Display.main.systemHeight==1080
                ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            if(!Application.isEditor && !StageReady)
                Screen.SetResolution(StageWidth,StageHeight,stageMode);
            settleUntil=Time.realtimeSinceStartupAsDouble+10;
        }

        bool StageReady => Screen.width==StageWidth && Screen.height==StageHeight &&
            Screen.fullScreenMode==stageMode;

        void UpdateAuto()
        {
            bool escape=Input.GetKeyDown(KeyCode.Escape);
            if(autoPath!=null)
            {
                if(escape) Application.Quit();
                else if(Input.GetKeyDown(KeyCode.F1))
                {
                    autoPath=null;
                    Application.targetFrameRate=-1;
                    ResetSample();
                }
                return;
            }
            if(escape) { StopAuto("Cancelled. No new file saved."); return; }
            if(benchmarking)
            {
                if(stageStarted && !StageReady) StopAuto("Display changed. No new file saved.");
                return;
            }
            if(stageStarted)
            {
                if(!string.IsNullOrEmpty(autoError) || autoReport.CompletedStages!=autoStage)
                    StopAuto(autoError ?? "Stage incomplete. No new file saved.");
                else if(autoStage<4) PrepareStage(autoStage+1);
                else
                {
                    if(Application.isEditor) { StopAuto("Saving disabled in Editor."); return; }
                    if(!autoReport.TrySave(GameFolder,Documents,out var path,out var error))
                    {
                        StopAuto(error);
                        return;
                    }
                    autoPath=path;
                    StopAuto(null);
                    Application.targetFrameRate=10;
                    Debug.Log("RECEPTION auto complete "+autoPath);
                }
                return;
            }

            // Window switches may briefly drop focus. Allow the display to
            // settle, but never begin a timer after losing an active window.
            if(Time.realtimeSinceStartupAsDouble>=settleUntil)
            {
                StopAuto(lost ? "Window lost focus." :
                    $"Requested {StageWidth} × {StageHeight}. Got {Screen.width} × {Screen.height} {Screen.fullScreenMode}.");
                return;
            }
            if(lost || !StageReady) { stableFrames=0; return; }
            if(++stableFrames<5) return;
            SetDetail(1);
            Debug.Log("RECEPTION auto stage "+autoTitle+" "+stageMode);
            stageStarted=true;
            RunBenchmark(null,autoStage==4,autoStage<=2 ? StressIntervals : 1);
        }

        void StopAuto(string reason)
        {
            if(!autoRunning) return;
            autoRunning=false;
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            if(previousExecutionState!=0) SetThreadExecutionState(previousExecutionState);
#endif
            Application.runInBackground=priorBackground;
            if(benchmarking && eye && actor) CancelBenchmark();
            autoReport=null;
            autoError=reason;
            benchmarkSummary="";
            if(reason!=null)
            {
                // Leave room in the narrow manual menu for the retry hint.
                int split=reason.Length>44 ? reason.LastIndexOf(' ',44) : -1;
                string message=split>0 ? reason.Remove(split,1).Insert(split,"\n") : reason;
                benchmarkSummary=$"Automatic run interrupted at stage {autoStage} of 4.\n{message}\nReopen Passage.exe to retry.";
                Debug.Log("RECEPTION auto interrupted "+reason);
            }
            if(!Application.isEditor) Screen.SetResolution(entryWidth,entryHeight,entryMode);
        }

        void DrawAuto()
        {
            if(Event.current.type!=EventType.Repaint) return;
            bool done=autoPath!=null;
            int size=Mathf.Clamp(Screen.width/70,13,25);
            float width=Mathf.Min(Screen.width-20,size*38);
            benchmarkStyle??=new GUIStyle {alignment=TextAnchor.MiddleCenter};
            benchmarkStyle.fontSize=size;
            benchmarkStyle.wordWrap=done;
            string body=done ? autoPath : benchmarking ? benchmarkProgress : "Preparing display     Esc for manual";
            float rows=done ? benchmarkStyle.CalcHeight(new GUIContent(body),width-size) : size*1.6f;
            float height=rows+size*(done ? 5 : 2.3f);
            var box=new Rect((Screen.width-width)/2,done ? (Screen.height-height)/2 : 16,width,height);
            GUI.color=MenuNavy;
            GUI.DrawTexture(box,Texture2D.whiteTexture);
            GUI.color=Color.white;
            void Line(string value,float y,float h,Color ink)
            {
                benchmarkStyle.normal.textColor=ink;
                GUI.Label(new Rect(box.x+size/2f,box.y+y,width-size,h),value,benchmarkStyle);
            }
            var gold=new Color32(244,201,132,255);
            Line(done ? "Complete    /    74 results saved     Send data.csv" : autoTitle,0,size*2,gold);
            Line(body,size*2,rows,MenuIvory);
            if(done) Line("F1   Manual controls       Esc   Quit",size*2.6f+rows,size*2,gold);
            benchmarkStyle.wordWrap=false;
        }
    }
}

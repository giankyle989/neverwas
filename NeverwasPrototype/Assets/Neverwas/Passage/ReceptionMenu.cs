using UnityEngine;
using static UnityEngine.Mathf;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        static readonly string[] MeshNames={"Original","Light","Compact","Low"};
        static readonly string[] PerformanceNames={"Reference","Native","Balanced","Speed"};
        string[] DetailNames => performanceStudy?PerformanceNames:MeshNames;
        int detailIndex,ignoreLookThrough;
        bool menuOpen,holdPose,inspecting,previousMoving;
        Pose previousView;
        float previousTime,previousFov;
        int sampleFrames,sampleWidth,sampleHeight;
        float sampleSeconds;
        string measured;
        string menuPower;

        void SetDetail(int index)
        {
            if(!menuStudy || Frozen || index<0 || index>=DetailNames.Length || index==detailIndex) return;
            bool wasMoving=Moving;
            detailIndex=index;
            lightGuests=performanceStudy || index!=0;
            if(performanceStudy) ApplyRenderPreset();
            if(wasMoving!=Moving) SyncFlow();
            for(int i=0;i<guestCount;i++) guests[i].lastPose=-1;
            if(inspecting && wasMoving!=Moving) Tour(4.6f);
            else
            {
                PoseReception();
                if(wasMoving!=Moving) GuardFlowCamera();
            }
            ResetSample();
        }

        void SetMenu(bool open)
        {
            if(!menuStudy || Frozen || menuOpen==open) return;
            menuOpen=open;
            Lock();
            ResetSample();
        }

        void SetHold(bool hold)
        {
            if(!menuStudy || Frozen || hold==holdPose) return;
            holdPose=hold;
            if(!hold && inspecting)
            {
                inspecting=false;
                time=previousTime;
                eye.fieldOfView=previousFov;
                eye.transform.SetPositionAndRotation(previousView.position,previousView.rotation);
                RestoreViewBands();
                if(previousMoving!=Moving) GuardFlowCamera();
            }
            PauseSound();
            ResetSample();
        }

        void CloseUp()
        {
            if(!menuStudy || Frozen || guestCount==0) return;
            if(inspecting) { SetHold(false); return; }
            previousView=new Pose(eye.transform.position,eye.transform.rotation);
            previousMoving=Moving;
            previousTime=time;
            previousFov=eye.fieldOfView;
            SetHold(true);
            inspecting=true;
            SaveViewBands();
            Tour(4.6f);
        }

        void ResetSample()
        {
            sampleWidth=Screen.width;
            sampleHeight=Screen.height;
            sampleFrames=-2; // Skip the transition and the next presented frame.
            sampleSeconds=0;
            measured="Measuring...";
            if(enduranceStudy && menuOpen && !benchmarking) menuPower=PowerReading.Read().Label;
        }

        void SampleMenu(float dt)
        {
            if(Screen.width!=sampleWidth || Screen.height!=sampleHeight) ResetSample();
            if(Frozen || holdPose || dt<=0 || ++sampleFrames<=0) return;
            sampleSeconds+=dt;
            if(sampleSeconds<1) return;
            measured=$"{sampleFrames/sampleSeconds:F1} FPS     {1000*sampleSeconds/sampleFrames:F1} ms";
            if(enduranceStudy && menuOpen) menuPower=PowerReading.Read().Label;
            sampleSeconds=0;
            sampleFrames=0;
        }

        void ResizeStudy(bool native)
        {
            if(native)
                Screen.SetResolution(Display.main.systemWidth,Display.main.systemHeight,FullScreenMode.FullScreenWindow);
            else Screen.SetResolution(1280,720,FullScreenMode.Windowed);
            ResetSample();
        }

        bool MenuInput()
        {
            if(Input.GetKeyDown(KeyCode.F1)) { SetMenu(!menuOpen); return true; }
            if(Input.GetKeyDown(KeyCode.Space)) { SetHold(!holdPose); return true; }
            if(Input.GetKeyDown(KeyCode.C)) { CloseUp(); return true; }
            for(int i=0;i<DetailNames.Length;i++)
                if(Input.GetKeyDown(KeyCode.F2+i)) { SetDetail(i); return true; }
            if(!menuOpen) return false;
            if(Input.GetKeyDown(KeyCode.Alpha7)) { ResizeStudy(false); return true; }
            if(Input.GetKeyDown(KeyCode.Alpha8)) { ResizeStudy(true); return true; }
            if(!holdPose && Input.GetKeyDown(KeyCode.B)) { StartBenchmark(); return true; }
            if(efficiencyStudy && !holdPose && Input.GetKeyDown(KeyCode.G)) { StartProfile(); return true; }
            if(Moving && !holdPose && Input.GetKeyDown(KeyCode.L)) { StartLong(); return true; }
            if(enduranceStudy && !holdPose && Input.GetKeyDown(KeyCode.T)) { StartStress(); return true; }
            return false;
        }

        GUIStyle menuText;
        static readonly Color MenuNavy=new Color32(10,22,36,249),MenuIvory=new Color32(250,246,234,255);

        void DrawMenu()
        {
            if(guests==null) return;
            Color navy=MenuNavy, gold=new Color32(244,201,132,255),
                ivory=MenuIvory, muted=new Color32(184,204,222,255),
                inset=new Color32(29,47,66,255), hover=new Color32(53,79,104,255);
            const int width=406;
            bool result=!string.IsNullOrEmpty(benchmarkSummary);
            int height=menuOpen?(result?(flowStudy?706:690):enduranceStudy?613:590):72;
            float unit=Min(Screen.height/720f,Screen.width/(width+24f));
            float left=Screen.width-(width+14)*unit, top=menuOpen?(Screen.height-height*unit)/2:14*unit;
            Rect Box(float x,float y,float w,float h) =>
                new Rect(Round(left+x*unit),Round(top+y*unit),Round(w*unit),Round(h*unit));
            void Fill(Rect area,Color color)
            {
                GUI.color=color;
                GUI.DrawTexture(area,Texture2D.whiteTexture);
                GUI.color=Color.white;
            }
            void Text(string value,float x,float y,float w,int size,Color ink,bool bold=false,bool right=false)
            {
                menuText??=new GUIStyle { clipping=TextClipping.Clip };
                menuText.alignment=right?TextAnchor.MiddleRight:TextAnchor.MiddleLeft;
                menuText.fontSize=RoundToInt(size*unit);
                menuText.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
                menuText.normal.textColor=ink;
                GUI.Label(Box(x,y,w,24),value,menuText);
            }
            bool Button(string label,int x,int y,int w,bool enabled=true)
            {
                var area=Box(x,y,w,35);
                bool over=enabled && !testing && area.Contains(Event.current.mousePosition);
                Fill(area,over?hover:inset);
                Text(label,x+12,y+5,w-18,15,enabled?ivory:muted,true);
                return enabled && !testing && GUI.Button(area,GUIContent.none,GUIStyle.none);
            }

            Fill(Box(0,0,width,height),navy);
            Fill(Box(0,0,width,3),gold);
            string status=holdPose?"Pose held     /     Space to resume":measured;
            if(!menuOpen)
            {
                Text($"{DetailNames[detailIndex]}    /    {guestCount} "+(Moving?"walkers":"guests"),18,10,245,16,gold,true);
                Text("F1   Menu",280,10,106,15,ivory,true,true);
                Text(status,18,37,290,16,ivory);
                Text("Q   Cycle",308,37,78,15,muted,false,true);
                return;
            }

            string version=finishStudy?"12":galleryStudy?"11":enduranceStudy?"10":flowStudy?"09":efficiencyStudy?"08":performanceStudy?"07":"06";
            Text("P A S S A G E    /    "+version,20,13,230,14,gold,true);
            Text(Moving?$"{guestCount} WALKERS":$"{guestCount} GUESTS",246,13,140,14,muted,true,true);
            Text(performanceStudy?"Graphics preset":"Character detail",19,44,270,25,ivory,true);
            Text("Q   Cycle",282,45,104,15,gold,true,true);
            Text(finishStudy?"Reference = 11 Native":galleryStudy?"Reference = 10 Native":enduranceStudy?"Reference = 09 Native":flowStudy?"Reference = 08 Native":efficiencyStudy?"Reference = 07 Native":performanceStudy?"Reference = 06 Low":"Vertices per guest",20,80,180,14,muted);
            Text(performanceStudy?"RENDER SIZE":"NEAR",178,80,99,13,muted,true,true);
            Text(performanceStudy?"SCALE":"FAR",285,80,88,13,muted,true,true);
            for(int i=0;i<DetailNames.Length;i++)
            {
                int y=108+i*41;
                var row=Box(20,y,366,37);
                bool active=detailIndex==i;
                bool over=!testing && row.Contains(Event.current.mousePosition);
                Fill(row,active?gold:over?hover:inset);
                Color ink=active?navy:ivory;
                Text("F"+(i+2),32,y+6,32,14,active?navy:muted,true);
                Text(DetailNames[i],71,y+6,125,17,ink,true);
                if(performanceStudy)
                {
                    float scale=StudyScale(i);
                    Text($"{(int)(Screen.width*scale)} × {(int)(Screen.height*scale)}",170,y+6,107,16,ink,false,true);
                    Text($"{100*scale:0.#}%",286,y+6,87,16,ink,false,true);
                }
                else
                {
                    Text(DetailMesh(i,true).vertexCount.ToString("N0"),190,y+6,87,16,ink,false,true);
                    Text(DetailMesh(i,false).vertexCount.ToString("N0"),286,y+6,87,16,ink,false,true);
                }
                if(!testing && GUI.Button(row,GUIContent.none,GUIStyle.none)) SetDetail(i);
            }

            Text(holdPose?(inspecting?"CLOSE-UP":"HELD"):"LIVE   /   1 s",20,280,108,14,gold,true);
            Text(holdPose?"Measurement paused":status,128,280,258,18,ivory,true,true);
            if(Button(holdPose?"Space   Resume":"Space   Hold pose",20,315,179)) SetHold(!holdPose);
            if(Button(inspecting?"C   Return":guestCount==0?"No guests":"C   Close-up",207,315,179,guestCount>0)) CloseUp();
            Text(SystemInfo.graphicsDeviceName,20,361,366,15,ivory,true);
            string output=$"{Screen.width} × {Screen.height}    /    {(Screen.fullScreen?"Full screen":"Window")}";
            if(performanceStudy) output=$"Output {output}    /    {UpscalingLabel}";
            Text(output,20,383,366,14,muted);
            if(Button("7   720p window",20,415,179)) ResizeStudy(false);
            if(Button("8   Native display",207,415,179)) ResizeStudy(true);
            if(enduranceStudy && !holdPose)
            {
                if(Button("B   All",20,458,73)) StartBenchmark();
                if(Button("G   Profile",100,458,98)) StartProfile();
                if(Button("L   120 s",205,458,84)) StartLong();
                if(Button("T   10 min",296,458,90)) StartStress();
            }
            else if(flowStudy && !holdPose)
            {
                if(Button("B   Benchmark",20,458,135)) StartBenchmark();
                if(Button("G   Profile",162,458,101)) StartProfile();
                if(Button("L   120 s",270,458,116,Moving)) StartLong();
            }
            else if(efficiencyStudy && !holdPose)
            {
                if(Button("B   Benchmark   /   150 guests",20,458,245)) StartBenchmark();
                if(Button("G   Profile",272,458,114)) StartProfile();
            }
            else if(Button(holdPose?"Resume to benchmark":"B   Benchmark all presets    /    150 guests",20,458,366,!holdPose)) StartBenchmark();
            if(enduranceStudy) Text(menuPower,20,496,366,14,gold,true);
            bool compact=galleryStudy && result && benchmarkSummary.Contains('\t');
            if(result)
            {
                int line=0;
                foreach(string value in benchmarkSummary.Split('\n'))
                {
                    // The gallery profile pairs five rows of results at 720p.
                    int y=(enduranceStudy?516:497)+(compact?16:19)*line++;
                    int tab=value.IndexOf('\t');
                    if(tab<0) Text(value,20,y,366,enduranceStudy?13:14,muted);
                    else
                    {
                        Text(value.Substring(0,tab),20,y,180,13,muted);
                        Text(value.Substring(tab+1),206,y,180,13,muted);
                    }
                }
            }
            int bottom=compact?height+14:height;
            if(Button(holdPose?"F1   Hide menu":"F1   Walk     /     WASD + mouse",20,bottom-88,366)) SetMenu(false);
            Text($"1–5 Crowd     R Reset     M {(silent?"Unmute":"Mute")}     P Pause     Esc Quit",20,bottom-44,366,13,muted);
        }
    }
}

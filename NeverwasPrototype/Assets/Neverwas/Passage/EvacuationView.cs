using Neverwas.Simulation;
using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.TextAnchor;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        const int PageRows=10;
        static readonly string[] ManifestTabs={"All","Saved","Lost","Changed"};
        int rememberedGuest=-1, manifestFilter, manifestRow, manifestTop;
        int[][] manifestIDs;

        void ResetEvacuationView()
        {
            rememberedGuest=-1;
            manifestFilter=manifestRow=manifestTop=0;
            manifestIDs=null;
        }

        void ReleaseEvacuationView()
        {
            if(linerFont) Destroy(linerFont);
        }

        void RememberPassenger()
        {
            if(lost || !rescueStarted || rescuePaused || rescue==null || rescue.Finished || confirmDeparture || focusGuest<0) return;
            rememberedGuest=rememberedGuest==focusGuest?-1:focusGuest;
        }

        void EvacuationViewInput()
        {
            if(lost || !rescueStarted || rescuePaused || rescue==null) return;
            if(!rescue.Finished)
            {
                if(Input.GetKeyDown(KeyCode.F)) RememberPassenger();
                return;
            }
            PrepareManifest();
            for(int i=0;i<ManifestTabs.Length;i++)
                if(Input.GetKeyDown(KeyCode.Alpha1+i)) FilterManifest(i);
            if(Input.GetKeyDown(KeyCode.LeftArrow)) FilterManifest((manifestFilter+3)%4);
            if(Input.GetKeyDown(KeyCode.RightArrow)) FilterManifest((manifestFilter+1)%4);
            if(Input.GetKeyDown(KeyCode.F) && rememberedGuest>=0) FilterManifest(0);

            float wheel=Input.mouseScrollDelta.y;
            if(Input.GetKeyDown(KeyCode.Home)) SelectRow(0);
            else if(Input.GetKeyDown(KeyCode.End)) SelectRow(EvacuationAttempt.Count);
            else if(Input.GetKeyDown(KeyCode.PageDown)) SelectRow(manifestRow+PageRows);
            else if(Input.GetKeyDown(KeyCode.PageUp)) SelectRow(manifestRow-PageRows);
            else if(Input.GetKeyDown(KeyCode.DownArrow) || wheel<0) SelectRow(manifestRow+1);
            else if(Input.GetKeyDown(KeyCode.UpArrow) || wheel>0) SelectRow(manifestRow-1);
        }

        // Build these indexes only after both attempts have reached departure.
        // Keep the same passenger numbers in every list and on the floor.
        void PrepareManifest()
        {
            if(manifestIDs!=null) return;
            var lists=new System.Collections.Generic.List<int>[ManifestTabs.Length];
            for(int i=0;i<lists.Length;i++) lists[i]=new System.Collections.Generic.List<int>();
            for(int id=0;id<EvacuationAttempt.Count;id++)
            {
                lists[0].Add(id);
                lists[rescue.Saved(id)?1:2].Add(id);
                if(rescue.Saved(id)!=control.Saved(id)) lists[3].Add(id);
            }
            manifestIDs=System.Array.ConvertAll(lists,list=>list.ToArray());
            FilterManifest(0);
        }

        void FilterManifest(int index)
        {
            manifestFilter=index;
            int row=System.Array.IndexOf(manifestIDs[index],rememberedGuest);
            manifestTop=Max(0,row-PageRows/2);
            SelectRow(Max(0,row));
        }

        void SelectRow(int index)
        {
            int count=manifestIDs[manifestFilter].Length;
            manifestRow=Clamp(index,0,Max(0,count-1));
            manifestTop=Clamp(manifestTop,Max(0,manifestRow-PageRows+1),Min(manifestRow,Max(0,count-PageRows)));
        }

        static readonly Color
            Ink=new Color32(18,35,46,255), Glass=new Color32(10,25,35,234),
            Paper=new Color32(247,239,219,255), Brass=new Color32(237,198,127,255),
            Rule=new Color32(187,162,118,255), Slate=new Color32(65,80,85,255),
            SavedInk=new Color32(15,94,81,255), LostInk=new Color32(137,57,39,255);

        Font linerFont;
        GUIStyle linerText;
        readonly GUIContent linerContent=new GUIContent();
        float printScale, pageWidth, pageHeight;

        Rect PrintArea(float x,float y,float w,float h) => Rect.MinMaxRect(
            Round(x*printScale),Round(y*printScale),Round((x+w)*printScale),Round((y+h)*printScale));

        void Block(float x,float y,float w,float h,Color ink)
        {
            GUI.color=ink;
            GUI.DrawTexture(PrintArea(x,y,w,h),Texture2D.whiteTexture);
            GUI.color=Color.white;
        }

        void Print(string value,float x,float y,float w,float h,int size,Color ink,
            TextAnchor align=MiddleLeft,bool serif=false,bool bold=false)
        {
            linerText.font=serif?linerFont:null;
            linerText.fontSize=RoundToInt(size*printScale);
            linerText.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
            linerText.normal.textColor=ink;
            linerText.alignment=align;
            linerContent.text=value;
            Rect box=PrintArea(x,y,w,h);
            // Allow for different system fonts and fractional display scales.
            float width=linerText.CalcSize(linerContent).x;
            if(width>box.width) linerText.fontSize=Max(1,FloorToInt(linerText.fontSize*box.width/width));
            GUI.Label(box,linerContent,linerText);
        }

        void DrawEvacuation()
        {
            if(rescue==null) return;
            printScale=Min(Screen.height/720f,Screen.width/1080f);
            if(printScale<=0) return;
            pageWidth=Screen.width/printScale;
            pageHeight=Screen.height/printScale;
            if(Event.current.type==EventType.MouseDown && Event.current.button==0 && rescue.Finished && !lost)
            {
                PrepareManifest();
                PickManifest();
                return;
            }
            if(Event.current.type!=EventType.Repaint) return;
            if(linerText==null)
            {
                linerFont=Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Cambria","Times New Roman"},22);
                linerText=new GUIStyle { clipping=TextClipping.Clip, richText=false };
            }
            Color old=GUI.color;
            if(rescue.Finished) DrawManifest();
            else if(!rescueStarted || rescuePaused) DrawInvitation();
            else DrawWatch();
            GUI.color=old;
        }

        static string ClockFace(int seconds) => $"{seconds/60:00}:{seconds%60:00}";
        string DepartureCountdown => ClockFace((int)System.Math.Ceiling(EvacuationAttempt.Duration-rescue.Seconds));
        string SoundKey => silent?"M   Unmute":"M   Mute";

        void DrawInvitation()
        {
            float x=pageWidth*.045f, y=(pageHeight-496)/2;
            Block(x,y,460,496,Glass);
            Block(x+8,y+8,444,1,Rule);
            Block(x+8,y+487,444,1,Rule);
            Block(x+8,y+9,1,478,Rule);
            Block(x+451,y+9,1,478,Rule);
            Block(x+38,y+47,82,1,Rule);
            Block(x+340,y+47,82,1,Rule);
            Print("R.M.S.   T I T A N I C",x+120,y+30,220,34,17,Brass,MiddleCenter,true);
            Print(rescueStarted?"Paused":"The last boats",x+26,y+70,408,68,51,Paper,MiddleCenter,true);
            Print($"RECEPTION HALL     /     {DepartureCountdown}  TO DEPARTURE",x+32,y+146,396,27,14,Brass,MiddleCenter,bold:true);
            bool open=rescue.Open;
            Print(open?"The starboard way is open.":"The starboard queue is trapped.",x+32,y+194,396,32,22,Paper,MiddleCenter,true);
            Print(open?"Watch the two boats take passengers.":"Find the lamp on the right-hand rail",x+32,y+233,396,25,18,Paper,MiddleCenter);
            Print(open?$"Allow {EvacuationAttempt.ToBoat} seconds from door to boat.":"at the second arch. Help the steward.",x+32,y+258,396,25,18,Paper,MiddleCenter);
            Block(x+38,y+306,384,1,Rule);
            Print("WASD   Walk      Mouse   Look      E   Pull lever",x+32,y+319,396,26,16,Paper,MiddleCenter);
            Print(rescueStarted?$"{SoundKey}       R   Retry       Q   Quit":"Point at a passenger and press F to remember them.",x+32,y+345,396,26,16,Paper,MiddleCenter);
            Block(x+38,y+390,384,45,Brass);
            Print(rescueStarted?"ESC     Resume":"ENTER     Begin evacuation",x+38,y+390,384,45,17,Ink,MiddleCenter,bold:true);
            Print("A fictional exercise with 150 passengers",x+28,y+445,404,30,15,Paper,MiddleCenter,true);
        }

        void DrawWatch()
        {
            int inHall=0, onStairs=0, turnedAway=0;
            for(int id=0;id<EvacuationAttempt.Count;id++)
            {
                if(!rescue.Departed(id)) inHall++;
                else if(!rescue.Saved(id))
                {
                    if(rescue.Reason(id)=="Boat full") turnedAway++;
                    else onStairs++;
                }
            }
            Block(20,20,374,80,Glass);
            Block(20,20,3,80,Brass);
            Print(DepartureCountdown,38,24,94,42,30,Paper,serif:true);
            Print("TO DEPARTURE",145,29,230,36,14,Brass,bold:true);
            Print($"{inHall} in hall   /   {onStairs} on stairs   /   {turnedAway} turned away",39,65,338,25,16,Paper);
            float right=pageWidth-320;
            Block(right,20,300,80,Glass);
            for(int side=0;side<2;side++)
            {
                float y=23+side*36;
                int n=rescue.Boarded(side), total=rescue.Capacity(side);
                Print(side==0?"Port":rescue.Open?"Starboard":"Starboard closed",right+16,y,136,29,17,Paper,serif:true);
                Print($"{n} / {total}  aboard",right+154,y,130,29,16,Brass,MiddleRight,bold:true);
                Block(right+16,y+29,268,2,Slate);
                if(n>0) Block(right+16,y+29,268f*n/total,2,Brass);
            }
            Block(pageWidth/2-2.5f,pageHeight/2-2.5f,5,5,Glass);
            Block(pageWidth/2-1.5f,pageHeight/2-1.5f,3,3,Paper);
            DrawPassenger();
            DrawCall();
        }

        void DrawPassenger()
        {
            float y=pageHeight-20;
            if(rememberedGuest>=0)
            {
                y-=70;
                int id=rememberedGuest;
                string status=rescue.Departed(id)?rescue.Reason(id):"In hall";
                Block(20,y,338,70,Glass);
                Print("REMEMBERED",36,y+7,144,22,13,Brass,bold:true);
                Print(status,192,y+7,150,22,15,Paper,MiddleRight);
                Print($"{id+1:000}    {rescue.Name(id)}",36,y+28,306,32,19,Paper,serif:true);
                y-=5;
            }
            if(focusGuest<0 || confirmDeparture) return;
            int who=focusGuest;
            y-=70;
            Block(20,y,338,70,Glass);
            Print(who==rememberedGuest?"F   Forget":"F   Remember",36,y+7,150,22,14,Brass,bold:true);
            Print(rescue.Side(who)==0?"Port":"Starboard",192,y+7,150,22,15,Paper,MiddleRight);
            Print($"{who+1:000}    {rescue.Name(who)}",36,y+28,306,32,19,Paper,serif:true);
        }

        void DrawCall()
        {
            // The attempt still accepts help throughout the last eligible millisecond.
            bool late=rescue.Seconds>=EvacuationAttempt.LastHelp+.001-1e-11;
            bool past=eye.transform.position.z>DoorDepths[1];
            bool facing=(eye.transform.forward.z<0)==past;
            string call, hint;
            if(confirmDeparture)
            {
                call="Wait for the boats to leave without helping?";
                hint="Tab   Wait for departure";
            }
            else if(rescue.Open)
            {
                call=rescue.OpenedAt>EvacuationAttempt.LastHelp?"“Too late. They can’t reach the boat in time.”":
                    rescue.Seconds-rescue.OpenedAt<6?"“That’s it! Starboard, up the stairs now!”":
                    $"“It’s {EvacuationAttempt.ToBoat} seconds from the door to the boat.”";
                hint="Tab   Wait for departure";
            }
            else
            {
                call=late?"“Too late. They can’t reach the boat in time.”":
                    inReach?"“Pull the lever! I’ll take them up to the boat.”":
                    "“I can’t leave the queue. Open starboard for me!”";
                hint=inReach?"E   Pull the brass lever":!facing?"Turn back towards the light on the rail":
                    past?"Walk to the light on the left rail":"Walk to the light at the second arch on the right";
            }
            float x=pageWidth-702, y=pageHeight-108;
            Block(x,y,682,88,Glass);
            Block(x,y,3,88,Brass);
            Print(confirmDeparture?"WAIT": "STEWARD",x+18,y+10,100,32,13,Brass,bold:true);
            Print(call,x+117,y+8,546,36,20,Paper,serif:true);
            Print(hint,x+18,y+46,390,29,16,Brass,bold:true);
            string keys=confirmDeparture?"Esc   Cancel":(rescue.Open?"":"Tab   Wait     ")+SoundKey+"     Esc   Pause";
            Print(keys,x+414,y+46,249,29,15,Paper,MiddleRight);
        }
    }
}

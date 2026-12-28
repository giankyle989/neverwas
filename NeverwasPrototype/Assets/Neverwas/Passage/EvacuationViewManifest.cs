using Neverwas.Simulation;
using UnityEngine;
using static UnityEngine.TextAnchor;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        const int LedgerWidth=1024, LedgerHeight=656, LedgerMargin=32;
        const int TabWidth=240, TabsY=108, RowsY=186, RowHeight=32;
        float LedgerX => (pageWidth-LedgerWidth)/2;
        float LedgerY => (pageHeight-LedgerHeight)/2;

        bool PointingAt(float x,float y,float w,float h) =>
            PrintArea(x,y,w,h).Contains(Event.current.mousePosition);

        void PickManifest()
        {
            float left=LedgerX+LedgerMargin;
            for(int i=0;i<ManifestTabs.Length;i++)
                if(PointingAt(left+TabWidth*i,LedgerY+TabsY,TabWidth,40))
                {
                    FilterManifest(i);
                    return;
                }
            for(int row=0;row<PageRows && manifestTop+row<manifestIDs[manifestFilter].Length;row++)
                if(PointingAt(left,LedgerY+RowsY+row*RowHeight,960,RowHeight))
                {
                    SelectRow(manifestTop+row);
                    return;
                }
        }

        void DrawManifest()
        {
            PrepareManifest();
            float x=LedgerX, y=LedgerY, left=x+LedgerMargin;
            Block(x,y,LedgerWidth,LedgerHeight,Paper);
            Block(x,y,LedgerWidth,95,Ink);
            Block(x,y+95,LedgerWidth,3,Brass);
            Print("Passenger manifest",left,y+9,392,50,36,Paper,serif:true);
            Print("R.M.S.  TITANIC     /     BOATS DEPARTED",left,y+57,388,24,14,Brass,bold:true);
            string port=$"Port   {rescue.Boarded(0)} / {rescue.Capacity(0)}";
            string starboard=$"Starboard   {rescue.Boarded(1)} / {rescue.Capacity(1)}";
            Print($"{port}       {starboard}   aboard",left+390,y+14,570,34,21,Paper,MiddleRight,true);
            int baseline=control.Boarded(0)+control.Boarded(1);
            string action=!rescue.Open?"Starboard stayed closed":rescue.OpenedAt>EvacuationAttempt.LastHelp?
                "Starboard opened too late":$"Starboard opened at {ClockFace((int)rescue.OpenedAt)}";
            Print($"{action}      /      {baseline} saved without help",left+390,y+53,570,28,16,Brass,MiddleRight);

            for(int tab=0;tab<ManifestTabs.Length;tab++)
            {
                float start=left+tab*TabWidth;
                bool active=tab==manifestFilter;
                bool hover=PointingAt(start,y+TabsY,TabWidth,40);
                if(active || hover) Block(start,y+TabsY,TabWidth,40,active?Ink:Brass);
                Print($"{tab+1}    {ManifestTabs[tab]}    {manifestIDs[tab].Length}",start,y+TabsY,TabWidth,40,
                    17,active?Paper:Ink,MiddleCenter,bold:true);
            }
            Block(left,y+TabsY+40,960,1,Rule);
            void Heading(string text,int offset,int width) =>
                Print(text,left+offset,y+152,width,29,13,Slate,bold:true);
            Heading("NO.",12,46);
            Heading("PASSENGER",66,239);
            Heading("BOAT",315,102);
            Heading("FATE",426,92);
            Heading("REASON",530,265);
            Heading("WITHOUT HELP",804,148);
            Block(left,y+RowsY-2,960,1,Rule);
            int[] list=manifestIDs[manifestFilter];
            if(list.Length==0)
            {
                string message=manifestFilter==3?"Everyone met the same fate as without help.":"No passengers in this list.";
                Print(message,left,y+RowsY,960,RowHeight*PageRows,24,Ink,MiddleCenter,true);
            }
            for(int row=0;row<PageRows && manifestTop+row<list.Length;row++)
                DrawEntry(left,y+RowsY+row*RowHeight,list[manifestTop+row],manifestRow==manifestTop+row);

            Block(left,y+510,960,1,Rule);
            if(list.Length>0)
            {
                int id=list[manifestRow];
                Print(rescue.Name(id),left,y+519,288,33,20,Ink,serif:true);
                Print("Without help   /   "+control.Reason(id),left+300,y+519,500,33,16,Slate);
                Print($"{manifestRow+1}   of   {list.Length}",left+800,y+519,160,33,16,Ink,MiddleRight,bold:true);
                string recorded=id==rememberedGuest?"Remembered passenger     /     ":"";
                string result=rescue.Saved(id)==control.Saved(id)?"Fate unchanged":
                    rescue.Saved(id)?"Saved with your help":"Lost after your intervention";
                Print(recorded+result,left,y+553,580,27,16,Ink,bold:true);
                if(rememberedGuest>=0)
                    Print($"F    Find {rescue.Name(rememberedGuest)}",left+580,y+553,380,27,16,Slate,MiddleRight);
            }
            Block(x,y+596,LedgerWidth,60,Ink);
            Print("1–4   Filter       Up / Down   Read       PgUp / PgDn   Page       Home / End   Jump",left,y+596,730,60,16,Paper);
            Print("R   Retry       Q   Quit",left+736,y+596,224,60,17,Brass,MiddleRight,bold:true);
        }

        void DrawEntry(float x,float y,int id,bool selected)
        {
            bool over=PointingAt(x,y,960,RowHeight);
            bool saved=rescue.Saved(id), unaided=control.Saved(id);
            if(selected || over) Block(x,y,960,RowHeight,selected?Brass:new Color32(232,219,188,255));
            if(saved!=unaided) Block(x,y+3,4,RowHeight-6,saved?SavedInk:LostInk);
            Print($"{id+1:000}",x+12,y,46,RowHeight,16,Slate);
            Print(rescue.Name(id),x+66,y,239,RowHeight,18,Ink,serif:true);
            Print(rescue.Side(id)==0?"Port":"Starboard",x+315,y,102,RowHeight,16,Ink);
            Print(saved?"Saved":"Lost",x+426,y,92,RowHeight,16,saved?SavedInk:LostInk,bold:true);
            string cause=saved?$"Boarded at {ClockFace((int)rescue.BoardedAt(id))}":rescue.Reason(id);
            Print(cause,x+530,y,265,RowHeight,16,Ink);
            Print(unaided?"Saved":"Lost",x+804,y,148,RowHeight,16,Slate,bold:saved!=unaided);
        }
    }
}

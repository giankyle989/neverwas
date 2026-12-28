using UnityEngine;
using Neverwas.Simulation;

namespace Neverwas
{
    public sealed partial class TitanicController
    {
        static readonly Color Night = new Color32(11,24,36,240);
        static readonly Color Gold = new Color32(244,197,126,255);
        static readonly Color Paper = new Color32(247,236,209,255);
        static readonly Color Blue = new Color32(197,220,227,255);
        Font serif;
        GUIStyle label;
        float unit, width, height;

        Rect Area(float x, float y, float w, float h) =>
            new Rect(x * unit, y * unit, w * unit, h * unit);

        void Fill(float x, float y, float w, float h, Color colour)
        {
            GUI.color = colour;
            GUI.DrawTexture(Area(x,y,w,h), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        void Line(float x, float y, float w, float h, string text, int size, Color colour,
                  bool book = false, bool left = false)
        {
            label.font = book ? serif : GUI.skin.label.font;
            label.fontSize = Mathf.RoundToInt(size * unit * (large ? 1.2f : 1));
            label.alignment = left ? TextAnchor.MiddleLeft : TextAnchor.MiddleCenter;
            label.normal.textColor = colour;
            var rect = Area(x,y,w,h);
            var content = new GUIContent(text);
            while (label.fontSize > 11 && label.CalcHeight(content,rect.width) > rect.height)
                label.fontSize--;
            GUI.Label(rect, content, label);
        }

        string Account => TitanicAftermath.Account(attempt.AdaBoarded, attempt.IvyBoarded, attempt.GeorgeBoarded);
        string Letter => TitanicAftermath.Letter(store.Accepted.Ada, store.Accepted.Ivy, store.Accepted.George);
        string Decision => !attempt.CanAccept ? "" : store.Accepted != null ? "ENTER    End replay       " :
            saveFailed ? "ENTER    Retry save       " : "ENTER    Continue       ";

        void Card(string heading, string title, string text, string keys)
        {
            float x = width / 2 - 400, y = height / 2 - 212;
            Fill(0,0,width,height,new Color(0,.035f,.06f,.46f));
            Fill(x,y,800,424,Night);
            Fill(x+16,y+15,768,1,Gold);
            Line(x+32,y+26,736,40,heading,16,Gold);
            Line(x+30,y+67,740,60,title,37,Paper,true);
            Line(x+54,y+125,692,202,text,text.Length > 165 ? 20 : 23,Paper,true,true);
            Fill(x+64,y+333,672,1,new Color(.72f,.64f,.48f,.58f));
            Line(x+25,y+345,750,60,keys,18,Blue);
        }

        void Caption(string speaker, string text, string keys = null)
        {
            float x = width / 2 - 435;
            float y = height - (keys == null ? 132 : 177);
            Fill(x,y,870,height-y-20,Night);
            Fill(x,y,3,height-y-20,Gold);
            Line(x+20,y+6,830,32,speaker,16,Gold);
            Line(x+20,y+35,830,68,text,text.Length > 95 ? 19 : 22,Paper,true);
            if (keys != null) Line(x+20,y+110,830,35,keys,18,Blue);
        }

        void Plate(float x, float y, float size, string text)
        {
            Fill(x,y,size,42,Night);
            Line(x+4,y,size-8,42,text,16,Paper);
        }

        void ShotText()
        {
            Plate(width-325,22,301,"SPACE    Skip        ESC    Pause");
            switch (stage)
            {
                case Stage.Calling:
                    if (helperCall)
                    {
                        Caption("HELPER    /    AT THE STAIR", "Mrs Bell? Come with us to wait if there’s no arm for you here.",
                            "ENTER    Finish the call       E    Break away");
                        break;
                    }
                    Caption("[KNOCKING]    ELLIS    /    " + (DoorIndex == 0 ? "FIRST DOOR" : "SECOND DOOR"),
                        attempt.CallProgress < 20 ? "Warm clothes and lifebelts, please. Up the stair!" :
                            attempt.CallProgress < 45 ? "There’s movement inside. Wait for a reply." : "Someone is coming to the door.",
                        "E    Break off and lose this call");
                    break;
                case Stage.Assisting:
                    Caption("IVY BELL", attempt.IvyProgress < 15 ? "Left arm, please. One, two. Good." :
                        attempt.IvyProgress < 30 ? "Three, four. Rest here by the entrance." :
                        attempt.IvyProgress < 45 ? "Let them pass. Now. Five, six." : "Seven … just a little farther.",
                        "E    Break away");
                    break;
                case Stage.IvyReceived:
                    Caption("OFFICER", attempt.IvyBoarded ? "Ivy Bell. I’ve got your arm. Step in, ma’am." :
                        "That boat’s away. Let’s sit you down.");
                    break;
                case Stage.Crossing:
                    Caption("ADA", attempt.Reunited ? "I saw Alf go with our neighbour. She had him by the hand."
                        : "He took her hands. Then it’s my turn.", "E    Break away");
                    break;
                case Stage.Receiving:
                    if (attempt.AdaBoarded) Caption("STEWARD", "Ada Finch. This way, ma’am. I’ve got you.");
                    else Caption("STEWARD", "Stand back. They’re lowering away!");
                    break;
                case Stage.RailResult:
                    Caption("OFFICER", attempt.GeorgeBoarded
                        ? "George Reed! Get in and take that oar." : "No more hands. Lower away.");
                    break;
                default: SequenceText(); break;
            }
        }

        void Hud()
        {
            bool roomView = stage == Stage.Room;
            string location = stage == Stage.Deck ? "BOAT DECK" : walker.Position.y > 2.5f ? "D DECK" : "SECOND CLASS";
            string time = $"0{(attempt.OnDeck ? 1 : 0)}:{20+attempt.Seconds/60:00}:{attempt.Seconds%60:00}";
            Plate(24,22,348,roomView ? "MORNING     /     CARPATHIA" : time + "     /     " + location);
            Plate(width-480,22,456,roomView ? "R    Read Ellis’s account" : "T   Wait 10 s      Y   Wait 30 s      ESC   Pause");
            Fill(width/2-2,height/2-2,4,4,Paper);
            if (roomView)
            {
                string who = cast.Speaker(eye.transform);
                Plate(width/2-245,height-92,490,who == null ? "Approach someone to talk   ·   ESC    Pause" : "E    Speak with " + who);
                return;
            }
            string prompt = Nearby() switch
            {
                Place.Foot => "E    Speak with Ada",
                Place.Turn => "E    Call from the turn",
                Place.Landing => attempt.AlfAtLanding ? "E    Speak with Alf" : "E    Ask the neighbour",
                Place.Exit => "E    Go up to the Boat Deck",
                Place.Ada => "E    Speak with Ada",
                Place.Husband => "E    Speak with the neighbour",
                Place.Ivy => "E    Speak with Mrs Bell",
                Place.George or Place.Queue => "E    Speak with George",
                Place.First => "E    First door",
                Place.Second => "E    Second door",
                Place.Seat => "E    Ask the helper",
                Place.Officer => "E    Speak with the officer",
                _ => null
            };
            if (prompt != null) Plate(width/2-190, height-77,380,prompt);
            if (replyTime > 0)
            {
                if (previousReply != null)
                {
                    Fill(width/2-445,height-264,890,80,Night);
                    Line(width/2-420,height-264,840,80,previousReply,19,Blue,true);
                }
                Fill(width/2-445,height-182,890,94,Night);
                Line(width/2-420,height-180,840,90,reply,20,Paper,true);
            }
        }

        void Dialogue()
        {
            string title = speaker switch
            {
                Place.Foot or Place.Ada => "ADA FINCH",
                Place.Landing when attempt.AlfAtLanding => "ALF FINCH",
                Place.Turn => "THE TURN",
                Place.Exit => "ONWARD STAIR",
                Place.Ivy => "IVY BELL",
                Place.George or Place.Queue => "GEORGE REED",
                Place.First => "FIRST DOOR",
                Place.Second => "SECOND DOOR",
                Place.Seat => "HELPER",
                Place.Officer => "OFFICER",
                _ => "NEIGHBOUR"
            };
            string line = speaker switch
            {
                Place.Foot => "We said we’d wait at the stair. I gave him my word.",
                Place.Landing => attempt.AlfAtLanding ? "I’m waiting here for Mum." : "They’ve left the landing.",
                Place.Exit => "Going up ends your round here. You won’t be able to come back.",
                Place.Turn => "From the bend you can call down to the foot and up to the landing.",
                Place.Husband => "The little boy? I saw him go. I can tell his mother. Allow ten seconds to walk me back.",
                Place.Ivy when !attempt.OnDeck => "Your left arm, at my pace. Walk Mrs Bell all the way up? You will leave this section.",
                Place.Ivy when attempt.IvyProgress > 0 => "There you are. Shall we finish counting?",
                Place.Ivy => "Let them pass. Now. Your left arm, if you please. I’ll set the pace.",
                Place.Seat => "We’re bringing the people who waited for help up the stair.",
                Place.George => "I’d take Mrs Bell up, Ellis. First I need both those rooms beyond the linen to answer.",
                Place.First or Place.Second => attempt.Answered(DoorIndex) ? "Someone has answered. Their belts are on." :
                    attempt.GeorgeDoor == DoorIndex ? "George is waiting for their answer." : "No answer yet. A second knock may bring them.",
                Place.Officer when attempt.Order == Relief.None && attempt.Seconds >= TitanicAttempt.CrewCall &&
                    attempt.Seconds < TitanicAttempt.GeorgeDeadline =>
                    "I need a rower. Bring Reed from the rail. Take this man or stay at Reed’s post yourself until duties close.",
                Place.Officer => CrewLine,
                Place.Queue when reliefWaiting => "Where’s my relief? I can’t leave this post empty.",
                Place.Queue when attempt.Order == Relief.Ellis => "Take over here? You’ll have to stay until duties close.",
                Place.Queue when attempt.Order == Relief.Steward => "Have him stand here and point them back. What’s the order?",
                Place.Queue => "Look where they’re queuing. There’s nothing there. I can’t leave them.",
                _ when attempt.GuideProgress > 0 => "Ready? I’ll stay close.",
                _ when attempt.Reunited => "I saw Alf go with our neighbour. Where do I go now?",
                _ when attempt.WitnessHere => "“He took my wife’s hands. I watched them go down the side.”   Ada closes the coat. “Then it’s my turn.”",
                _ => "I’m looking for my boy. The man under the lamp saw that boat leave."
            };
            float x = width / 2 - 385;
            float h = 225 + 43 * choices.Count;
            float y = height - h - 28;
            Fill(x,y,770,h,Night);
            Fill(x,y,4,h,Gold);
            Line(x+35,y+8,700,38,title,17,Gold);
            Line(x+35,y+44,700,103,line,21,Paper,true);
            for (int i = 0; i < choices.Count; i++)
            {
                if (choice == i) Fill(x+24,y+151+43*i,722,41,Gold);
                Line(x+30,y+151+43*i,710,41,choices[i].label,19,choice == i ? Night : Paper);
            }
            Line(x+10,y+h-66,750,60,(choices.Count > 1 ? "W / S    Choose          " : "") +
                "ENTER    Confirm          ESC    Step away",17,Blue);
        }

        void OnGUI()
        {
            InputEvent(Event.current);
            if (Event.current.type != EventType.Repaint) return;
            if (label == null)
            {
                serif = Font.CreateDynamicFontFromOSFont(new[] {"Georgia", "Cambria", "Arial"}, 36);
                label = new GUIStyle(GUI.skin.label) {
                    wordWrap = true, richText = false, padding = new RectOffset(), margin = new RectOffset()
                };
            }
            unit = Mathf.Min(Screen.width / 1120f, Screen.height / 690f);
            width = Screen.width / unit;
            height = Screen.height / unit;
            DrawOverlay();
        }

        void DrawOverlay()
        {
            if (paused)
            {
                Card("NEVERWAS", "Paused", "WASD to walk. Mouse or arrows to look. E to speak.\n\nT or Y waits 10 or 30 seconds. E interrupts a crossing. Reading and watching cost no extra time. " + (muted ? "Sound off." : "Sound on.") + (still ? " Fixed views." : " Moving views."),
                    "ESC    Resume     F2    Text     F3    Motion     M    Sound     Q    Quit");
            }
            else if (Duration > 0) ShotText();
            else if (Free) Hud();
            else switch (stage)
            {
                case Stage.Title:
                    Card("N E V E R W A S      /      R M S   T I T A N I C", "Where You Left Me",
                        "You are Ellis Ward, a steward on Titanic. Help passengers find their way up. This family and their night are fictional.\n\nWASD to walk. Mouse or arrows to look. E to speak. ESC to pause. Space to skip a scene.",
                        (store.Accepted != null ? "ENTER    Replay       L    Saved night" : "ENTER    Begin") +
                        "    F2    Text    F3    " + (still ? "Fixed views" : "Moving views") + "    M    Sound " + (muted ? "off" : "on") + "    Q    Quit");
                    if (store.Unreadable) Plate(width/2-340, height-91,680,"Saved night unreadable. The original file will be preserved.");
                    break;
                case Stage.Offer:
                    Dialogue();
                    break;
                case Stage.Talk:
                    Caption(talkingTo.ToUpperInvariant(), TitanicAftermath.Talk(talkingTo, attempt.AdaBoarded,
                        attempt.IvyBoarded, attempt.GeorgeBoarded, attempt.Reunited, attempt.Assisted),
                        "ENTER    Step away");
                    break;
                case Stage.Account:
                    Card("ELLIS WARD    /    FICTIONAL ACCOUNT", "Looking back after New York", Account,
                        Decision + "R    Try again       ESC    Return to the room");
                    if (saveFailed || store.Accepted != null)
                        Plate(width/2-372,height/2+226,744,saveFailed
                            ? "Couldn’t save. Your account is still here. Check storage and try again."
                            : "Replay    ·    Your saved night stays unchanged.");
                    break;
                case Stage.Retry:
                    Card("E DECK    /    00:20", "Return to the night?",
                        "You will give up this version of the night and return to the foot of the stair. All promises and choices will be lost.",
                        "ENTER    Try again          ESC    Keep reading");
                    break;
                case Stage.Recorded:
                    var saved = store.Accepted;
                    Card("ELLIS WARD    /    SAVED NIGHT    /    FICTIONAL ACCOUNT", "Looking back after New York",
                        TitanicAftermath.Account(saved.Ada, saved.Ivy, saved.George),
                        "ENTER    A letter home          ESC    Title");
                    break;
                case Stage.End:
                    Card("N E V E R W A S", "Where You Left Me",
                        "The night you chose is saved. You can play again without changing it.",
                        "L    Saved night          R    Play again       Q    Quit");
                    break;
            }
        }
    }
}

using UnityEngine;

namespace Neverwas
{
    public sealed partial class AttemptController
    {
        static readonly Color Copper = new Color32(237,183,117,255);
        static readonly Color Ink = new Color32(16,35,39,255);
        static readonly Color Linen = new Color32(252,239,213,255);
        GUIStyle type;
        bool savingFailed;
        string[] Labels()
        {
            switch (page)
            {
                case Page.Title: return new[] { store.Accepted == null ? "Begin the day" : "Replay the day", "Settings", "Quit" };
                case Page.Pause: return new[] { "Resume", "Settings", "Restart the day", "Quit" };
                case Page.Restart: return new[] { "Go back", "Restart" };
                case Page.Settings: return new[] {
                    "Text size                       " + Mathf.RoundToInt(100 * options.size) + "%",
                    "Look sensitivity         " + Mathf.RoundToInt(100 * options.sensitivity) + "%",
                    "High contrast              " + (options.contrast ? "On" : "Off"),
                    "Sound                            " + (options.muted ? "Off" : "On"),
                    "Back" };
                case Page.Decision:
                    if (store.Accepted != null || store.Unreadable)
                        return new[] { "Look around", "Retry", "End replay" };
                    if (!day.CanAccept) return new[] { "Look around", "Retry" };
                    return new[] { "Look around", "Retry", "Continue" };
                case Page.Confirm: return new[] { "Go back", "Keep this day" };
                case Page.End: return new[] { "Replay the day", "Quit" };
                default: return System.Array.Empty<string>();
            }
        }

        void MenuInput(KeyCode key)
        {
            var count = Labels().Length;
            if (key == KeyCode.Escape)
            {
                switch (page)
                {
                    case Page.Pause: case Page.Decision: Switch(Page.Explore); break;
                    case Page.Restart: Switch(Page.Pause); break;
                    case Page.Settings: LeaveSettings(); break;
                    case Page.Confirm: Switch(Page.Decision); break;
                }
            }
            else if (key == KeyCode.DownArrow || key == KeyCode.Tab || key == KeyCode.S)
                selected = (selected + 1) % count;
            else if (key == KeyCode.UpArrow || key == KeyCode.W)
                selected = (selected + count - 1) % count;
            else if (key == KeyCode.Return || key == KeyCode.KeypadEnter || key == KeyCode.Space)
                Choose(selected);
            else if (page == Page.Settings && selected < 4)
            {
                if (key == KeyCode.LeftArrow) Choose(selected,-1);
                if (key == KeyCode.RightArrow) Choose(selected);
            }
        }

        void Settings()
        {
            settingsReturn = page;
            Switch(Page.Settings);
        }

        void LeaveSettings()
        {
            savingFailed = !store.SavePreferences();
            Switch(settingsReturn);
        }

        void Choose(int i, int step = 1)
        {
            if (loading || entered == Time.frameCount) return;
            switch (page)
            {
                case Page.Title:
                    if (i == 0) Begin();
                    else if (i == 1) Settings();
                    else Application.Quit();
                    break;
                case Page.Pause:
                    if (i == 0)
                    {
                        Switch(Page.Explore);
                    }
                    else if (i == 1) Settings();
                    else if (i == 2) Switch(Page.Restart);
                    else Application.Quit();
                    break;
                case Page.Restart:
                    if (i == 0) Switch(Page.Pause); else Retry();
                    break;
                case Page.Settings:
                    selected = i;
                    if (i == 0)
                    {
                        float size = options.size + step * .175f;
                        options.size = size > 1.36f ? 1 : size < .99f ? 1.35f : size;
                    }
                    if (i == 1)
                    {
                        float value = options.sensitivity + step * .2f;
                        options.sensitivity = value > 2.01f ? .4f : value < .39f ? 2 : value;
                    }
                    if (i == 2) options.contrast = !options.contrast;
                    if (i == 3) ambience.mute = options.muted = !options.muted;
                    if (i == 4) LeaveSettings();
                    break;
                case Page.Decision:
                    if (i == 0) Switch(Page.Explore);
                    else if (i == 1) Retry();
                    else Switch(store.Accepted == null && !store.Unreadable ? Page.Confirm : Page.End);
                    break;
                case Page.Confirm:
                    if (i == 0) Switch(Page.Decision);
                    else if (day.CanAccept && store.Accept(Survivors)) Switch(Page.End);
                    else failure = "Couldn’t save. Check free space and try again, or go back.";
                    break;
                case Page.End:
                    if (i == 0) Retry(); else Application.Quit();
                    break;
            }
        }

        static void Fill(Rect r, Color c)
        {
            Color before = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = before;
        }

        void Text(Rect r, string line, float size, Color color, bool bold = false, bool centered = false)
        {
            type.fontSize = Mathf.RoundToInt(size);
            type.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            type.normal.textColor = color;
            type.alignment = centered ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
            GUI.Label(r, line, type);
        }

        void OnGUI()
        {
            if (story == null || loading) return;
#if DEVELOPMENT_BUILD
            if (testKeyboard != null && Event.current.type == EventType.Layout) DispatchProbeKey();
#endif
            var input = Event.current;
            if ((input.type == EventType.KeyDown && !Application.isFocused) || Command(input))
            {
                input.Use();
                return;
            }
            if (page == Page.Explore)
            {
                story.Scale = options.size;
                story.Contrast = options.contrast;
                story.Draw(day, focus, district.Cue(day, walker.Position));
                SetCursor();
                return;
            }
            if (type == null) type = new GUIStyle(GUI.skin.label) { wordWrap = true, padding = new RectOffset() };
            var prior = GUI.matrix;
            float factor = Mathf.Min(Screen.width / 1000f, Screen.height / 720f);
            float w = Screen.width / factor, h = Screen.height / factor;
            GUI.matrix = Matrix4x4.Scale(new Vector3(factor, factor, 1));
            if (page == Page.Event)
            {
                Fill(new Rect(0,0,w,h), Ink);
                Text(new Rect(0,h/2-64,w,44), "T I M B E R S    F A L L", 16, Copper, true, true);
                Text(new Rect(0,h/2,w,48), "Smoke closes over the lane.", 28, Linen, false, true);
            }
            else DrawPage(w,h);
            GUI.matrix = prior;
        }

        void DrawPage(float w, float h)
        {
            bool title = page == Page.Title;
            float width = title ? 536 : 604;
            float x = title ? 0 : (w-width)/2, y = (h-720)/2;
            float scale = options.size;
            Color paper = options.contrast ? Color.white : Linen;
            Fill(new Rect(0,0,w,h),new Color(.015f,.06f,.08f,title ? .13f : .58f));
            Fill(new Rect(x,0,width,h), options.contrast ? Color.black : new Color(.036f,.09f,.103f,.965f));
            Fill(new Rect(x+width-2,0,2,h), Copper);
            x += 44;
            width -= 88;
            string heading = "", body = "";
            string footer = "Arrow keys to choose     /     Enter to select";
            switch (page)
            {
                case Page.Title:
                    heading = "What we owe";
                    body = "London     /     2 September 1666\n\nWASD   Walk        Shift   Run\nMouse or arrows   Look        E   Interact\nT   Wait up to 30s     P   Pause";
                    footer = store.Accepted != null ? "Kept this day with " + store.Accepted + "." : "A single morning on the Thames";
                    break;
                case Page.Pause:
                    heading = "Paused";
                    body = "E   Interact    /    T   Wait    /    Esc   Back\nP   Pause while reading\nR   Decide after the fire\n\nQuitting ends this attempt.";
                    break;
                case Page.Settings:
                    heading = "Settings";
                    body = "Click to cycle or use the left and right arrows. Captions always accompany important sounds.";
                    break;
                case Page.Restart:
                    heading = "Return to morning?";
                    body = "Everyone returns to where they started. All actions and promises from this attempt are lost. A day you already kept stays safe.";
                    break;
                case Page.Decision:
                    heading = "Beyond the yard";
                    body = "Retry starts the morning over and gives up this attempt.";
                    if (store.Accepted != null || store.Unreadable) body += " Ending the replay leaves the original record untouched.";
                    else if (day.CanAccept) body += " Continue lets you keep this outcome after one more confirmation.";
                    break;
                case Page.Confirm:
                    heading = "Keep this day?";
                    body = "Record the day you came through with " + Survivors + ". You can return to the morning, but another attempt cannot replace this day.";
                    break;
                case Page.End:
                    heading = "What we owe";
                    body = store.Accepted != null ? "You kept the day with " + store.Accepted + ".\n\nYou can walk these streets again. That day will still be here." : "The replay has ended.";
                    break;
            }
            Text(new Rect(x,y+47,width,35), "N E V E R W A S      /      I", 18,Copper,true);
            Fill(new Rect(x,y+96,width,1), Copper);
            Text(new Rect(x,y+108,width,84), heading, title ? 54 : 42, paper,true);
            Text(new Rect(x,y+191,width,page == Page.Settings ? 100 : 174), body, (title ? 18 : 19)*scale,paper);
            var labels = Labels();
            float top = y + (labels.Length == 5 ? 307 : 375);
            for (int i=0; i<labels.Length; i++)
            {
                Rect r = new Rect(x,top + 63*i,width,54);
                bool hot = r.Contains(Event.current.mousePosition);
                if (hot && Event.current.type == EventType.MouseMove) selected = i;
                bool chosen = i == selected;
                Fill(r,chosen ? Copper : new Color(.95f,.93f,.8f,hot ? .24f : .085f));
                Text(new Rect(r.x+20,r.y,r.width-35,r.height),labels[i],19*scale,chosen ? Ink : paper,true);
                if (GUI.Button(r,GUIContent.none,GUIStyle.none)) { Choose(i); break; }
            }
            string issue = failure ?? (store.Unreadable ? "Saved day unreadable. Replay will preserve it." : savingFailed ? "Settings only apply to this session." : null);
            Text(new Rect(x,y+637,width,65),issue ?? footer,16*scale,issue == null ? paper : Copper);
        }
    }
}

using Neverwas.Simulation;
using UnityEngine;

namespace Neverwas
{
    public sealed partial class StoryUI
    {
        static readonly Color Ink = new Color32(16, 35, 39, 247);
        static readonly Color Cream = new Color32(255, 245, 222, 255);
        static readonly Color Copper = new Color32(237, 183, 117, 255);
        static readonly Color Quiet = new Color32(203, 220, 215, 255);
        Color Paper => Contrast ? Color.black : Ink;
        Color Text => Contrast ? Color.white : Cream;
        Color Accent => Contrast ? new Color(1, .86f, .45f) : Copper;
        GUIStyle body, title, small, detail;
        float unit;
        float W => Screen.width / unit;
        float H => Screen.height / unit;

        GUIStyle Style(int size, bool bold = false)
        {
            return new GUIStyle(GUI.skin.label) {
                fontSize = Mathf.RoundToInt(size * unit),
                fontStyle = bold ? FontStyle.Bold : FontStyle.Normal,
                alignment = TextAnchor.MiddleLeft, wordWrap = true,
                padding = new RectOffset(), margin = new RectOffset(), richText = false
            };
        }

        Rect Pixels(float x, float y, float w, float h)
        {
            return new Rect(x * unit, y * unit, w * unit, h * unit);
        }

        void Fill(float x, float y, float w, float h, Color color)
        {
            GUI.color = color;
            GUI.DrawTexture(Pixels(x, y, w, h), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        void Label(float x, float y, float w, float h, string value, GUIStyle style, Color color,
                   TextAnchor alignment = TextAnchor.MiddleLeft)
        {
            style.normal.textColor = color;
            style.alignment = alignment;
            GUI.Label(Pixels(x, y, w, h), value, style);
        }

        float Lines(GUIStyle style, string value, float width)
        {
            return style.CalcHeight(new GUIContent(value), width * unit) / unit + 4;
        }

        public void Draw(Day d, Target target, string cue)
        {
            float u = Mathf.Min(Screen.width / 1100f, Screen.height / 900f) * Mathf.Clamp(Scale, 1, 1.35f);
            if (body == null || !Mathf.Approximately(u, unit))
            {
                unit = u;
                body = Style(22);
                title = Style(32, true);
                small = Style(16, true);
                detail = Style(19);
            }
            var savedColor = GUI.color;
            GUI.color = Color.white;
            if (Open) Panel(d);
            else Hud(d, target, cue);
            GUI.color = savedColor;
        }

        void Hud(Day d, Target target, string cue)
        {
            const float edge = 24;
            string clock = d.Ended ? "Later" : $"08:{d.Seconds / 60:00}:{d.Seconds % 60:00}";
            Fill(edge, edge, 190, 86, Paper);
            Fill(edge, edge, 3, 86, Accent);
            Label(edge + 18, edge + 9, 164, 24, d.Ended ? "INLAND" : "SUNDAY   /   AM", small, Accent);
            Label(edge + 17, edge + 31, 165, 46, clock, title, Text);

            if (!d.Ended && d.HasTie)
            {
                Fill(edge, edge + 90, 190, 40, Paper);
                Label(edge + 18, edge + 90, 164, 40, "Carrying a tie", detail, Text);
            }
            float x = W / 2, y = H / 2;
            Fill(x - 4, y - 4, 8, 8, Paper);
            Fill(x - 2, y - 2, 4, 4, Text);
            if (target != Target.None)
            {
                string prompt = Prompt(target);
                float width = body.CalcSize(new GUIContent(prompt)).x / unit + 82;
                Fill(x - width / 2, y + 56, width, 52, Paper);
                Fill(x - width / 2 + 10, y + 66, 33, 32, Accent);
                Label(x - width / 2 + 10, y + 66, 33, 32, "E", small, Ink, TextAnchor.MiddleCenter);
                Label(x - width / 2 + 56, y + 56, width - 62, 52, prompt, body, Text);
            }

            if (!string.IsNullOrWhiteSpace(cue))
            {
                float width = Mathf.Min(Mathf.Min(850, W - edge * 2), detail.CalcSize(new GUIContent(cue)).x / unit + 46);
                float h = Lines(detail, cue, width - 36) + 17;
                Fill(x - width / 2, H - 79 - h, width, h, Paper);
                Label(x - width / 2 + 18, H - 79 - h, width - 36, h, cue, detail, Text, TextAnchor.MiddleCenter);
            }

            string controls = d.Ended
                ? "E    Interact         R    Decide         Esc    Pause"
                : "E    Interact         T    Wait up to 30s         Esc    Pause";
            float span = small.CalcSize(new GUIContent(controls)).x / unit + 44;
            Fill(x - span / 2, H - 59, span, 39, Paper);
            Label(x - span / 2, H - 59, span, 39, controls, small, Quiet, TextAnchor.MiddleCenter);
        }

        void Panel(Day d)
        {
            int rows = page == Page.Preview ? 2 : page == Page.Topics ? topics.Count + 1 : 1;
            float w = Mathf.Min(630, W - 60);
            float inner = w - 64;
            string heading = page == Page.Preview ? offer.Label : Name(subject);
            string prose = page == Page.Preview ? offer.Promise : passage;
            float proseH = Lines(body, prose, inner);
            float noteH = string.IsNullOrEmpty(context) ? 0 : Lines(detail, context, inner) + 14;
            float height = 192 + proseH + noteH + rows * 52;
            float left = W - w - 26, top = (H - height) / 2;
            float x = left + 32;
            Fill(0, 0, W, H, new Color(0, .03f, .04f, .22f));
            Fill(left + 4, top + 8, w, height, new Color(0, 0, 0, .3f));
            Fill(left, top, w, height, Paper);
            Fill(left, top, 86, 4, Accent);
            Fill(left + 86, top, w - 86, 1.5f, new Color(.9f, .7f, .45f, .45f));
            string mode = d.Ended ? "INLAND" : $"08:{d.Seconds / 60:00}:{d.Seconds % 60:00}    /    TIME PAUSED";
            Label(x, top + 21, inner - 80, 24, mode, small, Accent);
            Label(x + inner - 90, top + 21, 90, 24, "P   Pause", small, Quiet, TextAnchor.MiddleRight);
            Label(x, top + 51, inner, 44, heading, title, Text);
            float y = top + 107;
            Label(x, y, inner, proseH, prose, body, Text);
            y += proseH;
            if (noteH > 0) Label(x, y + 14, inner, noteH - 14, context, detail, Accent);
            y += noteH + 22;
            int pending = Keys(rows);
            for (int i = 0; i < rows; i++)
            {
                bool isBack = i == rows - 1;
                string label = isBack ? (page == Page.Preview ? "Go back" : "Leave")
                    : page == Page.Preview ? "Confirm" : topics[i].Label;
                string ending = isBack ? "Esc" : Day.Cost(page == Page.Preview ? offer.Action : topics[i].Action) + "s";
                var bounds = Pixels(x, y, inner, 46);
                bool hover = bounds.Contains(Event.current.mousePosition);
                if (hover && Event.current.type == EventType.MouseMove) selected = i;
                bool active = i == selected;
                Fill(x, y, inner, 46, active ? Accent : new Color(1, 1, 1, hover ? .20f : .075f));
                Label(x + 14, y, 32, 46, (i + 1).ToString(), small, active ? Ink : Accent);
                Label(x + 49, y, inner - 125, 46, label, body, active ? Ink : Text);
                Label(x + inner - 72, y, 56, 46, ending, small, active ? Ink : Accent, TextAnchor.MiddleRight);
                if (GUI.Button(bounds, GUIContent.none, GUIStyle.none)) pending = i;
                y += 52;
            }
            Label(x, y + 8, inner, 26, "Arrows or number keys     /     Enter to select", small, Quiet);
            if (pending >= 0) Choose(pending, d);
        }


        int Keys(int rows)
        {
            Event e = Event.current;
            if (e.type != EventType.KeyDown || e.alt || e.control) return -1;
            int result = -1;
            int index = (int)e.keyCode - (int)KeyCode.Alpha1;
            if (e.keyCode == KeyCode.DownArrow || e.keyCode == KeyCode.Tab && !e.shift)
                selected = (selected + 1) % rows;
            else if (e.keyCode == KeyCode.UpArrow || e.keyCode == KeyCode.Tab && e.shift)
                selected = (selected + rows - 1) % rows;
            else if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter || e.keyCode == KeyCode.Space ||
                     (index >= 0 && index < rows))
            {
                result = index >= 0 && index < rows ? index : selected;
            }
            else return -1;
            e.Use();
            return result;
        }
    }
}

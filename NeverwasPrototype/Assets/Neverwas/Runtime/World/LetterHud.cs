using Neverwas.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace Neverwas
{
    // All layout positions are measured from an anchor in a 720-high design.
    // Keeping this on the gameplay camera also makes the real HUD testable.
    internal sealed class LetterHud
    {
        static readonly Color32 Ivory = new(255, 246, 224, 255);
        static readonly Color32 Brass = new(245, 202, 134, 255);
        static readonly Color32 Ink = new(16, 25, 29, 245);
        static readonly Vector2 Left = new(0, 0);
        static readonly Vector2 Bottom = new(.5f, 0);
        static readonly Vector2 Center = new(.5f, .5f);
        readonly Font book, sans;
        readonly Texture2D shade;
        readonly RectTransform play, pause, choices, retry;
        readonly Text caption, speaker;
        readonly Canvas canvas;

        internal LetterHud(Camera camera, Transform parent)
        {
            book = Font.CreateDynamicFontFromOSFont(new[] { "Georgia", "Cambria", "Times New Roman" }, 26);
            sans = Font.CreateDynamicFontFromOSFont(new[] { "Segoe UI", "Arial" }, 20);
            var go = new GameObject("Postal HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            go.transform.SetParent(parent, false);
            canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = .08f;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1040, 720);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            var root = (RectTransform)go.transform;
            play = Stretch("In play", root);
            pause = Stretch("Paused", root);

            // The fade leaves the counter surface and letter unobscured.
            shade = new Texture2D(1, 128, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int i = 0; i < 128; i++)
                shade.SetPixel(0, i, new Color(1, 1, 1, 1 - Mathf.SmoothStep(0, 1, i / 127f)));
            shade.Apply(false, true);
            var fade = At("Footlight", play, Bottom, 0, 94, 0, 188);
            fade.anchorMin = Left;
            fade.anchorMax = Vector2.right;
            var veil = fade.gameObject.AddComponent<RawImage>();
            veil.texture = shade;
            veil.color = new Color32(6, 13, 18, 247);

            choices = Stretch("Letter choices", play);
            Action(choices, Left, 35, 85, "1", "Dispatch the letter");
            Action(choices, Left, 35, 42, "2", "Give it back");
            retry = Stretch("Retry option", play);
            Action(retry, Left, 35, 46, "R", "Try again");
            Key(play, Vector2.right, -136, 43, "Esc", 42);
            Label(play, Vector2.right, -70, 43, 86, "Controls", 17, Ivory, sans);
            speaker = Label(play, Bottom, 0, 87, 184, "", 15, Brass, sans, FontStyle.Bold);
            foreach (int side in new[] { -1, 1 })
            {
                Bar(play, Bottom, side * 112, 86, 56, 1, Brass);
                Bar(play, Bottom, side * 83, 86, 4, 4, Brass).localRotation = Quaternion.Euler(0, 0, 45);
            }
            caption = Label(play, Bottom, 0, 49, 516, "", 23, Ivory, book);

            Tint(pause, new Color32(6, 16, 21, 157));
            var paper = Bar(pause, Center, 0, 0, 464, 376, Ink);
            foreach (int side in new[] { -1, 1 })
                Bar(paper, Center, 0, 186 * side, 464, 2, Brass);
            Label(paper, Center, 0, 148, 360, "P A U S E D", 15, Brass, sans, FontStyle.Bold);
            Label(paper, Center, 0, 103, 430, "The Last Letter", 34, Ivory, book);
            Bar(paper, Center, 0, 65, 336, 1, new Color32(208, 178, 124, 140));
            Guide(paper, 38, "Walk", "W A S D");
            Guide(paper, 2, "Look", "Mouse or arrow keys");
            Guide(paper, -34, "Choose", "1 or 2");
            Guide(paper, -70, "Try again", "R");
            Bar(paper, Center, 0, -99, 336, 1, new Color32(208, 178, 124, 140));
            Label(paper, Center, 0, -141, 420, "Press Esc or click to resume", 19, Brass, book);
        }

        internal void Present(LetterOutcome outcome, bool paused, float seconds)
        {
            bool waiting = outcome == LetterOutcome.Waiting;
            pause.gameObject.SetActive(paused);
            play.gameObject.SetActive(!paused);
            choices.gameObject.SetActive(waiting);
            retry.gameObject.SetActive(!waiting);
            speaker.text = waiting ? "P O S T A L   C L E R K" : "T H E   L E T T E R";
            caption.text = outcome switch
            {
                LetterOutcome.Dispatched when seconds < .94f => "You send the letter.",
                LetterOutcome.Returned when seconds < .94f => "You slide the letter back.",
                LetterOutcome.Dispatched => "The letter is in the dispatch tray.",
                LetterOutcome.Returned => "The clerk has the letter back.",
                _ => "“Once it leaves here, I can’t call it back.”"
            };
        }

        internal void SetVisible(bool visible) => canvas.enabled = visible;

        internal void Dispose()
        {
            Object.Destroy(book);
            Object.Destroy(sans);
            Object.Destroy(shade);
        }

        static RectTransform At(string name, RectTransform parent, Vector2 anchor, float x, float y, float w, float h)
        {
            var t = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            t.SetParent(parent, false);
            t.anchorMin = t.anchorMax = anchor;
            t.anchoredPosition = new Vector2(x, y);
            t.sizeDelta = new Vector2(w, h);
            return t;
        }

        static RectTransform Stretch(string name, RectTransform parent)
        {
            var t = At(name, parent, Left, 0, 0, 0, 0);
            t.anchorMax = Vector2.one;
            return t;
        }

        static void Tint(RectTransform t, Color32 color)
        {
            var image = t.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
        }

        static RectTransform Bar(RectTransform parent, Vector2 anchor, float x, float y, float w, float h, Color32 color)
        {
            var t = At("Rule", parent, anchor, x, y, w, h);
            Tint(t, color);
            return t;
        }

        static Text Label(RectTransform parent, Vector2 anchor, float x, float y, float width,
                          string value, int size, Color32 color, Font font, FontStyle style = FontStyle.Normal,
                          TextAnchor alignment = TextAnchor.MiddleCenter)
        {
            var t = At(string.IsNullOrEmpty(value) ? "Caption" : value, parent, anchor, x, y, width, size + 12);
            var label = t.gameObject.AddComponent<Text>();
            label.font = font;
            label.fontSize = size;
            label.fontStyle = style;
            label.alignment = alignment;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.color = color;
            label.text = value;
            label.raycastTarget = false;
            var shadow = t.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0, 0, 0, .85f);
            shadow.effectDistance = new Vector2(0, -1);
            return label;
        }

        void Guide(RectTransform parent, int y, string verb, string keys)
        {
            Label(parent, Center, -95, y, 146, verb, 18, Ivory, sans, alignment: TextAnchor.MiddleLeft);
            Label(parent, Center, 64, y, 208, keys, 18, Brass, sans, alignment: TextAnchor.MiddleRight);
        }

        void Key(RectTransform parent, Vector2 anchor, float x, float y, string key, int width)
        {
            var cap = Bar(parent, anchor, x, y, width, 30, Brass);
            Bar(cap, Center, 0, 0, width - 2, 28, Ink);
            Label(cap, Center, 0, 1, width, key, 17, Brass, sans, FontStyle.Bold);
        }

        void Action(RectTransform parent, Vector2 anchor, float x, float y, string key, string title)
        {
            Key(parent, anchor, x + 15, y, key, 30);
            Label(parent, anchor, x + 144, y, 200, title, 20, Ivory, book, alignment: TextAnchor.MiddleLeft);
        }
    }
}

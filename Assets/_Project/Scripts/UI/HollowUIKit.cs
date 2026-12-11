using UnityEngine;

namespace TheHollowBelow.UI
{
    // Shared IMGUI look: OFL serif fonts (Cinzel display, Cormorant Garamond text) and procedural
    // souls-style primitives — thin framed bars, soft text strips, diamond quick slots.
    public static class HollowUIKit
    {
        private static Font display, displayBold, text, textBold, italic;
        private static Texture2D strip, barGloss, vertical, diamond, diamondFrame, glow;
        public static Font Display => display != null ? display : display = Resources.Load<Font>("HollowUI/Fonts/Cinzel-Regular");
        public static Font DisplayBold => displayBold != null ? displayBold : displayBold = Resources.Load<Font>("HollowUI/Fonts/Cinzel-Bold");
        public static Font Text => text != null ? text : text = Resources.Load<Font>("HollowUI/Fonts/CormorantGaramond-Medium");
        public static Font TextBold => textBold != null ? textBold : textBold = Resources.Load<Font>("HollowUI/Fonts/CormorantGaramond-SemiBold");
        public static Font Italic => italic != null ? italic : italic = Resources.Load<Font>("HollowUI/Fonts/CormorantGaramond-MediumItalic");

        public static readonly Color Ink = new Color(.03f, .025f, .02f), Bone = new Color(.9f, .86f, .76f), Ember = new Color(.86f, .64f, .34f),
            Blood = new Color(.62f, .1f, .08f), Echo = new Color(.36f, .66f, .82f), PostureColor = new Color(.95f, .62f, .2f);

        public static GUIStyle Style(Font font, int size, Color color, TextAnchor anchor = TextAnchor.UpperLeft, bool wrap = true)
        {
            var s = new GUIStyle(GUI.skin.label) { font = font, fontSize = size, alignment = anchor, wordWrap = wrap, richText = false, padding = new RectOffset(0, 0, 0, 0) };
            s.normal.textColor = color; return s;
        }

        // Horizontal strip that fades out at both ends: backing for prompts and messages without boxy panels.
        public static Texture2D Strip { get { if (strip == null) strip = Make(256, 1, (u, v) => { float e = Mathf.SmoothStep(0, 1, Mathf.Min(u, 1 - u) * 4.5f); return new Color(1, 1, 1, e); }); return strip; } }
        // Vertical gloss used over bar fills for a bevelled, inked look.
        public static Texture2D Gloss { get { if (barGloss == null) barGloss = Make(1, 32, (u, v) => { float g = v > .55f ? Mathf.Lerp(.15f, .32f, (v - .55f) / .45f) : 0; float s = v < .25f ? Mathf.Lerp(.35f, 0, v / .25f) : 0; return new Color(g > 0 ? 1 : 0, g > 0 ? 1 : 0, g > 0 ? 1 : 0, g > 0 ? g : s); }); return barGloss; } }
        public static Texture2D Vertical { get { if (vertical == null) vertical = Make(1, 64, (u, v) => new Color(1, 1, 1, Mathf.Clamp01(1 - v) * .95f)); return vertical; } }
        public static Texture2D Diamond { get { if (diamond == null) diamond = Make(96, 96, (u, v) => { float d = Mathf.Abs(u - .5f) + Mathf.Abs(v - .5f); return new Color(1, 1, 1, Mathf.Clamp01((.47f - d) * 60)); }); return diamond; } }
        public static Texture2D DiamondFrame { get { if (diamondFrame == null) diamondFrame = Make(96, 96, (u, v) => { float d = Mathf.Abs(u - .5f) + Mathf.Abs(v - .5f); float a = Mathf.Clamp01((.47f - d) * 60) * Mathf.Clamp01((d - .435f) * 60); return new Color(1, 1, 1, a); }); return diamondFrame; } }
        public static Texture2D Glow { get { if (glow == null) glow = Make(64, 64, (u, v) => { float d = Mathf.Clamp01(Vector2.Distance(new Vector2(u, v), new Vector2(.5f, .5f)) * 2); return new Color(1, 1, 1, Mathf.Pow(1 - d, 2.2f)); }); return glow; } }

        private static Texture2D Make(int w, int h, System.Func<float, float, Color> f)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
            var px = new Color[w * h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) px[y * w + x] = f(w == 1 ? 0 : x / (w - 1f), h == 1 ? 0 : y / (h - 1f));
            t.SetPixels(px); t.Apply(); return t;
        }

        public static void Fill(Rect r, Color c) { var o = GUI.color; GUI.color = c; GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = o; }
        public static void Draw(Rect r, Texture t, Color c) { var o = GUI.color; GUI.color = c; GUI.DrawTexture(r, t); GUI.color = o; }

        // Thin framed bar: dark well, 1px ember outline, trailing (delayed) damage, glossy fill and an end tick.
        public static void Bar(Rect r, float value, Color fill, float trail = -1, float alpha = 1)
        {
            value = Mathf.Clamp01(value);
            Fill(new Rect(r.x - 2, r.y - 2, r.width + 4, r.height + 4), new Color(0, 0, 0, .55f * alpha));
            Fill(new Rect(r.x - 1, r.y - 1, r.width + 2, r.height + 2), new Color(.55f, .45f, .3f, .7f * alpha));
            Fill(r, new Color(.05f, .04f, .035f, .92f * alpha));
            if (trail > value) Fill(new Rect(r.x, r.y, r.width * Mathf.Clamp01(trail), r.height), new Color(.93f, .82f, .55f, .75f * alpha));
            if (value > 0)
            {
                var f = new Rect(r.x, r.y, r.width * value, r.height);
                Fill(f, new Color(fill.r, fill.g, fill.b, alpha));
                Draw(f, Gloss, new Color(1, 1, 1, alpha));
                Fill(new Rect(f.xMax - 1, r.y, 1, r.height), new Color(1, .95f, .85f, .45f * alpha));
            }
        }

        // Centre-out bar (posture): grows from the middle toward both ends.
        public static void CenterBar(Rect r, float value, Color fill, float alpha = 1, bool flashing = false)
        {
            value = Mathf.Clamp01(value);
            Fill(new Rect(r.x - 1, r.y - 1, r.width + 2, r.height + 2), new Color(0, 0, 0, .6f * alpha));
            Fill(r, new Color(.06f, .05f, .04f, .8f * alpha));
            float half = r.width * .5f * value;
            var c = flashing ? Color.Lerp(fill, Color.white, .5f + .5f * Mathf.Sin(Time.unscaledTime * 22)) : Color.Lerp(fill * .85f, new Color(1, .35f, .1f), value * value);
            c.a = alpha;
            var f = new Rect(r.center.x - half, r.y, half * 2, r.height); Fill(f, c); Draw(f, Gloss, new Color(1, 1, 1, alpha));
            Fill(new Rect(r.center.x - .5f, r.y - 2, 1, r.height + 4), new Color(1, .9f, .7f, .7f * alpha));
        }

        public static void Shadowed(Rect r, string s, GUIStyle style, Color color, float shadowAlpha = .85f)
        {
            var c = style.normal.textColor;
            style.normal.textColor = new Color(0, 0, 0, shadowAlpha * color.a); GUI.Label(new Rect(r.x + 1.5f, r.y + 1.5f, r.width, r.height), s, style);
            style.normal.textColor = color; GUI.Label(r, s, style); style.normal.textColor = c;
        }

        // Message backing: soft dark strip with faint ember hairlines above and below.
        public static void TextStrip(Rect r, float alpha)
        {
            Draw(r, Strip, new Color(0, 0, 0, .72f * alpha));
            Draw(new Rect(r.x, r.y, r.width, 1), Strip, new Color(Ember.r, Ember.g, Ember.b, .5f * alpha));
            Draw(new Rect(r.x, r.yMax - 1, r.width, 1), Strip, new Color(Ember.r, Ember.g, Ember.b, .5f * alpha));
        }

        public static void Slot(Rect r, Texture icon, string count, GUIStyle countStyle, float alpha = 1, bool highlight = false)
        {
            Draw(r, Diamond, new Color(.04f, .035f, .03f, .78f * alpha));
            Draw(r, DiamondFrame, highlight ? new Color(1f, .82f, .5f, alpha) : new Color(.62f, .5f, .32f, .9f * alpha));
            if (icon != null) { var o = GUI.color; GUI.color = new Color(Bone.r, Bone.g, Bone.b, alpha); GUI.DrawTexture(new Rect(r.x + r.width * .27f, r.y + r.height * .27f, r.width * .46f, r.height * .46f), icon, ScaleMode.ScaleToFit); GUI.color = o; }
            if (!string.IsNullOrEmpty(count)) Shadowed(new Rect(r.x, r.yMax - r.height * .36f, r.width * .9f, 22), count, countStyle, new Color(Bone.r, Bone.g, Bone.b, alpha));
        }
    }
}

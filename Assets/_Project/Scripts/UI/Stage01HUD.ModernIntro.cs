using UnityEngine;
using K = TheHollowBelow.UI.HollowUIKit;

namespace TheHollowBelow.UI
{
    // Opening of a new journey, before the legend: Ethan's own view of the modern world he falls out of. A rainy night
    // city with his phone in hand, shelter in the mouth of an old cave where something speaks his name, the ground
    // cracking under him, then the fall. Drawn procedurally over black; part of the prologue timeline and skippable.
    public sealed partial class Stage01HUD
    {
        private const float ModernSeconds = 17f;
        private static readonly float[] ModernBeats = { 5.5f, 10.5f, 14f, ModernSeconds };
        private int modernCue = -1;

        private static float Hash(int i, float salt) => Mathf.Repeat(Mathf.Sin(i * 12.9898f + salt * 78.233f) * 43758.5453f, 1);

        private void ModernSounds(float t)
        {
            // One-shot cues at the collapse; nothing else plays over the opening's silence.
            if (t < .1f) modernCue = -1;
            if (t >= 10.6f && modernCue < 0) { modernCue = 0; OneShot("heavyhit", .55f, .55f); }
            if (t >= 12.1f && modernCue < 1) { modernCue = 1; OneShot("gate", .6f, .6f); }
        }

        private void DrawModernIntro(float w, float h, float t)
        {
            ModernSounds(t);
            K.Fill(new Rect(0, 0, w, h), Color.black);
            var previous = GUI.matrix;
            // The collapse shakes the view, then the whole picture drops away as Ethan falls.
            if (t > 10.5f && t < 14f)
            {
                float k = Mathf.Clamp01((t - 10.5f) / 1.6f);
                float shake = (t < 12.2f ? 3 + 9 * k : 14) * Mathf.Clamp01((14f - t) / 1.2f);
                float drop = t > 12.2f ? Mathf.Pow((t - 12.2f) / 1.8f, 2) * h * 1.2f : 0;
                var offset = new Vector3(Mathf.Sin(t * 61f) * shake, Mathf.Cos(t * 47f) * shake - drop, 0);
                GUI.matrix = previous * Matrix4x4.Translate(offset);
                if (t > 12.2f) GUIUtility.RotateAroundPivot(-(t - 12.2f) * 9f, new Vector2(w / 2, h / 2));
            }
            if (t < 5.5f) DrawCity(w, h, t);
            else if (t < 14f) DrawCave(w, h, t);
            GUI.matrix = previous;
            if (t >= 12.2f && t < 14f) K.Fill(new Rect(0, 0, w, h), new Color(1, 1, 1, .5f * Mathf.Clamp01(1 - Mathf.Abs(t - 12.35f) / .25f)));
            if (t >= 13.4f) DrawFall(w, h, t);

            // Captions, one per beat, across the top (the phone and the cracks own the lower half).
            string caption = t < 5.5f ? "Ethan Cole, dua puluh tiga tahun. Malam itu ia memotong jalan lewat bukit di pinggir kota, menghindari hujan."
                : t < 10.5f ? "Ia berteduh di mulut sebuah gua tua. Dari kegelapan, sesuatu menyebut namanya."
                : t < 14f ? "Lalu tanah di bawah kakinya runtuh." : "";
            if (caption.Length > 0)
            {
                float start = t < 5.5f ? 0 : t < 10.5f ? 5.5f : 10.5f, end = t < 5.5f ? 5.5f : t < 10.5f ? 10.5f : 13.4f;
                float ca = Mathf.Clamp01((t - start - .5f) / .8f) * Mathf.Clamp01((end - t) / .5f);
                var band = new Rect(w / 2 - 430, 70, 860, 66);
                K.TextStrip(band, ca * .9f);
                var cs = K.Style(K.Italic, 23, K.Bone, TextAnchor.MiddleCenter); cs.wordWrap = true;
                K.Shadowed(band, caption, cs, new Color(.93f, .9f, .84f, ca));
            }
            float fadeIn = Mathf.Clamp01(1 - t / 1.2f), fadeOut = Mathf.Clamp01((t - (ModernSeconds - 1f)) / 1f);
            K.Fill(new Rect(0, 0, w, h), new Color(0, 0, 0, Mathf.Max(fadeIn, fadeOut)));
        }

        private void Sky(float w, float h, Color top, Color bottom)
        {
            const int bands = 24;
            for (int i = 0; i < bands; i++) K.Fill(new Rect(-40, -60 + i * (h + 120) / bands, w + 80, (h + 120) / bands + 1), Color.Lerp(top, bottom, i / (float)(bands - 1)));
        }

        private void Rain(float w, float h, float t, int count, float alpha)
        {
            for (int i = 0; i < count; i++)
            {
                float x = Hash(i, 1) * (w + 80) - 40, speed = 900 + Hash(i, 2) * 500, len = 10 + Hash(i, 3) * 16;
                float y = Mathf.Repeat(t * speed + Hash(i, 4) * h, h + 60) - 40;
                K.Fill(new Rect(x - (y * .06f), y, 1.2f, len), new Color(.72f, .8f, .92f, alpha * (.35f + .65f * Hash(i, 5))));
            }
        }

        private void DrawCity(float w, float h, float t)
        {
            Sky(w, h, new Color(.025f, .03f, .055f), new Color(.09f, .075f, .1f));
            // City glow on the low clouds.
            K.Draw(new Rect(w * .1f, h * .35f, w * .8f, h * .6f), K.Glow, new Color(.9f, .55f, .3f, .12f));
            // Three skyline layers, far to near; lit windows flicker rarely.
            for (int layer = 0; layer < 3; layer++)
            {
                float baseY = h * (.62f + layer * .06f), tone = .035f + layer * .025f;
                float x = -30 + layer * 17;
                for (int b = 0; x < w + 30; b++)
                {
                    float bw = 50 + Hash(b + layer * 50, 7) * 90, bh = 70 + Hash(b + layer * 50, 8) * (220 - layer * 50);
                    var rect = new Rect(x, baseY - bh, bw, h - baseY + bh);
                    K.Fill(rect, new Color(tone, tone, tone * 1.25f, 1));
                    for (int wy = 0; wy < bh - 16; wy += 15)
                        for (int wx = 6; wx < bw - 8; wx += 12)
                        {
                            int id = b * 997 + wy * 13 + wx + layer * 7919;
                            if (Hash(id, 9) > .22f) continue;
                            float on = Hash(id, 10) > .03f ? 1 : .5f + .5f * Mathf.Sin(t * 3 + id);
                            K.Fill(new Rect(x + wx, baseY - bh + 8 + wy, 5, 7), new Color(1f, .78f, .42f, (.35f + .3f * layer) * on));
                        }
                    x += bw + 4;
                }
            }
            // Street level: wet road shine and one lamp.
            K.Fill(new Rect(-40, h * .8f, w + 80, h * .25f), new Color(.03f, .03f, .04f));
            K.Fill(new Rect(w * .78f, h * .45f, 6, h * .37f), new Color(.06f, .06f, .07f));
            K.Draw(new Rect(w * .78f - 120, h * .45f - 110, 246, 220), K.Glow, new Color(1f, .7f, .35f, .45f));
            K.Draw(new Rect(w * .78f - 160, h * .8f - 20, 326, 60), K.Glow, new Color(1f, .7f, .35f, .2f));
            Rain(w, h, t, 170, .5f);
            // Ethan's phone in hand, lower right: time, low battery, no signal, an unanswered message.
            float lift = (1 - Mathf.SmoothStep(0, 1, Mathf.Clamp01((t - .8f) / 1f))) * 120;
            var phone = new Rect(w * .56f, h - 300 + lift, 250, 360);
            K.Draw(new Rect(phone.x - 70, phone.y - 70, phone.width + 140, phone.height + 100), K.Glow, new Color(.55f, .7f, 1f, .16f));
            K.Fill(phone, new Color(.02f, .02f, .025f));
            var screen = new Rect(phone.x + 9, phone.y + 9, phone.width - 18, phone.height);
            K.Fill(screen, new Color(.08f, .11f, .17f));
            K.Shadowed(new Rect(screen.x, screen.y + 10, screen.width - 14, 16), "Tidak ada sinyal   ·   4%", K.Style(K.Text, 12, K.Bone, TextAnchor.MiddleRight, false), new Color(1f, .55f, .45f, .9f));
            K.Shadowed(new Rect(screen.x, screen.y + 34, screen.width, 56), "23:47", K.Style(K.Display, 46, K.Bone, TextAnchor.MiddleCenter, false), new Color(.92f, .95f, 1f));
            K.Shadowed(new Rect(screen.x, screen.y + 88, screen.width, 18), "Jumat, 13 Desember", K.Style(K.Text, 13, K.Bone, TextAnchor.MiddleCenter, false), new Color(.75f, .8f, .9f, .9f));
            float note = Mathf.Clamp01((t - 2.2f) / .5f);
            var msg = new Rect(screen.x + 10, screen.y + 122 + (1 - note) * 12, screen.width - 20, 64);
            K.Fill(msg, new Color(.16f, .2f, .28f, .95f * note));
            K.Shadowed(new Rect(msg.x + 10, msg.y + 6, msg.width - 20, 18), "Ibu", K.Style(K.TextBold, 13, K.Bone, TextAnchor.MiddleLeft, false), new Color(.95f, .97f, 1f, note));
            var body = K.Style(K.Text, 13, K.Bone, TextAnchor.UpperLeft); body.wordWrap = true;
            K.Shadowed(new Rect(msg.x + 10, msg.y + 24, msg.width - 20, 38), "Sudah sampai mana, Nak? Hujannya deras.", body, new Color(.85f, .9f, .97f, note));
        }

        private void DrawCave(float w, float h, float t)
        {
            Sky(w, h, new Color(.02f, .025f, .035f), new Color(.05f, .05f, .055f));
            // Rock face around the cave mouth: overlapping soft boulders, lit faintly from the torch side.
            for (int i = 0; i < 40; i++)
            {
                float x = Hash(i, 11) * w * 1.2f - w * .1f, y = Hash(i, 12) * h * 1.1f - h * .05f, s = 180 + Hash(i, 13) * 320;
                float tone = .06f + Hash(i, 14) * .06f;
                K.Draw(new Rect(x - s / 2, y - s * .4f, s, s * .8f), K.Glow, new Color(tone, tone * .96f, tone * .9f, 1));
            }
            // Wet ground at the mouth.
            K.Draw(new Rect(-100, h * .78f, w + 200, h * .5f), K.Glow, new Color(.1f, .1f, .11f, 1));
            // The mouth: a deep soft blackness, wider than tall.
            K.Draw(new Rect(w / 2 - 430, h * .12f, 860, h * .86f), K.Glow, new Color(0, 0, 0, .95f));
            K.Draw(new Rect(w / 2 - 300, h * .22f, 600, h * .7f), K.Glow, new Color(0, 0, 0, 1));
            // Deep inside, an ember pulses: the Hollow calling.
            float pulse = .5f + .5f * Mathf.Sin(t * 2.1f);
            float call = Mathf.Clamp01((t - 7f) / 1.5f);
            K.Draw(new Rect(w / 2 - 60, h * .46f - 40, 120, 80), K.Glow, new Color(1f, .5f, .2f, (.08f + .18f * pulse) * (.4f + .6f * call)));
            // Phone torch cone into the dark.
            float sweep = Mathf.Sin(t * .7f) * 40;
            K.Draw(new Rect(w / 2 - 260 + sweep, h * .38f, 520, 380), K.Glow, new Color(.75f, .85f, 1f, .13f));
            K.Draw(new Rect(w / 2 - 110 + sweep, h * .5f, 220, 180), K.Glow, new Color(.85f, .92f, 1f, .12f));
            // Rain only outside the mouth: along the edges.
            Rain(w * .22f, h, t, 50, .4f);
            var keep = GUI.matrix; GUI.matrix = keep * Matrix4x4.Translate(new Vector3(w * .8f, 0, 0)); Rain(w * .22f, h, t + 3, 50, .4f); GUI.matrix = keep;
            // The name, whispered from inside.
            if (t > 7.6f && t < 10.5f)
            {
                float a = Mathf.Clamp01((t - 7.6f) / .8f) * Mathf.Clamp01((10.4f - t) / .6f);
                K.Shadowed(new Rect(0, h * .42f, w, 40), "… E t h a n …", K.Style(K.Italic, 26, K.Bone, TextAnchor.MiddleCenter, false), new Color(1f, .7f, .45f, .75f * a));
            }
            // Cracks race across the ground once the collapse starts.
            if (t > 10.5f) Cracks(w, h, Mathf.Clamp01((t - 10.5f) / 1.5f));
        }

        private void Cracks(float w, float h, float grow)
        {
            for (int c = 0; c < 7; c++)
            {
                var p = new Vector2(w / 2 + (Hash(c, 20) - .5f) * 160, h + 10);
                float angle = -90 + (Hash(c, 21) - .5f) * 120;
                int steps = Mathf.RoundToInt(38 * grow);
                for (int s = 0; s < steps; s++)
                {
                    angle += (Hash(c * 100 + s, 22) - .5f) * 50;
                    var dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
                    for (int k = 0; k < 4; k++) { p += dir * 2.6f; K.Fill(new Rect(p.x - 1.5f, p.y - 1.5f, 3.4f - s * .05f, 3.4f - s * .05f), new Color(.85f, .55f, .3f, .85f)); }
                    K.Draw(new Rect(p.x - 6, p.y - 6, 12, 12), K.Glow, new Color(1f, .55f, .25f, .25f));
                }
            }
        }

        private void DrawFall(float w, float h, float t)
        {
            float a = Mathf.Clamp01((t - 13.4f) / .6f);
            K.Fill(new Rect(0, 0, w, h), new Color(0, 0, 0, a));
            // Speed lines rushing upward: falling.
            for (int i = 0; i < 70; i++)
            {
                float x = Hash(i, 30) * w, speed = 1400 + Hash(i, 31) * 1200, len = 40 + Hash(i, 32) * 120;
                float y = h - Mathf.Repeat(t * speed + Hash(i, 33) * h, h + len);
                K.Fill(new Rect(x, y, 1.5f, len), new Color(.6f, .65f, .75f, .35f * a * Mathf.Clamp01((ModernSeconds - .6f - t) / 1.2f)));
            }
            float wa = Mathf.Clamp01((t - 14.2f) / .6f) * Mathf.Clamp01((16.2f - t) / .8f);
            K.Shadowed(new Rect(0, h / 2 - 20, w, 40), "Aku masih ingat namaku. Ethan Cole. Ethan Cole…", K.Style(K.Italic, 22, K.Bone, TextAnchor.MiddleCenter, false), new Color(.88f, .86f, .82f, wa));
        }
    }
}

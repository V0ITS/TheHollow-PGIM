using TheHollowBelow.Memory;
using UnityEngine;
using K = TheHollowBelow.UI.HollowUIKit;

namespace TheHollowBelow.UI
{
    // Recovering a Memory Echo: the world drains to a cold blue hush while the memory's name and
    // Ethan's reflection surface, then the Echo Boon is named. Presentation only (gameplay keeps running).
    public sealed partial class Stage01HUD
    {
        private float visionAt = -99;
        private MemoryEchoDefinition visionEcho;
        private bool visionHooked;

        private void HookVision()
        {
            if (visionHooked) return; visionHooked = true;
            MemoryEchoPresence.OnRecovered += (echo, at) => { if (this != null) { visionEcho = echo; visionAt = Time.unscaledTime; OneShot("heal", .25f, .7f); } };
        }

        // While the vision card is up it owns the upper screen; the separate journal strip waits so the two never overlap.
        private bool EchoVisionActive => visionEcho != null && Time.unscaledTime - visionAt <= 9f;
        private void DrawEchoVision(float w, float h)
        {
            HookVision();
            float t = Time.unscaledTime - visionAt;
            if (visionEcho == null || t > 9f || IsPaused || InventoryOpen) return;
            float a = Mathf.Clamp01(t < .6f ? t / .6f : t > 7.5f ? 1 - (t - 7.5f) / 1.5f : 1);
            K.Fill(new Rect(0, 0, w, h), new Color(.55f, .75f, .9f, .16f * a));
            EdgeVignette(w, h, new Color(.75f, .9f, 1f, 1), .28f * a);
            float y = h * .26f;
            K.Shadowed(new Rect(0, y, w, 22), "MEMORI PULIH", K.Style(K.Display, 15, K.Echo, TextAnchor.MiddleCenter, false), new Color(.7f, .88f, 1f, a));
            K.Shadowed(new Rect(0, y + 22, w, 54), visionEcho.DisplayName, K.Style(K.Display, 38, K.Bone, TextAnchor.MiddleCenter, false), new Color(.95f, .97f, 1f, a));
            K.Draw(new Rect(w / 2 - 200, y + 80, 400, 1), K.Strip, new Color(.7f, .88f, 1f, .7f * a));
            bool valued = !string.IsNullOrEmpty(visionEcho.CharacterValue);
            if (valued)
            {
                float va = a * Mathf.Clamp01((t - .5f) * 2);
                var vs = K.Style(K.DisplayBold, 17, K.Ember, TextAnchor.MiddleCenter, false);
                string vt = "NILAI KARAKTER  ·  " + visionEcho.CharacterValue.ToUpperInvariant();
                float vw = vs.CalcSize(new GUIContent(vt)).x + 64;
                var ember = new Color(K.Ember.r, K.Ember.g, K.Ember.b, va);
                K.Fill(new Rect(w / 2 - vw / 2, y + 88, vw, 28), new Color(.08f, .06f, .04f, .72f * va));
                K.Draw(new Rect(w / 2 - vw / 2 + 8, y + 94, 16, 16), K.Diamond, ember);
                K.Draw(new Rect(w / 2 + vw / 2 - 24, y + 94, 16, 16), K.Diamond, ember);
                K.Shadowed(new Rect(0, y + 88, w, 28), vt, vs, new Color(1f, .78f, .45f, va));
                y += 34;
            }
            if (!string.IsNullOrEmpty(visionEcho.Reflection))
            {
                // Reflections run two or three lines; everything below follows their real height.
                var rs = K.Style(K.Italic, 21, K.Bone, TextAnchor.UpperCenter); string rt = "“" + visionEcho.Reflection + "”";
                float rh = Mathf.Max(56, rs.CalcHeight(new GUIContent(rt), 660));
                K.Shadowed(new Rect(w / 2 - 330, y + 90, 660, rh), rt, rs, new Color(.92f, .94f, .98f, a * Mathf.Clamp01((t - .8f) * 2)));
                y += rh - 62;
            }
            if (valued && !string.IsNullOrEmpty(visionEcho.Lesson))
            {
                float la = a * Mathf.Clamp01((t - 1.4f) * 2);
                var ls = K.Style(K.Text, 16, K.Bone, TextAnchor.UpperCenter); ls.wordWrap = true;
                K.Shadowed(new Rect(w / 2 - 300, y + 158, 600, 46), "Pelajaran: " + visionEcho.Lesson, ls, new Color(.98f, .9f, .74f, la));
                y += 48;
            }
            float boon = Mathf.Clamp01((t - 1.6f) * 2) * a;
            string gain = "Echo Boon  ·  Vitalitas +" + TheHollowBelow.RPG.PlayerRpg.EchoHealth + (memory.Count % 2 == 0 ? "   ·   Kekuatan +1" : "");
            K.Shadowed(new Rect(0, y + 162, w, 24), gain, K.Style(K.DisplayBold, 15, K.Ember, TextAnchor.MiddleCenter, false), new Color(K.Ember.r, K.Ember.g, K.Ember.b, boon));
            K.Shadowed(new Rect(0, y + 188, w, 22), "Jurnal diperbarui", K.Style(K.Italic, 17, K.Bone, TextAnchor.MiddleCenter, false), new Color(.85f, .88f, .92f, boon * .85f));
        }
    }
}

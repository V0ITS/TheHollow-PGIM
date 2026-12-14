using TheHollowBelow.Memory;
using UnityEngine;
using K = TheHollowBelow.UI.HollowUIKit;

namespace TheHollowBelow.UI
{
    // Recovering a Memory Echo: a cold hush washes over the world while Ethan picks the shard up, then the game pauses
    // and the memory opens as a readable page (dark backdrop, framed panel, the rest of the HUD hidden) until the player
    // closes it. The page is also kept in the Journal, so nothing here is missable.
    public sealed partial class Stage01HUD
    {
        private const float VisionDelay = .85f, VisionMinRead = .7f;
        private float visionAt = -99, visionClosedAt = -99;
        private MemoryEchoDefinition visionEcho;
        private bool visionHooked, visionOpen, visionPaused;

        private void HookVision()
        {
            if (visionHooked) return; visionHooked = true;
            MemoryEchoPresence.OnRecovered += (echo, at) =>
            {
                if (this == null) return;
                visionEcho = echo; visionAt = Time.unscaledTime; visionOpen = false; OneShot("heal", .25f, .7f);
            };
        }

        // The page (or its lead-in) owns the screen; region cards and the journal strip wait until it is closed.
        private bool EchoVisionActive => visionEcho != null && (visionOpen || Time.unscaledTime - visionAt < VisionDelay + .1f || Time.unscaledTime - visionClosedAt < .6f);
        private bool EchoPageOpen => visionEcho != null && visionOpen;

        // Called from Update before any other menu: opens the page after the pickup gesture and closes it on confirm.
        private bool UpdateEchoVision()
        {
            HookVision();
            if (visionEcho == null) return false;
            float t = Time.unscaledTime - visionAt;
            if (!visionOpen)
            {
                if (t < VisionDelay || t > VisionDelay + 3f) return false;
                if (IsPaused || InventoryOpen || ShrineMenuOpen || health.IsDead) return false;
                visionOpen = true; visionAt = Time.unscaledTime - VisionDelay; visionPaused = Time.timeScale > 0;
                if (visionPaused) Time.timeScale = 0;
                player.SuppressActionsThisFrame(); Sound("ui_page_turn");
                return true;
            }
            if (t - VisionDelay >= VisionMinRead && (input.Pressed("UI/Submit") || input.Pressed("UI/Cancel") || input.Pressed("Gameplay/Interact") || input.Pressed("UI/Pause")))
                CloseEchoPage();
            return true;
        }

        private void CloseEchoPage()
        {
            visionOpen = false; visionEcho = null; visionClosedAt = Time.unscaledTime;
            if (visionPaused && !IsPaused) Time.timeScale = 1;
            visionPaused = false; player.SuppressActionsThisFrame(); Sound("ui_cancel");
        }

        // Lead-in only: a brief cold wash while the shard is lifted (drawn under the normal HUD).
        private void DrawEchoVision(float w, float h)
        {
            HookVision();
            if (visionEcho == null || visionOpen || IsPaused || InventoryOpen) return;
            float t = Time.unscaledTime - visionAt; if (t > VisionDelay + .2f) return;
            float a = Mathf.Clamp01(t / VisionDelay);
            K.Fill(new Rect(0, 0, w, h), new Color(.55f, .75f, .9f, .14f * a));
            EdgeVignette(w, h, new Color(.75f, .9f, 1f, 1), .3f * a);
        }

        // The memory page itself.
        private void DrawEchoPage(float w, float h)
        {
            var echo = visionEcho; float t = Time.unscaledTime - visionAt - VisionDelay;
            float a = Mathf.Clamp01(t / .35f);
            K.Fill(new Rect(0, 0, w, h), new Color(.01f, .02f, .035f, .86f * a));
            EdgeVignette(w, h, new Color(.35f, .55f, .75f, 1), .35f * a);

            bool valued = !string.IsNullOrEmpty(echo.CharacterValue);
            var reflectionStyle = K.Style(K.Italic, 23, K.Bone, TextAnchor.UpperCenter); reflectionStyle.wordWrap = true;
            var lessonStyle = K.Style(K.Text, 18, K.Bone, TextAnchor.UpperCenter); lessonStyle.wordWrap = true;
            const float pw = 760, inner = 640;
            string reflection = string.IsNullOrEmpty(echo.Reflection) ? "" : "“" + echo.Reflection + "”";
            string lesson = valued && !string.IsNullOrEmpty(echo.Lesson) ? "Pelajaran: " + echo.Lesson : "";
            float rh = reflection.Length > 0 ? reflectionStyle.CalcHeight(new GUIContent(reflection), inner) : 0;
            float lh = lesson.Length > 0 ? lessonStyle.CalcHeight(new GUIContent(lesson), inner) : 0;
            float ph = 150 + (valued ? 40 : 0) + rh + (lh > 0 ? lh + 22 : 0) + 110;
            float rise = (1 - Mathf.SmoothStep(0, 1, a)) * 14;
            var panel = new Rect((w - pw) / 2, Mathf.Max(30, (h - ph) / 2) + rise, pw, ph);

            // Frame: deep blue-black slab with thin cold-blue rules and ember corner diamonds.
            K.Fill(panel, new Color(.04f, .055f, .075f, .96f * a));
            var cold = new Color(.62f, .82f, 1f, .75f * a);
            K.Fill(new Rect(panel.x, panel.y, pw, 2), cold); K.Fill(new Rect(panel.x, panel.yMax - 2, pw, 2), new Color(cold.r, cold.g, cold.b, cold.a * .6f));
            K.Fill(new Rect(panel.x + 10, panel.y + 10, pw - 20, 1), new Color(cold.r, cold.g, cold.b, .25f * a));
            K.Fill(new Rect(panel.x + 10, panel.yMax - 11, pw - 20, 1), new Color(cold.r, cold.g, cold.b, .25f * a));
            var ember = new Color(K.Ember.r, K.Ember.g, K.Ember.b, a);
            foreach (var c in new[] { new Vector2(panel.x, panel.y), new Vector2(panel.xMax, panel.y), new Vector2(panel.x, panel.yMax), new Vector2(panel.xMax, panel.yMax) })
                K.Draw(new Rect(c.x - 7, c.y - 7, 14, 14), K.Diamond, ember);
            K.Draw(new Rect(w / 2 - 180, panel.y - 40, 360, 120), K.Glow, new Color(.5f, .75f, 1f, .18f * a));

            float y = panel.y + 28;
            string count = memory != null && memory.Count > 0 ? "   ·   " + memory.Count + " memori dipulihkan" : "";
            K.Shadowed(new Rect(panel.x, y, pw, 22), "MEMORI PULIH" + count, K.Style(K.DisplayBold, 15, K.Echo, TextAnchor.MiddleCenter, false), new Color(.7f, .88f, 1f, a));
            K.Shadowed(new Rect(panel.x, y + 26, pw, 52), echo.DisplayName, K.Style(K.Display, 38, K.Bone, TextAnchor.MiddleCenter, false), new Color(.96f, .97f, 1f, a));
            K.Draw(new Rect(w / 2 - 220, y + 86, 440, 1), K.Strip, new Color(.7f, .88f, 1f, .7f * a));
            y += 104;
            if (valued)
            {
                var vs = K.Style(K.DisplayBold, 16, K.Ember, TextAnchor.MiddleCenter, false);
                string vt = "NILAI KARAKTER  ·  " + echo.CharacterValue.ToUpperInvariant();
                float vw = vs.CalcSize(new GUIContent(vt)).x + 64;
                K.Fill(new Rect(w / 2 - vw / 2, y, vw, 28), new Color(.12f, .08f, .04f, .9f * a));
                K.Draw(new Rect(w / 2 - vw / 2 + 8, y + 6, 16, 16), K.Diamond, ember);
                K.Draw(new Rect(w / 2 + vw / 2 - 24, y + 6, 16, 16), K.Diamond, ember);
                K.Shadowed(new Rect(0, y, w, 28), vt, vs, new Color(1f, .8f, .5f, a));
                y += 44;
            }
            if (rh > 0) { K.Shadowed(new Rect(w / 2 - inner / 2, y, inner, rh), reflection, reflectionStyle, new Color(.93f, .95f, .99f, a)); y += rh + 18; }
            if (lh > 0) { K.Shadowed(new Rect(w / 2 - inner / 2, y, inner, lh), lesson, lessonStyle, new Color(1f, .9f, .74f, a)); y += lh + 18; }
            K.Draw(new Rect(w / 2 - 160, y + 2, 320, 1), K.Strip, new Color(K.Ember.r, K.Ember.g, K.Ember.b, .5f * a));
            string gain = "Echo Boon  ·  Vitalitas +" + TheHollowBelow.RPG.PlayerRpg.EchoHealth + (memory.Count % 2 == 0 ? "   ·   Kekuatan +1" : "");
            K.Shadowed(new Rect(panel.x, y + 12, pw, 24), gain, K.Style(K.DisplayBold, 16, K.Ember, TextAnchor.MiddleCenter, false), ember);
            K.Shadowed(new Rect(panel.x, y + 38, pw, 20), "Tersimpan di Jurnal (Tab › Jurnal) untuk dibaca kembali", K.Style(K.Italic, 15, K.Bone, TextAnchor.MiddleCenter, false), new Color(.8f, .84f, .9f, .8f * a));

            // Continue prompt appears once the page has had a moment to be read.
            float ca = Mathf.Clamp01((t - VisionMinRead) / .3f) * a;
            var prompt = new Rect(panel.x, panel.yMax + 14, pw, 28);
            float pulse = .75f + .25f * Mathf.Sin(Time.unscaledTime * 3);
            K.Shadowed(prompt, Hint("[E] / [Enter]", "[Cross]", "[A]") + "  Lanjutkan", K.Style(K.DisplayBold, 17, K.Bone, TextAnchor.MiddleCenter, false), new Color(.95f, .9f, .8f, ca * pulse));
            if (ca > .5f && Event.current.type == EventType.MouseDown) { Event.current.Use(); CloseEchoPage(); }
        }
    }
}

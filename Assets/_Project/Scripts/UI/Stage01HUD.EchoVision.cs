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
        private bool EchoVisionActive => visionEcho != null && Time.unscaledTime - visionAt <= 6.5f;
        private void DrawEchoVision(float w, float h)
        {
            HookVision();
            float t = Time.unscaledTime - visionAt;
            if (visionEcho == null || t > 6.5f || IsPaused || InventoryOpen) return;
            float a = Mathf.Clamp01(t < .6f ? t / .6f : t > 5f ? 1 - (t - 5f) / 1.5f : 1);
            K.Fill(new Rect(0, 0, w, h), new Color(.55f, .75f, .9f, .16f * a));
            EdgeVignette(w, h, new Color(.75f, .9f, 1f, 1), .28f * a);
            float y = h * .26f;
            K.Shadowed(new Rect(0, y, w, 22), "MEMORY RECOVERED", K.Style(K.Display, 15, K.Echo, TextAnchor.MiddleCenter, false), new Color(.7f, .88f, 1f, a));
            K.Shadowed(new Rect(0, y + 22, w, 54), visionEcho.DisplayName, K.Style(K.Display, 38, K.Bone, TextAnchor.MiddleCenter, false), new Color(.95f, .97f, 1f, a));
            K.Draw(new Rect(w / 2 - 200, y + 80, 400, 1), K.Strip, new Color(.7f, .88f, 1f, .7f * a));
            if (!string.IsNullOrEmpty(visionEcho.Reflection))
                K.Shadowed(new Rect(w / 2 - 330, y + 90, 660, 70), "“" + visionEcho.Reflection + "”", K.Style(K.Italic, 21, K.Bone, TextAnchor.UpperCenter), new Color(.92f, .94f, .98f, a * Mathf.Clamp01((t - .8f) * 2)));
            float boon = Mathf.Clamp01((t - 1.6f) * 2) * a;
            string gain = "Echo Boon  ·  Vitality +" + TheHollowBelow.RPG.PlayerRpg.EchoHealth + (memory.Count % 2 == 0 ? "   ·   Strength +1" : "");
            K.Shadowed(new Rect(0, y + 162, w, 24), gain, K.Style(K.DisplayBold, 15, K.Ember, TextAnchor.MiddleCenter, false), new Color(K.Ember.r, K.Ember.g, K.Ember.b, boon));
            K.Shadowed(new Rect(0, y + 188, w, 22), "Journal updated", K.Style(K.Italic, 17, K.Bone, TextAnchor.MiddleCenter, false), new Color(.85f, .88f, .92f, boon * .85f));
        }
    }
}

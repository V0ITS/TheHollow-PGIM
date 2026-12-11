using TheHollowBelow.World;
using UnityEngine;
using K = TheHollowBelow.UI.HollowUIKit;

namespace TheHollowBelow.UI
{
    // Region title card: the first time Ethan steps into a region its name rises once in the upper third,
    // framed by thin ember rules, then fades. Presentation only; gameplay keeps running underneath.
    public sealed partial class Stage01HUD
    {
        private const float RegionTitleSeconds = 4.6f;

        private void DrawRegionTitle(float w, float h)
        {
            var region = WorldRegion.FirstEntered;
            float t = Time.unscaledTime - WorldRegion.FirstEnteredAt;
            if (region == null || region.Status == null || t < 0 || t > RegionTitleSeconds || IsPaused || InventoryOpen) return;
            float a = Mathf.Clamp01(t < .9f ? t / .9f : t > RegionTitleSeconds - 1.4f ? (RegionTitleSeconds - t) / 1.4f : 1);
            float rise = (1 - Mathf.SmoothStep(0, 1, Mathf.Clamp01(t / 1.2f))) * 10f;
            float y = h * .2f + rise;
            var band = new Rect(w / 2 - 360, y - 8, 720, 92); K.TextStrip(band, a * .85f);
            float rule = 260 * Mathf.SmoothStep(0, 1, Mathf.Clamp01((t - .2f) / 1f));
            var ember = new Color(K.Ember.r, K.Ember.g, K.Ember.b, .75f * a);
            K.Draw(new Rect(w / 2 - rule, y + 2, rule * 2, 1), K.Strip, ember);
            K.Shadowed(new Rect(0, y + 8, w, 56), region.Status.Title, K.Style(K.Display, 40, K.Bone, TextAnchor.MiddleCenter, false), new Color(K.Bone.r, K.Bone.g, K.Bone.b, a));
            K.Draw(new Rect(w / 2 - rule, y + 70, rule * 2, 1), K.Strip, ember);
        }
    }
}

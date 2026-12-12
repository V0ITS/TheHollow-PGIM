using TheHollowBelow.World;
using UnityEngine;
using K = TheHollowBelow.UI.HollowUIKit;

namespace TheHollowBelow.UI
{
    // Region title card: the first time Ethan steps into a region its chapter, name and one story line rise once in
    // the upper third, framed by thin ember rules, then fade. Presentation only; gameplay keeps running underneath.
    public sealed partial class Stage01HUD
    {
        private const float RegionTitleSeconds = 7f;
        // The first-entry chapter card is on screen (the short re-entry name card stays away meanwhile).
        private bool RegionTitleShowing
        {
            get { float t = Time.unscaledTime - Mathf.Max(WorldRegion.FirstEnteredAt, prologueEndedAt); return WorldRegion.FirstEntered != null && t >= 0 && t <= RegionTitleSeconds; }
        }

        private void DrawRegionTitle(float w, float h)
        {
            var region = WorldRegion.FirstEntered;
            // A region entered while the prologue covered the screen is announced when the prologue ends.
            float t = Time.unscaledTime - Mathf.Max(WorldRegion.FirstEnteredAt, prologueEndedAt);
            // A Memory Echo recovered right after entering takes the upper screen; the two cards never stack.
            if (region == null || region.Status == null || t < 0 || t > RegionTitleSeconds || IsPaused || InventoryOpen || EchoVisionActive) return;
            float a = Mathf.Clamp01(t < .9f ? t / .9f : t > RegionTitleSeconds - 1.4f ? (RegionTitleSeconds - t) / 1.4f : 1);
            float rise = (1 - Mathf.SmoothStep(0, 1, Mathf.Clamp01(t / 1.2f))) * 10f;
            float y = h * .2f + rise;
            int chapter = ChapterOf(region.Status);
            bool story = chapter >= 0;
            var band = new Rect(w / 2 - 400, y - 30, 800, story ? 150 : 92); K.TextStrip(band, a * .85f);
            float rule = 260 * Mathf.SmoothStep(0, 1, Mathf.Clamp01((t - .2f) / 1f));
            var ember = new Color(K.Ember.r, K.Ember.g, K.Ember.b, .75f * a);
            if (story) K.Shadowed(new Rect(0, y - 24, w, 22), ChapterNumber[chapter], K.Style(K.DisplayBold, 17, K.Ember, TextAnchor.MiddleCenter, false), new Color(K.Ember.r, K.Ember.g, K.Ember.b, a));
            K.Draw(new Rect(w / 2 - rule, y + 2, rule * 2, 1), K.Strip, ember);
            K.Shadowed(new Rect(0, y + 8, w, 56), region.Status.Title, K.Style(K.Display, 40, K.Bone, TextAnchor.MiddleCenter, false), new Color(K.Bone.r, K.Bone.g, K.Bone.b, a));
            K.Draw(new Rect(w / 2 - rule, y + 70, rule * 2, 1), K.Strip, ember);
            if (!story) return;
            // The story line arrives a beat after the name.
            float la = a * Mathf.Clamp01((t - 1f) / 1f);
            K.Shadowed(new Rect(w / 2 - 380, y + 76, 760, 42), ChapterLine[chapter], K.Style(K.Italic, 20, K.Bone, TextAnchor.MiddleCenter), new Color(.88f, .84f, .76f, la));
        }
    }
}

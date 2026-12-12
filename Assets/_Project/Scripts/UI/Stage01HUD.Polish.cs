using UnityEngine;

namespace TheHollowBelow.UI
{
    // Presentation-only polish: region title cards, boss-defeat banner, damage flash and low-health pulse.
    // Polls existing state; never changes gameplay.
    public sealed partial class Stage01HUD
    {
        private string observedRegion;
        private float regionCardAt = -10, damageFlash, bossBannerAt = -10;
        private int observedHp = -1;
        private bool observedBossAlive;
        private string bannerBoss;
        private GUIStyle cardStyle, cardSubStyle;
        private static readonly string[] RegionNumerals = { "I", "II", "III", "IV", "V" };

        private void ObservePolish()
        {
            if (health == null || stage == null) return;
            string title = Status.Title;
            if (title != observedRegion) { observedRegion = title; regionCardAt = Time.unscaledTime; }
            int hp = health.CurrentHP;
            if (observedHp >= 0 && hp < observedHp && !health.IsDead) damageFlash = Mathf.Clamp01(damageFlash + .35f + (observedHp - hp) / (float)health.MaxHP * 2.5f);
            observedHp = hp;
            damageFlash = Mathf.MoveTowards(damageFlash, 0, Time.unscaledDeltaTime * 1.6f);
            var boss = PresentedBoss;
            bool alive = boss != null && boss.Engaged && !boss.Health.IsDead;
            if (observedBossAlive && boss != null && boss.Health.IsDead) { bannerBoss = boss.BossName; bossBannerAt = Time.unscaledTime; }
            observedBossAlive = alive;
        }

        private int RegionIndex
        {
            get
            {
                if (stage is TheHollowBelow.Stage.Stage01Progress) return 0;
                if (stage is TheHollowBelow.Stage.Stage02Progress) return 1;
                if (stage is TheHollowBelow.Stage.Stage03Progress) return 2;
                if (stage is TheHollowBelow.Stage.Stage04Progress) return 3;
                return 4;
            }
        }

        // Soft edge vignette built from alpha strips (IMGUI has no shader pass).
        private void EdgeVignette(float w, float h, Color tint, float strength)
        {
            if (strength <= .01f) return;
            const int strips = 48; float depth = Mathf.Min(w, h) * .22f, step = depth / strips;
            for (int i = 0; i < strips; i++)
            {
                float a = strength * Mathf.Pow(1 - i / (float)strips, 2) * tint.a;
                var c = new Color(tint.r, tint.g, tint.b, a);
                Fill(new Rect(0, i * step, w, step), c); Fill(new Rect(0, h - (i + 1) * step, w, step), c);
                Fill(new Rect(i * step, 0, step, h), c); Fill(new Rect(w - (i + 1) * step, 0, step, h), c);
            }
        }

        private void DrawPolishUnder(float w, float h)
        {
            EdgeVignette(w, h, new Color(.75f, .05f, .03f, 1), damageFlash * .55f);
            if (!health.IsDead && health.CurrentHP <= health.MaxHP * .25f)
            {
                float beat = Mathf.Pow(Mathf.Abs(Mathf.Sin(Time.unscaledTime * 2.6f)), 6);
                EdgeVignette(w, h, new Color(.55f, .02f, .02f, 1), .18f + beat * .3f);
            }
        }

        private void DrawPolishOver(float w, float h)
        {
            if (cardStyle == null)
            {
                cardStyle = new GUIStyle(titleStyle) { fontSize = 46, alignment = TextAnchor.MiddleCenter, wordWrap = false };
                cardSubStyle = new GUIStyle(smallStyle) { fontSize = 16, alignment = TextAnchor.MiddleCenter };
            }
            if (InventoryOpen || IsPaused || health.IsDead) return;
            float t = Time.unscaledTime - regionCardAt;
            // Re-entering a region shows its name briefly; the first entry already has the chapter card.
            if (t < 4.2f && !RegionTitleShowing && !EchoVisionActive && !PrologueActive)
            {
                float a = t < .8f ? t / .8f : t > 3.2f ? 1 - (t - 3.2f) : 1; a = Mathf.Clamp01(a);
                float y = h * .42f; float rule = 420 * Mathf.SmoothStep(0, 1, Mathf.Clamp01(t / 1.1f));
                Fill(new Rect(0, y - 60, w, 150), new Color(0, 0, 0, .35f * a));
                var sub = cardSubStyle.normal.textColor; cardSubStyle.normal.textColor = new Color(.85f, .82f, .74f, a);
                GUI.Label(new Rect(0, y - 52, w, 24), "WILAYAH " + RegionNumerals[RegionIndex], cardSubStyle);
                ShadowText(new Rect(0, y - 26, w, 60), observedRegion.ToUpperInvariant(), cardStyle, new Color(Gold.r * 1.2f, Gold.g * 1.2f, Gold.b * 1.2f, a));
                Fill(new Rect(w / 2 - rule / 2, y + 40, rule, 1.5f), new Color(1, .6f, .3f, .8f * a));
                cardSubStyle.normal.textColor = sub;
            }
            float b = Time.unscaledTime - bossBannerAt;
            if (b < 5)
            {
                float a = Mathf.Clamp01(b < .6f ? b / .6f : b > 4f ? 5 - b : 1);
                float y = h * .38f;
                for (int i = 0; i < 20; i++) Fill(new Rect(0, y - 50 + i * 5, w, 5), new Color(0, 0, 0, .55f * a * (1 - Mathf.Abs(i - 10) / 10f)));
                var style = new GUIStyle(cardStyle) { fontSize = 58 };
                ShadowText(new Rect(0, y - 40, w, 70), "MUSUH DITUMBANGKAN", style, new Color(1f, .78f, .4f, a));
                var sub = cardSubStyle.normal.textColor; cardSubStyle.normal.textColor = new Color(.9f, .86f, .78f, a);
                GUI.Label(new Rect(0, y + 30, w, 24), bannerBoss, cardSubStyle); cardSubStyle.normal.textColor = sub;
            }
        }
    }
}

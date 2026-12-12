using System.Collections.Generic;
using TheHollowBelow.Combat;
using UnityEngine;
using K = TheHollowBelow.UI.HollowUIKit;

namespace TheHollowBelow.UI
{
    // Minimal action-RPG HUD: thin bars top-left, quiet objective top-right, diamond quick slots bottom-left,
    // centred prompts on soft strips, long boss bar bottom-centre, floating foe health/posture.
    public sealed partial class Stage01HUD
    {
        private GUIStyle hudName, hudSmall, hudObjective, hudRegion, hudPrompt, hudKey, hudMessage, hudBoss, hudCount, hudBanner, hudBannerSub;
        private string seenObjective;
        private float objectiveChangedAt = -99, controlsShownAt = -1, deathblowBannerAt = -99, brokenBannerAt = -99, energyTrail = -1;
        private readonly List<PostureSystem> foes = new List<PostureSystem>();
        private float nextFoeScan;
        private bool postureHooked;

        private void HudStyles()
        {
            if (hudName != null) return;
            hudName = K.Style(K.DisplayBold, 15, K.Bone, TextAnchor.MiddleLeft, false);
            hudSmall = K.Style(K.Text, 15, new Color(.8f, .77f, .7f), TextAnchor.MiddleLeft, false);
            hudObjective = K.Style(K.TextBold, 21, K.Bone, TextAnchor.UpperRight);
            hudRegion = K.Style(K.Display, 13, K.Ember, TextAnchor.UpperRight, false);
            hudPrompt = K.Style(K.TextBold, 21, K.Bone, TextAnchor.MiddleLeft, false);
            hudKey = K.Style(K.DisplayBold, 14, K.Ink, TextAnchor.MiddleCenter, false);
            hudMessage = K.Style(K.Italic, 20, K.Bone, TextAnchor.MiddleCenter);
            hudBoss = K.Style(K.Display, 19, K.Bone, TextAnchor.LowerLeft, false);
            hudCount = K.Style(K.DisplayBold, 15, K.Bone, TextAnchor.MiddleRight, false);
            hudBanner = K.Style(K.DisplayBold, 54, K.Bone, TextAnchor.MiddleCenter, false);
            hudBannerSub = K.Style(K.Text, 18, K.Bone, TextAnchor.MiddleCenter, false);
        }

        private void HookPosture()
        {
            if (postureHooked) return; postureHooked = true;
            PostureSystem.OnAnyDeathblow += (p, point) => { if (this != null) { deathblowBannerAt = Time.unscaledTime; Sound("ui_confirm"); } };
            PostureSystem.OnAnyBroken += p => { if (this != null) brokenBannerAt = Time.unscaledTime; };
        }

        private float Alpha(float since, float hold, float fade) => since < 0 ? 0 : since < hold ? 1 : Mathf.Clamp01(1 - (since - hold) / fade);

        private TheHollowBelow.Enemies.EnemyBrain AmbushTarget()
        {
            foreach (var f in foes)
            {
                if (f == null || f.IsBoss) continue;
                var b = f.GetComponent<TheHollowBelow.Enemies.EnemyBrain>();
                if (b != null && b.isActiveAndEnabled && b.CanBeAmbushedBy(player.transform)) return b;
            }
            return null;
        }

        private PostureSystem NearestBroken()
        {
            PostureSystem best = null; float bestD = 3.4f;
            foreach (var f in foes) { if (f == null || !f.IsBroken) continue; float d = Vector3.Distance(f.transform.position, player.transform.position); if (d < bestD) { bestD = d; best = f; } }
            return best;
        }

        private void DrawSoulsHud(float w, float h)
        {
            HudStyles(); HookPosture();
            if (Time.unscaledTime >= nextFoeScan) { nextFoeScan = Time.unscaledTime + .5f; foes.Clear(); foes.AddRange(FindObjectsByType<PostureSystem>(FindObjectsSortMode.None)); }
            if (controlsShownAt < 0) controlsShownAt = Time.unscaledTime;

            // Vitals — bar length grows with maximum, like a character sheet made visible.
            float hpWidth = Mathf.Clamp(170 + health.MaxHP * 1.3f, 220, 470);
            K.Shadowed(new Rect(34, 22, 300, 20), "ETHAN", hudName, K.Bone);
            K.Shadowed(new Rect(100, 22, 200, 20), "Lv " + rpg.Level, hudSmall, new Color(.85f, .8f, .7f));
            K.Bar(new Rect(34, 46, hpWidth, 10), (float)health.CurrentHP / health.MaxHP, K.Blood, hpTrail);
            K.Shadowed(new Rect(hpWidth + 44, 41, 120, 20), health.CurrentHP + " / " + health.MaxHP, hudSmall, new Color(.85f, .82f, .75f, .8f));
            if (energy != null)
            {
                float ratio = (float)energy.Current / energy.Maximum; energyTrail = energyTrail < 0 || ratio > energyTrail ? ratio : Mathf.MoveTowards(energyTrail, ratio, Time.unscaledDeltaTime * .5f);
                bool ready = energy.CounterUnlocked && energy.Current >= energy.CounterCost && energy.CooldownRemaining <= 0;
                var echo = ready ? Color.Lerp(K.Echo, Color.white, .25f + .25f * Mathf.Sin(Time.unscaledTime * 5)) : K.Echo;
                K.Bar(new Rect(34, 63, 190, 6), ratio, echo, energyTrail);
                if (energy.CounterUnlocked) K.Shadowed(new Rect(232, 58, 220, 16), ready ? "Echo Counter  [" + Hint("R", "L2", "LT") + "]" : "Echo", K.Style(K.Text, 13, K.Echo, TextAnchor.MiddleLeft, false), new Color(K.Echo.r, K.Echo.g, K.Echo.b, ready ? 1 : .6f));
            }
            float xp = rpg.AtMaxLevel ? 1 : (float)rpg.Experience / rpg.NextThreshold;
            K.Fill(new Rect(34, 76, 150, 2), new Color(0, 0, 0, .55f)); K.Fill(new Rect(34, 76, 150 * xp, 2), K.Ember);
            K.Shadowed(new Rect(190, 69, 200, 16), ExperienceText, K.Style(K.Text, 13, new Color(.75f, .7f, .6f), TextAnchor.MiddleLeft, false), new Color(.78f, .72f, .6f, .75f));

            // Objective — bright when it changes, then settles to a faint reminder.
            string objective = ObjectiveText;
            if (objective != seenObjective) { seenObjective = objective; objectiveChangedAt = Time.unscaledTime; }
            float oa = Mathf.Lerp(.42f, 1, Alpha(Time.unscaledTime - objectiveChangedAt, 6, 1.5f));
            int chapter = ChapterOf(Status);
            K.Shadowed(new Rect(w - 434, 24, 400, 18), (chapter >= 0 ? ChapterNumber[chapter] + "  ·  " : "") + Status.Title.ToUpperInvariant(), hudRegion, new Color(K.Ember.r, K.Ember.g, K.Ember.b, oa));
            K.Draw(new Rect(w - 260, 44, 226, 1), K.Strip, new Color(K.Ember.r, K.Ember.g, K.Ember.b, .55f * oa));
            K.Shadowed(new Rect(w - 434, 50, 400, 52), objective, hudObjective, new Color(K.Bone.r, K.Bone.g, K.Bone.b, oa));
            K.Shadowed(new Rect(w - 434, 100, 400, 20), Status.ProgressText, K.Style(K.Text, 15, K.Bone, TextAnchor.UpperRight, false), new Color(.8f, .76f, .68f, .75f * oa));

            // Quick slots (diamond cross): weapon above, healing potion below-right.
            var weaponIcon = Art(ItemIcon(rpg.EquippedWeapon)); var potionIcon = Art("potion");
            K.Slot(new Rect(40, h - 176, 82, 82), weaponIcon, null, hudCount);
            K.Slot(new Rect(92, h - 124, 74, 74), potionIcon, PotionText, hudCount, rpg.PotionQuantity > 0 ? 1 : .45f);
            K.Shadowed(new Rect(172, h - 100, 60, 22), Hint("Q", "Triangle", "Y"), K.Style(K.DisplayBold, 13, K.Ember, TextAnchor.MiddleLeft, false), K.Ember);
            K.Shadowed(new Rect(36, h - 44, 320, 20), WeaponText, K.Style(K.Display, 14, K.Bone, TextAnchor.MiddleLeft, false), new Color(.9f, .86f, .76f, .9f));
            K.Shadowed(new Rect(36, h - 26, 320, 18), Category(rpg.EquippedWeapon) + "   ·   " + Hint("Tab", "Touchpad", "Select") + "  Inventaris", K.Style(K.Text, 13, K.Bone, TextAnchor.MiddleLeft, false), new Color(.75f, .72f, .65f, .7f));

            // Controls primer: visible for the opening moments, then lives in Pause › Controls.
            float ca = Alpha(Time.unscaledTime - controlsShownAt, 35, 3) * .8f;
            if (ca > 0)
            {
                string line = Hint("LMB Serang   ·   RMB ", "R2 Serang   ·   R1 ", "RT Serang   ·   RB ") + player.HeavyName + Hint("   ·   F Tangkis   ·   Spasi Hindar   ·   MMB Kunci   ·   G Flare", "   ·   L1 Tangkis   ·   Cross Hindar   ·   R3 Kunci", "   ·   LB Tangkis   ·   A Hindar   ·   RS Kunci");
                K.Shadowed(new Rect(w - 760, h - 30, 730, 20), line, K.Style(K.Text, 14, K.Bone, TextAnchor.MiddleRight, false), new Color(.8f, .77f, .7f, ca));
            }

            DrawFoeBars(w, h);

            // Context prompt: deathblow takes precedence over world interaction.
            var broken = NearestBroken();
            if (!IsPaused && !health.IsDead && broken != null) Prompt(w, h, Hint("LMB", "R2", "RT"), "Pukulan Maut", new Color(.8f, .15f, .1f));
            else if (!IsPaused && !health.IsDead && AmbushTarget() != null) Prompt(w, h, Hint("LMB", "R2", "RT"), "Sergap", new Color(.85f, .35f, .1f));
            else if (!IsPaused && !health.IsDead && interaction.Current != null) Prompt(w, h, Hint("E", "Square", "X"), interaction.Current.Prompt, K.Ember);

            if (Status.FeedbackVisible && !InventoryOpen && !IsPaused && !ShrineMenuOpen)
            {
                float mw = Mathf.Min(760, hudMessage.CalcSize(new GUIContent(Status.Feedback)).x + 140);
                float mh = Mathf.Max(48, hudMessage.CalcHeight(new GUIContent(Status.Feedback), mw - 120) + 22);
                var r = new Rect((w - mw) / 2, h - 214 - mh / 2, mw, mh); K.TextStrip(r, 1);
                K.Shadowed(new Rect(r.x + 60, r.y, r.width - 120, r.height), Status.Feedback, hudMessage, K.Bone);
            }
            float lv = Time.unscaledTime - (levelNoticeUntil - 3);
            if (Time.unscaledTime < levelNoticeUntil)
            {
                float a = Alpha(lv, 2.2f, .8f); var r = new Rect(w / 2 - 260, 128, 520, 54); K.TextStrip(r, a);
                var lu = new Color(K.Ember.r * 1.15f, K.Ember.g * 1.15f, K.Ember.b * 1.1f, a);
                K.Draw(new Rect(r.x + 88, r.center.y - 13, 26, 26), Art("level_up"), lu); K.Draw(new Rect(r.xMax - 114, r.center.y - 13, 26, 26), Art("level_up"), lu);
                K.Shadowed(r, "LEVEL " + rpg.Level + " TERCAPAI", K.Style(K.DisplayBold, 26, K.Ember, TextAnchor.MiddleCenter, false), new Color(K.Ember.r * 1.15f, K.Ember.g * 1.15f, K.Ember.b * 1.1f, a));
            }
            if (Time.time < memoryNoticeUntil && !IsPaused && !InventoryOpen && !health.IsDead && !EchoVisionActive)
            {
                var r = new Rect(w / 2 - 280, 190, 560, 46); K.TextStrip(r, 1);
                K.Shadowed(r, "Jurnal diperbarui  —  " + memoryNotice, K.Style(K.Italic, 20, K.Bone, TextAnchor.MiddleCenter, false), K.Bone);
            }
            DrawRegionTitle(w, h);
            DrawChapterClosing(w, h);
            DrawBossIntro(w, h);
            DrawEchoVision(w, h);
            if (BossVisible) DrawBossBar(w, h);
            DrawCombatBanners(w, h);
        }

        private void Prompt(float w, float h, string key, string text, Color accent)
        {
            float tw = hudPrompt.CalcSize(new GUIContent(text)).x, kw = Mathf.Max(30, hudKey.CalcSize(new GUIContent(key)).x + 14);
            float total = kw + 14 + tw, x = (w - total) / 2, y = h - 132;
            K.TextStrip(new Rect(x - 90, y - 6, total + 180, 42), 1);
            K.Fill(new Rect(x, y + 4, kw, 24), new Color(accent.r * 1.1f, accent.g * 1.1f, accent.b * 1.1f, .95f));
            K.Fill(new Rect(x + 1, y + 5, kw - 2, 1), new Color(1, 1, 1, .35f));
            GUI.Label(new Rect(x, y + 4, kw, 24), key, hudKey);
            K.Shadowed(new Rect(x + kw + 14, y, tw + 4, 32), text, hudPrompt, K.Bone);
        }

        private void DrawBossBar(float w, float h)
        {
            var boss = PresentedBoss; float bw = Mathf.Min(760, w * .58f), x = (w - bw) / 2, y = h - 70;
            K.Shadowed(new Rect(x, y - 32, bw, 28), boss.BossName, hudBoss, K.Bone);
            K.Shadowed(new Rect(x, y - 30, bw, 26), boss.PhaseName + "   ", K.Style(K.Italic, 16, K.Bone, TextAnchor.LowerRight, false), new Color(.85f, .8f, .7f, .8f));
            bossTrail = bossTrail < 0 ? 1 : Mathf.MoveTowards(bossTrail, (float)boss.Health.CurrentHP / boss.Health.MaxHP, Time.unscaledDeltaTime * .3f);
            if ((float)boss.Health.CurrentHP / boss.Health.MaxHP > bossTrail) bossTrail = (float)boss.Health.CurrentHP / boss.Health.MaxHP;
            K.Bar(new Rect(x, y, bw, 11), (float)boss.Health.CurrentHP / boss.Health.MaxHP, new Color(.58f, .07f, .06f), bossTrail);
            var posture = boss.Posture;
            if (posture != null && (posture.Ratio > .01f || posture.IsBroken)) K.CenterBar(new Rect(w / 2 - bw * .3f, y - 46, bw * .6f, 6), posture.Ratio, K.PostureColor, 1, posture.IsBroken);
            string cue = boss.Cue; bool danger = cue.Contains("TAK BISA DITANGKIS");
            if (!string.IsNullOrEmpty(cue)) K.Shadowed(new Rect(x, y + 15, bw, 22), cue, K.Style(K.Display, 13, K.Bone, TextAnchor.UpperCenter, false), danger ? new Color(1, .35f, .25f) : new Color(.85f, .8f, .7f, .75f));
        }
        private float bossTrail = -1;

        // Awareness marker over an unaware foe: a dim diamond that fills amber as suspicion builds, a crimson flash
        // the moment it engages, and a pulsing ember when the player stands where an ambush would land.
        private void DrawAwareness(TheHollowBelow.Enemies.EnemyBrain brain, float x, float y, float a)
        {
            float since = Time.time - brain.NoticedAt; float cy = y - 30;
            if (since < .9f)
            {
                float pop = 1 + .5f * Mathf.Clamp01(1 - since / .25f), fade = Mathf.Clamp01((.9f - since) / .3f) * a;
                K.Draw(new Rect(x - 30 * pop, cy - 30 * pop, 60 * pop, 60 * pop), K.Glow, new Color(1, .15f, .08f, .8f * fade));
                K.Draw(new Rect(x - 13 * pop, cy - 13 * pop, 26 * pop, 26 * pop), K.Diamond, new Color(.95f, .18f, .1f, fade));
                K.Draw(new Rect(x - 15 * pop, cy - 15 * pop, 30 * pop, 30 * pop), K.DiamondFrame, new Color(1, .75f, .55f, fade));
                return;
            }
            if (player != null && brain.CanBeAmbushedBy(player.transform))
            {
                float pulse = .85f + .15f * Mathf.Sin(Time.unscaledTime * 8);
                K.Draw(new Rect(x - 32 * pulse, cy - 32 * pulse, 64 * pulse, 64 * pulse), K.Glow, new Color(1, .4f, .12f, .75f * a));
                K.Draw(new Rect(x - 11, cy - 11, 22, 22), K.Diamond, new Color(1, .5f, .2f, a));
                K.Draw(new Rect(x - 13, cy - 13, 26, 26), K.DiamondFrame, new Color(1, .85f, .6f, a));
                return;
            }
            // Suspicion: an amber diamond fills inside a dark frame as the foe grows wary.
            float sus = brain.Suspicion, size = 6 + 16 * sus;
            K.Draw(new Rect(x - 12, cy - 12, 24, 24), K.Diamond, new Color(0, 0, 0, .6f * a));
            K.Draw(new Rect(x - size / 2, cy - size / 2, size, size), K.Diamond, new Color(1, .72f, .25f, (.55f + .45f * sus) * a));
            K.Draw(new Rect(x - 13, cy - 13, 26, 26), K.DiamondFrame, new Color(1, .8f, .45f, (.5f + .5f * sus) * a));
        }

        private void DrawFoeBars(float w, float h)
        {
            var camera = Camera.main; if (camera == null) return;
            var boss = PresentedBoss;
            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            foreach (var foe in foes)
            {
                if (foe == null || foe.IsBoss || (boss != null && foe.gameObject == boss.gameObject)) continue;
                var hp = foe.GetComponent<Health>(); if (hp == null || hp.IsDead) continue;
                bool hurt = hp.CurrentHP < hp.MaxHP, active = foe.Ratio > .01f || foe.IsBroken;
                var brain = foe.GetComponent<TheHollowBelow.Enemies.EnemyBrain>();
                bool aware = brain != null && (brain.Unaware && (brain.Suspicion > .02f || player != null && brain.CanBeAmbushedBy(player.transform)) || Time.time - brain.NoticedAt < .9f);
                if (!hurt && !active && !aware) continue;
                Vector3 world = foe.transform.position + Vector3.up * 2.25f;
                float dist = Vector3.Distance(camera.transform.position, world); if (dist > 16) continue;
                Vector3 s = camera.WorldToScreenPoint(world); if (s.z <= 0) continue;
                float x = s.x / scale, y = (Screen.height - s.y) / scale, a = Mathf.Clamp01((16 - dist) / 4);
                if (aware) DrawAwareness(brain, x, y, a);
                if (!hurt && !active) continue;
                K.Bar(new Rect(x - 40, y, 80, 4), (float)hp.CurrentHP / hp.MaxHP, K.Blood, -1, a);
                if (active) K.CenterBar(new Rect(x - 34, y - 8, 68, 3), foe.Ratio, K.PostureColor, a, foe.IsBroken);
                if (foe.IsBroken)
                {
                    float pulse = .75f + .25f * Mathf.Sin(Time.unscaledTime * 10);
                    K.Draw(new Rect(x - 14 * pulse, y - 40 - 14 * pulse, 28 * pulse, 28 * pulse), K.Glow, new Color(1, .2f, .1f, .8f * a));
                    K.Draw(new Rect(x - 7, y - 47, 14, 14), K.Diamond, new Color(.95f, .2f, .12f, a));
                }
            }
        }

        private void DrawCombatBanners(float w, float h)
        {
            float d = Time.unscaledTime - deathblowBannerAt;
            if (d < 1.6f)
            {
                float a = Alpha(d, .9f, .7f), grow = 1 + (1 - Mathf.Clamp01(d * 4)) * .25f;
                var r = new Rect(0, h * .30f - 40 * grow, w, 80 * grow);
                for (int i = 0; i < 16; i++) K.Fill(new Rect(0, r.center.y - 48 + i * 6, w, 6), new Color(.12f, 0, 0, .5f * a * (1 - Mathf.Abs(i - 8) / 8f)));
                var style = new GUIStyle(hudBanner) { fontSize = Mathf.RoundToInt(54 * grow) };
                K.Shadowed(r, "PUKULAN MAUT", style, new Color(.85f, .16f, .1f, a));
                EdgeVignette(w, h, new Color(.5f, 0, 0, 1), .35f * a);
            }
            float b = Time.unscaledTime - brokenBannerAt;
            if (b < 1.4f && d > .2f)
            {
                float a = Alpha(b, .8f, .6f);
                K.Shadowed(new Rect(0, h * .30f - 18, w, 36), "KUDA-KUDA RUNTUH", K.Style(K.DisplayBold, 24, K.Ember, TextAnchor.MiddleCenter, false), new Color(1, .75f, .4f, a));
            }
        }
    }
}

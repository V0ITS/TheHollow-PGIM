using System.Collections.Generic;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Player;
using TheHollowBelow.Save;
using TheHollowBelow.Stage;
using TheHollowBelow.World;
using UnityEngine;
using K = TheHollowBelow.UI.HollowUIKit;

namespace TheHollowBelow.UI
{
    // Lock-on reticle, Perilous warning glyph, Ember Flare slot, lost-echo marker,
    // the Ember Shrine menu (rest / travel) and the ending epilogue sequence.
    public sealed partial class Stage01HUD
    {
        // ---------------------------------------------------------------- shrine menu
        public bool ShrineMenuOpen { get; private set; }
        private SaveShrine menuShrine;
        private readonly List<(string region, string checkpoint, string title)> destinations = new List<(string, string, string)>();
        private int shrineIndex; private bool shrineTravel, shrineNavHeld;

        public void OpenShrineMenu(SaveShrine shrine)
        {
            if (!worldMode || WorldSession.Instance == null || health.IsDead) return;
            menuShrine = shrine; ShrineMenuOpen = true; shrineTravel = false; shrineIndex = 0; shrineNavHeld = true;
            destinations.Clear();
            foreach (var d in WorldSession.Instance.AttunedShrines())
                if (!(shrine != null && d.region == shrine.Region.Id && d.checkpoint == shrine.CheckpointId)) destinations.Add(d);
            player.SuppressActionsThisFrame(); Time.timeScale = 0;
        }
        private void CloseShrineMenu() { ShrineMenuOpen = false; menuShrine = null; player.SuppressActionsThisFrame(); Time.timeScale = 1; }
        private int ShrineOptionCount => shrineTravel ? destinations.Count + 1 : 2;

        private void UpdateShrineMenu()
        {
            if (health.IsDead) { CloseShrineMenu(); return; }
            var actions = player.GetComponent<UnityEngine.InputSystem.PlayerInput>().actions;
            Vector2 nav = actions.FindAction("UI/Navigate", true).ReadValue<Vector2>();
            bool held = Mathf.Abs(nav.y) > .5f;
            if (held && !shrineNavHeld) { shrineIndex = (shrineIndex + (nav.y < 0 ? 1 : -1) + ShrineOptionCount) % ShrineOptionCount; Sound("ui_select_move"); }
            shrineNavHeld = held;
            if (input.Pressed("UI/Cancel") || input.Pressed("UI/Pause")) { Sound("ui_cancel"); if (shrineTravel) { shrineTravel = false; shrineIndex = 0; } else CloseShrineMenu(); return; }
            if (input.Pressed("UI/Submit")) ChooseShrineOption(shrineIndex);
        }
        private void ChooseShrineOption(int i)
        {
            Sound("ui_confirm");
            if (!shrineTravel)
            {
                if (i == 0 && destinations.Count > 0) { shrineTravel = true; shrineIndex = 0; }
                else CloseShrineMenu();
                return;
            }
            if (i >= destinations.Count) { shrineTravel = false; shrineIndex = 0; return; }
            var d = destinations[i]; ShrineMenuOpen = false; menuShrine = null; Time.timeScale = 1;
            if (WorldSession.Instance.TravelTo(d.region, d.checkpoint, out string error)) SaveSystem.Notify("API MEMBAWAMU", d.title, true, 4);
            else SaveSystem.Notify("PERJALANAN GAGAL", error, false, 4);
        }

        private void DrawShrineMenu(float w, float h)
        {
            K.Fill(new Rect(0, 0, w, h), new Color(0, 0, 0, .55f));
            EdgeVignette(w, h, new Color(.35f, .12f, 0, 1), .5f);
            float pw = 520, x = (w - pw) / 2, y = h * .36f;
            K.Draw(new Rect(w / 2 - 160, y - 70, 320, 160), K.Glow, new Color(1, .5f, .15f, .25f));
            var banner = new Rect(w / 2 - 190, y - 12, 380, 50); Panel(banner, "header_banner", 20);
            K.Draw(new Rect(w / 2 - 16, y - 58, 32, 32), Art("fire"), new Color(1, .72f, .42f, .95f));
            K.Shadowed(new Rect(0, y - 6, w, 40), "EMBER SHRINE", K.Style(K.DisplayBold, 30, K.Ember, TextAnchor.MiddleCenter, false), K.Ember);
            K.Shadowed(new Rect(0, y + 40, w, 24), menuShrine != null ? menuShrine.Region.Status.Title + " — " + SaveSystem.Pretty(menuShrine.CheckpointId) : "", K.Style(K.Italic, 18, K.Bone, TextAnchor.MiddleCenter, false), new Color(.85f, .8f, .7f, .85f));
            Divider(w / 2 - 170, y + 72, 340, .9f);
            var labels = new List<string>();
            if (!shrineTravel)
            {
                labels.Add(destinations.Count > 0 ? "Pindah ke shrine lain" : "Pindah  (belum ada shrine lain yang tersambung)");
                labels.Add("Bangkit dan lanjutkan");
            }
            else { foreach (var d in destinations) labels.Add(d.title); labels.Add("Kembali"); }
            var style = K.Style(K.TextBold, 22, K.Bone, TextAnchor.MiddleCenter, false);
            for (int i = 0; i < labels.Count; i++)
            {
                var r = new Rect(x, y + 84 + i * 48, pw, 42); bool sel = i == shrineIndex;
                if (r.Contains(Event.current.mousePosition) && Event.current.type == EventType.MouseMove && shrineIndex != i) { shrineIndex = i; Sound("ui_hover"); }
                if (sel) { K.TextStrip(r, 1); K.Draw(new Rect(r.x + 40, r.center.y - 6, 12, 12), K.Diamond, K.Ember); }
                K.Shadowed(r, labels[i], style, sel ? K.Bone : new Color(.7f, .66f, .6f, .8f));
                if (GUI.Button(r, GUIContent.none, GUIStyle.none)) ChooseShrineOption(i);
            }
            string foot = "Nyawa dan ramuan dipulihkan  ·  musuh yang tumbang telah bangkit  ·  " + ShrineNetwork.Count + " shrine tersambung";
            K.Shadowed(new Rect(0, y + 100 + labels.Count * 48, w, 22), foot, K.Style(K.Text, 15, K.Bone, TextAnchor.MiddleCenter, false), new Color(.75f, .7f, .62f, .75f));
        }

        // ---------------------------------------------------------------- combat overlays
        private bool perilousHooked; private float perilousSoundAt = -9; private EnemyState lastBossState;
        private void HookPerilous()
        {
            if (perilousHooked) return; perilousHooked = true;
            EnemyBrain.OnPerilous += h => { if (this != null && h != null && player != null && Vector3.Distance(h.transform.position, player.transform.position) < 14) PerilousCue(); };
        }
        private void PerilousCue()
        {
            if (Time.unscaledTime - perilousSoundAt < .4f) return;
            perilousSoundAt = Time.unscaledTime; OneShot("broken", .32f, .62f);
        }

        private static void Glyph(float x, float y, float size, float a)
        {
            float pulse = 1 + .12f * Mathf.Sin(Time.unscaledTime * 18);
            K.Draw(new Rect(x - size * 1.3f * pulse, y - size * 1.3f * pulse, size * 2.6f * pulse, size * 2.6f * pulse), K.Glow, new Color(1, .1f, .05f, .75f * a));
            K.Draw(new Rect(x - size * .62f, y - size * .62f, size * 1.24f, size * 1.24f), K.DiamondFrame, new Color(1, .25f, .15f, a));
            K.Draw(new Rect(x - size * .36f, y - size * .36f, size * .72f, size * .72f), K.Diamond, new Color(.95f, .12f, .08f, a));
        }

        // Top of the visible mesh, so markers sit just above heads of any model height.
        private static Vector3 HeadTop(Transform t)
        {
            float top = t.position.y + 1.8f; bool any = false;
            foreach (var r in t.GetComponentsInChildren<Renderer>())
            {
                if (!(r is SkinnedMeshRenderer || r is MeshRenderer) || !r.enabled) continue;
                top = any ? Mathf.Max(top, r.bounds.max.y) : r.bounds.max.y; any = true;
            }
            return new Vector3(t.position.x, top, t.position.z);
        }
        private void DrawCombatOverlays(float w, float h)
        {
            HookPerilous();
            var camera = Camera.main; if (camera == null) return;
            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            bool ScreenAt(Vector3 world, out float sx, out float sy)
            {
                Vector3 s = camera.WorldToScreenPoint(world); sx = s.x / scale; sy = (Screen.height - s.y) / scale; return s.z > 0;
            }
            // Perilous glyph over telegraphing foes.
            foreach (var foe in foes)
            {
                if (foe == null || !foe.TryGetComponent<EnemyBrain>(out var brain) || !brain.Perilous || brain.State != EnemyState.Windup) continue;
                if (Vector3.Distance(foe.transform.position, player.transform.position) > 16) continue;
                if (ScreenAt(HeadTop(foe.transform) + Vector3.up * .45f, out float x, out float y)) Glyph(x, y, 22, 1);
            }
            var boss = PresentedBoss;
            if (boss != null && boss.Engaged && !boss.Health.IsDead)
            {
                bool perilous = boss.State == EnemyState.Windup && !boss.CurrentStrike.parryable;
                if (perilous && lastBossState != EnemyState.Windup) PerilousCue();
                lastBossState = boss.State;
                if (perilous && ScreenAt(HeadTop(boss.transform) + Vector3.up * .6f, out float x, out float y)) Glyph(x, y, 30, 1);
            }
            // Lock-on reticle.
            var locked = LockOnSystem.Current;
            if (locked != null && !locked.IsDead && ScreenAt(locked.transform.position + Vector3.up * 1.15f, out float lx, out float ly))
            {
                float s = 9 + 1.5f * Mathf.Sin(Time.unscaledTime * 4);
                K.Draw(new Rect(lx - s * 1.6f, ly - s * 1.6f, s * 3.2f, s * 3.2f), K.Glow, new Color(1, .9f, .7f, .35f));
                K.Draw(new Rect(lx - 5, ly - 5, 10, 10), K.Diamond, new Color(1, .95f, .85f, .95f));
            }
            // Lost echoes marker (screen-edge clamped when off view).
            var lost = LostEchoes.Instance;
            if (lost != null && lost.StainAmount > 0)
            {
                Vector3 p = lost.StainPosition + Vector3.up * .8f; float d = Vector3.Distance(p, player.transform.position);
                if (d < 60)
                {
                    Vector3 s = camera.WorldToScreenPoint(p); float sx = s.x / scale, sy = (Screen.height - s.y) / scale;
                    if (s.z < 0) { sx = w - sx; sy = h - 40; }
                    sx = Mathf.Clamp(sx, 40, w - 40); sy = Mathf.Clamp(sy, 90, h - 150);
                    K.Draw(new Rect(sx - 14, sy - 14, 28, 28), K.Glow, new Color(1, .4f, .2f, .55f));
                    K.Draw(new Rect(sx - 5, sy - 5, 10, 10), K.Diamond, new Color(1, .5f, .3f, .9f));
                    K.Shadowed(new Rect(sx - 80, sy + 8, 160, 18), lost.StainAmount + " EXP  ·  " + Mathf.RoundToInt(d) + " m", K.Style(K.Text, 13, K.Bone, TextAnchor.MiddleCenter, false), new Color(1, .7f, .55f, .85f));
                }
            }
            // Ember Flare quick slot (left of the potion diamond).
            if (player.TryGetComponent<EmberSkill>(out var skill))
            {
                var r = new Rect(170, h - 176, 62, 62); bool ready = skill.Ready;
                K.Slot(r, null, null, hudCount, ready ? 1 : .45f);
                float cd = skill.CooldownRemaining / EmberSkill.Cooldown;
                K.Draw(new Rect(r.center.x - 15, r.center.y - 15, 30, 30), K.Glow, new Color(1, .5f, .15f, ready ? .9f : .3f));
                K.Draw(new Rect(r.center.x - 6, r.center.y - 6, 12, 12), K.Diamond, new Color(1, .65f, .3f, ready ? 1 : .4f));
                if (cd > 0) K.Shadowed(new Rect(r.x, r.y, r.width, r.height), Mathf.CeilToInt(skill.CooldownRemaining).ToString(), hudCount, K.Bone);
                K.Shadowed(new Rect(238, h - 166, 200, 18), "Ember Flare  [" + Hint("G", "D-pad Atas", "D-pad Atas") + "]", K.Style(K.Text, 13, K.Ember, TextAnchor.MiddleLeft, false), new Color(K.Ember.r, K.Ember.g, K.Ember.b, ready ? 1 : .55f));
                K.Shadowed(new Rect(238, h - 150, 200, 16), EmberSkill.Cost + " Echo", K.Style(K.Text, 12, K.Echo, TextAnchor.MiddleLeft, false), new Color(K.Echo.r, K.Echo.g, K.Echo.b, .7f));
            }
        }

        // ---------------------------------------------------------------- ending epilogue
        private float epilogueStart = -1, epilogueSkip; private int epilogueCompletion = -1;
        private string[] epilogueLines;
        private const float LineSeconds = 5.2f, TitleSeconds = 4.5f, CreditSeconds = 16f;
        private static readonly string[] CreditLines =
        {
            "THE HOLLOW BELOW", "", "Penjelajahan ke kedalaman bergaya souls-like", "", "Desain · Kode · Dunia", "V0ITS", "",
            "Tekstur — ambientCG (CC0)", "Audio — Kenney, kontributor OpenGameArt (CC0)", "Musik — Juhani Junkala (CC0)",
            "Fon — Cinzel, Cormorant Garamond (SIL OFL)", "Model — Quaternius, KayKit, Kenney (CC0)", "", "Terima kasih telah mengingat.",
        };
        private float EpilogueLength => TitleSeconds + (epilogueLines != null ? epilogueLines.Length : 0) * LineSeconds + CreditSeconds;
        private float EpilogueTime => epilogueStart < 0 ? 0 : Time.unscaledTime - epilogueStart + epilogueSkip;
        public bool EpiloguePlaying(Stage05Progress finale)
        {
            if (finale == null || !finale.IsComplete || !worldMode) return false;
            if (epilogueCompletion != finale.CompletionCount)
            {
                epilogueCompletion = finale.CompletionCount; epilogueStart = Time.unscaledTime; epilogueSkip = 0;
                var lines = new List<string>();
                foreach (var part in finale.EndingText.Split(new[] { ". " }, System.StringSplitOptions.RemoveEmptyEntries)) lines.Add(part.TrimEnd('.') + ".");
                lines.Add(KeeperQuest.Stage >= 3 ? "Di suatu tempat di atas, sebuah patung yang dulunya lelaki bernama Aldren menghela napas panjang, lalu diam." : "Di belakangmu, lentera sang Keeper meredup tanpa jawaban.");
                epilogueLines = lines.ToArray();
            }
            return EpilogueTime < EpilogueLength;
        }
        private void AdvanceEpilogue()
        {
            float t = EpilogueTime;
            if (t < TitleSeconds) epilogueSkip += TitleSeconds - t;
            else if (t < EpilogueLength - CreditSeconds) epilogueSkip += LineSeconds - ((t - TitleSeconds) % LineSeconds);
            else epilogueSkip = EpilogueLength - (Time.unscaledTime - epilogueStart);
        }

        private void DrawEpilogue(float w, float h, Stage05Progress finale)
        {
            float t = EpilogueTime;
            K.Fill(new Rect(0, 0, w, h), new Color(0, 0, 0, Mathf.Clamp01(t / 1.6f)));
            bool seal = finale.Ending == HollowEnding.Seal;
            Color accent = seal ? new Color(.55f, .8f, 1f) : new Color(1f, .55f, .25f);
            if (t < TitleSeconds)
            {
                float a = Mathf.Clamp01((t - .8f) / 1.2f) * Mathf.Clamp01((TitleSeconds - t) / .8f);
                K.Draw(new Rect(w / 2 - 260, h / 2 - 130, 520, 260), K.Glow, new Color(accent.r, accent.g, accent.b, .18f * a));
                K.Shadowed(new Rect(0, h / 2 - 50, w, 60), Stage05Progress.EndingTitle(finale.Ending), K.Style(K.DisplayBold, 52, accent, TextAnchor.MiddleCenter, false), new Color(accent.r, accent.g, accent.b, a));
                K.Shadowed(new Rect(0, h / 2 + 16, w, 28), seal ? "Sumpah itu diperbarui oleh seseorang yang tak berutang apa pun padanya." : "Pintu terbuka, dan kegelapan mengikutinya menuju cahaya.", K.Style(K.Italic, 20, K.Bone, TextAnchor.MiddleCenter, false), new Color(.85f, .8f, .72f, a));
                return;
            }
            float lt = t - TitleSeconds;
            if (lt < epilogueLines.Length * LineSeconds)
            {
                int i = Mathf.Min(epilogueLines.Length - 1, (int)(lt / LineSeconds)); float local = lt - i * LineSeconds;
                float a = Mathf.Clamp01(local / 1f) * Mathf.Clamp01((LineSeconds - local) / .9f);
                var style = K.Style(K.Italic, 26, K.Bone, TextAnchor.MiddleCenter);
                K.Shadowed(new Rect(w * .16f, h / 2 - 70, w * .68f, 140), epilogueLines[i], style, new Color(.9f, .86f, .78f, a));
                K.Shadowed(new Rect(0, h - 48, w, 20), "[" + Hint("Enter", "Cross", "South") + "]  lanjutkan", K.Style(K.Text, 14, K.Bone, TextAnchor.MiddleCenter, false), new Color(.6f, .58f, .52f, .5f));
                return;
            }
            float ct = lt - epilogueLines.Length * LineSeconds, rowH = 34, total = CreditLines.Length * rowH;
            float offset = h + 20 - (ct / CreditSeconds) * (h + total + 40);
            for (int i = 0; i < CreditLines.Length; i++)
            {
                float y = offset + i * rowH; if (y < -rowH || y > h) continue;
                bool head = i == 0 || CreditLines[i] == "V0ITS";
                K.Shadowed(new Rect(0, y, w, rowH), CreditLines[i], head ? K.Style(K.DisplayBold, i == 0 ? 34 : 22, K.Ember, TextAnchor.MiddleCenter, false) : K.Style(K.Text, 19, K.Bone, TextAnchor.MiddleCenter, false), head ? K.Ember : new Color(.82f, .78f, .7f, .9f));
            }
        }
    }
}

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

        private bool shrineSaved; private string shrineSaveError; private float shrineOpenedAt;
        public void OpenShrineMenu(SaveShrine shrine) => OpenShrineMenu(shrine, true, null);
        public void OpenShrineMenu(SaveShrine shrine, bool saved, string saveError)
        {
            if (!worldMode || WorldSession.Instance == null || health.IsDead) return;
            menuShrine = shrine; ShrineMenuOpen = true; shrineTravel = false; shrineIndex = 0; shrineNavHeld = true;
            shrineSaved = saved; shrineSaveError = saveError; shrineOpenedAt = Time.unscaledTime;
            destinations.Clear();
            foreach (var d in WorldSession.Instance.AttunedShrines())
                if (!(shrine != null && d.region == shrine.Region.Id && d.checkpoint == shrine.CheckpointId)) destinations.Add(d);
            player.SuppressActionsThisFrame(); Time.timeScale = 0;
            Sound(saved ? "ui_success_var_1" : "ui_error");
        }
        private void CloseShrineMenu() { ShrineMenuOpen = false; menuShrine = null; player.SuppressActionsThisFrame(); Time.timeScale = 1; }
        // Main page: 0 = continue (default), 1 = travel (only selectable when another shrine is attuned).
        private int ShrineOptionCount => shrineTravel ? destinations.Count + 1 : 2;
        private bool ShrineOptionEnabled(int i) => shrineTravel || i == 0 || destinations.Count > 0;

        private void UpdateShrineMenu()
        {
            if (health.IsDead) { CloseShrineMenu(); return; }
            var actions = player.GetComponent<UnityEngine.InputSystem.PlayerInput>().actions;
            Vector2 nav = actions.FindAction("UI/Navigate", true).ReadValue<Vector2>();
            bool held = Mathf.Abs(nav.y) > .5f;
            if (held && !shrineNavHeld)
            {
                int step = nav.y < 0 ? 1 : -1, next = shrineIndex;
                for (int k = 0; k < ShrineOptionCount; k++) { next = (next + step + ShrineOptionCount) % ShrineOptionCount; if (ShrineOptionEnabled(next)) break; }
                if (next != shrineIndex) { shrineIndex = next; Sound("ui_select_move"); }
            }
            shrineNavHeld = held;
            if (input.Pressed("UI/Cancel") || input.Pressed("UI/Pause")) { Sound("ui_cancel"); if (shrineTravel) { shrineTravel = false; shrineIndex = 1; } else CloseShrineMenu(); return; }
            bool interact = Time.unscaledTime - shrineOpenedAt > .3f && input.Pressed("Gameplay/Interact");
            if (input.Pressed("UI/Submit") || interact) ChooseShrineOption(shrineIndex);
        }
        private void ChooseShrineOption(int i)
        {
            if (!ShrineOptionEnabled(i)) { Sound("ui_error"); return; }
            Sound("ui_confirm");
            if (!shrineTravel)
            {
                if (i == 1) { shrineTravel = true; shrineIndex = 0; }
                else CloseShrineMenu();
                return;
            }
            if (i >= destinations.Count) { shrineTravel = false; shrineIndex = 1; return; }
            var d = destinations[i]; ShrineMenuOpen = false; menuShrine = null; Time.timeScale = 1;
            if (WorldSession.Instance.TravelTo(d.region, d.checkpoint, out string error)) SaveSystem.Notify("API MEMBAWAMU", d.title, true, 4);
            else SaveSystem.Notify("PERJALANAN GAGAL", error, false, 4);
        }

        // One framed panel owns the screen: where you are, whether the game was saved, what resting did, and two clear choices.
        private void DrawShrineMenu(float w, float h)
        {
            float open = Mathf.Clamp01((Time.unscaledTime - shrineOpenedAt) / .3f);
            K.Fill(new Rect(0, 0, w, h), new Color(0, 0, 0, .72f * open));
            EdgeVignette(w, h, new Color(.35f, .12f, 0, 1), .55f * open);
            var labels = new List<string>();
            if (!shrineTravel)
            {
                labels.Add("Lanjutkan perjalanan");
                labels.Add(destinations.Count > 0 ? "Pindah ke shrine lain  (" + destinations.Count + ")" : "Pindah ke shrine lain  —  belum ada yang tersambung");
            }
            else { foreach (var d in destinations) labels.Add(d.title); labels.Add("Kembali"); }
            const float pw = 600; float ph = 226 + labels.Count * 50;
            var panel = new Rect((w - pw) / 2, Mathf.Max(24, (h - ph) / 2), pw, ph);
            K.Draw(new Rect(w / 2 - 200, panel.y - 70, 400, 180), K.Glow, new Color(1, .5f, .15f, .22f * open));
            K.Fill(panel, new Color(.06f, .045f, .035f, .95f * open));
            var ember = new Color(K.Ember.r, K.Ember.g, K.Ember.b, open);
            K.Fill(new Rect(panel.x, panel.y, pw, 2), ember); K.Fill(new Rect(panel.x, panel.yMax - 2, pw, 2), new Color(ember.r, ember.g, ember.b, .55f * open));
            foreach (var c in new[] { new Vector2(panel.x, panel.y), new Vector2(panel.xMax, panel.y), new Vector2(panel.x, panel.yMax), new Vector2(panel.xMax, panel.yMax) })
                K.Draw(new Rect(c.x - 7, c.y - 7, 14, 14), K.Diamond, ember);

            float y = panel.y + 18;
            K.Draw(new Rect(w / 2 - 16, y, 32, 32), Art("fire"), new Color(1, .72f, .42f, .95f * open));
            K.Shadowed(new Rect(panel.x, y + 34, pw, 38), shrineTravel ? "PINDAH KE SHRINE" : "EMBER SHRINE", K.Style(K.DisplayBold, 30, K.Ember, TextAnchor.MiddleCenter, false), ember);
            K.Shadowed(new Rect(panel.x, y + 72, pw, 24), menuShrine != null ? menuShrine.Region.Status.Title + " — " + SaveSystem.Pretty(menuShrine.CheckpointId) : "", K.Style(K.Italic, 18, K.Bone, TextAnchor.MiddleCenter, false), new Color(.88f, .83f, .74f, .9f * open));
            // Save status line with an icon: green-gold check when written, red warning when the write failed.
            var status = new Rect(panel.x + 40, y + 104, pw - 80, 34);
            K.Fill(status, shrineSaved ? new Color(.16f, .12f, .05f, .9f * open) : new Color(.25f, .06f, .05f, .9f * open));
            string st = shrineSaved ? "Progres tersimpan  ·  Slot " + (SaveSystem.ActiveSlot + 1) + "  ·  " + System.DateTime.Now.ToString("HH:mm") : "Gagal menyimpan: " + shrineSaveError;
            K.Draw(new Rect(status.x + 12, status.y + 7, 20, 20), Art(shrineSaved ? "check" : "warning"), shrineSaved ? new Color(1, .85f, .5f, open) : new Color(1, .5f, .4f, open));
            K.Shadowed(new Rect(status.x + 42, status.y, status.width - 50, status.height), st, K.Style(K.TextBold, 17, K.Bone, TextAnchor.MiddleLeft, false), new Color(.96f, .92f, .84f, open));
            K.Shadowed(new Rect(panel.x, y + 144, pw, 22), "Nyawa dan ramuan pulih  ·  musuh yang tumbang bangkit kembali  ·  " + ShrineNetwork.Count + " shrine tersambung", K.Style(K.Text, 14, K.Bone, TextAnchor.MiddleCenter, false), new Color(.78f, .73f, .65f, .8f * open));
            Divider(w / 2 - 200, y + 178, 400, .8f * open);

            var style = K.Style(K.TextBold, 21, K.Bone, TextAnchor.MiddleCenter, false);
            for (int i = 0; i < labels.Count; i++)
            {
                var r = new Rect(panel.x + 50, y + 192 + i * 50, pw - 100, 42); bool sel = i == shrineIndex, enabled = ShrineOptionEnabled(i);
                if (enabled && r.Contains(Event.current.mousePosition) && Event.current.type == EventType.MouseMove && shrineIndex != i) { shrineIndex = i; Sound("ui_hover"); }
                if (sel) { K.TextStrip(r, open); K.Draw(new Rect(r.x + 24, r.center.y - 6, 12, 12), K.Diamond, ember); K.Draw(new Rect(r.xMax - 36, r.center.y - 6, 12, 12), K.Diamond, ember); }
                Color c = !enabled ? new Color(.5f, .47f, .43f, .6f * open) : sel ? new Color(K.Bone.r, K.Bone.g, K.Bone.b, open) : new Color(.72f, .68f, .62f, .85f * open);
                K.Shadowed(r, labels[i], enabled ? style : K.Style(K.Text, 17, K.Bone, TextAnchor.MiddleCenter, false), c);
                if (GUI.Button(r, GUIContent.none, GUIStyle.none)) ChooseShrineOption(i);
            }
            string keys = Hint("W/S atau ↑/↓ pilih   ·   Enter / E konfirmasi   ·   Esc tutup", "D-pad pilih   ·   Cross konfirmasi   ·   Circle tutup", "D-pad pilih   ·   A konfirmasi   ·   B tutup");
            K.Shadowed(new Rect(panel.x, panel.yMax + 12, pw, 22), keys, K.Style(K.Text, 15, K.Bone, TextAnchor.MiddleCenter, false), new Color(.82f, .78f, .7f, .8f * open));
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
        private const float LineSeconds = 5.2f, TitleSeconds = 4.5f, CreditSeconds = 18f, SummarySeconds = 8f;
        private AudioSource endingAudio;
        private static readonly string[] CreditLines =
        {
            "THE HOLLOW BELOW", "", "Penjelajahan ke kedalaman bergaya souls-like", "", "Desain · Kode · Dunia", "Tim Last Dance", "",
            "Tekstur — ambientCG (CC0)", "Audio — Kenney, kontributor OpenGameArt (CC0)", "Musik — Juhani Junkala (CC0)", "Musik ending — Tim Last Dance (orisinal)",
            "Fon — Cinzel, Cormorant Garamond (SIL OFL)", "Model — Quaternius, KayKit, Kenney (CC0)", "", "Terima kasih telah mengingat.",
        };
        private float EpilogueLength => TitleSeconds + (epilogueLines != null ? epilogueLines.Length : 0) * LineSeconds + CreditSeconds + SummarySeconds;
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
                StartEndingMusic();
            }
            return EpilogueTime < EpilogueLength;
        }
        private void AdvanceEpilogue()
        {
            float t = EpilogueTime;
            if (t < TitleSeconds) epilogueSkip += TitleSeconds - t;
            else if (t < EpilogueLength - CreditSeconds - SummarySeconds) epilogueSkip += LineSeconds - ((t - TitleSeconds) % LineSeconds);
            else if (t < EpilogueLength - SummarySeconds) epilogueSkip += EpilogueLength - SummarySeconds - t;
            else epilogueSkip = EpilogueLength - (Time.unscaledTime - epilogueStart);
        }

        // The ending theme (original, Resources/HollowAudio/music_ending) starts with the epilogue and plays through it.
        private void StartEndingMusic()
        {
            if (endingAudio == null) { endingAudio = gameObject.AddComponent<AudioSource>(); endingAudio.playOnAwake = false; endingAudio.loop = false; endingAudio.spatialBlend = 0; endingAudio.ignoreListenerPause = true; endingAudio.priority = 0; }
            endingAudio.clip = Resources.Load<AudioClip>("HollowAudio/music_ending");
            if (endingAudio.clip == null) return;
            endingAudio.volume = 0; endingAudio.time = 0; endingAudio.Play();
        }

        // Epilogue over the frozen, darkened world: memory motes rise in the ending's colour between letterbox bars, the
        // ending title, Ethan's closing lines, the credits, then a journey summary.
        private void DrawEpilogue(float w, float h, Stage05Progress finale)
        {
            float t = EpilogueTime;
            bool seal = finale.Ending == HollowEnding.Seal;
            Color accent = seal ? new Color(.55f, .8f, 1f) : new Color(1f, .6f, .28f);
            if (endingAudio != null && endingAudio.clip != null && Event.current.type == EventType.Repaint)
                endingAudio.volume = .55f * PresentationSettings.Music * Mathf.Clamp01((Time.unscaledTime - epilogueStart) / 3f) * Mathf.Clamp01((EpilogueLength - t) / 3f + .35f);

            float veil = Mathf.Clamp01(t / 2f);
            K.Fill(new Rect(0, 0, w, h), new Color(0, 0, 0, .93f * veil));
            EdgeVignette(w, h, Color.black, .7f * veil);
            // A shaft of light from above in the ending's colour.
            K.Draw(new Rect(w / 2 - 380, -260, 760, 640), K.Glow, new Color(accent.r, accent.g, accent.b, .13f * veil));
            // Rising memory motes (deterministic per index; drawn in unscaled time while the world is frozen).
            float now = Time.unscaledTime - epilogueStart;
            for (int i = 0; i < 46; i++)
            {
                float hx = Mathf.Repeat(Mathf.Sin(i * 12.9898f) * 43758.55f, 1), hs = Mathf.Repeat(Mathf.Sin(i * 78.233f) * 12345.67f, 1);
                float speed = 14 + hs * 26, size = 3 + hs * 7;
                float y = h + 30 - Mathf.Repeat(now * speed + hx * (h + 60), h + 60);
                float x = hx * w + Mathf.Sin(now * (.2f + hs * .3f) + i) * 22;
                float twinkle = .45f + .55f * Mathf.Abs(Mathf.Sin(now * (.8f + hs) + i * 1.7f));
                Dot(new Vector2(x, y), size * 3.2f, new Color(accent.r, accent.g, accent.b, .55f * twinkle * veil));
            }
            float bars = 64 * Mathf.SmoothStep(0, 1, Mathf.Clamp01(t / 1.5f));
            K.Fill(new Rect(0, 0, w, bars), Color.black); K.Fill(new Rect(0, h - bars, w, bars), Color.black);

            var rule = new Color(accent.r, accent.g, accent.b, .7f);
            if (t < TitleSeconds)
            {
                float a = Mathf.Clamp01((t - .8f) / 1.2f) * Mathf.Clamp01((TitleSeconds - t) / .8f);
                float span = 280 * Mathf.SmoothStep(0, 1, Mathf.Clamp01((t - .6f) / 1.6f));
                K.Draw(new Rect(w / 2 - 260, h / 2 - 130, 520, 260), K.Glow, new Color(accent.r, accent.g, accent.b, .2f * a));
                K.Shadowed(new Rect(0, h / 2 - 92, w, 22), "AKHIR PERJALANAN", K.Style(K.DisplayBold, 16, accent, TextAnchor.MiddleCenter, false), new Color(accent.r, accent.g, accent.b, .9f * a));
                K.Draw(new Rect(w / 2 - span, h / 2 - 60, span * 2, 1), K.Strip, new Color(rule.r, rule.g, rule.b, rule.a * a));
                K.Shadowed(new Rect(0, h / 2 - 52, w, 62), Stage05Progress.EndingTitle(finale.Ending), K.Style(K.DisplayBold, 52, accent, TextAnchor.MiddleCenter, false), new Color(accent.r, accent.g, accent.b, a));
                K.Draw(new Rect(w / 2 - span, h / 2 + 14, span * 2, 1), K.Strip, new Color(rule.r, rule.g, rule.b, rule.a * a));
                K.Shadowed(new Rect(0, h / 2 + 24, w, 28), seal ? "Sumpah itu diperbarui oleh seseorang yang tak berutang apa pun padanya." : "Pintu terbuka, dan kegelapan mengikutinya menuju cahaya.", K.Style(K.Italic, 20, K.Bone, TextAnchor.MiddleCenter, false), new Color(.88f, .84f, .76f, a));
                return;
            }
            float lt = t - TitleSeconds;
            if (lt < epilogueLines.Length * LineSeconds)
            {
                int i = Mathf.Min(epilogueLines.Length - 1, (int)(lt / LineSeconds)); float local = lt - i * LineSeconds;
                float a = Mathf.Clamp01(local / 1f) * Mathf.Clamp01((LineSeconds - local) / .9f);
                float drift = (1 - Mathf.SmoothStep(0, 1, Mathf.Clamp01(local / 1.4f))) * 8;
                var style = K.Style(K.Italic, 27, K.Bone, TextAnchor.MiddleCenter);
                K.Shadowed(new Rect(w * .16f, h / 2 - 70 + drift, w * .68f, 140), epilogueLines[i], style, new Color(.93f, .89f, .8f, a));
                // Progress pips: one per line.
                for (int k = 0; k < epilogueLines.Length; k++)
                    K.Draw(new Rect(w / 2 - epilogueLines.Length * 9 + k * 18, h - bars - 26, 8, 8), K.Diamond, new Color(accent.r, accent.g, accent.b, k == i ? .9f : k < i ? .45f : .18f));
                K.Shadowed(new Rect(0, h - bars + 20, w, 20), "[" + Hint("Enter", "Cross", "A") + "]  lanjutkan", K.Style(K.Text, 14, K.Bone, TextAnchor.MiddleCenter, false), new Color(.6f, .58f, .52f, .6f));
                return;
            }
            float ct = lt - epilogueLines.Length * LineSeconds;
            if (ct < CreditSeconds)
            {
                float rowH = 36, total = CreditLines.Length * rowH;
                float offset = h + 20 - (ct / CreditSeconds) * (h + total + 40);
                for (int i = 0; i < CreditLines.Length; i++)
                {
                    float y = offset + i * rowH; if (y < bars - rowH || y > h - bars) continue;
                    // Fade near the letterbox edges.
                    float edge = Mathf.Clamp01(Mathf.Min(y - bars, h - bars - y - rowH) / 70f);
                    bool head = i == 0 || CreditLines[i] == "Tim Last Dance";
                    var style = head ? K.Style(K.DisplayBold, i == 0 ? 36 : 26, K.Ember, TextAnchor.MiddleCenter, false) : K.Style(K.Text, 19, K.Bone, TextAnchor.MiddleCenter, false);
                    Color c = head ? new Color(accent.r, accent.g, accent.b, edge) : new Color(.84f, .8f, .72f, .92f * edge);
                    K.Shadowed(new Rect(0, y, w, rowH), CreditLines[i], style, c);
                }
                return;
            }
            // Journey summary: what this playthrough was.
            float st = ct - CreditSeconds, sa = Mathf.Clamp01(st / 1.2f) * Mathf.Clamp01((SummarySeconds - st) / 1.2f);
            K.Shadowed(new Rect(0, h / 2 - 150, w, 70), "TAMAT", K.Style(K.DisplayBold, 64, accent, TextAnchor.MiddleCenter, false), new Color(accent.r, accent.g, accent.b, sa));
            K.Shadowed(new Rect(0, h / 2 - 78, w, 26), Stage05Progress.EndingTitle(finale.Ending), K.Style(K.Italic, 22, K.Bone, TextAnchor.MiddleCenter, false), new Color(.9f, .86f, .78f, sa));
            K.Draw(new Rect(w / 2 - 240, h / 2 - 40, 480, 1), K.Strip, new Color(rule.r, rule.g, rule.b, rule.a * sa));
            var session = WorldSession.Instance;
            var stats = new (string label, string value)[]
            {
                ("WAKTU MAIN", session != null ? SaveData.FormatPlaytime(session.Playtime) : "--:--:--"), ("MEMORI DIPULIHKAN", (memory != null ? memory.Count : 0).ToString()),
                ("NILAI KARAKTER", ValueCount().ToString()), ("LEVEL ETHAN", rpg != null ? rpg.Level.ToString() : "-"),
            };
            float cw = 190, x0 = w / 2 - cw * stats.Length / 2;
            for (int i = 0; i < stats.Length; i++)
            {
                K.Shadowed(new Rect(x0 + i * cw, h / 2 - 20, cw, 20), stats[i].label, K.Style(K.DisplayBold, 13, K.Ember, TextAnchor.MiddleCenter, false), new Color(accent.r, accent.g, accent.b, .85f * sa));
                K.Shadowed(new Rect(x0 + i * cw, h / 2 + 2, cw, 36), stats[i].value, K.Style(K.Display, 28, K.Bone, TextAnchor.MiddleCenter, false), new Color(.95f, .92f, .86f, sa));
            }
            K.Shadowed(new Rect(0, h / 2 + 70, w, 28), "Terima kasih telah mengingat.", K.Style(K.Italic, 21, K.Bone, TextAnchor.MiddleCenter, false), new Color(.88f, .84f, .76f, sa));
        }
    }
}

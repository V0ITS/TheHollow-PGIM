using TheHollowBelow.Save;
using TheHollowBelow.World;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TheHollowBelow.UI
{
    // Pause menu: arc-list layout with a description strip and current location, plus settings,
    // controls and confirmation popups. Presentation partial of the existing HUD owner.
    public sealed partial class Stage01HUD
    {
        public enum PausePage { Main, Settings, Controls, Confirm }
        private enum PauseAction { Resume, Inventory, Retry, Load, Settings, Controls, Title, Quit }
        private static readonly string[] PauseLabels = { "Lanjutkan", "Inventaris & Jurnal", "Ulangi dari checkpoint", "Muat simpanan terakhir", "Pengaturan", "Kontrol", "Layar judul", "Keluar dari game" };
        private static readonly string[] PauseDescriptions =
        {
            "Kembali ke Hollow.",
            "Lihat perlengkapan, item, dan memori yang telah dipulihkan.",
            "Kembali ke api checkpoint terakhir yang kamu sentuh. Progres sejak saat itu akan hilang.",
            "Muat ulang simpanan terakhir di slot ini (Ember Shrine atau simpan otomatis).",
            "Atur volume utama, musik, dan efek.",
            "Tombol keyboard, mouse, dan kontroler.",
            "Tinggalkan perjalanan dan kembali ke layar judul.",
            "Tutup game."
        };
        public PausePage CurrentPausePage { get; private set; }
        public int PauseIndex { get; private set; }
        private PauseAction confirmAction;
        private int pageSelection;
        private float pauseRepeatAt;
        private bool pauseNavHeld;
        private Vector2 pauseMouse;
        private static Texture2D glow;
        private SaveData pauseSave;
        private GUIStyle menuItemStyle, locationStyle, shadowStyle;

        private static Texture2D Glow
        {
            get
            {
                if (glow != null) return glow;
                const int size = 64; glow = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
                for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + .5f, y + .5f), new Vector2(size / 2f, size / 2f)) / (size / 2f);
                    float a = Mathf.Clamp01(1 - d); a = a * a * (3 - 2 * a);
                    glow.SetPixel(x, y, new Color(1, 1, 1, a));
                }
                glow.Apply(); return glow;
            }
        }

        private bool PauseItemEnabled(int i)
        {
            if ((PauseAction)i == PauseAction.Load) return worldMode && WorldSession.Instance != null && pauseSave != null;
            if ((PauseAction)i == PauseAction.Inventory) return rpg != null;
            return true;
        }

        public void OpenPauseMenu()
        {
            CurrentPausePage = PausePage.Main; PauseIndex = 0; pageSelection = 0; pauseNavHeld = true; pauseSave = SaveSystem.Read(SaveSystem.ActiveSlot);
            SetPaused(true);
        }

        private void ClosePauseMenu() { CurrentPausePage = PausePage.Main; SetPaused(false); }

        private int PageRows => CurrentPausePage == PausePage.Main ? PauseLabels.Length : CurrentPausePage == PausePage.Settings ? 4 : CurrentPausePage == PausePage.Confirm ? 2 : 1;

        private void UpdatePauseMenu()
        {
            if (input.Pressed("UI/Pause") || input.Pressed("UI/Cancel"))
            {
                if (CurrentPausePage == PausePage.Main) ClosePauseMenu();
                else { CurrentPausePage = PausePage.Main; Sound("ui_cancel"); }
                return;
            }
            var navigation = player.GetComponent<PlayerInput>().actions.FindAction("UI/Navigate", true).ReadValue<Vector2>();
            bool held = navigation.sqrMagnitude > .3f;
            if (held && (!pauseNavHeld || Time.unscaledTime > pauseRepeatAt))
            {
                bool vertical = Mathf.Abs(navigation.y) >= Mathf.Abs(navigation.x);
                if (CurrentPausePage == PausePage.Confirm && !vertical) MovePause(navigation.x > 0 ? 1 : -1);
                else if (vertical) MovePause(navigation.y < 0 ? 1 : -1);
                else if (CurrentPausePage == PausePage.Settings) AdjustSetting(navigation.x > 0 ? 1 : -1);
                pauseRepeatAt = Time.unscaledTime + (pauseNavHeld ? .14f : .38f);
            }
            pauseNavHeld = held;
            if (input.Pressed("UI/Submit")) ActivatePause();
        }

        private void MovePause(int delta)
        {
            if (CurrentPausePage == PausePage.Main)
            {
                for (int step = 0; step < PauseLabels.Length; step++)
                {
                    PauseIndex = (PauseIndex + delta + PauseLabels.Length) % PauseLabels.Length;
                    if (PauseItemEnabled(PauseIndex)) break;
                }
            }
            else pageSelection = (pageSelection + delta + PageRows) % PageRows;
            Sound("ui_select_move");
        }

        private void AdjustSetting(int direction)
        {
            if (pageSelection > 2) return;
            float m = PresentationSettings.Master, u = PresentationSettings.Music, s = PresentationSettings.Sfx;
            if (pageSelection == 0) m += direction * .1f; else if (pageSelection == 1) u += direction * .1f; else s += direction * .1f;
            PresentationSettings.SetAudio(m, u, s); Sound("ui_scroll_tick");
        }

        private void ActivatePause()
        {
            if (CurrentPausePage == PausePage.Settings) { if (pageSelection == 3) { CurrentPausePage = PausePage.Main; Sound("ui_cancel"); } else AdjustSetting(1); return; }
            if (CurrentPausePage == PausePage.Controls) { CurrentPausePage = PausePage.Main; Sound("ui_cancel"); return; }
            if (CurrentPausePage == PausePage.Confirm) { if (pageSelection == 0) { Sound("ui_confirm"); Execute(confirmAction); } else { CurrentPausePage = PausePage.Main; Sound("ui_cancel"); } return; }
            if (!PauseItemEnabled(PauseIndex)) { Sound("ui_error"); return; }
            Sound("ui_confirm");
            var action = (PauseAction)PauseIndex;
            switch (action)
            {
                case PauseAction.Resume: ClosePauseMenu(); break;
                case PauseAction.Inventory: InventoryOpen = true; JournalOpen = false; navigationHeld = true; break;
                case PauseAction.Settings: CurrentPausePage = PausePage.Settings; pageSelection = 0; break;
                case PauseAction.Controls: CurrentPausePage = PausePage.Controls; pageSelection = 0; break;
                default: confirmAction = action; CurrentPausePage = PausePage.Confirm; pageSelection = 1; break;
            }
        }

        private void Execute(PauseAction action)
        {
            string error = null;
            CurrentPausePage = PausePage.Main;
            switch (action)
            {
                case PauseAction.Retry: Restart(); return;
                case PauseAction.Load: if (!SaveSystem.BeginLoad(SaveSystem.ActiveSlot, out error)) SaveSystem.Notify("TIDAK DAPAT MEMUAT", error, false); return;
                case PauseAction.Title: if (!SaveSystem.ReturnToTitle(out error)) SaveSystem.Notify("TIDAK DAPAT KELUAR", error, false); return;
                case PauseAction.Quit:
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
#else
                    Application.Quit(0);
#endif
                    return;
            }
        }

        private string ConfirmText
        {
            get
            {
                switch (confirmAction)
                {
                    case PauseAction.Retry: return "Kembali ke checkpoint terakhir?\n\nSemua yang terjadi sejak kamu terakhir menyentuh api checkpoint akan dibatalkan.";
                    case PauseAction.Load:
                        var data = pauseSave;
                        return "Muat slot " + (SaveSystem.ActiveSlot + 1) + (data != null ? " — " + data.locationTitle + ", " + data.checkpointLabel + "\nDisimpan " + data.SavedAtLocal.ToString("dd MMM yyyy HH:mm", TheHollowBelow.UI.Lokal.Id) : "") +
                            "?\n\nProgres sejak simpanan itu akan hilang.";
                    case PauseAction.Title: return "Kembali ke layar judul?\n\nProgres sejak simpanan terakhir (api checkpoint atau Ember Shrine) akan hilang.";
                    default: return "Keluar dari game?\n\nProgres sejak simpanan terakhir (api checkpoint atau Ember Shrine) akan hilang.";
                }
            }
        }

        // ---- Drawing --------------------------------------------------------------------------

        private void PauseStyles()
        {
            if (menuItemStyle != null) return;
            menuItemStyle = new GUIStyle(bodyStyle) { font = HollowUIKit.Display, fontSize = 20, alignment = TextAnchor.MiddleLeft, padding = new RectOffset(26, 12, 0, 0) };
            locationStyle = new GUIStyle(bodyStyle) { font = HollowUIKit.DisplayBold, fontSize = 25, alignment = TextAnchor.UpperRight };
            shadowStyle = new GUIStyle(locationStyle); shadowStyle.normal.textColor = new Color(0, 0, 0, .8f);
        }

        private static readonly Color Ember = new Color(1f, .58f, .24f);
        private const float ArcRadius = 780, ArcCenterX = -350;
        private float ArcX(float y, float h, float radius = ArcRadius)
        { float dy = y - h * .5f; return ArcCenterX + Mathf.Sqrt(Mathf.Max(0, radius * radius - dy * dy)); }

        private void Dot(Vector2 center, float size, Color tint)
        { var old = GUI.color; GUI.color = tint; GUI.DrawTexture(new Rect(center.x - size / 2, center.y - size / 2, size, size), Glow); GUI.color = old; }

        private void ShadowText(Rect rect, string text, GUIStyle style, Color color)
        {
            var old = style.normal.textColor; style.normal.textColor = new Color(0, 0, 0, .85f * color.a);
            GUI.Label(new Rect(rect.x + 2, rect.y + 2, rect.width, rect.height), text, style);
            style.normal.textColor = color; GUI.Label(rect, text, style); style.normal.textColor = old;
        }

        private Rect PauseItemRect(int i, float h) { float y = 150 + i * 50; return new Rect(64, y, 360, 42); }

        // Left: the choices as a clean column. Right: a journey card (chapter, place, checkpoint, Ethan's state, last save).
        private void DrawPauseMenu(float w, float h)
        {
            PauseStyles();
            var e = Event.current; var mouse = e.mousePosition; bool mouseMoved = (mouse - pauseMouse).sqrMagnitude > 1; pauseMouse = mouse;
            HollowUIKit.Fill(new Rect(0, 0, w, h), new Color(.012f, .01f, .008f, .74f));
            EdgeVignette(w, h, new Color(0, 0, 0, 1), .65f);
            HollowUIKit.Draw(new Rect(-260, h * .5f - 420, 900, 840), HollowUIKit.Glow, new Color(1, .45f, .12f, .07f));
            HollowUIKit.Fill(new Rect(0, 0, 480, h), new Color(.03f, .022f, .016f, .55f));
            HollowUIKit.Fill(new Rect(480, 0, 1, h), new Color(Ember.r, Ember.g, Ember.b, .35f));

            HollowUIKit.Shadowed(new Rect(64, 46, 400, 20), "THE HOLLOW BELOW", HollowUIKit.Style(HollowUIKit.DisplayBold, 14, HollowUIKit.Ember, TextAnchor.MiddleLeft, false), new Color(Ember.r, Ember.g, Ember.b, .85f));
            HollowUIKit.Shadowed(new Rect(62, 66, 400, 52), "JEDA", HollowUIKit.Style(HollowUIKit.DisplayBold, 42, HollowUIKit.Bone, TextAnchor.MiddleLeft, false), Parchment);
            HollowUIKit.Draw(new Rect(64, 124, 220, 1), HollowUIKit.Strip, new Color(Ember.r, Ember.g, Ember.b, .7f));

            if (CurrentPausePage == PausePage.Main)
            {
                for (int i = 0; i < PauseLabels.Length; i++)
                {
                    var rect = PauseItemRect(i, h); bool enabled = PauseItemEnabled(i); bool selected = i == PauseIndex;
                    if (enabled && rect.Contains(mouse))
                    {
                        if (mouseMoved && PauseIndex != i) { PauseIndex = i; Sound("ui_hover"); }
                        if (e.type == EventType.MouseDown && e.button == 0) { PauseIndex = i; e.Use(); ActivatePause(); return; }
                    }
                    // Group break before the leave-the-journey actions.
                    if (i == 6) HollowUIKit.Fill(new Rect(rect.x + 24, rect.y - 5, 200, 1), new Color(.75f, .6f, .45f, .25f));
                    if (selected)
                    {
                        HollowUIKit.TextStrip(rect, 1);
                        HollowUIKit.Draw(new Rect(rect.x + 2, rect.center.y - 6, 12, 12), HollowUIKit.Diamond, HollowUIKit.Ember);
                        Dot(new Vector2(rect.x + 8, rect.center.y), 34, new Color(1, .55f, .2f, .45f));
                    }
                    var style = HollowUIKit.Style(selected ? HollowUIKit.DisplayBold : HollowUIKit.Display, 20, HollowUIKit.Bone, TextAnchor.MiddleLeft, false);
                    Color c = !enabled ? new Color(.45f, .43f, .4f, .8f) : selected ? new Color(1, .95f, .86f) : new Color(.8f, .76f, .68f, .9f);
                    HollowUIKit.Shadowed(new Rect(rect.x + 26, rect.y, rect.width - 30, rect.height), PauseLabels[i], style, c);
                }
                string description = PauseDescriptions[PauseIndex];
                var ds = HollowUIKit.Style(HollowUIKit.Italic, 17, HollowUIKit.Bone, TextAnchor.UpperLeft); ds.wordWrap = true;
                float top = PauseItemRect(PauseLabels.Length - 1, h).yMax + 22;
                HollowUIKit.Shadowed(new Rect(64, top, 380, 60), description, ds, new Color(.86f, .82f, .74f, .9f));
            }
            else DrawPausePage(w, h, mouse, mouseMoved, e);

            if (CurrentPausePage == PausePage.Main) DrawJourneyCard(w, h);
            ShadowText(new Rect(64, h - 42, 900, 24), Hint("W/S atau Panah  pilih     Enter  konfirmasi     Esc  kembali", "D-pad  pilih     Cross  konfirmasi     Circle  kembali", "D-pad  pilih     A  konfirmasi     B  kembali"), smallStyle, new Color(.72f, .69f, .63f));
        }

        private void DrawJourneyCard(float w, float h)
        {
            var session = WorldSession.Instance;
            var card = new Rect(w - 560, 120, 500, 400);
            HollowUIKit.Fill(card, new Color(.05f, .04f, .032f, .9f));
            HollowUIKit.Fill(new Rect(card.x, card.y, card.width, 2), new Color(Ember.r, Ember.g, Ember.b, .9f));
            HollowUIKit.Fill(new Rect(card.x, card.yMax - 1, card.width, 1), new Color(Ember.r, Ember.g, Ember.b, .4f));
            foreach (var c in new[] { new Vector2(card.x, card.y), new Vector2(card.xMax, card.y) })
                HollowUIKit.Draw(new Rect(c.x - 7, c.y - 6, 14, 14), HollowUIKit.Diamond, HollowUIKit.Ember);
            float x = card.x + 34, y = card.y + 26, cw = card.width - 68;
            int chapter = ChapterOf(Status);
            HollowUIKit.Shadowed(new Rect(x, y, cw, 20), chapter >= 0 ? ChapterNumber[chapter] : "PERJALANAN", HollowUIKit.Style(HollowUIKit.DisplayBold, 15, HollowUIKit.Ember, TextAnchor.MiddleLeft, false), HollowUIKit.Ember);
            HollowUIKit.Shadowed(new Rect(x, y + 22, cw, 40), Status.Title, HollowUIKit.Style(HollowUIKit.Display, 30, HollowUIKit.Bone, TextAnchor.MiddleLeft, false), Parchment);
            string objective = Status.ObjectiveText;
            if (!string.IsNullOrEmpty(objective))
                HollowUIKit.Shadowed(new Rect(x, y + 64, cw, 24), "Tujuan:  " + objective, HollowUIKit.Style(HollowUIKit.Italic, 18, HollowUIKit.Bone, TextAnchor.MiddleLeft, false), new Color(.9f, .85f, .76f, .95f));
            string checkpoint = session != null && session.CheckpointId != null ? SaveSystem.Pretty(session.CheckpointId) : "—";
            HollowUIKit.Shadowed(new Rect(x, y + 90, cw, 22), "Api checkpoint terakhir:  " + checkpoint, HollowUIKit.Style(HollowUIKit.Text, 16, HollowUIKit.Bone, TextAnchor.MiddleLeft, false), new Color(.78f, .74f, .66f, .9f));
            Divider(x, y + 128, cw, .8f);

            // Ethan's state as four small columns.
            string played = session != null ? SaveData.FormatPlaytime(session.Playtime) : "--:--:--";
            var stats = new (string label, string value)[]
            {
                ("LEVEL", rpg.Level.ToString()), ("NYAWA", health.CurrentHP + " / " + health.MaxHP),
                ("MEMORI", (memory != null ? memory.Count : 0).ToString()), ("WAKTU", played),
            };
            float colW = cw / stats.Length;
            for (int i = 0; i < stats.Length; i++)
            {
                var r = new Rect(x + i * colW, y + 146, colW, 54);
                HollowUIKit.Shadowed(new Rect(r.x, r.y, r.width, 18), stats[i].label, HollowUIKit.Style(HollowUIKit.DisplayBold, 12, HollowUIKit.Ember, TextAnchor.MiddleLeft, false), new Color(Ember.r, Ember.g, Ember.b, .85f));
                HollowUIKit.Shadowed(new Rect(r.x, r.y + 20, r.width, 30), stats[i].value, HollowUIKit.Style(HollowUIKit.Display, 21, HollowUIKit.Bone, TextAnchor.MiddleLeft, false), Parchment);
            }
            HollowUIKit.Shadowed(new Rect(x, y + 206, cw, 22), "Senjata:  " + WeaponText + "     ·     Nilai karakter:  " + ValueCount(), HollowUIKit.Style(HollowUIKit.Text, 16, HollowUIKit.Bone, TextAnchor.MiddleLeft, false), new Color(.8f, .76f, .68f, .9f));
            Divider(x, y + 244, cw, .8f);

            var save = pauseSave;
            HollowUIKit.Shadowed(new Rect(x, y + 260, cw, 18), "SLOT " + (SaveSystem.ActiveSlot + 1), HollowUIKit.Style(HollowUIKit.DisplayBold, 12, HollowUIKit.Ember, TextAnchor.MiddleLeft, false), new Color(Ember.r, Ember.g, Ember.b, .85f));
            string saveLine = save == null ? "Belum ada simpanan di slot ini." :
                (save.autosave ? "Simpan otomatis  " : "Disimpan  ") + save.SavedAtLocal.ToString("dd MMM, HH:mm", TheHollowBelow.UI.Lokal.Id) + "\n" + save.locationTitle + " — " + save.checkpointLabel;
            var sl = HollowUIKit.Style(HollowUIKit.Text, 16, HollowUIKit.Bone, TextAnchor.UpperLeft); sl.wordWrap = true;
            HollowUIKit.Shadowed(new Rect(x, y + 280, cw, 46), saveLine, sl, new Color(.86f, .82f, .74f, .95f));
            HollowUIKit.Shadowed(new Rect(x, y + 330, cw, 20), "Progres tersimpan otomatis setiap kali menyentuh api checkpoint.", HollowUIKit.Style(HollowUIKit.Italic, 14, HollowUIKit.Bone, TextAnchor.MiddleLeft, false), new Color(.7f, .67f, .6f, .8f));
        }

        private void DrawPausePage(float w, float h, Vector2 mouse, bool mouseMoved, Event e)
        {
            bool controlsPage = CurrentPausePage == PausePage.Controls; float x = 470, y = controlsPage ? 96 : 120, width = Mathf.Min(720, w - 520), height = controlsPage ? 524 : 330;
            Panel(new Rect(x, y, width, height), "panel_ornate", 26);
            string title = CurrentPausePage == PausePage.Settings ? "PENGATURAN" : CurrentPausePage == PausePage.Controls ? "KONTROL" : PauseLabels[(int)confirmAction].ToUpperInvariant();
            Icon(new Rect(x + 32, y + 28, 32, 32), CurrentPausePage == PausePage.Settings ? "settings" : CurrentPausePage == PausePage.Controls ? "info" : "warning");
            Text(new Rect(x + 76, y + 26, width - 108, 36), title, titleStyle);
            Divider(x + 32, y + 70, width - 64, .9f);
            if (CurrentPausePage == PausePage.Controls)
            {
                var controls = new GUIStyle(smallStyle) { fontSize = 14, wordWrap = false };
                var keys = new GUIStyle(controls) { fontStyle = FontStyle.Bold }; keys.normal.textColor = new Color(.95f, .78f, .45f); var notes = new GUIStyle(controls) { wordWrap = true };
                MainMenuPresentation.DrawControls(new Rect(x + 32, y + 80, width - 64, height - 150), 18, (rc, tx, key) => Text(rc, tx, tx == MainMenuPresentation.ControlNotes ? notes : key ? keys : controls));
                PageButton(0, new Rect(x + 32, y + height - 62, 220, 40), "Kembali", mouse, mouseMoved, e);
                return;
            }
            if (CurrentPausePage == PausePage.Settings)
            {
                string[] labels = { "Volume utama", "Volume musik", "Volume efek / suasana", "Kembali" };
                float[] values = { PresentationSettings.Master, PresentationSettings.Music, PresentationSettings.Sfx };
                for (int i = 0; i < 4; i++)
                {
                    var row = new Rect(x + 32, y + 86 + i * 56, width - 64, 44);
                    PageButton(i, row, labels[i], mouse, mouseMoved, e);
                    if (i < 3)
                    {
                        var frame = new Rect(row.xMax - 262, row.y + 8, 200, 28);
                        var bar = new Rect(frame.x + 8, frame.y, frame.width - 16, frame.height);
                        Bar(frame, values[i], "bar_fill_ember", -1, true);
                        Text(new Rect(row.xMax - 60, row.y + 10, 56, 24), Mathf.RoundToInt(values[i] * 100) + "%", smallStyle);
                        if (e.type == EventType.MouseDown && e.button == 0 && new Rect(bar.x - 6, row.y, bar.width + 12, row.height).Contains(mouse))
                        {
                            pageSelection = i; float t = Mathf.Round(Mathf.Clamp01((mouse.x - bar.x) / bar.width) * 10) / 10;
                            PresentationSettings.SetAudio(i == 0 ? t : PresentationSettings.Master, i == 1 ? t : PresentationSettings.Music, i == 2 ? t : PresentationSettings.Sfx);
                            e.Use(); Sound("ui_scroll_tick");
                        }
                    }
                }
                return;
            }
            Text(new Rect(x + 32, y + 86, width - 64, 140), ConfirmText);
            PageButton(0, new Rect(x + 32, y + height - 70, (width - 84) / 2, 44), "Ya", mouse, mouseMoved, e);
            PageButton(1, new Rect(x + 52 + (width - 84) / 2, y + height - 70, (width - 84) / 2, 44), "Tidak", mouse, mouseMoved, e);
        }

        private void PageButton(int index, Rect rect, string label, Vector2 mouse, bool mouseMoved, Event e)
        {
            bool selected = pageSelection == index;
            if (rect.Contains(mouse))
            {
                if (mouseMoved && pageSelection != index) { pageSelection = index; Sound("ui_hover"); }
                if (e.type == EventType.MouseDown && e.button == 0 && !(CurrentPausePage == PausePage.Settings && index < 3 && mouse.x > rect.xMax - 260))
                { pageSelection = index; e.Use(); ActivatePause(); return; }
            }
            Fill(rect, selected ? new Color(.55f, .22f, .06f, .6f) : new Color(.06f, .05f, .045f, .7f));
            Fill(new Rect(rect.x, rect.y, 3, rect.height), selected ? Ember : new Color(.75f, .6f, .45f, .4f));
            ShadowText(new Rect(rect.x + 18, rect.y, rect.width - 20, rect.height), label, new GUIStyle(bodyStyle) { alignment = TextAnchor.MiddleLeft }, selected ? Color.white : Parchment);
        }

        private int ValueCount()
        {
            int n = 0; var seen = new System.Collections.Generic.HashSet<string>();
            for (int i = 0; memory != null && i < memory.Count; i++) { var e = memory.GetEcho(i); if (e != null && !string.IsNullOrEmpty(e.CharacterValue) && seen.Add(e.CharacterValue)) n++; }
            return n;
        }
        // Autosave indicator: a small turning ember and a word in the lower right, never over the play area.
        private void DrawAutosave(float w, float h)
        {
            float t = Time.unscaledTime - SaveSystem.LastAutosaveAt; if (t < 0 || t > 2.6f) return;
            float a = Mathf.Clamp01(t / .25f) * Mathf.Clamp01((2.6f - t) / .6f);
            bool failed = SaveSystem.LastAutosaveFailed;
            var c = new Vector2(w - 46, h - 44);
            for (int i = 0; i < 8; i++)
            {
                float ang = Time.unscaledTime * 5f + i * Mathf.PI / 4; float k = (i + 1) / 8f;
                Dot(c + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * 11, 7 * k + 2, new Color(1, failed ? .3f : .6f, .25f, a * k));
            }
            var style = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleRight, fontSize = 15 };
            ShadowText(new Rect(w - 300, h - 56, 230, 24), failed ? "Simpan otomatis gagal" : "Menyimpan otomatis…", style, new Color(.92f, .86f, .74f, a));
        }
        private void DrawSaveNotice(float w, float h)
        {
            if (!SaveSystem.NoticeVisible) return;
            var old = GUI.color; float a = SaveSystem.NoticeFade;
            // The body wraps onto as many lines as it needs; the panel grows with it instead of clipping the text.
            var body = new GUIStyle(smallStyle) { wordWrap = true }; body.normal.textColor = new Color(.9f, .87f, .8f, a);
            float bodyH = Mathf.Max(30, body.CalcHeight(new GUIContent(SaveSystem.NoticeBody), 620 - 100));
            var rect = new Rect((w - 620) / 2, 138, 620, 48 + bodyH);
            GUI.color = new Color(1, 1, 1, a);
            Fill(rect, new Color(0, 0, 0, .7f * a));
            Color accent = SaveSystem.NoticeSuccess ? Ember : new Color(.75f, .35f, .3f);
            Fill(new Rect(rect.x, rect.y, rect.width, 2), new Color(accent.r, accent.g, accent.b, a)); Fill(new Rect(rect.x, rect.yMax - 2, rect.width, 2), new Color(accent.r, accent.g, accent.b, a * .6f));
            float pulse = .8f + Mathf.Sin(Time.unscaledTime * 4) * .2f;
            Dot(new Vector2(rect.x + 42, rect.center.y), 54 * pulse, new Color(accent.r, accent.g * .9f, accent.b, .75f * a));
            string glyph = !SaveSystem.NoticeSuccess ? "warning" : SaveSystem.NoticeTitle.StartsWith("MISI SELESAI") ? "trophy" : SaveSystem.NoticeTitle.Contains("ECHO") ? "check" : "fire";
            GUI.color = new Color(1, .95f, .82f, a); GUI.DrawTexture(new Rect(rect.x + 28, rect.center.y - 14, 28, 28), Art(glyph), ScaleMode.ScaleToFit); GUI.color = new Color(1, 1, 1, a);
            var heading = new GUIStyle(headingStyle) { fontSize = 19 }; heading.normal.textColor = new Color(accent.r, accent.g, accent.b, a);
            GUI.Label(new Rect(rect.x + 82, rect.y + 12, rect.width - 100, 26), SaveSystem.NoticeTitle, heading);
            GUI.Label(new Rect(rect.x + 82, rect.y + 40, rect.width - 100, bodyH), SaveSystem.NoticeBody, body);
            GUI.color = old;
        }
    }
}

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
            "Muat ulang simpanan Ember Shrine terakhir di slot ini.",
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
                    case PauseAction.Title: return "Kembali ke layar judul?\n\nProgres sejak terakhir menyimpan di Ember Shrine akan hilang.";
                    default: return "Keluar dari game?\n\nProgres sejak terakhir menyimpan di Ember Shrine akan hilang.";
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

        private Rect PauseItemRect(int i, float h) { float y = 132 + i * 60; return new Rect(ArcX(y + 22, h) + 34 - i * 4, y, 372, 44); }

        private void DrawPauseMenu(float w, float h)
        {
            PauseStyles();
            var e = Event.current; var mouse = e.mousePosition; bool mouseMoved = (mouse - pauseMouse).sqrMagnitude > 1; pauseMouse = mouse;
            // Backdrop: dimmed world, heavy left vignette, ember haze along the bottom.
            Fill(new Rect(0, 0, w, h), new Color(.02f, .015f, .01f, .45f));
            for (int i = 0; i < 28; i++) Fill(new Rect(i * 24, 0, 24, h), new Color(0, 0, 0, .62f * (1 - i / 28f)));
            for (int i = 0; i < 12; i++) Fill(new Rect(0, h - 120 + i * 10, w, 10), new Color(.45f, .16f, .04f, .02f * i));
            // Arc: solid ember line plus a dashed inner echo.
            for (float y = -10; y < h + 10; y += 2.5f) Fill(new Rect(ArcX(y, h) - 1.2f, y, 2.4f, 2.6f), new Color(Ember.r, Ember.g, Ember.b, .85f));
            for (float y = 90; y < h - 60; y += 11) Fill(new Rect(ArcX(y, h, ArcRadius - 46) - 1, y, 2, 6), new Color(1, .85f, .6f, .55f));
            Dot(new Vector2(ArcX(102, h, ArcRadius - 46), 102), 16, new Color(1, .85f, .6f, .9f));
            // Header.
            ShadowText(new Rect(44, 34, 300, 44), "MENU", titleStyle, Parchment);
            Fill(new Rect(0, 82, ArcX(82, h) + 40, 2), new Color(Ember.r, Ember.g, Ember.b, .9f));
            Fill(new Rect(44, 76, 46, 2), Gold);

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
                    var node = new Vector2(ArcX(rect.center.y, h), rect.center.y);
                    Fill(new Rect(node.x, node.y - 1, rect.x - node.x, 2), new Color(Ember.r, Ember.g, Ember.b, selected ? .9f : .4f));
                    if (selected) Dot(node, 34, new Color(1, .55f, .2f, .75f));
                    Dot(node, selected ? 14 : 9, selected ? Color.white : new Color(1, .8f, .55f, enabled ? .9f : .35f));
                    if (selected)
                    {
                        Fill(rect, new Color(.55f, .22f, .06f, .55f));
                        for (int g = 0; g < 10; g++) Fill(new Rect(rect.x + rect.width * g / 10f, rect.y, rect.width / 10f + 1, rect.height), new Color(1, .5f, .15f, .18f * (1 - g / 10f)));
                        Fill(new Rect(rect.x, rect.y, rect.width, 2), Ember); Fill(new Rect(rect.x, rect.yMax - 2, rect.width, 2), Ember);
                        Fill(new Rect(rect.xMax - 2, rect.y, 2, rect.height), Ember);
                    }
                    else
                    {
                        Fill(rect, new Color(.06f, .05f, .045f, .72f));
                        Fill(new Rect(rect.x, rect.y, rect.width, 1), new Color(.75f, .6f, .45f, .35f)); Fill(new Rect(rect.x, rect.yMax - 1, rect.width, 1), new Color(.75f, .6f, .45f, .35f));
                        Fill(new Rect(rect.xMax - 1, rect.y, 1, rect.height), new Color(.75f, .6f, .45f, .35f));
                    }
                    ShadowText(rect, PauseLabels[i], menuItemStyle, !enabled ? new Color(.5f, .48f, .45f) : selected ? new Color(1, .96f, .88f) : Parchment);
                }
            }
            else DrawPausePage(w, h, mouse, mouseMoved, e);

            // Location + journey summary (right).
            var session = WorldSession.Instance;
            string checkpoint = session != null && session.CheckpointId != null ? SaveSystem.Pretty(session.CheckpointId) : "Jalan tanpa nama";
            if (CurrentPausePage != PausePage.Controls) ShadowText(new Rect(w - 520, h - 206, 490, 70), Status.Title + ":\n" + checkpoint, locationStyle, new Color(1, .7f, .4f));
            var summary = new GUIStyle(smallStyle) { alignment = TextAnchor.UpperRight };
            string played = session != null ? SaveData.FormatPlaytime(session.Playtime) : "--:--:--";
            var save = pauseSave;
            ShadowText(new Rect(w - 520, 30, 490, 22), "ETHAN  ·  LEVEL " + rpg.Level + "  ·  " + (memory != null ? memory.Count : 0) + " MEMORI  ·  " + ValueCount() + " NILAI  ·  " + played, summary, new Color(.85f, .82f, .74f));
            ShadowText(new Rect(w - 520, 52, 490, 22), "SLOT " + (SaveSystem.ActiveSlot + 1) + "  ·  " + (save != null ? "Terakhir disimpan " + save.SavedAtLocal.ToString("dd MMM HH:mm", TheHollowBelow.UI.Lokal.Id) + " di " + save.checkpointLabel : "Belum ada simpanan di shrine"), summary, new Color(.7f, .68f, .62f));
            // Description strip (bottom right) with angled ember rule.
            var strip = new Rect(w - 700, h - 96, 700, 70);
            for (int i = 0; i < 40; i++) Fill(new Rect(strip.x + i * 4 - 40, strip.y - i * .9f + 36, 6, 2), new Color(Ember.r, Ember.g, Ember.b, .8f));
            Fill(new Rect(strip.x, strip.y, strip.width, 1.6f), new Color(Ember.r, Ember.g, Ember.b, .9f));
            Fill(new Rect(strip.x, strip.y + 2, strip.width, strip.height), new Color(0, 0, 0, .55f));
            string description = CurrentPausePage == PausePage.Main ? PauseDescriptions[PauseIndex] :
                CurrentPausePage == PausePage.Settings ? "Kiri / Kanan mengatur volume terpilih. Tersimpan otomatis." :
                CurrentPausePage == PausePage.Controls ? "Pilih atau Kembali untuk ke menu." : "Pilihlah dengan cermat.";
            ShadowText(new Rect(strip.x + 40, strip.y + 14, strip.width - 70, 44), description, bodyStyle, Parchment);
            ShadowText(new Rect(44, h - 40, 600, 24), Hint("Panah / Mouse  Pilih     Enter  Konfirmasi     Esc  Kembali", "D-pad  Pilih     Cross  Konfirmasi     Circle  Kembali", "D-pad  Pilih     South  Konfirmasi     East  Kembali"), smallStyle, new Color(.75f, .72f, .66f));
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

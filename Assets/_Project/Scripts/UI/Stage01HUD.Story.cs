using TheHollowBelow.Save;
using TheHollowBelow.Stage;
using TheHollowBelow.World;
using UnityEngine;
using K = TheHollowBelow.UI.HollowUIKit;

namespace TheHollowBelow.UI
{
    // Story presentation: a prologue before a new journey, a chapter number and one narrative line under each region
    // title, a closing reflection when a region is finished, and "Kisah Sejauh Ini" at the top of the Journal.
    // Presentation only: no gameplay state is read back from here.
    public sealed partial class Stage01HUD
    {
        private static readonly string[] ChapterNumber = { "BAB I", "BAB II", "BAB III", "BAB IV", "BAB V" };
        private static readonly string[] ChapterLine =
        {
            "Gerbang tempat para penjaga pertama bersumpah. Kini hanya tulang mereka yang masih berjaga.",
            "Air menelan aula ini, tetapi gema lonceng para penjaga belum ikut tenggelam.",
            "Di sini nama-nama dicatat agar tidak hilang. Sebagian halamannya sudah kosong.",
            "Penjaga terakhir masih memegang sumpahnya, meski ia lupa untuk siapa.",
            "Di dasar segala ingatan, sesuatu menunggu agar dunia melupakan dirinya sendiri.",
        };
        // Ethan's thought when a region is finished (the Heart closes with the ending and epilogue instead).
        private static readonly string[] ChapterClosing =
        {
            "Gerbang itu tidak dibuat untuk menahanku di dalam. Ia dibuat agar sesuatu tidak pernah keluar.",
            "Para penjaga di sini tenggelam bersama tugasnya. Tak seorang pun datang untuk mengingat mereka — sampai sekarang.",
            "Penjara ini bukan untukku. Mereka mengurung sesuatu yang memakan nama, dan aku sedang berjalan ke arahnya.",
            "Sang Warden tidak bertarung untuk membunuhku. Ia ingin tahu apakah aku layak melewatinya.",
            "",
        };
        // Journal chronicle: what each chapter revealed, written once the chapter has been entered.
        private static readonly string[] ChapterChronicle =
        {
            "Ethan terbangun di antara tulang dan rantai. Para penjaga yang tersisa menyerang siapa saja tanpa mengenali wajahnya. Sebuah gerbang tua menahan jalan, dan kuncinya disimpan para penjaga bersama perbekalan mereka.",
            "Di bawah gerbang, air telah merebut aula para penjaga. Pintu airnya masih menuruti urutan lama: hentikan air yang masuk, kosongkan kolam, baru gerbang bisa terangkat. Di dekat lonceng yang tenggelam, Ethan mendengar sebuah ingatan yang tersesat.",
            "Arsip ini menyimpan kesaksian tentang penghalang, catatan para juru arsip, dan penjaga terakhir. Dari tiga fragmen yang dipulihkan Ethan, kebenarannya tersusun: Hollow bukan penjara bagi yang tersesat, melainkan penahan bagi The Unremembered.",
            "Di Sanctum yang retak, The Last Warden masih berdiri di depan segel terakhir. Ia tidak menjaga Hollow dari Ethan; ia menjaga dunia di atas dari apa yang ada di bawah.",
            "Di Heart of the Hollow, The Unremembered menunggu. Segel kuno masih bisa diperbarui — atau dihancurkan oleh seseorang yang tidak terikat sumpah lama.",
        };
        private static readonly string[] PrologueCards =
        {
            "Konon, di bawah bukit-bukit tua itu ada sebuah penjara yang tidak pernah tercatat di peta mana pun.",
            "Para penjaga membangunnya untuk mengurung The Unremembered — makhluk yang sentuhannya menghapus nama, wajah, dan kenangan.",
            "Mereka bersumpah berjaga selamanya. Namun abad demi abad segel itu melemah, dan ingatan para penjaga ikut terkikis.",
            "Malam itu, Ethan Cole — dua puluh tiga tahun, bukan pahlawan, bukan penjaga — berteduh di mulut sebuah gua. Tanah di bawah kakinya runtuh.",
            "Ia masih ingat namanya sendiri. Di Hollow, hanya itu yang membuatnya berbeda dari semua yang tinggal di sana.",
        };
        private const string StorySoFar = "Kisah Sejauh Ini";
        private const float PrologueTitleSeconds = 4f, PrologueCardSeconds = 7f;

        private static int ChapterOf(IStageStatus status) =>
            status is Stage01Progress ? 0 : status is Stage02Progress ? 1 : status is Stage03Progress ? 2 : status is Stage04Progress ? 3 : status is Stage05Progress ? 4 : -1;

        // ---------------------------------------------------------------- prologue
        private float prologueStart = -1, prologueSkip, prologueEndedAt = -99;
        public bool PrologueActive => prologueStart >= 0;
        public void BeginPrologue() { prologueStart = Time.unscaledTime; prologueSkip = 0; Time.timeScale = 0; }
        private float PrologueTime => Time.unscaledTime - prologueStart + prologueSkip;
        private float PrologueLength => PrologueTitleSeconds + PrologueCards.Length * PrologueCardSeconds;

        // Returns true while the prologue owns input.
        private bool UpdatePrologue()
        {
            if (!PrologueActive) return false;
            player.SuppressActionsThisFrame(); Time.timeScale = 0;
            if (input.Pressed("UI/Cancel") || input.Pressed("UI/Pause")) prologueSkip = PrologueLength;
            else if (input.Pressed("UI/Submit"))
            {
                float t = PrologueTime;
                prologueSkip += t < PrologueTitleSeconds ? PrologueTitleSeconds - t : PrologueCardSeconds - ((t - PrologueTitleSeconds) % PrologueCardSeconds);
            }
            if (PrologueTime < PrologueLength) return true;
            EndPrologue(); return false;
        }

        private void EndPrologue()
        {
            prologueStart = -1; prologueEndedAt = Time.unscaledTime;
            if (!IsPaused && !SaveSystem.Restoring) Time.timeScale = 1;
            // What played underneath the prologue is shown again now that the player can see it.
            if (Status is Stage01Progress forsaken) forsaken.Notify(Stage01Progress.AwakeningLine, 9);
            if (SaveSystem.NoticeTitle == "PERJALANAN BARU") SaveSystem.Notify(SaveSystem.NoticeTitle, SaveSystem.NoticeBody, true, 5);
        }

        private void DrawPrologue(float w, float h)
        {
            float t = PrologueTime;
            K.Fill(new Rect(0, 0, w, h), Color.black);
            var hint = K.Style(K.Text, 14, K.Bone, TextAnchor.MiddleCenter, false);
            if (t < PrologueTitleSeconds)
            {
                float a = Mathf.Clamp01((t - .4f) / 1.2f) * Mathf.Clamp01((PrologueTitleSeconds - t) / .8f);
                K.Draw(new Rect(w / 2 - 280, h / 2 - 120, 560, 240), K.Glow, new Color(K.Ember.r, K.Ember.g, K.Ember.b, .14f * a));
                K.Shadowed(new Rect(0, h / 2 - 44, w, 60), "THE HOLLOW BELOW", K.Style(K.DisplayBold, 54, K.Ember, TextAnchor.MiddleCenter, false), new Color(K.Ember.r, K.Ember.g, K.Ember.b, a));
                K.Shadowed(new Rect(0, h / 2 + 22, w, 28), "Yang terlupa tidak pernah benar-benar pergi.", K.Style(K.Italic, 20, K.Bone, TextAnchor.MiddleCenter, false), new Color(.85f, .8f, .72f, a));
            }
            else
            {
                float lt = t - PrologueTitleSeconds;
                int i = Mathf.Min(PrologueCards.Length - 1, (int)(lt / PrologueCardSeconds)); float local = lt - i * PrologueCardSeconds;
                float a = Mathf.Clamp01(local / 1.1f) * Mathf.Clamp01((PrologueCardSeconds - local) / .9f);
                float rule = 180 * Mathf.SmoothStep(0, 1, Mathf.Clamp01(local / 1.4f));
                var ember = new Color(K.Ember.r, K.Ember.g, K.Ember.b, .6f * a);
                K.Draw(new Rect(w / 2 - rule, h / 2 - 92, rule * 2, 1), K.Strip, ember);
                K.Shadowed(new Rect(w * .17f, h / 2 - 80, w * .66f, 160), PrologueCards[i], K.Style(K.Italic, 28, K.Bone, TextAnchor.MiddleCenter), new Color(.9f, .86f, .78f, a));
                K.Draw(new Rect(w / 2 - rule, h / 2 + 92, rule * 2, 1), K.Strip, ember);
                K.Shadowed(new Rect(0, h - 70, w, 20), (i + 1) + " / " + PrologueCards.Length, hint, new Color(.6f, .58f, .52f, .45f));
            }
            K.Shadowed(new Rect(0, h - 46, w, 20), "[" + Hint("Enter", "Cross", "South") + "]  lanjutkan     [" + Hint("Escape", "Circle", "East") + "]  lewati", hint, new Color(.6f, .58f, .52f, .55f));
        }

        // ---------------------------------------------------------------- chapter closing card
        private readonly System.Collections.Generic.Dictionary<IStageStatus, bool> chapterComplete = new System.Collections.Generic.Dictionary<IStageStatus, bool>();
        private int closingChapter = -1; private float closingAt = -99;
        private const float ClosingSeconds = 7.5f;

        private void ObserveChapters()
        {
            if (!worldMode || stage == null) return;
            var status = Status; bool complete = status.IsComplete;
            bool known = chapterComplete.TryGetValue(status, out bool was);
            chapterComplete[status] = complete;
            // A restored or freshly bound region records its state silently; only finishing it now speaks.
            if (!known || was || !complete || SaveSystem.Restoring) return;
            int chapter = ChapterOf(status);
            if (chapter >= 0 && !string.IsNullOrEmpty(ChapterClosing[chapter])) { closingChapter = chapter; closingAt = Time.unscaledTime; }
        }

        private void DrawChapterClosing(float w, float h)
        {
            float t = Time.unscaledTime - closingAt;
            if (closingChapter < 0 || t > ClosingSeconds || IsPaused || InventoryOpen) return;
            float a = Mathf.Clamp01(t / 1f) * Mathf.Clamp01((ClosingSeconds - t) / 1.4f);
            float y = h * .26f;
            K.TextStrip(new Rect(w / 2 - 400, y - 6, 800, 112), a * .85f);
            var ember = new Color(K.Ember.r, K.Ember.g, K.Ember.b, a);
            K.Shadowed(new Rect(0, y + 4, w, 24), ChapterNumber[closingChapter] + " SELESAI", K.Style(K.DisplayBold, 18, K.Ember, TextAnchor.MiddleCenter, false), ember);
            K.Draw(new Rect(w / 2 - 150, y + 32, 300, 1), K.Strip, new Color(K.Ember.r, K.Ember.g, K.Ember.b, .6f * a));
            K.Shadowed(new Rect(w / 2 - 360, y + 38, 720, 62), "“" + ChapterClosing[closingChapter] + "”", K.Style(K.Italic, 21, K.Bone, TextAnchor.MiddleCenter), new Color(.9f, .86f, .78f, a));
        }

        // ---------------------------------------------------------------- journal chronicle
        private FiveRegionWorld storyWorld;
        private string storyText, storyKey;
        private string StoryText
        {
            get
            {
                if (storyWorld == null) storyWorld = FindAnyObjectByType<FiveRegionWorld>();
                var regions = storyWorld != null && storyWorld.Ready
                    ? new[] { storyWorld.First?.Region, storyWorld.Second?.Region, storyWorld.Third?.Region, storyWorld.Fourth?.Region, storyWorld.Fifth?.Region }
                    : new WorldRegion[0];
                var key = new System.Text.StringBuilder();
                foreach (var r in regions) key.Append(r != null && r.Visited ? (r.Status.IsComplete ? 'c' : 'v') : '-');
                if (storyText != null && storyKey == key.ToString()) return storyText;
                storyKey = key.ToString();
                var sb = new System.Text.StringBuilder(StorySoFar.ToUpperInvariant());
                sb.Append("\n\nEthan Cole terperosok ke Hollow, penjara kuno yang dibangun para penjaga untuk mengurung The Unremembered. Ia bukan penjaga dan tidak terikat sumpah mereka. Karena itulah segel kuno mau mendengarnya.");
                int reached = 0;
                for (int i = 0; i < regions.Length; i++)
                {
                    var r = regions[i]; if (r == null || !r.Visited) continue; reached++;
                    sb.Append("\n\n").Append(ChapterNumber[i]).Append(" — ").Append(r.Status.Title).Append("\n").Append(ChapterChronicle[i]);
                    if (r.Status.IsComplete && !string.IsNullOrEmpty(ChapterClosing[i])) sb.Append("\n“").Append(ChapterClosing[i]).Append("”");
                }
                if (reached < 5) sb.Append("\n\nKisah ini belum selesai. Masih ada ").Append(5 - reached).Append(" bab yang belum ditempuh.");
                return storyText = sb.ToString();
            }
        }
    }
}

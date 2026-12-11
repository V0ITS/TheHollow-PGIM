using TheHollowBelow.Combat;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
using UnityEngine;

namespace TheHollowBelow.Stage
{
    // Two optional, authored narrative readings. Never a boss/ending prerequisite or reward source.
    public sealed class SealInterpretation : MonoBehaviour
    {
        [SerializeField] private MonoBehaviour stage;
        [SerializeField] private GameObject restoredVisual;
        private IStageStatus Status => (IStageStatus)stage;
        private int consumedFrame = -1;
        public int Progress { get; private set; }
        public int FailedAttempts { get; private set; }
        public bool IsFinal => stage is Stage05Progress;
        public bool Solved => Progress == (IsFinal ? 3 : 1);
        public bool CanRead => !Status.IsComplete && !(stage is Stage05Progress final && final.ChoicePending);
        public string Clue => IsFinal
            ? "Ini pemulihan, bukan pilihan akhir: jaga harus dinyalakan sebelum penghalang bisa diperbarui. Nama hanya bisa dicatat setelah terlindungi. Baca ketiga lempeng peran; tiap peran dipakai satu kali."
            : "Sumpah itu berbunyi: 'Kami bukan sipir bagi yang tak bersalah; kami berdiri di antara Hollow dan dunia di atas.' Lambang mana yang mewakili tugas itu? Baca ketiga lempeng peran. Bacaan opsional ini tidak membuka arena.";
        public string Hint => FailedAttempts < 2 ? Clue : IsFinal
            ? "Petunjuk opsional: ini prosedur pemulihan, bukan sejarah Archive. Jaga memungkinkan perlindungan; perlindungan memungkinkan ingatan. Cocokkan peran dengan simbolnya."
            : "Petunjuk opsional: pikirkan tujuan sumpah itu. Pilih perlindungan dunia, bukan catatan atau sang penjaga sendiri.";
        private void OnEnable() { Status.OnRestarting += ResetReading; Refresh(); }
        private void OnDisable() { if (stage != null) Status.OnRestarting -= ResetReading; }
        public void Inspect() { if (CanRead) Status.Notify(Solved ? "Prasasti telah dipulihkan. " + Clue : Hint, 20); }
        public bool Select(ArchiveSymbol symbol)
        {
            var player = Status.Player;
            if (!CanRead || Solved || Time.timeScale <= 0 || player.GetComponent<Health>().IsDead || player.State != CombatState.Normal ||
                player.ActionsSuppressedThisFrame || consumedFrame == Time.frameCount || !System.Enum.IsDefined(typeof(ArchiveSymbol), symbol)) return false;
            consumedFrame = Time.frameCount;
            var expected = IsFinal ? (Progress == 0 ? ArchiveSymbol.Flame : Progress == 1 ? ArchiveSymbol.Shield : ArchiveSymbol.Eye) : ArchiveSymbol.Shield;
            if (symbol != expected)
            {
                Progress = 0; FailedAttempts++;
                Status.Notify("Tafsiranmu bertentangan dengan prasasti. Semua tanda diatur ulang; nyawa, item, dan pilihan akhir tidak hilang." +
                    (FailedAttempts >= 2 ? " Periksa prasasti untuk petunjuk opsional." : " Bandingkan lempeng-lempeng peran."), 12);
            }
            else
            {
                Progress++;
                Status.Notify(Solved ? (IsFinal
                    ? "Prasasti yang pulih bercahaya: seorang penjaga menopang penghalang agar nama-nama tetap bertahan. Memahami cara kerjanya tidak menentukan nasibnya. Kedua pilihan tetap milikmu."
                    : "Relief sumpah itu bercahaya: para penjaga melindungi dunia, bukan menjaga penjara di dalamnya. Arena tetap terbuka; dekati saat kamu siap.")
                    : "Tanda itu bertahan (" + Progress + "/3). Pikirkan peran mana yang bisa menyusul.", 16);
            }
            Refresh(); return true;
        }
        private void ResetReading() { Progress = FailedAttempts = 0; consumedFrame = -1; Refresh(); }
        private void Refresh() { if (restoredVisual != null) restoredVisual.SetActive(Solved); }
    }
}

using System;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
using UnityEngine;

namespace TheHollowBelow.Stage
{
    public enum HollowEnding { None, Seal, Release }

    public sealed partial class Stage05Progress : MonoBehaviour, IStageStatus
    {
        [SerializeField] private PlayerCombat player;
        [SerializeField] private LastWarden boss;
        [SerializeField] private StageGate gate;
        [SerializeField] private Checkpoint startingCheckpoint;
        [SerializeField] private GameObject sealedCore, releasedCore;
        private Health health, bossHealth;
        private PlayerRespawn respawn;
        private PlayerStageSnapshot entry;
        private float feedbackUntil;
        private int previewFrame, completedFrame;
        private bool confirmationArmed;
        public PlayerCombat Player => player;
        public LastWarden Boss => boss;
        public bool BossDefeated { get; private set; }
        public HollowEnding PendingEnding { get; private set; }
        public HollowEnding Ending { get; private set; }
        public bool SealCompleted => Ending == HollowEnding.Seal;
        public bool ReleaseCompleted => Ending == HollowEnding.Release;
        public string CompletionFlag => SealCompleted ? "ending.the-seal" : ReleaseCompleted ? "ending.the-release" : "";
        public int CompletionCount { get; private set; }
        public bool IsComplete => Ending != HollowEnding.None;
        public bool ChoicePending => PendingEnding != HollowEnding.None;
        public bool CanRestartFromInput => IsComplete && Time.frameCount > completedFrame+1;
        public string Title => "THE HEART OF THE HOLLOW";
        public string ObjectiveText => IsComplete ? "Perjalanan selesai" : BossDefeated ? "Hadapi jantung segel" : "Hadapi The Unremembered";
        public string ProgressText => IsComplete ? EndingTitle(Ending) : BossDefeated ? "Perbuatanmu sudah memilih — letakkan tanganmu di atas segel" : "Segel terakhir menanti";
        public string Feedback { get; private set; }
        public bool FeedbackVisible => Time.unscaledTime < feedbackUntil;
        public string Revelation => "Segel kuno itu mengurung The Unremembered, yang sentuhannya menghapus nama dan kehidupan. The Last Warden menjaganya demi dunia di atas. Ethan adalah orang luar yang tidak terikat sumpah lama: Hollow tidak menimbang kata-katanya, tetapi apa yang telah ia lakukan." +
            (player.GetComponent<PlayerMemory>().HasFlag("memory.archive.last-guardian") ? " Ingatan tentang Penjaga Terakhir yang kamu pulihkan memberi nama pada penjagaannya yang panjang." : "") +
            (player.GetComponent<PlayerMemory>().HasAbility(EchoEnergy.CounterAbility) ? " Pertahanan sang penjaga yang kamu ingat telah membantumu sampai ke tempat ini." : "") +
            (player.GetComponent<PlayerMemory>().HasFlag("memory.heart.witness") ? " Prasasti yang terkikis itu meminta agar seorang asing memilih dengan bebas." : "");
        private HollowEnding fated;
        // Sealed in at the Unremembered's fall from the deeds recorded by ResolveLedger; computed live after a restore.
        public HollowEnding DeterminedEnding => fated != HollowEnding.None ? fated : ResolveLedger.Determine(player.GetComponent<PlayerMemory>());
        public string Reckoning => ResolveLedger.Reckoning(player.GetComponent<PlayerMemory>());
        public static string EndingTitle(HollowEnding ending) => ending == HollowEnding.Seal ? "PENYEGELAN" : ending == HollowEnding.Release ? "PEMBEBASAN" : "";
        public static string Consequence(HollowEnding ending) => ending == HollowEnding.Seal
            ? "Pulihkan segel. The Unremembered tetap terkurung dan dunia tetap memiliki ingatannya. Ethan harus tinggal di bawah agar segel yang diperbarui tetap utuh. Perlindungan itu akan merenggut kehidupan yang bisa ia jalani di atas."
            : "Hancurkan segel. Ethan bisa keluar dari Hollow, tetapi The Unremembered akan terlepas ke dunia, tempat nama dan jati diri bisa lenyap. Kebebasan tidak bisa menjanjikan apa yang datang sesudahnya.";
        public string EndingText => SealCompleted
            ? "Ethan memulihkan segel kuno. Suara-suara itu terdiam; nama-nama yang tersimpan dalam Memory Echo tetap bertahan. Ia tinggal di bawah tanah untuk menahan kegelapan. Dunia tidak akan tahu pilihannya, tetapi dunia akan tetap mengingat dirinya sendiri. Ia masih boleh meratapi kehidupan di balik bebatuan ini."
            : "Ethan menghancurkan segel kuno. Jalan menuju permukaan terbuka, dan ia pun lolos. Di belakangnya, The Unremembered bangkit. Di dunia atas, nama-nama yang akrab mulai memudar. Ethan membawa kesadaran tentang apa yang dilepaskan oleh kebebasannya. Langit terbuka tidak memberi jawaban atas kehilangan itu.";
        public event Action OnRestarting;
        // Presentation notification only; snapshot restoration never publishes a new choice.
        public event Action<HollowEnding> OnEndingConfirmed;
        private void Awake() { health = player.GetComponent<Health>(); bossHealth = boss.GetComponent<Health>(); respawn = player.GetComponent<PlayerRespawn>(); }
        private void OnEnable() { bossHealth.OnDied += Defeated; boss.OnPhaseChanged += PhaseChanged; health.OnDied += CancelChoice; if(worldRegion==null){respawn.OnRespawning += BeforeRespawn; respawn.OnRespawned += AfterRespawn;} }
        private void OnDisable()
        {
            if (bossHealth != null) bossHealth.OnDied -= Defeated;
            if (boss != null) boss.OnPhaseChanged -= PhaseChanged;
            if (health != null) health.OnDied -= CancelChoice;
            if (respawn != null) { respawn.OnRespawning -= BeforeRespawn; respawn.OnRespawned -= AfterRespawn; }
            if (worldRegion==null && (ChoicePending || IsComplete)) Time.timeScale = 1;
        }
        private void Start()
        {
            if(worldRegion!=null)return;
            var incoming = StageTravel.Consume(); if (incoming != null) incoming.Restore(player);
            entry = new PlayerStageSnapshot(player); Time.timeScale = 1; respawn.SetCheckpoint(startingCheckpoint); AfterRespawn(); UpdateCore();
            Notify("Segel terakhir ada di depan. Lewati rune arena saat kamu siap; mundur akan mengulang pertarungan.",10);
        }
        public void Notify(string message,float seconds = 5) { Feedback = message; feedbackUntil = Time.unscaledTime+seconds; }
        private void PhaseChanged() => Notify("THE UNRAVELING — Ancaman yang sama kembali. Perhatikan denyutnya; hindari atau keluar dari lingkarannya.",8);
        private void Defeated() { if (BossDefeated) return; BossDefeated = true; fated = ResolveLedger.Determine(player.GetComponent<PlayerMemory>()); gate.Open(); Notify(Revelation,30); }
        public bool PreviewChoice(HollowEnding choice)
        {
            if ((worldRegion!=null?!worldRegion.CanPlay:entry==null) || !BossDefeated || !gate.IsOpen || IsComplete || ChoicePending || health.IsDead || Time.timeScale <= 0 || player.State != CombatState.Normal || (choice != HollowEnding.Seal && choice != HollowEnding.Release) || choice != DeterminedEnding) return false;
            PendingEnding = choice; previewFrame = Time.frameCount; confirmationArmed = false; player.SuppressActionsThisFrame(); Time.timeScale = 0; return true;
        }
        // A held Submit cannot confirm the preview or immediately restart the ending.
        public void ObserveConfirmationRelease(bool submitHeld)
        { if (ChoicePending && Time.frameCount > previewFrame && !submitHeld) confirmationArmed = true; }
        public bool ConfirmChoice()
        {
            if ((worldRegion!=null&&!worldRegion.CanPlay) || !ChoicePending || !confirmationArmed || Time.frameCount <= previewFrame || health.IsDead || !BossDefeated || IsComplete) return false;
            Ending = PendingEnding; PendingEnding = HollowEnding.None; CompletionCount++; completedFrame = Time.frameCount;
            player.SuppressActionsThisFrame(); Time.timeScale = 0; UpdateCore(); OnEndingConfirmed?.Invoke(Ending); return true;
        }
        public void CancelChoice()
        {
            if (!ChoicePending) return;
            PendingEnding = HollowEnding.None; confirmationArmed = false; player.SuppressActionsThisFrame(); Time.timeScale = IsComplete ? 0 : 1;
        }
        private void UpdateCore() { if (sealedCore != null) sealedCore.SetActive(!ReleaseCompleted); if (releasedCore != null) releasedCore.SetActive(ReleaseCompleted); }
        private void BeforeRespawn() { CancelChoice(); if (!BossDefeated) boss.ResetEncounter(); }
        private void AfterRespawn() { health.GrantInvulnerability(2); player.SuppressActionsThisFrame(); }
        public void RestartStage()
        {
            if(worldRegion!=null){Time.timeScale=1;worldRegion.Session.Restart();return;}
            if (entry == null) return;
            CancelChoice(); Time.timeScale = 1; OnRestarting?.Invoke(); Ending = PendingEnding = HollowEnding.None; CompletionCount = 0; BossDefeated = false; fated = HollowEnding.None;
            gate.ResetGate(); respawn.SetCheckpoint(startingCheckpoint); respawn.ResetToCheckpoint(); entry.Restore(player); AfterRespawn(); UpdateCore(); Notify("Heart of the Hollow diulang dengan perlengkapan saat kamu tiba.");
        }
    }
}

using System;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using UnityEngine;

namespace TheHollowBelow.Stage
{
    public sealed partial class Stage02Progress : MonoBehaviour, IStageStatus
    {
        [SerializeField] private PlayerCombat player;
        [SerializeField] private Checkpoint startingCheckpoint;
        [SerializeField] private EnemyBrain[] enemies;
        [SerializeField] private StageGate gate;
        [SerializeField] private ItemDefinition ironSword;
        [SerializeField] private int[] sequence = { 2, 1, 3 };
        private PlayerRespawn respawn;
        private Health health;
        private PlayerStageSnapshot entry;
        private bool restarting;
        private float feedbackUntil;
        private int lastLeverFrame = -1;
        private int objective;
        public PlayerCombat Player => player;
        public string Title => "THE DROWNED HALLS";
        public int PuzzleProgress { get; private set; }
        public bool PuzzleSolved { get; private set; }
        public int FailedAttempts { get; private set; }
        public string ContextHint => FailedAttempts < 2 ? "Diagram pintu air: Saluran Masuk (II) mengalirkan air ke kolam, kolam yang penuh menekan gerbang, Pembuangan (I) mengosongkan kolam, dan Pengangkat (III) menaikkan gerbang. Bandingkan dengan peringatan tekanan di dekat sini untuk menentukan urutan tuas." :
            "Petunjuk opsional: membuka gerbang yang tertahan air itu berbahaya. Hentikan dulu air yang masuk, lalu kosongkan kolam; hanya kolam kosong yang melepaskan gerbang.";
        public bool SwordCollected { get; private set; }
        public int CompletionCount { get; private set; }
        public bool IsComplete => CompletionCount > 0;
        public int SequenceLength => sequence.Length;
        public string ObjectiveText => new[] { "Jelajahi Drowned Halls", "Cari jalan melewati waduk", "Temukan urutan tuas",
            "Aktifkan ketiga tuas", "Masuki Drainage Passage", "The Drowned Halls tuntas" }[objective];
        public string ProgressText => $"Tuas: {PuzzleProgress}/{SequenceLength} | Pedang Besi: {(SwordCollected ? "Didapat" : "Tersedia setelah teka-teki")}";
        public string Feedback { get; private set; }
        public bool FeedbackVisible => Time.unscaledTime < feedbackUntil;
        public event Action OnRestarting;
        public event Action OnPuzzleChanged;
        public bool CanProgress => (worldRegion != null ? worldRegion.CanPlay : entry != null) && Time.timeScale > 0 && !health.IsDead && !IsComplete;
        private void Awake() { health = player.GetComponent<Health>(); respawn = player.GetComponent<PlayerRespawn>(); }
        private void OnEnable() { if(worldRegion != null)return; respawn.OnRespawning += BeforeRespawn; respawn.OnRespawned += AfterRespawn; }
        private void OnDisable() { if(worldRegion != null)return; respawn.OnRespawning -= BeforeRespawn; respawn.OnRespawned -= AfterRespawn; }
        private void Start()
        {
            if (sequence.Length != 3 || Array.IndexOf(sequence, 1) < 0 || Array.IndexOf(sequence, 2) < 0 || Array.IndexOf(sequence, 3) < 0)
                throw new InvalidOperationException("Stage2 lever sequence must contain I, II, III once each.");
            if(worldRegion != null)return;
            var incoming = StageTravel.Consume();
            if (incoming != null) incoming.Restore(player);
            entry = new PlayerStageSnapshot(player); Time.timeScale = 1;
            respawn.SetCheckpoint(startingCheckpoint); player.SuppressActionsThisFrame(); health.GrantInvulnerability(2);
            Notify("Air berbisik di bawah bebatuan. Gerbang pembuangan pasti mengarah lebih jauh.", 8);
        }
        public void Notify(string message, float seconds = 4) { Feedback = message; feedbackUntil = Time.unscaledTime + seconds; }
        public void EnterArea(int index)
        {
            if (!CanProgress || PuzzleSolved) return;
            objective = Mathf.Max(objective, Mathf.Clamp(index, 0, 3));
        }
        public bool IsLeverActive(int id)
        {
            for (int i = 0; i < PuzzleProgress; i++) if (sequence[i] == id) return true;
            return false;
        }
        public bool ActivateLever(int id)
        {
            if (!CanProgress || player.State != CombatState.Normal || PuzzleSolved || id < 1 || id > 3 || lastLeverFrame == Time.frameCount) return false;
            lastLeverFrame = Time.frameCount; objective = 3;
            if (sequence[PuzzleProgress] != id)
            {
                PuzzleProgress = 0; FailedAttempts++;
                Notify("Urutan salah: tekanan memicu kait pengaman. Semua tuas kembali (0/3); tidak ada kerusakan atau item yang hilang." +
                    (FailedAttempts >= 2 ? " Periksa diagram pintu air untuk petunjuk." : " Bandingkan lempeng-lempeng fungsi."), 9);
            }
            else
            {
                PuzzleProgress++;
                if (PuzzleProgress == sequence.Length)
                {
                    PuzzleSolved = true; objective = 4; gate.Open();
                    Notify("Gerbang pembuangan terbuka. Sebilah Pedang Besi tergeletak di samping lorong.", 7);
                }
                else Notify($"Tuas diterima — {PuzzleProgress}/{sequence.Length}. " + (id == 2 ? "Saluran masuk tertutup; tidak ada air baru yang masuk." : "Pembuangan terbuka; tekanan menurun."), 6);
            }
            OnPuzzleChanged?.Invoke(); return true;
        }
        public bool TryCollectSword()
        {
            if (!CanProgress || player.State != CombatState.Normal || !PuzzleSolved || SwordCollected) return false;
            if (!player.GetComponent<PlayerRpg>().Inventory.TryAdd(ironSword, 1))
            { Notify("Inventaris penuh. Kosongkan tempat, lalu kembali untuk mengambil Pedang Besi."); return false; }
            SwordCollected = true; Notify("Pedang Besi didapat (+2 Serangan). Pakai dari Inventaris; Pedang Berkarat tetap disimpan.", 7); return true;
        }
        public bool CompleteStage()
        {
            if (!CanProgress || !PuzzleSolved || !gate.IsOpen) return false;
            CompletionCount++; objective = 5; if(worldRegion == null){player.SuppressActionsThisFrame(); Time.timeScale = 0;}
            Notify("Di balik lorong pembuangan terbentang Forgotten Archive.", 8); return true;
        }
        private void BeforeRespawn() { foreach (var enemy in enemies) if (restarting || !enemy.Health.IsDead) enemy.ResetEnemy(); }
        private void AfterRespawn() { health.GrantInvulnerability(2); player.SuppressActionsThisFrame(); }
        public void RestartStage()
        {
            if(worldRegion != null){worldRegion.Session.Restart();return;}
            if (entry == null) return;
            Time.timeScale = 1; restarting = true; OnRestarting?.Invoke();
            objective = PuzzleProgress = CompletionCount = FailedAttempts = 0; PuzzleSolved = SwordCollected = false; lastLeverFrame = -1;
            gate.ResetGate(); respawn.SetCheckpoint(startingCheckpoint); respawn.ResetToCheckpoint();
            entry.Restore(player); health.GrantInvulnerability(2); player.SuppressActionsThisFrame();
            restarting = false; OnPuzzleChanged?.Invoke(); Notify("Drowned Halls diulang dengan perlengkapan saat kamu tiba.");
        }
    }
}

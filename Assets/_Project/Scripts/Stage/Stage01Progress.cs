using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Player;
using UnityEngine;

namespace TheHollowBelow.Stage
{
    public enum StageObjective { ExploreDungeon, FindGate, LocateKey, UnlockGate, ReachExit, Complete }

    public sealed partial class Stage01Progress : MonoBehaviour, IStageStatus
    {
        [SerializeField] private PlayerCombat player;
        [SerializeField] private Checkpoint startingCheckpoint;
        [SerializeField] private EnemyBrain[] enemies;
        [SerializeField] private StageGate gate;
        [SerializeField] private GameObject key;
        private PlayerRespawn respawn;
        private Health health;
        private bool restarting;
        private float feedbackUntil;
        public PlayerCombat Player => player;
        public string Title => "THE FORSAKEN GATE";
        public string ProgressText => $"Selesai: {CompletedObjectives}/5 | Kunci: {(HasKey ? "Didapat" : "Belum ada")}";
        public event System.Action OnRestarting;
        public StageObjective Objective { get; private set; }
        public bool HasKey { get; private set; }
        public bool GateUnlocked { get; private set; }
        public bool IsComplete => Objective == StageObjective.Complete;
        public int CompletedObjectives => (int)Objective;
        public int PickupCount { get; private set; }
        public int CompletionCount { get; private set; }
        public string Feedback { get; private set; }
        public bool FeedbackVisible => Time.unscaledTime < feedbackUntil;
        public string ObjectiveText => new[] { "Jelajahi dungeon", "Cari jalan melewati gerbang", "Temukan kunci gerbang",
            "Buka Forsaken Gate", "Capai jalan keluar", "The Forsaken Gate tuntas" }[(int)Objective];
        private bool CanProgress => (worldRegion == null || worldRegion.CanPlay) && !health.IsDead && Time.timeScale > 0 && !IsComplete;
        private void Awake() { health = player.GetComponent<Health>(); respawn = player.GetComponent<PlayerRespawn>(); }
        private void OnEnable() { if(worldRegion != null)return; respawn.OnRespawning += BeforeRespawn; respawn.OnRespawned += AfterRespawn; }
        private void OnDisable() { if(worldRegion != null)return; respawn.OnRespawning -= BeforeRespawn; respawn.OnRespawned -= AfterRespawn; }
        public const string AwakeningLine = "Di mana... aku? Tempat ini terasa asing. Aku harus mencari jalan keluar.";
        private void Start() => Notify(AwakeningLine, 9);
        public void Notify(string message, float seconds = 4) { Feedback = message; feedbackUntil = Time.unscaledTime + seconds; }
        private void Advance(StageObjective objective) { Objective = objective; Notify("Tujuan: " + ObjectiveText); }
        public void EnterHall()
        {
            if (CanProgress && Objective == StageObjective.ExploreDungeon) Advance(StageObjective.FindGate);
        }
        public void InspectGate()
        {
            if (!CanProgress) return;
            if (Objective == StageObjective.FindGate) Advance(StageObjective.LocateKey);
            Notify("Gemboknya bertanda cincin terbelah. Prasasti usang berbunyi: 'Penjaga menyimpan kembarannya bersama perbekalan.' Cari tanda yang sama.", 12);
        }
        public bool CollectKey()
        {
            if (!CanProgress || HasKey) return false;
            if (Objective != StageObjective.LocateKey) { Notify("Kunci gerbang tua. Periksa dulu gerbang besi di aula."); return false; }
            HasKey = true; PickupCount++; key.SetActive(false); Advance(StageObjective.UnlockGate);
            Notify("Kunci Forsaken Gate didapat. Kembali ke gerbang besi."); return true;
        }
        public bool UnlockGate()
        {
            if (!CanProgress || !HasKey || GateUnlocked || Objective != StageObjective.UnlockGate) return false;
            GateUnlocked = true; gate.Open(); Advance(StageObjective.ReachExit); Notify("Forsaken Gate terbuka."); return true;
        }
        public bool CompleteStage()
        {
            if (!CanProgress || !HasKey || !GateUnlocked || !gate.IsOpen || Objective != StageObjective.ReachExit) return false;
            CompletionCount++; Advance(StageObjective.Complete); if(worldRegion == null){player.SuppressActionsThisFrame(); Time.timeScale = 0;} return true;
        }
        private void BeforeRespawn()
        {
            foreach (var enemy in enemies) if (restarting || !enemy.Health.IsDead) enemy.ResetEnemy();
        }
        private void AfterRespawn() { health.GrantInvulnerability(2); player.SuppressActionsThisFrame(); }
        public void RestartStage()
        {
            if(worldRegion != null){worldRegion.Session.Restart();return;}
            Time.timeScale = 1; restarting = true;
            OnRestarting?.Invoke();
            Objective = StageObjective.ExploreDungeon; HasKey = GateUnlocked = false; PickupCount = CompletionCount = 0;
            gate.ResetGate(); key.SetActive(true); respawn.SetCheckpoint(startingCheckpoint); respawn.ResetToCheckpoint();
            restarting = false; Notify("Aku harus mencari jalan keluar.");
        }
    }
}

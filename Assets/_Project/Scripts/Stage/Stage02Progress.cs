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
        public string ContextHint => FailedAttempts < 2 ? "Inspect the sluice diagram and the lever function plates. The keeper's Echo explains why water pressure matters." :
            "Optional hint: opening a loaded gate is unsafe. First stop incoming water, then empty the basin; only an empty basin releases the gate.";
        public bool SwordCollected { get; private set; }
        public int CompletionCount { get; private set; }
        public bool IsComplete => CompletionCount > 0;
        public int SequenceLength => sequence.Length;
        public string ObjectiveText => new[] { "Explore the Drowned Halls", "Find a way through the reservoir", "Discover the lever sequence",
            "Activate the three levers", "Enter the Drainage Passage", "The Drowned Halls Cleared" }[objective];
        public string ProgressText => $"Levers: {PuzzleProgress}/{SequenceLength} | Iron Sword: {(SwordCollected ? "Collected" : "Available after puzzle")}";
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
            Notify("Water whispers beneath the stones. The drainage gate must lead onward.", 8);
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
                Notify("Wrong order: pressure trips the safety latch. All levers reset (0/3); no damage or lost items." +
                    (FailedAttempts >= 2 ? " Inspect the sluice diagram for a hint." : " Compare the function plates."), 9);
            }
            else
            {
                PuzzleProgress++;
                if (PuzzleProgress == sequence.Length)
                {
                    PuzzleSolved = true; objective = 4; gate.Open();
                    Notify("The drainage gate opens. An Iron Sword rests beside the passage.", 7);
                }
                else Notify($"Lever accepted — {PuzzleProgress}/{sequence.Length}. " + (id == 2 ? "Inlet closed; no new water enters." : "Drain open; pressure falls."), 6);
            }
            OnPuzzleChanged?.Invoke(); return true;
        }
        public bool TryCollectSword()
        {
            if (!CanProgress || player.State != CombatState.Normal || !PuzzleSolved || SwordCollected) return false;
            if (!player.GetComponent<PlayerRpg>().Inventory.TryAdd(ironSword, 1))
            { Notify("Inventory full. Make room, then return for the Iron Sword."); return false; }
            SwordCollected = true; Notify("Iron Sword acquired (+2 ATK). Equip it from Inventory; Rusty Sword is retained.", 7); return true;
        }
        public bool CompleteStage()
        {
            if (!CanProgress || !PuzzleSolved || !gate.IsOpen) return false;
            CompletionCount++; objective = 5; if(worldRegion == null){player.SuppressActionsThisFrame(); Time.timeScale = 0;}
            Notify("Beyond the drainage passage lies the Forgotten Archive.", 8); return true;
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
            restarting = false; OnPuzzleChanged?.Invoke(); Notify("Drowned Halls restarted from your arrival loadout.");
        }
    }
}

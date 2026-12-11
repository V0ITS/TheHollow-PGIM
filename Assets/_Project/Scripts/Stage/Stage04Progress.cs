using System;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using UnityEngine;

namespace TheHollowBelow.Stage
{
    public sealed partial class Stage04Progress : MonoBehaviour, IStageStatus
    {
        [SerializeField] private PlayerCombat player;
        [SerializeField] private Checkpoint startingCheckpoint;
        [SerializeField] private LastWarden boss;
        [SerializeField] private StageGate gate;
        [SerializeField] private ItemDefinition guardianBlade;
        private Health health, bossHealth;
        private PlayerRespawn respawn;
        private PlayerStageSnapshot entry;
        private float feedbackUntil;
        public const string Revelation = "Sang Warden tidak menjaga dungeon ini darimu. Ia menjaga dunia dari apa yang ada di bawah. Segel terakhir masih bertahan.";
        public PlayerCombat Player => player;
        public LastWarden Boss => boss;
        public bool BossDefeated { get; private set; }
        public bool SwordCollected { get; private set; }
        public int CompletionCount { get; private set; }
        public bool IsComplete => CompletionCount > 0;
        public string Title => "THE BROKEN SANCTUM";
        public string ObjectiveText => IsComplete ? "The Broken Sanctum tuntas" : BossDefeated ? (SwordCollected ? "Masuki Sealed Passage" : "Ambil Pedang Penjaga") : boss.Engaged ? "Hadapi The Last Warden" : "Dekati arena sang penjaga";
        public string ProgressText => $"Warden: {(BossDefeated ? "Dikalahkan" : "Belum dikalahkan")} | Pedang Penjaga: {(SwordCollected ? "Didapat" : "Tersegel")}";
        public string Feedback { get; private set; }
        public bool FeedbackVisible => Time.unscaledTime < feedbackUntil;
        public bool CanProgress => (worldRegion != null ? worldRegion.CanPlay : entry != null) && Time.timeScale > 0 && !health.IsDead && !IsComplete;
        public event Action OnRestarting;
        private void Awake() { health = player.GetComponent<Health>(); respawn = player.GetComponent<PlayerRespawn>(); bossHealth = boss.GetComponent<Health>(); }
        private void OnEnable() { if(worldRegion == null){respawn.OnRespawning += BeforeRespawn; respawn.OnRespawned += AfterRespawn;} bossHealth.OnDied += Defeated; boss.OnPhaseChanged += PhaseChanged; }
        private void OnDisable()
        {
            if (respawn != null) { respawn.OnRespawning -= BeforeRespawn; respawn.OnRespawned -= AfterRespawn; }
            if (bossHealth != null) bossHealth.OnDied -= Defeated;
            if (boss != null) boss.OnPhaseChanged -= PhaseChanged;
        }
        private void Start()
        {
            if(worldRegion != null)return;
            var incoming = StageTravel.Consume(); if (incoming != null) incoming.Restore(player);
            entry = new PlayerStageSnapshot(player); Time.timeScale = 1; respawn.SetCheckpoint(startingCheckpoint);
            player.SuppressActionsThisFrame(); health.GrantInvulnerability(2);
            Notify("The Last Warden masih memegang sumpahnya. Lewati ambang rune saat kamu siap; mundur akan mengulang ujiannya.",10);
        }
        public void Notify(string message,float seconds = 5) { Feedback = message; feedbackUntil = Time.unscaledTime+seconds; }
        private void PhaseChanged() => Notify("THE LAST STAND — Sumpahnya bertahan. Perhatikan setiap ancang-ancang; Judgment tidak bisa ditangkis.",7);
        private void Defeated() { if (BossDefeated) return; BossDefeated = true; gate.Open(); Notify(Revelation,22); }
        public bool TryCollectSword()
        {
            if (!CanProgress || player.State != CombatState.Normal || !BossDefeated || SwordCollected) return false;
            if (!player.GetComponent<PlayerRpg>().Inventory.TryAdd(guardianBlade,1)) { Notify("Inventaris penuh. Kosongkan tempat, lalu kembali untuk mengambil Pedang Penjaga."); return false; }
            SwordCollected = true; Notify("Pedang Penjaga didapat (+4 Serangan). Pakai dari Inventaris. " + Revelation,22); return true;
        }
        public bool CompleteStage()
        {
            if (!CanProgress || !BossDefeated || !SwordCollected || !gate.IsOpen) return false;
            CompletionCount++; if(worldRegion == null){player.SuppressActionsThisFrame(); Time.timeScale = 0;} Notify(Revelation,25); return true;
        }
        private void BeforeRespawn() { if (!BossDefeated) boss.ResetEncounter(); }
        private void AfterRespawn() { health.GrantInvulnerability(2); player.SuppressActionsThisFrame(); }
        public void RestartStage()
        {
            if(worldRegion != null){worldRegion.Session.Restart();return;}
            if (entry == null) return;
            Time.timeScale = 1; OnRestarting?.Invoke(); BossDefeated = SwordCollected = false; CompletionCount = 0;
            gate.ResetGate(); respawn.SetCheckpoint(startingCheckpoint); respawn.ResetToCheckpoint(); entry.Restore(player);
            health.GrantInvulnerability(2); player.SuppressActionsThisFrame(); Notify("Broken Sanctum diulang dengan perlengkapan saat kamu tiba.");
        }
    }
}

using System;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
using UnityEngine;

namespace TheHollowBelow.Stage
{
    public sealed partial class Stage03Progress : MonoBehaviour, IStageStatus
    {
        [SerializeField] private PlayerCombat player;
        [SerializeField] private Checkpoint startingCheckpoint;
        [SerializeField] private EnemyBrain[] enemies;
        [SerializeField] private StageGate gate;
        [SerializeField] private ArchiveReconstructionDefinition puzzle;
        private PlayerRespawn respawn;
        private Health health;
        private PlayerMemory memory;
        private PlayerStageSnapshot entry;
        private bool restarting, explored;
        private int lastSymbolFrame = -1;
        private float feedbackUntil;
        public PlayerCombat Player => player;
        public ArchiveReconstructionDefinition Puzzle => puzzle;
        public string Title => "THE FORGOTTEN ARCHIVE";
        public int FragmentCount => puzzle.CollectedCount(memory);
        public int PuzzleProgress { get; private set; }
        public bool PuzzleSolved { get; private set; }
        public int FailedAttempts { get; private set; }
        public string ContextHint => FailedAttempts < 2 ? "Tiga peristiwa, bukan tiga lokasi. Pulihkan fragmennya dan bandingkan apa yang terjadi sebelum dan sesudah tiap peristiwa di Jurnal." :
            "Petunjuk opsional: catatan itu berada di antara perlindungan dunia dan jaga terakhir sang penjaga. Cocokkan tiap peristiwa dengan simbolnya.";
        public int CompletionCount { get; private set; }
        public bool IsComplete => CompletionCount > 0;
        public string ObjectiveText => IsComplete ? "Lanjutkan ke Broken Sanctum" : PuzzleSolved ? "Masuki pintu keluar Sealed Archive" :
            FragmentCount == 3 ? (PuzzleProgress > 0 ? "Pulihkan segel arsip" : "Temukan urutannya di Jurnal") : explored ? "Pulihkan tiga fragmen memori" : "Jelajahi Forgotten Archive";
        public string ProgressText => $"Fragmen: {FragmentCount}/3 | Simbol: {PuzzleProgress}/{puzzle.Length}";
        public string Feedback { get; private set; }
        public bool FeedbackVisible => Time.unscaledTime < feedbackUntil;
        public const string Revelation = "Dungeon ini mengurung The Unremembered; ia dibangun agar makhluk itu tidak lolos.\nThe Last Warden tetap tinggal untuk melindungi segel terakhir.";
        public event Action OnRestarting;
        public event Action OnPuzzleChanged;
        public bool CanProgress => (worldRegion != null ? worldRegion.CanPlay : entry != null) && Time.timeScale > 0 && !health.IsDead && !IsComplete;
        private void Awake() { health = player.GetComponent<Health>(); respawn = player.GetComponent<PlayerRespawn>(); memory = player.GetComponent<PlayerMemory>(); }
        private void OnEnable() { if(worldRegion != null){worldRegion.Restored += PublishWorldRestore;return;} respawn.OnRespawning += BeforeRespawn; respawn.OnRespawned += AfterRespawn; }
        private void OnDisable() { if(worldRegion != null){worldRegion.Restored -= PublishWorldRestore;return;} respawn.OnRespawning -= BeforeRespawn; respawn.OnRespawned -= AfterRespawn; }
        private void Start()
        {
            puzzle.Validate();
            if(worldRegion != null)return;
            var incoming = StageTravel.Consume(); if (incoming != null) incoming.Restore(player);
            entry = new PlayerStageSnapshot(player); Time.timeScale = 1;
            respawn.SetCheckpoint(startingCheckpoint); AfterRespawn();
            Notify("Arsip kehidupan yang terlupakan. Pulihkan tiga memorinya; simbol-simbolnya akan memulihkan segel.", 9);
        }
        public void Notify(string message, float seconds = 4) { Feedback = message; feedbackUntil = Time.unscaledTime + seconds; }
        public void EnterArchive() { if (CanProgress) explored = true; }
        public bool IsSymbolActive(ArchiveSymbol symbol)
        { for (int i = 0; i < PuzzleProgress; i++) if (puzzle.Step(i) == symbol) return true; return false; }
        public bool ActivateSymbol(ArchiveSymbol symbol)
        {
            if (!CanProgress || player.State != CombatState.Normal || PuzzleSolved || !Enum.IsDefined(typeof(ArchiveSymbol), symbol) || lastSymbolFrame == Time.frameCount) return false;
            lastSymbolFrame = Time.frameCount;
            if (FragmentCount != 3) { Notify($"Segel belum lengkap. Pulihkan ketiga memori ({FragmentCount}/3)."); return false; }
            if (puzzle.Step(PuzzleProgress) != symbol)
            { PuzzleProgress = 0; FailedAttempts++; Notify("Urutan salah: kesaksiannya saling bertentangan. Semua simbol memudar (0/3); fragmenmu tetap aman." +
                (FailedAttempts >= 2 ? " Periksa indeks arsip untuk petunjuk." : " Bandingkan sebelum/sesudah di Jurnal."), 9); }
            else
            {
                PuzzleProgress++;
                if (PuzzleProgress == puzzle.Length) { PuzzleSolved = true; gate.Open(); Notify(Revelation, 20); }
                else Notify($"{symbol.Label()} dipulihkan — {PuzzleProgress}/{puzzle.Length}.");
            }
            OnPuzzleChanged?.Invoke(); return true;
        }
        public bool CompleteStage()
        {
            if (!CanProgress || !PuzzleSolved || !gate.IsOpen) return false;
            CompletionCount++; if(worldRegion == null){player.SuppressActionsThisFrame(); Time.timeScale = 0;} Notify(Revelation, 30); return true;
        }
        private void BeforeRespawn() { foreach (var enemy in enemies) if (restarting || !enemy.Health.IsDead) enemy.ResetEnemy(); }
        private void AfterRespawn() { health.GrantInvulnerability(2); player.SuppressActionsThisFrame(); }
        public void RestartStage()
        {
            if(worldRegion != null){worldRegion.Session.Restart();return;}
            if (entry == null) return;
            Time.timeScale = 1; restarting = true; OnRestarting?.Invoke();
            PuzzleProgress = CompletionCount = FailedAttempts = 0; PuzzleSolved = explored = false; lastSymbolFrame = -1;
            gate.ResetGate(); respawn.SetCheckpoint(startingCheckpoint); respawn.ResetToCheckpoint(); entry.Restore(player);
            AfterRespawn(); restarting = false; OnPuzzleChanged?.Invoke(); Notify("Forgotten Archive diulang dengan perlengkapan saat kamu tiba.");
        }
    }
}

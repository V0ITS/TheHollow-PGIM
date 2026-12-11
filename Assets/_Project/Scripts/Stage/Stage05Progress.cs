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
        public string ObjectiveText => IsComplete ? "Journey complete" : BossDefeated ? "Face the heart of the seal" : "Confront The Unremembered";
        public string ProgressText => IsComplete ? EndingTitle(Ending) : BossDefeated ? "Your deeds have already chosen — lay your hand upon the seal" : "The final seal awaits";
        public string Feedback { get; private set; }
        public bool FeedbackVisible => Time.unscaledTime < feedbackUntil;
        public string Revelation => "The ancient seal held The Unremembered, whose touch erases names and lives. The Last Warden guarded it for the world above. Ethan is an outsider, unbound by the old oath: the Hollow weighs not his words but what he has done." +
            (player.GetComponent<PlayerMemory>().HasFlag("memory.archive.last-guardian") ? " Your recovered Last Guardian memory gives his long vigil a name." : "") +
            (player.GetComponent<PlayerMemory>().HasAbility(EchoEnergy.CounterAbility) ? " The guardian's remembered stand helped you reach this place." : "") +
            (player.GetComponent<PlayerMemory>().HasFlag("memory.heart.witness") ? " The erased inscription asked that a stranger choose freely." : "");
        private HollowEnding fated;
        // Sealed in at the Unremembered's fall from the deeds recorded by ResolveLedger; computed live after a restore.
        public HollowEnding DeterminedEnding => fated != HollowEnding.None ? fated : ResolveLedger.Determine(player.GetComponent<PlayerMemory>());
        public string Reckoning => ResolveLedger.Reckoning(player.GetComponent<PlayerMemory>());
        public static string EndingTitle(HollowEnding ending) => ending == HollowEnding.Seal ? "THE SEAL" : ending == HollowEnding.Release ? "THE RELEASE" : "";
        public static string Consequence(HollowEnding ending) => ending == HollowEnding.Seal
            ? "Restore the seal. The Unremembered remains contained and the world keeps its memories. Ethan must remain below to keep the renewed seal intact. Protection will cost him the life he could have lived above."
            : "Break the seal. Ethan can escape the Hollow, but The Unremembered is released into the world, where names and identities may vanish. Freedom cannot promise what comes after it.";
        public string EndingText => SealCompleted
            ? "Ethan restores the ancient seal. The voices fall silent; the names preserved in the Memory Echoes endure. He remains beneath the earth to hold the darkness back. The world will not know his choice, but it will remember itself. He can still mourn the life beyond these stones."
            : "Ethan breaks the ancient seal. A path opens to the surface, and he escapes. Behind him, The Unremembered rises. In the world above, familiar names begin to fade. Ethan carries the knowledge of what his freedom released. The open sky offers no answer to that loss.";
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
            Notify("The final seal lies ahead. Cross the arena runes when ready; retreat resets the encounter.",10);
        }
        public void Notify(string message,float seconds = 5) { Feedback = message; feedbackUntil = Time.unscaledTime+seconds; }
        private void PhaseChanged() => Notify("THE UNRAVELING — The same threats return. Watch the pulse; dodge or leave its ring.",8);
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
            gate.ResetGate(); respawn.SetCheckpoint(startingCheckpoint); respawn.ResetToCheckpoint(); entry.Restore(player); AfterRespawn(); UpdateCore(); Notify("Heart of the Hollow restarted from your arrival loadout.");
        }
    }
}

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
            ? "A restoration, not a choice of ending: the watch must be lit before the barrier can be renewed. Names can be recorded only once sheltered. Read the three role plates; each role is used once."
            : "The oath reads: 'Not jailers of the innocent, we stand between the Hollow and the world above.' Which emblem represents that duty? Read the three role plates. This optional reading does not open the arena.";
        public string Hint => FailedAttempts < 2 ? Clue : IsFinal
            ? "Optional hint: this is a restoration procedure, not the Archive's history. The watch enables protection; protection enables remembrance. Match roles to symbols."
            : "Optional hint: consider the oath's purpose. Choose protection of the world, not the record or the keeper himself.";
        private void OnEnable() { Status.OnRestarting += ResetReading; Refresh(); }
        private void OnDisable() { if (stage != null) Status.OnRestarting -= ResetReading; }
        public void Inspect() { if (CanRead) Status.Notify(Solved ? "The inscription is restored. " + Clue : Hint, 20); }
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
                Status.Notify("The reading contradicts the inscription. All marks reset; no health, items or ending choices lost." +
                    (FailedAttempts >= 2 ? " Inspect the inscription for an optional hint." : " Compare the role plates."), 12);
            }
            else
            {
                Progress++;
                Status.Notify(Solved ? (IsFinal
                    ? "The restored inscription glows: a keeper sustains the barrier so names endure. Understanding the mechanism does not decide its fate. Both choices remain yours."
                    : "The oath relief glows: the guardians protected the world, not a prison within. The arena remains open; approach when ready.")
                    : "The mark holds (" + Progress + "/3). Consider which role can now follow.", 16);
            }
            Refresh(); return true;
        }
        private void ResetReading() { Progress = FailedAttempts = 0; consumedFrame = -1; Refresh(); }
        private void Refresh() { if (restoredVisual != null) restoredVisual.SetActive(Solved); }
    }
}

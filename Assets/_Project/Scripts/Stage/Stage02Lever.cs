using UnityEngine;

namespace TheHollowBelow.Stage
{
    public sealed class Stage02Lever : StageInteractable
    {
        [SerializeField] private Stage02Progress stage;
        [SerializeField, Range(1, 3)] private int leverId = 1;
        [SerializeField, Min(.1f)] private float interactionRadius = 2.5f;
        [SerializeField] private Transform handle;
        public int Id => leverId;
        public override string Prompt => "Aktifkan " + new[] { "I — Pembuangan", "II — Saluran Masuk", "III — Pengangkat Gerbang" }[leverId - 1];
        public override string InputPrompt => "[E] " + Prompt + " | [Square]";
        public override bool IsAvailable => !stage.PuzzleSolved;
        public override float GetInteractionRadius(float defaultRadius) => Mathf.Max(.1f, interactionRadius);
        private void OnEnable() { stage.OnPuzzleChanged += Refresh; Refresh(); }
        private void OnDisable() => stage.OnPuzzleChanged -= Refresh;
        private void Refresh() { if (handle != null) handle.localRotation = Quaternion.Euler(stage.IsLeverActive(leverId) ? -45 : 35, 0, 0); }
        public override void Interact()
        {
            var interaction = stage.Player.GetComponent<StageInteraction>(); interaction.RefreshTarget();
            if (interaction.Current == this) stage.ActivateLever(leverId);
        }
    }
}

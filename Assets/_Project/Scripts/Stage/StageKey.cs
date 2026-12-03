using UnityEngine;

namespace TheHollowBelow.Stage
{
    public sealed class StageKey : StageInteractable
    {
        [SerializeField] private Stage01Progress stage;
        [SerializeField, Min(0.1f)] private float interactionRadius = 2.5f;
        public override string Prompt => "Pick Up Forsaken Gate Key";
        public override string InputPrompt => "[E] " + Prompt + "  |  [Square]";
        // Distance and solid-wall LOS only; the player's facing is intentionally irrelevant.
        public override float GetInteractionRadius(float defaultRadius) => Mathf.Max(0.1f, interactionRadius);
        public override bool IsAvailable => !stage.HasKey;
        public override void Interact() => stage.CollectKey();
    }
}

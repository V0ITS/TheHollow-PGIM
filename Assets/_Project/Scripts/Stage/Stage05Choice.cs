using UnityEngine;

namespace TheHollowBelow.Stage
{
    public sealed class Stage05Choice : StageInteractable
    {
        [SerializeField] private Stage05Progress stage;
        [SerializeField] private HollowEnding choice;
        public HollowEnding Choice => choice;
        public override string Prompt => "Lay your hand upon the heart of the seal";
        public override string InputPrompt => "[E] " + Prompt + " | [Square]";
        // Only the altar of the fate Ethan's deeds have earned answers; the other stays cold.
        public override bool IsAvailable => stage.BossDefeated && !stage.IsComplete && !stage.ChoicePending && choice == stage.DeterminedEnding;
        public override float GetInteractionRadius(float defaultRadius) => 2.5f;
        public override void Interact()
        {
            var interaction = stage.Player.GetComponent<StageInteraction>(); interaction.RefreshTarget();
            if (interaction.Current == this) stage.PreviewChoice(choice);
        }
    }
}

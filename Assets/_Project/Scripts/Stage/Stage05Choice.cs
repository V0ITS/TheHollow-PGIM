using UnityEngine;

namespace TheHollowBelow.Stage
{
    public sealed class Stage05Choice : StageInteractable
    {
        [SerializeField] private Stage05Progress stage;
        [SerializeField] private HollowEnding choice;
        public HollowEnding Choice => choice;
        public override string Prompt => "Inspect " + Stage05Progress.EndingTitle(choice);
        public override string InputPrompt => "[E] " + Prompt + " | [Square]";
        public override bool IsAvailable => stage.BossDefeated && !stage.IsComplete && !stage.ChoicePending;
        public override float GetInteractionRadius(float defaultRadius) => 2.5f;
        public override void Interact()
        {
            var interaction = stage.Player.GetComponent<StageInteraction>(); interaction.RefreshTarget();
            if (interaction.Current == this) stage.PreviewChoice(choice);
        }
    }
}

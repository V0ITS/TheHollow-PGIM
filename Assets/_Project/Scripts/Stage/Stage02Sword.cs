using UnityEngine;

namespace TheHollowBelow.Stage
{
    public sealed class Stage02Sword : StageInteractable
    {
        [SerializeField] private Stage02Progress stage;
        [SerializeField] private GameObject visual;
        [SerializeField, Min(.1f)] private float interactionRadius = 2.5f;
        public override string Prompt => "Ambil Pedang Besi (+2 Serangan)";
        public override string InputPrompt => "[E] " + Prompt + " | [Square]";
        public override bool IsAvailable => stage.PuzzleSolved && !stage.SwordCollected;
        public override float GetInteractionRadius(float defaultRadius) => Mathf.Max(.1f, interactionRadius);
        private void Update() { if (visual != null) visual.SetActive(!stage.SwordCollected); }
        public override void Interact()
        {
            var interaction = stage.Player.GetComponent<StageInteraction>(); interaction.RefreshTarget();
            if (interaction.Current == this) stage.TryCollectSword();
        }
    }
}

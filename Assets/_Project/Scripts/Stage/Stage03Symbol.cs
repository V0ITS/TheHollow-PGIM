using TheHollowBelow.Memory;
using UnityEngine;

namespace TheHollowBelow.Stage
{
    public sealed class Stage03Symbol : StageInteractable
    {
        [SerializeField] private Stage03Progress stage;
        [SerializeField] private ArchiveSymbol symbol;
        [SerializeField, Min(.1f)] private float interactionRadius = 2.5f;
        [SerializeField] private GameObject activatedVisual;
        public ArchiveSymbol Symbol => symbol;
        public override string Prompt => "Pulihkan " + symbol.Label() + (stage.FragmentCount < 3 ? " — pulihkan ketiga fragmen dulu" : "");
        public override string InputPrompt => "[E] " + Prompt + " | [Square]";
        public override bool IsAvailable => !stage.PuzzleSolved && !stage.IsComplete;
        public override float GetInteractionRadius(float defaultRadius) => Mathf.Max(.1f, interactionRadius);
        private void OnEnable() { stage.OnPuzzleChanged += Refresh; Refresh(); }
        private void OnDisable() => stage.OnPuzzleChanged -= Refresh;
        private void Refresh() { if (activatedVisual != null) activatedVisual.SetActive(stage.IsSymbolActive(symbol)); }
        public override void Interact()
        {
            var interaction = stage.Player.GetComponent<StageInteraction>(); interaction.RefreshTarget();
            if (interaction.Current == this) stage.ActivateSymbol(symbol);
        }
    }
}

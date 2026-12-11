using UnityEngine;

namespace TheHollowBelow.Stage
{
    public sealed class StageGateInteraction : StageInteractable
    {
        [SerializeField] private Stage01Progress stage;
        public override string Prompt => stage.HasKey ? "Unlock Forsaken Gate" : "Inspect Locked Gate";
        public override bool IsAvailable => !stage.GateUnlocked;
        public override void Interact() { if (stage.HasKey) stage.UnlockGate(); else stage.InspectGate(); }
    }
}

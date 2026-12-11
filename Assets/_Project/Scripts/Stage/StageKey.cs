using UnityEngine;

namespace TheHollowBelow.Stage
{
    // The Forsaken Gate key, kept in an old chest: interacting opens the chest (animated) and then collects the key.
    public sealed class StageKey : StageInteractable
    {
        [SerializeField] private Stage01Progress stage;
        [SerializeField, Min(0.1f)] private float interactionRadius = 2.5f;
        private KeyChest chest;
        public override string Prompt => "Buka peti tua";
        public override string InputPrompt => "[E] " + Prompt + "  |  [Square]";
        // Distance and solid-wall LOS only; the player's facing is intentionally irrelevant.
        public override float GetInteractionRadius(float defaultRadius) => Mathf.Max(0.1f, interactionRadius);
        public override bool IsAvailable => !stage.HasKey && (chest == null || !chest.Opening);
        private void Start() { if (chest == null) chest = KeyChest.Create(gameObject, () => stage.CollectKey()); }
        public override void Interact()
        {
            if (chest == null || stage.HasKey) { stage.CollectKey(); return; }
            if (stage.Objective != StageObjective.LocateKey)
            { stage.Notify("Peti tua bertanda cincin terbelah. Ada yang bergemerincing di dalamnya. Periksa dulu gerbang besi di aula."); return; }
            chest.BeginOpening();
        }
    }
}

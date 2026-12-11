using TheHollowBelow.Stage;
using UnityEngine;

namespace TheHollowBelow.Memory
{
    public sealed class MemoryEchoPickup : StageInteractable
    {
        [SerializeField] private MemoryEchoDefinition definition;
        [SerializeField] private PlayerMemory recipient;
        [SerializeField] private GameObject visual;
        [SerializeField, Min(.1f)] private float interactionRadius = 2.5f;
        public MemoryEchoDefinition Definition => definition;
        public void BindWorld(PlayerMemory player)
        {
            if(isActiveAndEnabled && recipient != null)recipient.OnChanged -= RefreshVisual;
            recipient = player;
            if(isActiveAndEnabled){recipient.OnChanged += RefreshVisual;RefreshVisual();}
        }
        public override string Prompt => "Pulihkan Memori: " + (definition != null ? definition.DisplayName : "Tak Dikenal");
        public override string InputPrompt => "[E] " + Prompt + " | [Square]";
        public override float GetInteractionRadius(float defaultRadius) => Mathf.Max(.1f, interactionRadius);
        public override bool IsAvailable => definition != null && recipient != null && !recipient.IsCollected(definition.Id);
        private void OnEnable() { if (!TryGetComponent<MemoryEchoPresence>(out _)) gameObject.AddComponent<MemoryEchoPresence>(); if (recipient != null) recipient.OnChanged += RefreshVisual; RefreshVisual(); }
        private void OnDisable() { if (recipient != null) recipient.OnChanged -= RefreshVisual; }
        private void RefreshVisual() { if (visual != null) visual.SetActive(IsAvailable); }
        public override void Interact()
        {
            // Even direct calls must pass the shared range/LOS/pause/death target validation.
            if (!IsAvailable) return;
            var interaction = recipient.GetComponent<StageInteraction>();
            if (interaction == null) return;
            interaction.RefreshTarget();
            if (interaction.Current == this) recipient.TryCollect(definition);
        }
    }
}

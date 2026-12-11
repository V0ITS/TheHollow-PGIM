using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using UnityEngine;

namespace TheHollowBelow.Stage
{
    [RequireComponent(typeof(PlayerCombat), typeof(PlayerInputHandler))]
    public sealed class StageInteraction : MonoBehaviour
    {
        [SerializeField] private StageInteractable[] targets;
        [SerializeField] private float range = 2.3f;
        private PlayerCombat combat;
        private PlayerInputHandler input;
        private Health health;
        private int consumedFrame = -1;
        public StageInteractable Current { get; private set; }
        // Runtime-spawned interactables that live outside a region's bound target list (e.g. lost echoes).
        public static readonly System.Collections.Generic.List<StageInteractable> Roaming = new System.Collections.Generic.List<StageInteractable>();
        public void BindTargets(StageInteractable[] regionalTargets)
        { targets = regionalTargets ?? System.Array.Empty<StageInteractable>(); Current = null; }
        public event System.Action OnInteracted;
        // Presentation hook (audio): the interactable about to be used.
        public static event System.Action<StageInteractable> OnAnyInteracting;
        private bool CanInteract => Time.timeScale > 0 && !health.IsDead && combat.State == CombatState.Normal && !combat.ActionsSuppressedThisFrame;
        private void Awake() { combat = GetComponent<PlayerCombat>(); input = GetComponent<PlayerInputHandler>(); health = GetComponent<Health>(); }
        private void Update() { RefreshTarget(); if (input.Pressed("Gameplay/Interact")) TryInteract(); }
        public void RefreshTarget()
        {
            Current = null; if (!CanInteract) return;
            float closest = float.PositiveInfinity;
            foreach (var target in System.Linq.Enumerable.Concat(targets ?? System.Array.Empty<StageInteractable>(), Roaming))
            {
                if (target == null || !target.isActiveAndEnabled || !target.IsAvailable) continue;
                Vector3 origin = transform.position + Vector3.up * 0.9f;
                Vector3 end = target.transform.position + Vector3.up * 0.9f;
                float distance = Vector3.Distance(origin, end);
                if (distance > target.GetInteractionRadius(range) || distance > closest) continue;
                bool blocked = false;
                foreach (var hit in Physics.RaycastAll(origin, (end - origin).normalized, distance, ~0, QueryTriggerInteraction.Ignore))
                {
                    if (hit.collider.GetComponentInParent<Health>() == health || hit.collider.GetComponentInParent<StageInteractable>() == target) continue;
                    blocked = true; break;
                }
                if (!blocked) { Current = target; closest = distance; }
            }
        }
        public bool TryInteract()
        {
            RefreshTarget();
            if (!CanInteract || Current == null || consumedFrame == Time.frameCount) return false;
            consumedFrame = Time.frameCount; combat.InvalidateCombo(); OnAnyInteracting?.Invoke(Current); Current.Interact(); OnInteracted?.Invoke(); return true;
        }
    }
}

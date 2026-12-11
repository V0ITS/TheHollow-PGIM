using TheHollowBelow.Player;
using UnityEngine;

namespace TheHollowBelow.Stage
{
    public sealed class Stage04Zone : MonoBehaviour
    {
        [SerializeField] private Stage04Progress stage;
        // Stay permits retry after a full inventory/reward visit without requiring a precise trigger re-entry.
        private void OnTriggerStay(Collider other)
        { if (other.GetComponentInParent<PlayerCombat>() == stage.Player) stage.CompleteStage(); }
    }
}

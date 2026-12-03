using TheHollowBelow.Player;
using UnityEngine;

namespace TheHollowBelow.Stage
{
    public sealed class StageZone : MonoBehaviour
    {
        [SerializeField] private Stage01Progress stage;
        [SerializeField] private bool exit;
        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerCombat>() != stage.Player) return;
            if (exit) stage.CompleteStage(); else stage.EnterHall();
        }
    }
}

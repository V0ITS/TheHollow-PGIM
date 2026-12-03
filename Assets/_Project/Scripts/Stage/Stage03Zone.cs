using TheHollowBelow.Player;
using UnityEngine;

namespace TheHollowBelow.Stage
{
    public sealed class Stage03Zone : MonoBehaviour
    {
        [SerializeField] private Stage03Progress stage;
        [SerializeField] private bool exit;
        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerCombat>() != stage.Player) return;
            if (exit) stage.CompleteStage(); else stage.EnterArchive();
        }
    }
}

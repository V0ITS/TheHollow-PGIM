using TheHollowBelow.Player;
using UnityEngine;

namespace TheHollowBelow.Stage
{
    public sealed class Stage02Zone : MonoBehaviour
    {
        [SerializeField] private Stage02Progress stage;
        [SerializeField] private int area;
        [SerializeField] private bool exit;
        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerCombat>() != stage.Player) return;
            if (exit) stage.CompleteStage(); else stage.EnterArea(area);
        }
    }
}

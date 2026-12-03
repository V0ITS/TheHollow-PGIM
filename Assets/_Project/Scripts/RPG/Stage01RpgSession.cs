using TheHollowBelow.Stage;
using UnityEngine;

namespace TheHollowBelow.RPG
{
    [RequireComponent(typeof(Stage01Progress))]
    public sealed class Stage01RpgSession : MonoBehaviour
    {
        [SerializeField] private PlayerRpg player;
        private Stage01Progress stage;
        private void Awake() => stage = GetComponent<Stage01Progress>();
        private void OnEnable() => stage.OnRestarting += ResetSession;
        private void OnDisable() => stage.OnRestarting -= ResetSession;
        private void ResetSession() => player.ResetSession();
    }
}

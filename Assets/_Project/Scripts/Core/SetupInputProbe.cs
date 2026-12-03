using UnityEngine;
using UnityEngine.InputSystem;

namespace TheHollowBelow.Core
{
    /// <summary>Temporary setup diagnostic; does not implement player gameplay.</summary>
    public sealed class SetupInputProbe : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputActions;
        private InputActionAsset runtimeActions;
        private InputAction move;
        private string lastAction = "Belum ada input";

        private void OnEnable()
        {
            if (inputActions == null)
            {
                Debug.LogError("SetupInputProbe membutuhkan HollowInputActions.", this);
                enabled = false;
                return;
            }

            runtimeActions = Instantiate(inputActions);
            move = runtimeActions.FindAction("Gameplay/Move", true);
            foreach (InputAction action in runtimeActions)
                action.performed += OnAction;
            runtimeActions.Enable();
        }

        private void OnAction(InputAction.CallbackContext context)
        {
            lastAction = context.action.name;
        }

        private void OnDisable()
        {
            if (runtimeActions == null) return;
            runtimeActions.Disable();
            foreach (InputAction action in runtimeActions)
                action.performed -= OnAction;
            Destroy(runtimeActions);
            runtimeActions = null;
            move = null;
        }

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(20, 20, 460, 200), GUI.skin.box);
            GUILayout.Label("THE HOLLOW BELOW | Iterasi 01 - Project Setup");
            GUILayout.Label("Scene greybox URP. Ethan masih berupa placeholder statis.");
            GUILayout.Space(10);
            GUILayout.Label("WASD: Move | LMB: Attack | RMB: Special | Space: Dodge");
            GUILayout.Label("E: Interact | Q: Potion | Tab: Inventory | Esc: Pause");
            GUILayout.Label($"Move: {(move == null ? Vector2.zero : move.ReadValue<Vector2>())}");
            GUILayout.Label($"Input terakhir: {lastAction}");
            GUILayout.Label("Binding diuji di sini; aksi gameplay belum diimplementasikan.");
            GUILayout.EndArea();
        }
    }
}

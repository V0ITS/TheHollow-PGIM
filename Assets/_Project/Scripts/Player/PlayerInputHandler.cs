using UnityEngine;
using UnityEngine.InputSystem;

namespace TheHollowBelow.Player
{
    [RequireComponent(typeof(PlayerInput))]
    public sealed class PlayerInputHandler : MonoBehaviour
    {
        private PlayerInput playerInput;
        private InputAction move;
        private InputAction aim;
        private InputActionMap gameplay;
        private InputActionMap ui;

        public Vector2 Move => isActiveAndEnabled && move != null ? move.ReadValue<Vector2>() : Vector2.zero;
        public Vector2 Aim => isActiveAndEnabled && aim != null ? aim.ReadValue<Vector2>() : Vector2.zero;
        public string ControlScheme => playerInput != null ? playerInput.currentControlScheme : string.Empty;

        public bool Pressed(string actionPath) => isActiveAndEnabled && playerInput != null &&
            playerInput.actions != null && playerInput.actions.FindAction(actionPath, true).WasPressedThisFrame();
        public bool Held(string actionPath) => isActiveAndEnabled && playerInput != null &&
            playerInput.actions != null && playerInput.actions.FindAction(actionPath,true).IsPressed();
        public bool Released(string actionPath) => isActiveAndEnabled && playerInput != null &&
            playerInput.actions != null && playerInput.actions.FindAction(actionPath,true).WasReleasedThisFrame();

        private void OnEnable()
        {
            playerInput = GetComponent<PlayerInput>();
            if (playerInput.actions == null)
            {
                Debug.LogError("PlayerInput requires the HollowInputActions asset.", this);
                enabled = false;
                return;
            }
            gameplay = playerInput.actions.FindActionMap("Gameplay", true);
            ui = playerInput.actions.FindActionMap("UI", true);
            move = gameplay.FindAction("Move", true);
            aim = gameplay.FindAction("Aim", true);
            gameplay.Enable();
            ui.Enable();
        }

        private void OnDisable()
        {
            gameplay?.Disable();
            ui?.Disable();
        }
    }
}

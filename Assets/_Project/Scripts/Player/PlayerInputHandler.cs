using UnityEngine;
using UnityEngine.InputSystem;

namespace TheHollowBelow.Player
{
    [RequireComponent(typeof(PlayerInput))]
    public sealed class PlayerInputHandler : MonoBehaviour
    {
        private PlayerInput playerInput;
        private InputAction move;
        private InputAction look;
        private InputActionMap gameplay;
        private InputActionMap ui;

        public Vector2 Move => isActiveAndEnabled && move != null ? move.ReadValue<Vector2>() : Vector2.zero;
        // Camera look: mouse delta in pixels this frame, or right stick deflection (-1..1).
        public Vector2 Look => isActiveAndEnabled && look != null ? look.ReadValue<Vector2>() : Vector2.zero;
        public bool LookFromPointer => look != null && look.activeControl != null && look.activeControl.device is Pointer;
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
            look = gameplay.FindAction("Look", true);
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

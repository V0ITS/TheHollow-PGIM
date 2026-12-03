using UnityEngine;

namespace TheHollowBelow.Player
{
    [RequireComponent(typeof(CharacterController), typeof(PlayerInputHandler))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private Transform movementCamera;
        [SerializeField, Min(0)] private float walkSpeed = 4.5f;
        [SerializeField, Min(0.01f)] private float acceleration = 24f;
        [SerializeField, Min(0.01f)] private float rotationSpeed = 12f;
        [SerializeField] private float gravity = -9.81f;
        [SerializeField, Min(1)] private float terminalSpeed = 30f;

        private CharacterController controller;
        private PlayerInputHandler input;
        private Vector3 horizontalVelocity;
        private float verticalVelocity;
        private bool movementLocked;
        private Vector3 dodgeVelocity;
        private float dodgeRemaining;
        public bool IsDodging => dodgeRemaining > 0;
        public Vector3 MovementDirection => CameraRelative(Vector2.ClampMagnitude(input.Move, 1f));

        public void SetMovementLocked(bool value)
        {
            movementLocked = value;
            if (value) horizontalVelocity = Vector3.zero;
        }

        public void BeginDodge(Vector3 direction, float distance, float duration)
        {
            dodgeRemaining = Mathf.Max(0.01f, duration);
            dodgeVelocity = Vector3.ProjectOnPlane(direction, Vector3.up).normalized * distance / dodgeRemaining;
            horizontalVelocity = Vector3.zero;
        }

        public void ResetMotion()
        {
            dodgeRemaining = 0;
            horizontalVelocity = Vector3.zero;
            verticalVelocity = 0;
        }
        public bool IsGrounded => controller != null && controller.isGrounded;
        public Vector3 FacingDirection => transform.forward;
        public float WalkSpeed => walkSpeed;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            input = GetComponent<PlayerInputHandler>();
            if (movementCamera == null && Camera.main != null) movementCamera = Camera.main.transform;
            if (movementCamera == null)
            {
                Debug.LogError("PlayerController requires a movement camera.", this);
                enabled = false;
            }
        }

        public Vector3 CameraRelative(Vector2 value)
        {
            Vector3 forward = Vector3.ProjectOnPlane(movementCamera.forward, Vector3.up).normalized;
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            return forward * value.y + right * value.x;
        }

        private void Update()
        {
            if (!controller.enabled || movementCamera == null || Time.timeScale <= 0) return;
            float dt = Time.deltaTime;
            if (IsDodging)
            {
                float step = Mathf.Min(dt, dodgeRemaining);
                dodgeRemaining = Mathf.Max(0, dodgeRemaining - dt);
                if (controller.isGrounded && verticalVelocity < 0) verticalVelocity = -2f;
                verticalVelocity = Mathf.Max(verticalVelocity + gravity * dt, -terminalSpeed);
                controller.Move(dodgeVelocity * step + Vector3.up * verticalVelocity * dt);
                return;
            }
            Vector3 movement = CameraRelative(Vector2.ClampMagnitude(input.Move, 1f));
            if (movementLocked) movement = Vector3.zero;
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, movement * walkSpeed, acceleration * dt);
            Vector3 facing = input.Aim.sqrMagnitude > 0.0001f ? CameraRelative(input.Aim) : movement;
            if (!movementLocked && facing.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(facing), 1f - Mathf.Exp(-rotationSpeed * dt));

            if (controller.isGrounded && verticalVelocity < 0) verticalVelocity = -2f;
            verticalVelocity = Mathf.Max(verticalVelocity + gravity * dt, -terminalSpeed);
            CollisionFlags flags = controller.Move((horizontalVelocity + Vector3.up * verticalVelocity) * dt);
            if ((flags & CollisionFlags.Above) != 0 && verticalVelocity > 0) verticalVelocity = 0;
        }

        private void OnDisable()
        {
            ResetMotion();
        }

        private void OnValidate()
        {
            gravity = -Mathf.Max(0.01f, Mathf.Abs(gravity));
        }
    }
}

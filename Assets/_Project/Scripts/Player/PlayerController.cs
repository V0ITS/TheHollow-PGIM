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
        private float dodgeRemaining, dodgeDuration;
        public bool IsDodging => dodgeRemaining > 0;
        public Vector3 MovementDirection => CameraRelative(Vector2.ClampMagnitude(input.Move, 1f));

        public void SetMovementLocked(bool value)
        {
            movementLocked = value;
            if (value) horizontalVelocity = Vector3.zero;
        }

        public void BeginDodge(Vector3 direction, float distance, float duration)
        {
            dodgeRemaining = dodgeDuration = Mathf.Max(0.01f, duration);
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
        public Transform LockTarget { get; set; }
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

        public Vector3 CameraForward
        {
            get
            {
                Vector3 forward = Vector3.ProjectOnPlane(movementCamera.forward, Vector3.up);
                // Looking straight down leaves no planar forward; fall back to the camera's up vector.
                if (forward.sqrMagnitude < 0.0001f) forward = Vector3.ProjectOnPlane(movementCamera.up, Vector3.up);
                return forward.normalized;
            }
        }

        public Vector3 CameraRelative(Vector2 value)
        {
            Vector3 forward = CameraForward;
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            return forward * value.y + right * value.x;
        }

        // Instant turn used when an action commits (attack), so the strike goes where the player intends.
        public void FaceTowards(Vector3 direction)
        {
            direction = Vector3.ProjectOnPlane(direction, Vector3.up);
            if (direction.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(direction);
        }

        private void Update()
        {
            if (!controller.enabled || movementCamera == null || Time.timeScale <= 0) return;
            float dt = Time.deltaTime;
            if (IsDodging)
            {
                float step = Mathf.Min(dt, dodgeRemaining);
                // Ease-out burst: 1.6x average speed at launch falling to 0.4x; the integral keeps the authored distance.
                float u0 = 1 - dodgeRemaining / dodgeDuration, u1 = 1 - (dodgeRemaining - step) / dodgeDuration;
                float profile = (1.6f * (u1 - u0) - .6f * (u1 * u1 - u0 * u0)) / Mathf.Max(1e-5f, u1 - u0);
                dodgeRemaining = Mathf.Max(0, dodgeRemaining - dt);
                if (dodgeRemaining <= 0) horizontalVelocity = dodgeVelocity * .25f; // carry momentum into locomotion
                if (controller.isGrounded && verticalVelocity < 0) verticalVelocity = -2f;
                verticalVelocity = Mathf.Max(verticalVelocity + gravity * dt, -terminalSpeed);
                controller.Move(dodgeVelocity * profile * step + Vector3.up * verticalVelocity * dt);
                return;
            }
            Vector3 movement = CameraRelative(Vector2.ClampMagnitude(input.Move, 1f));
            if (movementLocked) movement = Vector3.zero;
            // Exponential response: quick start, soft settle; braking is slightly firmer than accelerating.
            Vector3 desired = movement * walkSpeed;
            float response = acceleration * (desired.sqrMagnitude < horizontalVelocity.sqrMagnitude ? .55f : .42f);
            horizontalVelocity = Vector3.Lerp(horizontalVelocity, desired, 1f - Mathf.Exp(-response * dt));
            if (!movementLocked && movement.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(movement), 1f - Mathf.Exp(-rotationSpeed * dt));
            else if (!movementLocked && LockTarget != null)
            {
                // Locked on and standing: square up to the foe.
                Vector3 toTarget = Vector3.ProjectOnPlane(LockTarget.position - transform.position, Vector3.up);
                if (toTarget.sqrMagnitude > .01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(toTarget), 1f - Mathf.Exp(-rotationSpeed * .8f * dt));
            }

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

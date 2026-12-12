using TheHollowBelow.Combat;
using TheHollowBelow.UI;
using UnityEngine;

namespace TheHollowBelow.Player
{
    // Orbit camera behind Ethan (action-game style). The cursor is locked and hidden only while playing and is
    // enforced every frame, so menus always show it and gameplay never leaks it. Mouse look is lightly smoothed,
    // the view drifts back behind Ethan while running without camera input, and tapping lock-on with no target recentres it.
    [RequireComponent(typeof(Camera))]
    public sealed class ThirdPersonCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 pivotOffset = new Vector3(0, 1.55f, 0);
        [SerializeField] private float shoulderOffset = 0.4f;
        [SerializeField, Min(1)] private float distance = 4.2f;
        [SerializeField, Min(0.1f)] private float minDistance = 0.5f;
        [SerializeField, Range(-89, 0)] private float minPitch = -30f;
        [SerializeField, Range(0, 89)] private float maxPitch = 70f;
        [SerializeField, Range(-30, 60)] private float defaultPitch = 14f;
        [Tooltip("Degrees per mouse pixel.")]
        [SerializeField, Min(0)] private float mouseSensitivity = 0.12f;
        [Tooltip("Degrees per second at full right-stick deflection.")]
        [SerializeField, Min(0)] private float stickSpeed = 200f;
        [SerializeField] private bool invertY;
        [SerializeField, Min(0)] private float followSmoothTime = 0.05f;
        [SerializeField, Min(0.01f)] private float collisionRadius = 0.25f;
        [SerializeField, Min(0)] private float zoomOutSpeed = 6f;
        [SerializeField] private LayerMask collisionMask = Physics.DefaultRaycastLayers;
        [SerializeField, Range(30, 90)] private float fieldOfView = 60f;

        private readonly RaycastHit[] hits = new RaycastHit[16];
        private PlayerInputHandler input;
        private Health targetHealth;
        private Stage01HUD hud;
        private float nextHudSearch;
        private float yaw, pitch, currentDistance;
        private Vector3 pivot, pivotVelocity, lastTargetPosition;

        public float Yaw => yaw;
        public float DefaultPitch => defaultPitch;
        public float Pitch => pitch;
        // Scripted framing (the awakening): the caller sets the view every frame while it owns the shot.
        public void SetView(float newYaw, float newPitch) { yaw = Mathf.Repeat(newYaw, 360f); pitch = Mathf.Clamp(newPitch, minPitch, maxPitch); }
        private Vector2 smoothedLook; private int settleFrames; private float lastLookTime, recenterUntil;
        // Lock-on pressed with nothing to lock: swing the view behind Ethan.
        public static void Recenter() { if (active != null) active.recenterUntil = Time.unscaledTime + .35f; }

        private void OnEnable()
        {
            active = this;
            if (target == null)
            {
                Debug.LogError("ThirdPersonCamera requires a target.", this);
                enabled = false;
                return;
            }
            var view = GetComponent<Camera>();
            view.orthographic = false;
            view.fieldOfView = fieldOfView;
            view.nearClipPlane = Mathf.Min(view.nearClipPlane, 0.1f);
            input = target.GetComponent<PlayerInputHandler>();
            targetHealth = target.GetComponent<Health>();
            SnapToTarget();
        }

        private void OnDisable() => SetCursorLocked(false);

        // Places the camera directly behind the target's facing, e.g. after spawn, respawn or restart.
        public void SnapToTarget()
        {
            if (target == null) return;
            yaw = target.eulerAngles.y;
            pitch = defaultPitch;
            pivot = target.position + pivotOffset;
            pivotVelocity = Vector3.zero;
            currentDistance = distance;
            Apply(true);
        }

        private void LateUpdate()
        {
            if (target == null) return;
            bool focus = GameplayFocus();
            // Re-entering play: drop the first frames of mouse delta so the view does not jump from the unlock.
            if (focus && Cursor.lockState != CursorLockMode.Locked) settleFrames = 3;
            SetCursorLocked(focus);
            if (!focus) smoothedLook = Vector2.zero;
            if (focus && input != null)
            {
                Vector2 look = input.Look;
                if (settleFrames > 0) { settleFrames--; look = Vector2.zero; }
                if (input.LookFromPointer) { smoothedLook = Vector2.Lerp(smoothedLook, look, 1f - Mathf.Exp(-Time.unscaledDeltaTime / .025f)); look = smoothedLook; }
                if (look.sqrMagnitude > .0001f) { lastLookTime = Time.unscaledTime; recenterUntil = 0; }
                if (invertY) look.y = -look.y;
                if (LockTarget != null) look = Vector2.zero; // locked: view is owned by the target
                if (input.LookFromPointer) { yaw += look.x * mouseSensitivity; pitch -= look.y * mouseSensitivity; }
                else { yaw += look.x * stickSpeed * Time.deltaTime; pitch -= look.y * stickSpeed * 0.6f * Time.deltaTime; }
                yaw = Mathf.Repeat(yaw, 360f);
            }
            if (LockTarget != null)
            {
                Vector3 to = LockTarget.position + Vector3.up * 1.1f - (target.position + pivotOffset);
                Vector3 flat = Vector3.ProjectOnPlane(to, Vector3.up);
                if (flat.sqrMagnitude > .25f)
                {
                    float k = 1f - Mathf.Exp(-9f * Time.unscaledDeltaTime);
                    yaw = Mathf.LerpAngle(yaw, Quaternion.LookRotation(flat).eulerAngles.y, k);
                    float desiredPitch = Mathf.Clamp(-Mathf.Atan2(to.y, flat.magnitude) * Mathf.Rad2Deg + 12f, minPitch, maxPitch);
                    pitch = Mathf.Lerp(pitch, desiredPitch, k * .6f);
                }
            }
            else if (focus && Time.timeScale > 0)
            {
                float behind = target.eulerAngles.y;
                if (Time.unscaledTime < recenterUntil)
                { float k = 1f - Mathf.Exp(-14f * Time.unscaledDeltaTime); yaw = Mathf.LerpAngle(yaw, behind, k); pitch = Mathf.Lerp(pitch, defaultPitch, k); }
                else if (Time.unscaledTime - lastLookTime > 1.4f && Vector3.ProjectOnPlane(target.position - lastTargetPosition, Vector3.up).magnitude > .02f)
                {
                    // Gentle auto-follow: only drifts toward Ethan's back when he runs sideways/away, never yanks.
                    float gap = Mathf.DeltaAngle(yaw, behind); if (Mathf.Abs(gap) < 150f) yaw += gap * (1f - Mathf.Exp(-.9f * Time.deltaTime));
                }
            }
            lastTargetPosition = target.position;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            pivot = Vector3.SmoothDamp(pivot, target.position + pivotOffset, ref pivotVelocity, followSmoothTime);
            Apply(false);
        }

        private void Apply(bool immediate)
        {
            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
            Vector3 arm = rotation * new Vector3(shoulderOffset, 0, -distance);
            float allowed = ArmLength(pivot, arm);
            // Pull in instantly when blocked, ease back out so the view does not snap after passing a pillar.
            currentDistance = immediate || allowed < currentDistance ? allowed
                : Mathf.MoveTowards(currentDistance, allowed, zoomOutSpeed * Time.deltaTime);
            Vector3 shake = Vector3.zero;
            if (shakeAmount > .001f && !immediate)
            {
                float time = Time.unscaledTime * 38f;
                shake = rotation * new Vector3(Mathf.PerlinNoise(time, 0) - .5f, Mathf.PerlinNoise(0, time) - .5f, 0) * shakeAmount;
                shakeAmount = Mathf.MoveTowards(shakeAmount, 0, Time.unscaledDeltaTime * shakeDecay);
            }
            transform.SetPositionAndRotation(pivot + arm.normalized * currentDistance + shake, rotation);
            if (baseFov > 0)
            {
                fovPunch = Mathf.MoveTowards(fovPunch, 0, Time.unscaledDeltaTime * 14f);
                var cam = GetComponent<Camera>(); if (cam != null) cam.fieldOfView = baseFov - fovPunch;
                if (fovPunch <= 0) baseFov = -1;
            }
        }

        private float shakeAmount, shakeDecay = 1, fovPunch, baseFov = -1;
        public static Transform LockTarget { get; set; }
        // Brief field-of-view squeeze for cinematic beats (deathblow).
        public static void Punch(float degrees)
        {
            if (active == null) return; var cam = active.GetComponent<Camera>(); if (cam == null) return;
            if (active.baseFov < 0) active.baseFov = cam.fieldOfView; active.fovPunch = degrees;
        }
        private static ThirdPersonCamera active;
        // Brief trauma shake for heavy impacts (deathblows, stance breaks, boss slams).
        public static void Shake(float amount, float seconds)
        {
            if (active == null || !active.isActiveAndEnabled) return;
            active.shakeAmount = Mathf.Max(active.shakeAmount, amount); active.shakeDecay = active.shakeAmount / Mathf.Max(.05f, seconds);
        }

        // Collider-free scenery the camera must not pass behind (procedural ruin walls), registered per owner and
        // dropped automatically when the owner is destroyed (region unloaded).
        private static readonly System.Collections.Generic.List<(Object owner, Bounds box)> blockers = new System.Collections.Generic.List<(Object, Bounds)>();
        public static void RegisterBlockers(Object owner, System.Collections.Generic.IEnumerable<Bounds> boxes) { foreach (var b in boxes) blockers.Add((owner, b)); }

        private float ArmLength(Vector3 origin, Vector3 arm)
        {
            float length = arm.magnitude, allowed = length;
            blockers.RemoveAll(b => b.owner == null);
            var ray = new Ray(origin, arm / length);
            foreach (var (_, box) in blockers)
            {
                var padded = box; padded.Expand(collisionRadius * 2);
                if (!padded.Contains(origin) && padded.IntersectRay(ray, out float d) && d < allowed) allowed = d;
            }
            int count = Physics.SphereCastNonAlloc(origin, collisionRadius, arm / length, hits, length, collisionMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                var hit = hits[i];
                // Ignore Ethan, enemies and anything already overlapping the pivot.
                if (hit.distance <= 0 || hit.collider.transform.IsChildOf(target) || hit.collider.GetComponentInParent<Health>() != null) continue;
                allowed = Mathf.Min(allowed, hit.distance);
            }
            return Mathf.Clamp(allowed, Mathf.Min(minDistance, length), length);
        }

        private bool GameplayFocus()
        {
            if (Time.timeScale <= 0 || !Application.isFocused || (targetHealth != null && targetHealth.IsDead)) return false;
            if (hud == null && Time.unscaledTime >= nextHudSearch)
            {
                hud = FindAnyObjectByType<Stage01HUD>();
                nextHudSearch = Time.unscaledTime + 1f;
            }
            return hud == null || !hud.MenuVisible;
        }

        private static void SetCursorLocked(bool locked)
        {
            var mode = locked ? CursorLockMode.Locked : CursorLockMode.None;
            if (Cursor.lockState != mode) Cursor.lockState = mode;
            if (Cursor.visible == locked) Cursor.visible = !locked;
        }
    }
}

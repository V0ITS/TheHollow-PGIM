using TheHollowBelow.Combat;
using UnityEngine;

namespace TheHollowBelow.Player
{
    // Target lock (middle mouse / R3): camera holds the foe, attacks and standing guard face it.
    // Flick the mouse or right stick sideways to switch; lock breaks on death, distance or lost sight.
    public sealed class LockOnSystem : MonoBehaviour
    {
        private const float Range = 15f, BreakRange = 19f, SightGrace = 1.4f;
        private PlayerInputHandler input;
        private PlayerController movement;
        private Health self;
        private float lostSightAt = -1, switchReadyAt;
        public static Health Current { get; private set; }

        private void Awake() { input = GetComponent<PlayerInputHandler>(); movement = GetComponent<PlayerController>(); self = GetComponent<Health>(); }
        private void OnDisable() => Release();

        public void Release()
        {
            Current = null; ThirdPersonCamera.LockTarget = null; if (movement != null) movement.LockTarget = null;
        }
        private void Set(Health target)
        {
            Current = target; lostSightAt = -1;
            ThirdPersonCamera.LockTarget = target != null ? target.transform : null;
            movement.LockTarget = target != null ? target.transform : null;
        }

        private static bool Valid(Health h) => h != null && !h.IsDead && h.isActiveAndEnabled && h.gameObject.activeInHierarchy;
        private bool Visible(Health h) => IncomingHitResolver.HasLineOfSight(transform.position + Vector3.up * 1.3f, h.transform.position + Vector3.up * 1.1f, self, h);

        // Best candidate: in front of the camera, near the screen centre, close, unobstructed. side: -1/+1 picks the next foe left/right.
        private Health Pick(int side = 0)
        {
            var camera = Camera.main; if (camera == null) return null;
            Health best = null; float bestScore = float.MaxValue;
            Vector3 currentScreen = Current != null ? camera.WorldToViewportPoint(Current.transform.position) : new Vector3(.5f, .5f, 1);
            foreach (var posture in FindObjectsByType<PostureSystem>(FindObjectsSortMode.None))
            {
                var h = posture.GetComponent<Health>();
                if (!Valid(h) || h == Current || h == self) continue;
                float d = Vector3.Distance(transform.position, h.transform.position); if (d > Range) continue;
                Vector3 v = camera.WorldToViewportPoint(h.transform.position + Vector3.up);
                if (v.z <= 0 || v.x < -.1f || v.x > 1.1f) continue;
                if (side != 0 && Mathf.Sign(v.x - currentScreen.x) != side) continue;
                if (!Visible(h)) continue;
                float score = side == 0 ? Mathf.Abs(v.x - .5f) * 12 + d * .35f : Mathf.Abs(v.x - currentScreen.x) * 10 + d * .2f;
                if (score < bestScore) { bestScore = score; best = h; }
            }
            return best;
        }

        private void Update()
        {
            if (Time.timeScale <= 0) return;
            if (self.IsDead) { if (Current != null) Release(); return; }
            if (input.Pressed("Gameplay/LockOn")) { if (Current != null) Release(); else { var t = Pick(); if (t != null) Set(t); else ThirdPersonCamera.Recenter(); } }
            if (Current == null) return;
            if (!Valid(Current) || Vector3.Distance(transform.position, Current.transform.position) > BreakRange)
            { var next = Pick(); Release(); if (next != null && !Valid(Current)) Set(next); return; }
            if (!Visible(Current)) { if (lostSightAt < 0) lostSightAt = Time.time; else if (Time.time - lostSightAt > SightGrace) { Release(); return; } }
            else lostSightAt = -1;
            // Switch targets with a deliberate sideways flick.
            float flick = input.Look.x * (input.LookFromPointer ? 1f : 12f);
            if (Mathf.Abs(flick) > 9f && Time.unscaledTime >= switchReadyAt)
            { var next = Pick(flick > 0 ? 1 : -1); if (next != null) Set(next); switchReadyAt = Time.unscaledTime + .35f; }
        }
    }
}

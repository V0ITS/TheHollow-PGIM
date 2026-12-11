using TheHollowBelow.Combat;
using TheHollowBelow.Memory;
using UnityEngine;

namespace TheHollowBelow.Player
{
    // Ember Flare (G / D-pad up): a short-range burst of shrine fire from Ethan's off hand.
    // Costs Echo Energy, light damage, heavy posture pressure and a brief stagger — a tool for opening guards.
    public sealed class EmberSkill : MonoBehaviour
    {
        public const int Cost = 25;
        public const float Cooldown = 5f, Range = 3.6f, Arc = 140f;
        // Cast clock (unchanged): the flare releases ReleaseDelay after the press, the cast ends at CastDuration.
        public const float ReleaseDelay = .18f, CastDuration = .5f;
        public float CastElapsed => Time.time - (castEnds - CastDuration);
        private PlayerCombat combat;
        private PlayerController movement;
        private PlayerInputHandler input;
        private PlayerStats stats;
        private EchoEnergy energy;
        private Health self;
        private float ready, castAt = -1, castEnds;
        public float CooldownRemaining => Mathf.Max(0, ready - Time.time);
        public bool Ready => energy != null && energy.Current >= Cost && CooldownRemaining <= 0;
        public bool Casting => castEnds > Time.time;
        public int Uses { get; private set; }

        private void Awake()
        {
            combat = GetComponent<PlayerCombat>(); movement = GetComponent<PlayerController>(); input = GetComponent<PlayerInputHandler>();
            stats = GetComponent<PlayerStats>(); energy = GetComponent<EchoEnergy>(); self = GetComponent<Health>();
        }
        private void OnEnable() => PostureSystem.OnAnyDeathblow += Refund;
        private void OnDisable() { PostureSystem.OnAnyDeathblow -= Refund; if (Casting) { castEnds = 0; movement.SetMovementLocked(false); } }
        private void Refund(PostureSystem p, Vector3 at) { if (energy != null) energy.Gain(20); }

        public bool TryCast()
        {
            if (Time.timeScale <= 0 || self.IsDead || Casting || combat.State != CombatState.Normal || combat.ActionsSuppressedThisFrame || CooldownRemaining > 0) return false;
            if (energy == null || !energy.TrySpend(Cost)) return false;
            var target = LockOnSystem.Current;
            movement.FaceTowards(target != null ? target.transform.position - transform.position : movement.MovementDirection.sqrMagnitude > .01f ? movement.MovementDirection : transform.forward);
            ready = Time.time + Cooldown; castAt = Time.time + ReleaseDelay; castEnds = Time.time + CastDuration; Uses++;
            movement.SetMovementLocked(true); return true;
        }

        private void Update()
        {
            if (input.Pressed("Gameplay/Skill")) TryCast();
            if (!Casting) { if (castEnds > 0) { castEnds = 0; if (combat.State == CombatState.Normal && !self.IsDead) movement.SetMovementLocked(false); } return; }
            combat.SuppressActionsThisFrame();
            if (castAt > 0 && Time.time >= castAt) { castAt = -1; Release(); }
        }

        private void Release()
        {
            Vector3 origin = transform.position + Vector3.up * 1.1f + transform.forward * .5f;
            CombatVFX.Flare(origin, transform.forward);
            foreach (var posture in FindObjectsByType<PostureSystem>(FindObjectsSortMode.None))
            {
                var h = posture.GetComponent<Health>(); if (h == null || h.IsDead || h == self) continue;
                Vector3 delta = Vector3.ProjectOnPlane(h.transform.position - transform.position, Vector3.up);
                if (delta.magnitude > Range || Vector3.Angle(transform.forward, delta) > Arc * .5f) continue;
                if (!IncomingHitResolver.HasLineOfSight(origin, h.transform.position + Vector3.up, self, h)) continue;
                h.TakeDamage(DamageCalculator.Calculate(stats.Attack, h.Defense, .7f));
                posture.Add(posture.Maximum * (posture.IsBoss ? .18f : .45f));
                if (h.TryGetComponent<StaggerSystem>(out var stagger)) stagger.Apply(.5f);
            }
        }
    }
}

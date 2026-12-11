using UnityEngine;

namespace TheHollowBelow.Combat
{
    public enum HitResult { Invalid, Duplicate, Parried, Invulnerable, Damaged, Guarded }

    // One token per attack against the single player, also used by projectiles.
    public sealed class IncomingHit
    {
        public readonly Health Owner;
        public readonly int AttackPower;
        public readonly bool Parryable;
        public bool Consumed { get; internal set; }
        public IncomingHit(Health owner, int attackPower, bool parryable)
        { Owner = owner; AttackPower = attackPower; Parryable = parryable; }
    }

    public static class IncomingHitResolver
    {
        private static readonly RaycastHit[] Hits = new RaycastHit[64];

        // Health-bearing actors don't occlude each other; solid environment does.
        public static bool HasLineOfSight(Vector3 from, Vector3 to, Health source, Health target)
        {
            Vector3 delta = to - from;
            if (delta.sqrMagnitude < 0.0001f) return true;
            int count = Physics.RaycastNonAlloc(from, delta.normalized, Hits, delta.magnitude, ~0, QueryTriggerInteraction.Ignore);
            if (count == Hits.Length) return false; // Fail closed instead of losing an obstacle in a full buffer.
            for (int i = 0; i < count; i++)
            {
                var health = Hits[i].collider.GetComponentInParent<Health>();
                if (health == source || health == target || health != null) continue;
                return false;
            }
            return true;
        }

        public static HitResult Resolve(IncomingHit hit, Health target, Vector3 contactOrigin, bool checkLineOfSight = true)
        {
            if (hit == null || target == null || target.IsDead || hit.Owner == null || hit.Owner.IsDead || target == hit.Owner || Time.timeScale <= 0)
                return HitResult.Invalid;
            if (hit.Consumed) return HitResult.Duplicate;
            if (checkLineOfSight && !HasLineOfSight(contactOrigin, target.transform.position + Vector3.up * 0.9f, hit.Owner, target))
                return HitResult.Invalid;
            hit.Consumed = true;
            var parry = target.GetComponent<ParrySystem>();
            if (hit.Parryable && !hit.Owner.IsDead && parry != null && parry.TryIntercept(hit)) return HitResult.Parried;
            if (target.IsInvulnerable) return HitResult.Invulnerable;
            if(parry!=null && parry.TryGuard(hit))
            { target.TakeDamage(Mathf.Max(1,Mathf.CeilToInt(DamageCalculator.Calculate(hit.AttackPower,target.Defense)*.5f)));return HitResult.Guarded; }
            return target.TakeDamage(DamageCalculator.Calculate(hit.AttackPower, target.Defense)) > 0 ? HitResult.Damaged : HitResult.Invalid;
        }
    }
}

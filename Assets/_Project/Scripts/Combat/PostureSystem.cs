using System;
using UnityEngine;

namespace TheHollowBelow.Combat
{
    // Enemy balance meter (posture). Hits and especially parries fill it; a full meter breaks the
    // foe's stance, opening a Deathblow window. Recovers after a short pause, slower when the foe is wounded.
    [RequireComponent(typeof(Health))]
    public sealed class PostureSystem : MonoBehaviour
    {
        [SerializeField, Min(1)] private float maximum = 100;
        [SerializeField, Min(.1f)] private float brokenDuration = 2.6f;
        [SerializeField, Min(0)] private float hitFactor = .75f;
        [SerializeField] private bool boss;
        private Health health;
        private StaggerSystem stagger;
        private float brokenUntil, lastChange = -99;
        private bool applyingDeathblow;
        public float Maximum => maximum;
        public float Current { get; private set; }
        public float Ratio => Mathf.Clamp01(Current / maximum);
        public bool IsBoss => boss;
        public bool IsBroken => brokenUntil > 0 && Time.time < brokenUntil && health != null && !health.IsDead;
        public float BrokenRemaining => IsBroken ? brokenUntil - Time.time : 0;
        public float SinceChange => Time.time - lastChange;
        public static event Action<PostureSystem> OnAnyBroken;
        public static event Action<PostureSystem, Vector3> OnAnyDeathblow;

        public void Configure(float max, bool isBoss)
        {
            maximum = Mathf.Max(1, max); boss = isBoss; brokenDuration = isBoss ? 2.2f : 2.8f; hitFactor = isBoss ? .55f : .8f;
            Current = Mathf.Min(Current, maximum);
        }
        private void Awake() { health = GetComponent<Health>(); stagger = GetComponent<StaggerSystem>(); }
        private void OnEnable() { health.OnDamaged += Damaged; health.OnHealthChanged += HealthChanged; }
        private void OnDisable() { health.OnDamaged -= Damaged; health.OnHealthChanged -= HealthChanged; ResetPosture(); }
        private void Damaged(int applied) { if (!applyingDeathblow) Add(applied * hitFactor); }
        // Full health (encounter reset, respawn, world restore) clears the meter.
        private void HealthChanged(int current, int max) { if (current >= max) ResetPosture(); }
        public void ResetPosture() { Current = 0; brokenUntil = 0; }

        public void Add(float amount)
        {
            if (amount <= 0 || health.IsDead || IsBroken || Time.timeScale <= 0) return;
            Current = Mathf.Min(maximum, Current + amount); lastChange = Time.time;
            if (Current >= maximum) Break();
        }
        // A deflected strike shakes the attacker far more than a landed blow.
        public void AddDeflect(int attackPower) => Add(maximum * (boss ? .17f : .34f) + attackPower * .6f);
        private void Break()
        {
            brokenUntil = Time.time + brokenDuration; Current = maximum;
            if (stagger != null) { stagger.ResetStagger(); stagger.Apply(brokenDuration); }
            OnAnyBroken?.Invoke(this);
        }
        // Ambush: a strike from behind on a foe that never noticed the player lands as a Deathblow without a broken stance.
        public int ApplyAmbush(int strikeDamage, Vector3 point)
        {
            if (boss || health.IsDead) return 0;
            brokenUntil = Time.time + .01f; return ApplyDeathblow(strikeDamage, point);
        }
        // Deathblow: ordinary foes fall outright; bosses lose a large share and regain their stance.
        public int ApplyDeathblow(int strikeDamage, Vector3 point)
        {
            if (!IsBroken) return 0;
            int damage = boss ? Mathf.Max(strikeDamage * 3, Mathf.CeilToInt(health.MaxHP * .22f)) : health.CurrentHP;
            applyingDeathblow = true;
            int applied;
            try { applied = health.TakeDamage(damage); }
            finally { applyingDeathblow = false; }
            Current = 0; brokenUntil = 0; lastChange = Time.time;
            if (stagger != null) { stagger.ResetStagger(); if (!health.IsDead) stagger.Apply(.45f); }
            if (applied > 0) OnAnyDeathblow?.Invoke(this, point);
            return applied;
        }

        private void Update()
        {
            if (Time.timeScale <= 0 || health.IsDead) return;
            if (brokenUntil > 0 && Time.time >= brokenUntil) { brokenUntil = 0; Current = maximum * .45f; lastChange = Time.time; }
            if (IsBroken || Current <= 0 || Time.time - lastChange < 1.6f) return;
            float vitality = Mathf.Lerp(.3f, 1f, (float)health.CurrentHP / health.MaxHP);
            Current = Mathf.Max(0, Current - maximum * (boss ? .06f : .14f) * vitality * Time.deltaTime);
        }
    }
}

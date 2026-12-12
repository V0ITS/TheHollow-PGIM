using System;
using UnityEngine;

namespace TheHollowBelow.Combat
{
    [DisallowMultipleComponent]
    public sealed class Health : MonoBehaviour
    {
        [SerializeField, Min(1)] private int maxHP = 100;
        [SerializeField, Min(0)] private int defense;
        private int currentHP;
        private bool initialized;
        private float invulnerableUntil;
        private bool worldNotificationsDeferred;
        public int MaxHP => Mathf.Max(1, maxHP);
        public int CurrentHP { get { Initialize(); return currentHP; } }
        public int Defense { get => defense; set => defense = Mathf.Max(0, value); }
        public bool IsDead => CurrentHP == 0;
        public bool IsInvulnerable => Time.time < invulnerableUntil;
        public event Action<int> OnDamaged;
        public event Action<int, int> OnHealthChanged;
        public event Action OnDied;
        // Presentation hook (VFX/audio) for any combat death; not raised by world-state restoration.
        public static event Action<Health> OnAnyDied;

        private void Awake() => Initialize();
        private void Initialize()
        {
            if (initialized) return;
            initialized = true;
            currentHP = MaxHP;
        }

        // HP a single blow cannot push below (a boss phase threshold); 0 means no floor.
        public int DamageFloor { get; set; }

        public int TakeDamage(int amount)
        {
            if (amount <= 0 || IsDead || IsInvulnerable) return 0;
            int applied = Mathf.Min(amount, currentHP - Mathf.Clamp(DamageFloor, 0, currentHP));
            if (applied <= 0) return 0;
            currentHP -= applied;
            bool died = currentHP == 0;
            OnDamaged?.Invoke(applied);
            OnHealthChanged?.Invoke(currentHP, MaxHP);
            if (died) { OnDied?.Invoke(); OnAnyDied?.Invoke(this); }
            return applied;
        }

        public void Heal(int amount)
        {
            if (amount <= 0 || IsDead) return;
            currentHP += Mathf.Min(amount, MaxHP - currentHP);
            OnHealthChanged?.Invoke(currentHP, MaxHP);
        }

        public void SetMaxHP(int value)
        {
            Initialize();
            maxHP = Mathf.Max(1, value);
            currentHP = Mathf.Min(currentHP, MaxHP);
            if(!worldNotificationsDeferred)OnHealthChanged?.Invoke(currentHP, MaxHP);
        }

        public void GrantInvulnerability(float seconds) => invulnerableUntil = Mathf.Max(invulnerableUntil, Time.time + Mathf.Max(0, seconds));
        public void ClearInvulnerability() => invulnerableUntil = 0;
        public void RestoreWorldDefeat(bool defeated)
        { Initialize(); currentHP = defeated ? 0 : MaxHP; ClearInvulnerability(); }
        public void DeferWorldNotifications(bool defer) => worldNotificationsDeferred = defer;
        public void PublishWorldHealth() => OnHealthChanged?.Invoke(CurrentHP, MaxHP);
        // Scene handoff/restart only; does not simulate damage or emit combat/death rewards.
        public void RestoreCurrentHP(int value)
        {
            Initialize(); currentHP = Mathf.Clamp(value, 1, MaxHP); ClearInvulnerability();
            if(!worldNotificationsDeferred)OnHealthChanged?.Invoke(currentHP, MaxHP);
        }

        public void ResetHealth()
        {
            initialized = true;
            currentHP = MaxHP;
            ClearInvulnerability();
            OnHealthChanged?.Invoke(currentHP, MaxHP);
        }

        private void OnValidate() { maxHP = Mathf.Max(1, maxHP); defense = Mathf.Max(0, defense); }
    }
}

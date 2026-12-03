using System;
using UnityEngine;

namespace TheHollowBelow.Combat
{
    [RequireComponent(typeof(Health))]
    public sealed class StaggerSystem : MonoBehaviour
    {
        [SerializeField] private bool canStagger = true;
        [SerializeField, Min(0.01f)] private float duration = 1;
        private Health health;
        private float until;
        public bool IsStaggered => health != null && !health.IsDead && Time.time < until;
        public event Action OnStaggered;
        private void Awake() => health = GetComponent<Health>();
        public bool Apply(float minimumDuration = 0)
        {
            if (!isActiveAndEnabled || health.IsDead || !canStagger) return false;
            until = Mathf.Max(until, Time.time + Mathf.Max(duration, minimumDuration));
            OnStaggered?.Invoke(); return true;
        }
        public void ResetStagger() => until = 0;
    }
}

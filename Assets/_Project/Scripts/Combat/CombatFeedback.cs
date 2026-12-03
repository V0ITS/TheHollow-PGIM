using TheHollowBelow.Player;
using UnityEngine;

namespace TheHollowBelow.Combat
{
    [RequireComponent(typeof(Health))]
    public sealed class CombatFeedback : MonoBehaviour
    {
        [SerializeField] private LineRenderer swing;
        private Health health;
        private PlayerCombat combat;
        private Renderer[] renderers;
        private MaterialPropertyBlock properties;
        private float flashUntil, swingUntil;
        private WeaponVisualPolish polish;
        private EncounterFeedback encounter;
        private void Awake()
        {
            health = GetComponent<Health>(); combat = GetComponent<PlayerCombat>();
            polish = GetComponent<WeaponVisualPolish>();
            encounter = GetComponent<EncounterFeedback>();
            renderers = GetComponentsInChildren<Renderer>(); properties = new MaterialPropertyBlock();
        }
        private void OnEnable()
        {
            health.OnDamaged += Damaged;
            if (combat != null) { combat.OnAttackStarted += Attack; combat.OnDodgeStarted += Dodge; }
        }
        private void OnDisable()
        {
            health.OnDamaged -= Damaged;
            if (combat != null) { combat.OnAttackStarted -= Attack; combat.OnDodgeStarted -= Dodge; }
            foreach (var renderer in renderers) if (renderer != null && renderer != swing) renderer.SetPropertyBlock(null);
            if (swing != null) swing.enabled = false;
        }
        private void Damaged(int amount) => flashUntil = Time.time + 0.15f;
        private void Dodge() => flashUntil = Time.time + 0.2f;
        private void Attack(bool special, float range, float arc)
        {
            if (swing == null) return;
            if (polish != null && polish.isActiveAndEnabled) { swing.enabled=false; return; }
            swing.enabled = true; swingUntil = Time.time + 0.2f;
            swing.positionCount = 25;
            swing.startWidth = swing.endWidth = special ? 0.16f : 0.08f;
            swing.startColor = swing.endColor = special ? Color.cyan : Color.white;
            for (int i = 0; i < 25; i++)
            {
                Vector3 direction = Quaternion.AngleAxis(-arc * 0.5f + arc * i / 24f, Vector3.up) * transform.forward;
                swing.SetPosition(i, transform.position + Vector3.up * 0.12f + direction * range);
            }
        }
        private void Update()
        {
            if (swing != null && Time.time >= swingUntil) swing.enabled = false;
            // EncounterFeedback owns material feedback when present; retain the legacy fallback.
            if (encounter != null && encounter.isActiveAndEnabled) return;
            foreach (var renderer in renderers)
            {
                if (renderer == null || renderer == swing) continue;
                if (!health.IsDead && Time.time >= flashUntil) { renderer.SetPropertyBlock(null); continue; }
                properties.Clear();
                properties.SetColor("_BaseColor", health.IsDead ? new Color(0.15f, 0.15f, 0.17f) : (health.IsInvulnerable ? Color.cyan : Color.red));
                renderer.SetPropertyBlock(properties);
            }
        }
    }
}

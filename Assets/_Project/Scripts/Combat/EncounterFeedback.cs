using TheHollowBelow.Enemies;
using UnityEngine;

namespace TheHollowBelow.Combat
{
    [RequireComponent(typeof(Health))]
    public sealed class EncounterFeedback : MonoBehaviour
    {
        [SerializeField] private Transform visual;
        private Health health;
        private EnemyBrain enemy;
        private ParrySystem parry;
        private TheHollowBelow.Player.PlayerCombat combat;
        private Renderer[] renderers;
        private MaterialPropertyBlock block;
        private float flashUntil;
        private Color flash;
        private Quaternion rest;
        private EnemyVisualAdapter presentation;
        private void Awake()
        {
            health = GetComponent<Health>(); enemy = GetComponent<EnemyBrain>(); parry = GetComponent<ParrySystem>();
            presentation = GetComponent<EnemyVisualAdapter>();
            combat = GetComponent<TheHollowBelow.Player.PlayerCombat>();
            renderers = (visual != null ? visual : transform).GetComponentsInChildren<Renderer>();
            block = new MaterialPropertyBlock(); if (visual != null) rest = visual.localRotation;
        }
        private void OnEnable()
        {
            health.OnDamaged += Damaged;
            if (combat != null) combat.OnDodgeStarted += Dodged;
            if (parry != null) { parry.OnStarted += Started; parry.OnSucceeded += Succeeded; parry.OnFailed += Failed; }
        }
        private void OnDisable()
        {
            health.OnDamaged -= Damaged;
            if (combat != null) combat.OnDodgeStarted -= Dodged;
            if (parry != null) { parry.OnStarted -= Started; parry.OnSucceeded -= Succeeded; parry.OnFailed -= Failed; }
            foreach (var renderer in renderers) renderer.SetPropertyBlock(null);
        }
        private void Damaged(int value) { flash = Color.red; flashUntil = Time.time + 0.15f; }
        private void Dodged() { flash = new Color(.4f,.7f,.8f); flashUntil = Time.time + .12f; }
        private void Started() { flash = Color.cyan; flashUntil = Time.time + 0.2f; }
        private void Succeeded() { flash = Color.white; flashUntil = Time.time + 0.3f; }
        private void Failed() { flash = new Color(0.6f, 0.3f, 0.1f); flashUntil = Time.time + 0.15f; }
        private void LateUpdate()
        {
            Color? color = null; float tilt = 0;
            if (enemy != null)
            {
                switch (enemy.State)
                {
                    case EnemyState.Alert: color = Color.yellow; break;
                    case EnemyState.Windup: color = enemy.Kind == EnemyKind.ArcaneWisp ? Color.cyan : new Color(1, 0.5f, 0); tilt = -25; break;
                    case EnemyState.Attack: color = Color.white; tilt = 35; break;
                    case EnemyState.Staggered: color = Color.cyan; tilt = -40; break;
                }
            }
            if (Time.time < flashUntil) color = flash;
            if (health.IsDead) { color = Color.gray; tilt = 80; }
            foreach (var renderer in renderers)
            {
                if (!color.HasValue) { renderer.SetPropertyBlock(null); continue; }
                block.Clear(); block.SetColor("_BaseColor", color.Value); renderer.SetPropertyBlock(block);
            }
            if (visual != null && presentation == null) visual.localRotation = rest * Quaternion.Euler(tilt, 0, 0);
        }
    }
}

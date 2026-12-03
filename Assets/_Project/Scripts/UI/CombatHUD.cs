using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using UnityEngine;

namespace TheHollowBelow.UI
{
    [DefaultExecutionOrder(-200)]
    public sealed class CombatHUD : MonoBehaviour
    {
        [SerializeField] private PlayerCombat player;
        [SerializeField] private TrainingDummy dummy;
        private PlayerInputHandler input;
        private Health health;
        private float previousTimeScale = 1;
        public bool IsPaused { get; private set; }
        public string HPText => $"Ethan HP: {health.CurrentHP} / {health.MaxHP}";
        public bool GameOverVisible => health.IsDead;
        private void Awake() { input = player.GetComponent<PlayerInputHandler>(); health = player.GetComponent<Health>(); }
        private void Update()
        {
            if (input.Pressed("UI/Pause")) SetPaused(!IsPaused);
            else if (IsPaused && input.Pressed("UI/Cancel")) SetPaused(false);
            else if (health.IsDead && input.Pressed("UI/Submit")) Respawn();
            else if (IsPaused && input.Pressed("Gameplay/Interact")) ResetDummy();
            else if (IsPaused && input.Pressed("Gameplay/SpecialAttack")) TestDamage();
        }
        public void SetPaused(bool value)
        {
            if (value == IsPaused) return;
            player.SuppressActionsThisFrame();
            if (value) { previousTimeScale = Time.timeScale; Time.timeScale = 0; }
            else Time.timeScale = previousTimeScale;
            IsPaused = value;
        }
        public void Respawn()
        {
            player.SuppressActionsThisFrame();
            player.GetComponent<PlayerRespawn>().Respawn();
            SetPaused(false);
        }
        public void ResetDummy() { player.SuppressActionsThisFrame(); dummy.ResetDummy(); }
        public void TestDamage()
        {
            // Explicit diagnostic damage, not a gameplay action while paused.
            player.SuppressActionsThisFrame();
            health.TakeDamage(DamageCalculator.Calculate(30, health.Defense));
        }
        private void OnDisable() { if (IsPaused) SetPaused(false); }
        private void OnGUI()
        {
            if (health == null || dummy == null) return;
            GUI.Box(new Rect(12, 12, 340, 155), "Combat Test — Phase 4");
            GUI.Label(new Rect(24, 40, 310, 24), HPText);
            GUI.Box(new Rect(24, 67, 300, 16), GUIContent.none);
            Color old = GUI.color; GUI.color = Color.red;
            GUI.DrawTexture(new Rect(26, 69, 296f * health.CurrentHP / health.MaxHP, 12), Texture2D.whiteTexture);
            GUI.color = old;
            GUI.Label(new Rect(24, 88, 310, 24), $"Dummy HP: {dummy.Health.CurrentHP} / {dummy.Health.MaxHP}");
            GUI.Label(new Rect(24, 113, 310, 24), $"Wide Slash: {player.SpecialRemaining:F1}s | Dodge: {player.DodgeRemaining:F1}s");
            GUI.Label(new Rect(24, 138, 310, 24), "Escape / Options: pause + diagnostics");
            if (!IsPaused && !health.IsDead) return;
            float x = Mathf.Max(12, (Screen.width - 380) * 0.5f), y = 180;
            GUI.Box(new Rect(x, y, 380, 220), health.IsDead ? "GAME OVER" : "PAUSED — diagnostics");
            if (health.IsDead)
            {
                if (GUI.Button(new Rect(x + 20, y + 40, 340, 32), "Respawn — Enter / Cross")) Respawn();
            }
            else if (GUI.Button(new Rect(x + 20, y + 40, 340, 32), "Resume — Escape / Options / Circle")) SetPaused(false);
            if (GUI.Button(new Rect(x + 20, y + 85, 340, 32), "Reset Dummy — E / Square (paused)")) ResetDummy();
            if (GUI.Button(new Rect(x + 20, y + 130, 340, 32), "Test Damage 25 — RMB / R1 (paused)")) TestDamage();
            GUI.Label(new Rect(x + 20, y + 175, 340, 32), "Diagnostic controls are exclusive to this test HUD.");
        }
    }
}

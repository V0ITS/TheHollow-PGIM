using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TheHollowBelow.UI
{
    public sealed class EnemyEncounterHUD : MonoBehaviour
    {
        [SerializeField] private PlayerCombat player;
        [SerializeField] private EnemyBrain[] enemies;
        private CombatHUD hud;
        private ParrySystem parry;
        private InputAction navigate;
        private bool navigating;
        public int Selected { get; private set; }
        public EnemyBrain SelectedEnemy => enemies[Selected];
        private void Awake()
        {
            hud = GetComponent<CombatHUD>(); parry = player.GetComponent<ParrySystem>();
            navigate = player.GetComponent<PlayerInput>().actions.FindAction("UI/Navigate", true);
        }
        private void Update()
        {
            float x = navigate.ReadValue<Vector2>().x;
            if (hud.IsPaused && Mathf.Abs(x) > 0.5f && !navigating) Select((Selected + (x > 0 ? 1 : enemies.Length - 1)) % enemies.Length);
            navigating = Mathf.Abs(x) > 0.5f;
        }
        public void Select(int index)
        {
            player.SuppressActionsThisFrame();
            Selected = Mathf.Clamp(index, 0, enemies.Length - 1);
            for (int i = 0; i < enemies.Length; i++)
            {
                if (i == Selected) enemies[i].ResetEnemy();
                else enemies[i].gameObject.SetActive(false);
            }
        }
        private void OnGUI()
        {
            GUI.Box(new Rect(12, 175, 340, 145), "Enemy Combat Test — Phase 5");
            GUI.Label(new Rect(24, 200, 315, 24), $"Parry F / L1: {parry.CooldownRemaining:F1}s | {player.State}");
            GUI.Label(new Rect(24, 225, 315, 24), $"{SelectedEnemy.Kind}: {SelectedEnemy.State}");
            GUI.Label(new Rect(24, 250, 315, 24), $"Enemy HP: {SelectedEnemy.GetComponent<Health>().CurrentHP}");
            GUI.Label(new Rect(24, 275, 315, 36), "Pause: Left/Right selects and resets enemy");
            if (!hud.IsPaused) return;
            for (int i = 0; i < enemies.Length; i++)
                if (GUI.Button(new Rect(12 + i * 180, 420, 175, 32), "Reset " + enemies[i].Kind)) Select(i);
        }
    }
}

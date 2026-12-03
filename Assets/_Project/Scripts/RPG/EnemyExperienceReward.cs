using TheHollowBelow.Combat;
using UnityEngine;

namespace TheHollowBelow.RPG
{
    [RequireComponent(typeof(Health))]
    public sealed class EnemyExperienceReward : MonoBehaviour
    {
        [SerializeField] private PlayerRpg recipient;
        [SerializeField, Min(1)] private int experience = 25;
        private Health health;
        private string worldId;
        public void BindWorld(PlayerRpg player, string regionId, string actorId)
        {
            if(string.IsNullOrWhiteSpace(regionId) || string.IsNullOrWhiteSpace(actorId))throw new System.ArgumentException("Stable reward identity required.");
            recipient = player; worldId = regionId + "/" + actorId;
        }
        private void Awake() => health = GetComponent<Health>();
        private void OnEnable() => health.OnDied += Reward;
        private void OnDisable() => health.OnDied -= Reward;
        private void Reward() { if (recipient != null) { if(worldId != null)recipient.TryRewardWorld(worldId, health, experience);else recipient.TryReward(health, experience); } }
    }
}

using TheHollowBelow.Combat;
using UnityEngine;

namespace TheHollowBelow.Player
{
    [RequireComponent(typeof(PlayerCombat), typeof(CharacterController))]
    public sealed class PlayerRespawn : MonoBehaviour
    {
        [SerializeField] private Checkpoint activeCheckpoint;
        private Vector3 initialPosition;
        private Quaternion initialRotation;
        private TheHollowBelow.World.WorldSession world;
        public Checkpoint ActiveCheckpoint => world != null ? world.ResolveCheckpoint() : activeCheckpoint;
        public void BindWorld(TheHollowBelow.World.WorldSession session) { world = session; activeCheckpoint = null; }
        public event System.Action OnRespawning;
        public event System.Action OnRespawned;
        private void Awake() { initialPosition = transform.position; initialRotation = transform.rotation; }
        public void SetCheckpoint(Checkpoint checkpoint)
        { if(world != null){world.Commit(checkpoint);return;} if (checkpoint != null) activeCheckpoint = checkpoint; }
        public bool Respawn()
        {
            var health = GetComponent<Health>();
            if (!health.IsDead) return false;
            // Rising after death always restores full health: a checkpoint crossed while nearly dead must not
            // trap the player in a respawn-at-1-HP loop (the snapshot HP still applies to shrine loads and retries).
            // Like the legacy AfterRespawn, two seconds of grace keep a foe whose post is near the flame from striking at once.
            if(world != null){ if(!world.Restart()) return false; health.RestoreCurrentHP(health.MaxHP); health.GrantInvulnerability(2); return true; }
            ResetToCheckpoint();
            return true;
        }
        public void ResetToCheckpoint()
        {
            if(world != null){world.Restart();return;}
            OnRespawning?.Invoke();
            var health = GetComponent<Health>();
            Transform point = activeCheckpoint != null ? activeCheckpoint.SpawnPoint : null;
            var body = GetComponent<CharacterController>();
            body.enabled = false;
            transform.SetPositionAndRotation(point != null ? point.position : initialPosition, point != null ? point.rotation : initialRotation);
            body.enabled = true;
            health.ResetHealth();
            GetComponent<PlayerCombat>().ResetCombat();
            Physics.SyncTransforms();
            if (Camera.main != null) Camera.main.GetComponent<ThirdPersonCamera>()?.SnapToTarget();
            OnRespawned?.Invoke();
        }
    }
}

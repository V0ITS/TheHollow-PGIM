using TheHollowBelow.Player;
using UnityEngine;

namespace TheHollowBelow.Combat
{
    public sealed class Checkpoint : MonoBehaviour
    {
        [SerializeField] private Transform spawnPoint;
        public Transform SpawnPoint => spawnPoint != null ? spawnPoint : transform;
        private void OnTriggerEnter(Collider other)
        {
            var respawn = other.GetComponentInParent<PlayerRespawn>();
            if (respawn != null) respawn.SetCheckpoint(this);
        }
        private void OnTriggerStay(Collider other)
        {
            // A boundary checkpoint can overlap the player before its region becomes current.
            // WorldSession rejects foreign checkpoints and deduplicates the active stable handle.
            var session=TheHollowBelow.World.WorldSession.Instance;
            if(session!=null && other.GetComponentInParent<PlayerRespawn>()==session.Player.GetComponent<PlayerRespawn>())
                session.Commit(this);
        }
    }
}

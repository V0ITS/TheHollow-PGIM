using System.Collections.Generic;
using TheHollowBelow.Combat;
using UnityEngine;

namespace TheHollowBelow.Enemies
{
    public sealed class MagicProjectile : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float speed = 4;
        [SerializeField, Min(0.1f)] private float lifetime = 5;
        [SerializeField, Min(0.01f)] private float radius = 0.18f;
        // Presentation only: which shaped visual this projectile wears (see ProjectileVisual).
        [SerializeField] private ProjectileLook look = ProjectileLook.ArcaneBolt;
        public ProjectileLook Look => look;
        private ProjectileVisual visual;
        private static readonly List<MagicProjectile> Active = new List<MagicProjectile>();
        private readonly RaycastHit[] hits = new RaycastHit[32];
        private readonly Collider[] overlaps = new Collider[32];
        private IncomingHit attack;
        private Vector3 direction;
        private float expires;
        private bool finished;
        public void Launch(IncomingHit hit, Vector3 heading)
        {
            attack = hit; direction = heading.normalized; expires = Time.time + lifetime;
            if (direction.sqrMagnitude > .0001f) transform.rotation = Quaternion.LookRotation(direction);
            visual = ProjectileVisual.Attach(gameObject, look);
            ProjectileVisual.Muzzle(look, transform.position, direction);
        }
        // Editor QA preview: wear the shaped visual without launching.
        private void PreviewVisual(Vector3 heading) { transform.rotation = Quaternion.LookRotation(heading); ProjectileVisual.Attach(gameObject, look); }
        private void OnEnable() => Active.Add(this);
        private void OnDisable() => Active.Remove(this);
        public static void ClearOwner(Health owner)
        {
            for (int i = Active.Count - 1; i >= 0; i--)
            {
                var projectile = Active[i];
                if (projectile.attack != null && projectile.attack.Owner == owner) projectile.Finish();
            }
        }
        public static bool HasOwnerInScene(UnityEngine.SceneManagement.Scene scene)
        {
            foreach(var projectile in Active)
                if(!projectile.finished && projectile.attack?.Owner != null && projectile.attack.Owner.gameObject.scene == scene)return true;
            return false;
        }
        // Read-only presentation query; does not extend or change projectile lifetime.
        public static bool HasLiveOwner(Health owner)
        {
            foreach(var projectile in Active)
                if(!projectile.finished && projectile.attack?.Owner == owner)return true;
            return false;
        }
        private void Finish() { if (finished) return; finished = true; if (visual != null) visual.Release(); Destroy(gameObject); }
        private void Update()
        {
            if (finished || Time.timeScale <= 0) return;
            if (attack == null || attack.Owner == null || attack.Owner.IsDead || Time.time >= expires) { Finish(); return; }
            int count = Physics.OverlapSphereNonAlloc(transform.position, radius, overlaps, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++) if (Valid(overlaps[i])) { Impact(overlaps[i]); return; }
            if (count == overlaps.Length) { Finish(); return; }
            float travel = speed * Time.deltaTime;
            count = Physics.SphereCastNonAlloc(transform.position, radius, direction, hits, travel, ~0, QueryTriggerInteraction.Ignore);
            if (count == hits.Length) { Finish(); return; }
            float nearest = float.PositiveInfinity; Collider collision = null;
            for (int i = 0; i < count; i++)
                if (Valid(hits[i].collider) && hits[i].distance < nearest) { nearest = hits[i].distance; collision = hits[i].collider; }
            if (collision != null) { Impact(collision); return; }
            transform.position += direction * travel;
        }
        private bool Valid(Collider collider) => collider.GetComponentInParent<Health>() != attack.Owner && !collider.transform.IsChildOf(transform);
        private void Impact(Collider collider)
        {
            var target = collider.GetComponentInParent<Player.PlayerCombat>();
            if (target != null) IncomingHitResolver.Resolve(attack, target.GetComponent<Health>(), transform.position);
            ProjectileVisual.Impact(look, transform.position, -direction);
            Finish();
        }
    }
}

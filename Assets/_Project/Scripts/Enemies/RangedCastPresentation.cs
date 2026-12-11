using TheHollowBelow.Combat;
using UnityEngine;

namespace TheHollowBelow.Enemies
{
    // Telegraph for ranged foes, read from EnemyBrain's existing state clock (never changes timing or damage):
    // during the windup arcane casters gather a swirling orb in the casting hand and crossbow archers show a
    // growing glint at the bolt; the orb collapses into the muzzle flash the moment the projectile leaves.
    [DefaultExecutionOrder(150), DisallowMultipleComponent]
    public sealed class RangedCastPresentation : MonoBehaviour
    {
        private EnemyBrain brain;
        private EnemyVisualAdapter adapter;
        private Transform hand, orb;
        private VfxSprite core, swirl, ring;
        private Light glow;
        private ProjectileLook look;
        private EnemyState last = (EnemyState)(-1);

        private void Start()
        {
            brain = GetComponent<EnemyBrain>(); adapter = GetComponent<EnemyVisualAdapter>();
            look = brain.ProjectileLook;
            hand = FindHand(adapter != null && adapter.animator != null ? adapter.animator.transform : transform);
            orb = new GameObject("Cast orb").transform; orb.SetParent(transform, false);
            bool arcane = look == ProjectileLook.ArcaneBolt;
            Color tint = arcane ? ProjectileVisual.ArcaneEdge : ProjectileVisual.BoltGlint;
            if (arcane) swirl = HollowVfx.Sprite(orb, "Gather", "twirl_01", new Color(.5f, .7f, 1f, .9f), Vector2.one * .8f, VfxSprite.Facing.Billboard).Spin(-600);
            ring = HollowVfx.Sprite(orb, "Draw", arcane ? "magic_04" : "flare_01", tint, Vector2.one * (arcane ? 1f : .7f), VfxSprite.Facing.Billboard).Spin(arcane ? 90 : 0);
            core = HollowVfx.Sprite(orb, "Core", "star_06", arcane ? ProjectileVisual.ArcaneCore : new Color(1f, .6f, .4f), Vector2.one * (arcane ? .55f : .35f), VfxSprite.Facing.Billboard).Pulse(.15f);
            glow = HollowVfx.Glow(orb, arcane ? new Color(.45f, .7f, 1f) : new Color(1f, .45f, .25f), arcane ? 3.2f : 1.8f, 0);
            orb.gameObject.SetActive(false);
        }

        // The weapon hand is the bone the authored axe is skinned to (Rigify ORG-* bones carry no animation).
        public static Transform WeaponBone(Transform model)
        {
            foreach (var r in model.GetComponentsInChildren<Renderer>(true))
            {
                if (!r.name.ToLowerInvariant().Contains("axe")) continue;
                if (r is SkinnedMeshRenderer sk && sk.sharedMesh != null && sk.bones.Length > 0)
                {
                    var counts = new float[sk.bones.Length];
                    foreach (var w in sk.sharedMesh.boneWeights) { counts[w.boneIndex0] += w.weight0; counts[w.boneIndex1] += w.weight1; }
                    int best = 0; for (int i = 1; i < counts.Length; i++) if (counts[i] > counts[best]) best = i;
                    if (sk.bones[best] != null) return sk.bones[best];
                }
                if (!(r is SkinnedMeshRenderer)) return r.transform.parent;
            }
            return null;
        }
        // Weapon hand of the rig; falls back to a point in front of the chest.
        private static Transform FindHand(Transform root)
        {
            var weapon = WeaponBone(root); if (weapon != null) return weapon;
            Transform best = null;
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                string n = t.name.ToLowerInvariant().Replace(" ", "").Replace("_", "").Replace(".", "");
                if (!n.Contains("hand") || n.Contains("index") || n.Contains("thumb") || n.Contains("finger") || n.Contains("slot")) continue;
                bool right = n.EndsWith("r") || n.Contains("right") || n.StartsWith("r");
                if (right && (best == null || t.name.Length < best.name.Length)) best = t;
            }
            return best;
        }

        private void LateUpdate()
        {
            if (brain == null || orb == null) return;
            var state = brain.State;
            if (state != last)
            {
                if (last == EnemyState.Windup && state == EnemyState.Attack) orb.gameObject.SetActive(false);
                last = state;
            }
            bool charging = state == EnemyState.Windup && !brain.Health.IsDead;
            if (orb.gameObject.activeSelf != charging) orb.gameObject.SetActive(charging);
            if (!charging) return;
            float total = Mathf.Max(.05f, brain.StateDuration), t = Mathf.Clamp01(1 - brain.StateRemaining / total);
            float grow = Mathf.SmoothStep(0, 1, t);
            Vector3 anchor = hand != null ? hand.position : transform.position + Vector3.up * 1.2f;
            orb.position = anchor + transform.forward * .22f;
            orb.localScale = Vector3.one * Mathf.Lerp(.25f, 1.1f, grow);
            glow.intensity = Mathf.Lerp(0, look == ProjectileLook.ArcaneBolt ? 3f : 1.6f, grow);
            if (swirl != null) swirl.Alpha = grow;
            ring.Alpha = Mathf.Lerp(.2f, 1, grow); core.Alpha = Mathf.Lerp(.4f, 1, grow);
        }
    }
}

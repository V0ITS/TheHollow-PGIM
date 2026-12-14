using UnityEngine;

namespace TheHollowBelow.World
{
    // The visible face of a region seal: a carved stone facade across the threshold hall with a two-leaf stone door,
    // a sigil in the colour of the region beyond and two braziers. FiveRegionWorld calls SetOpen instead of hiding
    // renderers; when the region before it is finished the sigil flares, the leaves swing away from the player and
    // the braziers catch. Presentation only: the seal collider still decides passage (the facade walls beside the
    // door carry their own colliders).
    [DisallowMultipleComponent]
    public sealed class RegionGate : MonoBehaviour
    {
        public Transform leftLeaf, rightLeaf;
        public Renderer[] sigils;
        public Renderer rune;
        public Light glow;
        public Light[] braziers;
        public ParticleSystem[] flames;
        public Color color = new Color(.4f, .7f, 1f);
        public float openAngle = 84f, openSeconds = 3.2f;
        private float open = -1, target;
        private float glowBase;
        private MaterialPropertyBlock block;
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        // Set by the world right after a journey is restored, so gates of finished regions start open without a show.
        public static float SnapUntil;

        private void Awake()
        {
            if (glow != null) glowBase = glow.intensity;
            block = new MaterialPropertyBlock();
        }

        public void SetOpen(bool value)
        {
            float next = value ? 1 : 0;
            if (open < 0 || Time.unscaledTime < SnapUntil) { open = target = next; Apply(); return; } // first call or a restore: no animation
            if (Mathf.Approximately(next, target)) return;
            target = next;
            if (value)
            {
                var clip = TheHollowBelow.UI.HollowAudioKit.Pick("gate");
                if (clip != null) AudioSource.PlayClipAtPoint(clip, transform.position + Vector3.up * 2f, .9f * TheHollowBelow.UI.PresentationSettings.Sfx);
            }
        }

        private void Update()
        {
            if (open < 0) return;
            if (!Mathf.Approximately(open, target)) open = Mathf.MoveTowards(open, target, Time.deltaTime / openSeconds);
            Apply();
        }

        private void Apply()
        {
            // A short hesitation, then a heavy swing that settles.
            float e = Mathf.Clamp01((open - .12f) / .88f); e = e * e * (3 - 2 * e);
            if (leftLeaf != null) leftLeaf.localRotation = Quaternion.Euler(0, -openAngle * e, 0);
            if (rightLeaf != null) rightLeaf.localRotation = Quaternion.Euler(0, openAngle * e, 0);
            float t = Time.time;
            float pulse = .8f + .2f * Mathf.Sin(t * 1.6f + transform.position.z) + .05f * Mathf.Sin(t * 5.1f);
            // The sigil burns while sealed, flares as it breaks, then fades to an ember on the open leaves.
            float flare = Mathf.Sin(Mathf.Clamp01(open) * Mathf.PI) * 1.4f;
            float sigil = Mathf.Lerp(.85f, .22f, e) * pulse + flare;
            foreach (var s in sigils) Tint(s, color, Mathf.Clamp01(sigil));
            Tint(rune, color, (.3f + .5f * (1 - e)) * pulse);
            if (glow != null) { glow.color = color; glow.intensity = glowBase * (.55f + .45f * (1 - e) + flare * .6f) * pulse; }
            // Braziers: a low ember while sealed, a full flame once the way is open.
            float flick = 1 + .14f * Mathf.Sin(t * 11.3f) + .08f * Mathf.Sin(t * 23.9f);
            foreach (var b in braziers) if (b != null) { b.color = Color.Lerp(new Color(1f, .45f, .18f), color, .65f); b.intensity = Mathf.Lerp(.35f, 2.4f, e) * flick; }
            foreach (var f in flames)
            {
                if (f == null) continue;
                var em = f.emission; em.rateOverTime = Mathf.Lerp(3, 26, e);
                var main = f.main; main.startColor = Color.Lerp(new Color(1f, .5f, .2f, .8f), new Color(color.r, color.g, color.b, .85f), .6f);
                if (!f.isPlaying) f.Play();
            }
        }

        private void Tint(Renderer r, Color c, float alpha)
        {
            if (r == null) return;
            r.enabled = alpha > .01f; c.a = alpha;
            block.Clear(); block.SetColor(BaseColor, c); r.SetPropertyBlock(block);
        }
    }
}

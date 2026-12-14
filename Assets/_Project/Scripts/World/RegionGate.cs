using UnityEngine;

namespace TheHollowBelow.World
{
    // The visible face of a region seal: a stone arch with an iron portcullis and a veil of light in the colour of the
    // region beyond. Sits on the seal collider; FiveRegionWorld calls SetOpen instead of hiding renderers, and the bars
    // sink into the floor when the region before it is finished. Presentation only: the collider still decides passage.
    [DisallowMultipleComponent]
    public sealed class RegionGate : MonoBehaviour
    {
        public Transform bars;
        public Renderer veil, rune;
        public Light glow;
        public Color color = new Color(.4f, .7f, 1f);
        public float lift = -3.3f; // negative: the bars sink into the floor slot (the arch is open above)
        private Vector3 barsClosed;
        private float open = -1, target;
        private float glowBase;
        private MaterialPropertyBlock block;
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        private void Awake()
        {
            if (bars != null) barsClosed = bars.localPosition;
            if (glow != null) glowBase = glow.intensity;
            block = new MaterialPropertyBlock();
        }

        // Set by the world right after a journey is restored, so gates of finished regions start open without a show.
        public static float SnapUntil;
        public void SetOpen(bool value)
        {
            float next = value ? 1 : 0;
            if (open < 0 || Time.unscaledTime < SnapUntil) { open = target = next; Apply(); return; } // first call or a restore: no animation
            if (Mathf.Approximately(next, target)) return;
            target = next;
            if (value)
            {
                var clip = TheHollowBelow.UI.HollowAudioKit.Pick("gate");
                if (clip != null) AudioSource.PlayClipAtPoint(clip, transform.position + Vector3.up * 1.5f, .8f * TheHollowBelow.UI.PresentationSettings.Sfx);
            }
        }

        private void Update()
        {
            if (open < 0) return;
            if (!Mathf.Approximately(open, target)) { open = Mathf.MoveTowards(open, target, Time.deltaTime / 2.2f); Apply(); }
            else if (open < 1) Apply();
        }

        private void Apply()
        {
            float eased = open * open * (3 - 2 * open);
            if (bars != null) { bars.localPosition = barsClosed + Vector3.up * lift * eased; bars.gameObject.SetActive(eased < .999f); }
            float pulse = .8f + .2f * Mathf.Sin(Time.time * 1.7f + transform.position.z) + .06f * Mathf.Sin(Time.time * 5.3f);
            float shown = 1 - eased;
            Tint(veil, color, .55f * pulse * shown);
            Tint(rune, color, (.35f + .65f * shown) * pulse);
            if (glow != null) { glow.color = color; glow.intensity = glowBase * (.35f + .65f * shown) * pulse; }
        }

        private void Tint(Renderer r, Color c, float alpha)
        {
            if (r == null) return;
            r.enabled = alpha > .01f; c.a = alpha;
            block.Clear(); block.SetColor(BaseColor, c); r.SetPropertyBlock(block);
        }
    }
}

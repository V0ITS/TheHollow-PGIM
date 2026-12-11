using UnityEngine;

namespace TheHollowBelow.Stage
{
    // Remodel26 presentation for the Drowned sluice puzzle. Reads Stage02Progress every frame (so loads, retries and
    // wrong pulls need no extra events): closing the inlet (lever II) stops the cistern stream, draining the basin
    // (lever I after II) lowers and clears the reservoir water, and a bad pull floods it back. Visual only.
    public sealed class DrownedSluiceWater : MonoBehaviour
    {
        [SerializeField] private Stage02Progress stage;
        [SerializeField] private Renderer[] basin = new Renderer[0];
        [SerializeField] private ParticleSystem[] inletStreams = new ParticleSystem[0];
        [SerializeField] private Light inletGlow;
        [SerializeField] private GameObject inletHint;
        [SerializeField] private float drainedDrop = .09f;
        private Vector3[] rest;
        private MaterialPropertyBlock block;
        private float level = 1, glowBase = -1;
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private Color[] colors;
        private void Awake()
        {
            rest = new Vector3[basin.Length]; colors = new Color[basin.Length]; block = new MaterialPropertyBlock();
            for (int i = 0; i < basin.Length; i++)
            {
                if (basin[i] == null) continue; rest[i] = basin[i].transform.localPosition;
                var m = basin[i].sharedMaterial; colors[i] = m != null && m.HasProperty(BaseColor) ? m.GetColor(BaseColor) : new Color(.08f, .28f, .29f, .6f);
            }
            if (inletGlow != null) glowBase = inletGlow.intensity;
        }
        private void Update()
        {
            if (stage == null) return;
            bool inletClosed = stage.PuzzleSolved || stage.IsLeverActive(2);
            bool drained = stage.PuzzleSolved || (stage.IsLeverActive(2) && stage.IsLeverActive(1));
            // Draining is slow and visible; a bad pull floods back faster.
            float target = drained ? 0 : 1;
            level = Mathf.MoveTowards(level, target, Time.deltaTime * (target > level ? .6f : .22f));
            for (int i = 0; i < basin.Length; i++)
            {
                var r = basin[i]; if (r == null) continue;
                r.transform.localPosition = rest[i] + Vector3.down * (drainedDrop * (1 - level));
                var c = colors[i]; c.a *= Mathf.Lerp(.08f, 1, level);
                r.GetPropertyBlock(block); block.SetColor(BaseColor, c); r.SetPropertyBlock(block);
                r.enabled = level > .02f;
            }
            foreach (var s in inletStreams)
            {
                if (s == null) continue;
                if (inletClosed && s.isEmitting) s.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                else if (!inletClosed && !s.isEmitting) s.Play(true);
            }
            if (inletHint != null && inletHint.activeSelf == inletClosed) inletHint.SetActive(!inletClosed);
            if (inletGlow != null) inletGlow.intensity = Mathf.MoveTowards(inletGlow.intensity, inletClosed ? 0 : glowBase, Time.deltaTime * glowBase);
        }
    }
}

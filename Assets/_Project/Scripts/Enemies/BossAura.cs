using UnityEngine;
using UnityEngine.Rendering;

namespace TheHollowBelow.Enemies
{
    // Presentation only: sets a boss apart from the regular foes that share its rig. Particles stream off the body's
    // own skinned surface, the eyes burn, a coloured light follows it, and everything intensifies in the Last Stand.
    // Never touches timing, hits or health.
    [DefaultExecutionOrder(160)]
    [DisallowMultipleComponent]
    public sealed class BossAura : MonoBehaviour
    {
        public enum Style { Ember, Void }
        public Style style = Style.Ember;
        public Color auraColor = new Color(1f, .45f, .12f), lastStandColor = new Color(1f, .18f, .06f), eyeColor = new Color(1f, .55f, .2f);
        public Material particleMaterial;
        private LastWarden boss;
        private ParticleSystem aura, eyes, orbit;
        private Light glow;
        private Transform head;
        private int phase = -1;

        private void Awake()
        {
            boss = GetComponent<LastWarden>();
            if (particleMaterial == null && TryGetComponent<BossSkillPresentation>(out var skill)) particleMaterial = skill.sparkMaterial;
            var body = LargestSkin();
            foreach (var t in GetComponentsInChildren<Transform>(true))
                if (t.name == "ORG-head" || t.name == "Head") { head = t; break; }
            aura = MakeSystem("Boss aura", transform);
            var shape = aura.shape;
            if (body != null) { shape.shapeType = ParticleSystemShapeType.SkinnedMeshRenderer; shape.skinnedMeshRenderer = body; shape.meshShapeType = ParticleSystemMeshShapeType.Triangle; }
            else { shape.shapeType = ParticleSystemShapeType.Circle; shape.radius = .6f; }
            var main = aura.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(style == Style.Void ? 1.2f : .8f, style == Style.Void ? 2f : 1.4f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(.25f, .7f); // along the surface normal: wisps leave the body
            main.startSize = new ParticleSystem.MinMaxCurve(style == Style.Void ? .08f : .04f, style == Style.Void ? .2f : .11f);
            main.gravityModifier = style == Style.Void ? -.02f : -.12f;
            main.maxParticles = 400;
            var noise = aura.noise; noise.enabled = true; noise.strength = style == Style.Void ? .45f : .25f; noise.frequency = .6f;
            var size = aura.sizeOverLifetime; size.enabled = true; size.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.EaseInOut(0, style == Style.Void ? .6f : 1f, 1, style == Style.Void ? 1.6f : 0f));
            Fade(aura);
            if (style == Style.Void)
            {
                // Memory shards circling the Unremembered: what it has taken, never quite let go.
                orbit = MakeSystem("Orbiting memory shards", transform);
                var os = orbit.shape; os.shapeType = ParticleSystemShapeType.Circle; os.radius = 1.6f; os.radiusThickness = .2f; os.rotation = new Vector3(90, 0, 0);
                orbit.transform.localPosition = Vector3.up * 1.8f;
                var om = orbit.main; om.startLifetime = 4f; om.startSpeed = 0; om.startSize = new ParticleSystem.MinMaxCurve(.16f, .3f); om.maxParticles = 60;
                var vel = orbit.velocityOverLifetime; vel.enabled = true; vel.space = ParticleSystemSimulationSpace.Local; vel.orbitalY = .9f; vel.y = new ParticleSystem.MinMaxCurve(-.08f, .08f);
                vel.x = vel.z = new ParticleSystem.MinMaxCurve(0, 0);
                Fade(orbit);
            }
            if (head != null)
            {
                // Parented to the root (the head bone carries the FBX scale) and moved to the head each frame.
                eyes = MakeSystem("Burning eyes", transform);
                eyes.transform.position = head.position + transform.forward * .12f + transform.up * .04f;
                var es = eyes.shape; es.shapeType = ParticleSystemShapeType.Sphere; es.radius = .04f;
                var em = eyes.main; em.startLifetime = .5f; em.startSpeed = new ParticleSystem.MinMaxCurve(.05f, .2f); em.startSize = new ParticleSystem.MinMaxCurve(.07f, .14f);
                em.simulationSpace = ParticleSystemSimulationSpace.World; em.gravityModifier = -.25f; em.startColor = eyeColor;
                var ee = eyes.emission; ee.rateOverTime = 16;
                Fade(eyes);
            }
            var lightObject = new GameObject("Boss presence light"); lightObject.transform.SetParent(transform, false); // Above and in front of the head, so it lights the floor and the boss's front instead of glowing from inside it.
            lightObject.transform.localPosition = new Vector3(0, style == Style.Void ? 4.2f : 3.4f, .8f);
            glow = lightObject.AddComponent<Light>(); glow.type = LightType.Point; glow.range = style == Style.Void ? 7 : 6; glow.shadows = LightShadows.None;
            ApplyPhase(1);
        }

        private SkinnedMeshRenderer LargestSkin()
        {
            SkinnedMeshRenderer best = null; float size = 0;
            foreach (var r in GetComponentsInChildren<SkinnedMeshRenderer>(true))
            { float s = r.bounds.size.sqrMagnitude; if (r.sharedMesh != null && s > size) { size = s; best = r; } }
            return best;
        }

        private ParticleSystem MakeSystem(string label, Transform parent)
        {
            var obj = new GameObject(label, typeof(ParticleSystem)); obj.transform.SetParent(parent, false);
            var ps = obj.GetComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.simulationSpace = ParticleSystemSimulationSpace.World; main.playOnAwake = true; main.loop = true; main.scalingMode = ParticleSystemScalingMode.Local;
            var r = obj.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = particleMaterial; r.renderMode = ParticleSystemRenderMode.Billboard;
            r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
            return ps;
        }

        private static void Fade(ParticleSystem ps)
        {
            var c = ps.colorOverLifetime; c.enabled = true; var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                      new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .2f), new GradientAlphaKey(.6f, .7f), new GradientAlphaKey(0, 1) });
            c.color = g;
        }

        private void ApplyPhase(int p)
        {
            phase = p; bool last = p == 2; var color = last ? lastStandColor : auraColor;
            var main = aura.main; var soft = new Color(color.r, color.g, color.b, .7f); main.startColor = new ParticleSystem.MinMaxGradient(soft, Color.Lerp(soft, Color.white, .3f));
            var e = aura.emission; e.rateOverTime = style == Style.Void ? (last ? 34 : 16) : (last ? 40 : 18);
            if (orbit != null) { var om = orbit.main; om.startColor = color; var oe = orbit.emission; oe.rateOverTime = last ? 14 : 7; }
            if (eyes != null) { var em = eyes.main; em.startColor = last ? Color.Lerp(eyeColor, lastStandColor, .6f) : eyeColor; }
            glow.color = color;
        }

        private void LateUpdate()
        {
            if (boss == null) return;
            bool alive = !boss.Health.IsDead;
            int p = boss.Phase;
            if (p != phase) ApplyPhase(p);
            SetPlaying(aura, alive); SetPlaying(eyes, alive); SetPlaying(orbit, alive);
            float baseIntensity = boss.Engaged ? (phase == 2 ? 2.2f : 1.4f) : .7f;
            float flicker = 1 + .12f * Mathf.Sin(Time.time * 9.1f) + .07f * Mathf.Sin(Time.time * 23.7f);
            glow.intensity = alive ? baseIntensity * flicker : Mathf.MoveTowards(glow.intensity, 0, Time.deltaTime * 2);
            if (eyes != null && head != null) eyes.transform.position = head.position + transform.forward * .12f + transform.up * .04f;
        }

        private static void SetPlaying(ParticleSystem ps, bool on)
        {
            if (ps == null) return;
            if (on && !ps.isEmitting) ps.Play(true);
            else if (!on && ps.isEmitting) ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
}

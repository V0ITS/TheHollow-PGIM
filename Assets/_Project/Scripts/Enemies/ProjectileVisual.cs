using System.Collections.Generic;
using TheHollowBelow.Combat;
using UnityEngine;
using UnityEngine.Rendering;

namespace TheHollowBelow.Enemies
{
    public enum ProjectileLook { ArcaneBolt, CrossbowBolt }

    // Shaped, presentation-only look for an enemy projectile (MagicProjectile keeps all hit/travel authority):
    // ArcaneBolt  — a spectral comet: star core, spinning twirl, travel-aligned streak, tapering trail, sparks, cold light.
    // CrossbowBolt — a real bolt: shaft, iron head and fletching (procedural mesh), a faint cursed glint and thin trail.
    // Also owns the muzzle flash at launch and the impact burst, which outlive the projectile.
    [DisallowMultipleComponent]
    public sealed class ProjectileVisual : MonoBehaviour
    {
        public static readonly Color ArcaneCore = new Color(.75f, .95f, 1f), ArcaneEdge = new Color(.35f, .55f, 1f), BoltGlint = new Color(1f, .35f, .2f);
        private ProjectileLook look;
        private readonly List<ParticleSystem> emitters = new List<ParticleSystem>();
        private TrailRenderer trail;
        private Light glow;
        private Transform spinner;
        private float baseIntensity, seed;

        public static ProjectileVisual Attach(GameObject projectile, ProjectileLook look)
        {
            var v = projectile.GetComponent<ProjectileVisual>(); if (v != null) return v;
            // The authored placeholder sphere stays in the prefab (and as a fallback) but is hidden once the shape exists.
            foreach (var r in projectile.GetComponentsInChildren<MeshRenderer>(true)) r.enabled = false;
            v = projectile.AddComponent<ProjectileVisual>(); v.look = look; v.seed = Random.value * 10;
            if (look == ProjectileLook.CrossbowBolt) v.BuildBolt(); else v.BuildArcane();
            return v;
        }

        private void BuildArcane()
        {
            var root = new GameObject("Arcane bolt").transform; root.SetParent(transform, false);
            HollowVfx.Sprite(root, "Streak", "trace_06", new Color(.45f, .75f, 1f, .85f), new Vector2(.5f, 1.5f), VfxSprite.Facing.Axial).transform.localPosition = new Vector3(0, 0, -.55f);
            HollowVfx.Sprite(root, "Twirl", "twirl_01", new Color(.55f, .6f, 1f, .9f), new Vector2(.75f, .75f), VfxSprite.Facing.Billboard).Spin(-540);
            HollowVfx.Sprite(root, "Twirl b", "twirl_01", new Color(.3f, .9f, 1f, .7f), new Vector2(.6f, .6f), VfxSprite.Facing.Billboard).Spin(420);
            HollowVfx.Sprite(root, "Core", "star_06", ArcaneCore, new Vector2(.7f, .7f), VfxSprite.Facing.Billboard).Pulse(.12f);
            HollowVfx.Sprite(root, "Heart", "flare_01", Color.white, new Vector2(.35f, .35f), VfxSprite.Facing.Billboard);
            spinner = root;
            trail = Trail(root, .26f, .42f, new Color(.6f, .85f, 1f, .75f), new Color(.35f, .3f, 1f, 0));
            var sparks = HollowVfx.Emitter(root, "Wake sparks", "spark_04", 60, false);
            var main = sparks.main; main.startLifetime = new ParticleSystem.MinMaxCurve(.25f, .5f); main.startSpeed = new ParticleSystem.MinMaxCurve(.1f, .6f);
            main.startSize = new ParticleSystem.MinMaxCurve(.12f, .28f); main.startColor = new ParticleSystem.MinMaxGradient(new Color(.55f, .85f, 1f), new Color(.5f, .45f, 1f));
            main.startRotation = new ParticleSystem.MinMaxCurve(0, Mathf.PI * 2);
            var em = sparks.emission; em.enabled = true; em.rateOverDistance = 14; em.rateOverTime = 6;
            var sh = sparks.shape; sh.radius = .12f; sparks.Play(); emitters.Add(sparks);
            var motes = HollowVfx.Emitter(root, "Wake motes", "star_06", 40, false);
            main = motes.main; main.startLifetime = new ParticleSystem.MinMaxCurve(.4f, .7f); main.startSpeed = new ParticleSystem.MinMaxCurve(0, .25f);
            main.startSize = new ParticleSystem.MinMaxCurve(.05f, .11f); main.startColor = new ParticleSystem.MinMaxGradient(new Color(.8f, .95f, 1f), new Color(.6f, .7f, 1f));
            em = motes.emission; em.enabled = true; em.rateOverDistance = 10; sh = motes.shape; sh.radius = .18f; motes.Play(); emitters.Add(motes);
            glow = HollowVfx.Glow(root, new Color(.45f, .7f, 1f), 3.6f, 2.6f); baseIntensity = glow.intensity;
        }

        private void BuildBolt()
        {
            var root = new GameObject("Crossbow bolt").transform; root.SetParent(transform, false);
            var go = new GameObject("Bolt mesh"); go.transform.SetParent(root, false); go.transform.localPosition = new Vector3(0, 0, -.18f);
            go.AddComponent<MeshFilter>().sharedMesh = BoltMesh();
            var r = go.AddComponent<MeshRenderer>(); r.sharedMaterials = BoltMaterials(); r.shadowCastingMode = ShadowCastingMode.Off;
            HollowVfx.Sprite(root, "Glint", "star_06", BoltGlint, new Vector2(.32f, .32f), VfxSprite.Facing.Billboard).Pulse(.25f).transform.localPosition = new Vector3(0, 0, .14f);
            HollowVfx.Sprite(root, "Rush", "trace_06", new Color(.85f, .8f, .75f, .25f), new Vector2(.12f, 1.1f), VfxSprite.Facing.Axial).transform.localPosition = new Vector3(0, 0, -.7f);
            trail = Trail(root, .045f, .2f, new Color(.9f, .85f, .8f, .45f), new Color(.6f, .55f, .5f, 0));
            trail.transform.localPosition = new Vector3(0, 0, -.45f);
            glow = HollowVfx.Glow(root, new Color(1f, .4f, .25f), 1.6f, 1.1f); glow.transform.localPosition = new Vector3(0, 0, .14f); baseIntensity = glow.intensity;
        }

        private static TrailRenderer Trail(Transform parent, float width, float time, Color head, Color tail)
        {
            var t = new GameObject("Trail").AddComponent<TrailRenderer>(); t.transform.SetParent(parent, false);
            t.sharedMaterial = HollowVfx.Additive("trace_06"); t.time = time; t.minVertexDistance = .04f; t.textureMode = LineTextureMode.Stretch;
            t.widthCurve = new AnimationCurve(new Keyframe(0, width), new Keyframe(1, 0)); t.shadowCastingMode = ShadowCastingMode.Off;
            t.alignment = LineAlignment.View; t.numCapVertices = 2;
            var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(head, 0), new GradientColorKey(tail, 1) }, new[] { new GradientAlphaKey(head.a, 0), new GradientAlphaKey(0, 1) });
            t.colorGradient = g; return t;
        }

        private void Update()
        {
            if (glow != null) glow.intensity = baseIntensity * (.8f + .4f * Mathf.PerlinNoise(seed, Time.time * 9));
            // The arcane comet slowly rolls around its travel axis so the sprites never read as a flat card.
            if (spinner != null) spinner.Rotate(0, 0, 160 * Time.deltaTime, Space.Self);
        }

        // Leaves the trail and wake particles behind to fade naturally instead of vanishing with the projectile.
        public void Release()
        {
            var keep = HollowVfx.OneShot("Projectile wake", transform.position, transform.rotation, 1.2f);
            if (trail != null) { trail.transform.SetParent(keep, true); trail.emitting = false; }
            foreach (var e in emitters) if (e != null) { e.transform.SetParent(keep, true); e.Stop(false, ParticleSystemStopBehavior.StopEmitting); }
        }

        public static void Muzzle(ProjectileLook look, Vector3 at, Vector3 direction)
        {
            var fx = HollowVfx.OneShot("Projectile muzzle", at, Quaternion.LookRotation(direction), .6f);
            if (look == ProjectileLook.CrossbowBolt)
            {
                HollowVfx.Sprite(fx, "Snap", "star_06", new Color(1f, .7f, .5f, .8f), new Vector2(.4f, .4f), VfxSprite.Facing.Billboard).Life(.12f, 1.6f);
                var dust = HollowVfx.Emitter(fx, "Snap dust", "smoke_01", 8, false);
                HollowVfx.Burst(dust, 5, new Color(.5f, .46f, .42f, .35f), new Color(.35f, .32f, .3f, .25f), .2f, .7f, .15f, .35f, .3f, .55f, -.05f);
                return;
            }
            HollowVfx.Sprite(fx, "Flash", "magic_04", new Color(.55f, .8f, 1f), new Vector2(1.1f, 1.1f), VfxSprite.Facing.Billboard).Life(.22f, 1.7f);
            HollowVfx.Sprite(fx, "Ring", "light_02", new Color(.45f, .6f, 1f, .8f), new Vector2(.6f, .6f), VfxSprite.Facing.Billboard).Life(.3f, 2.6f);
            var sparks = HollowVfx.Emitter(fx, "Cast sparks", "spark_04", 24, false);
            HollowVfx.Burst(sparks, 12, new Color(.6f, .9f, 1f), new Color(.5f, .5f, 1f), .8f, 2.6f, .12f, .3f, .15f, .35f);
        }

        public static void Impact(ProjectileLook look, Vector3 at, Vector3 normal)
        {
            var fx = HollowVfx.OneShot("Projectile impact", at, Quaternion.LookRotation(normal.sqrMagnitude > .001f ? normal : Vector3.up), 1.2f);
            if (look == ProjectileLook.CrossbowBolt)
            {
                var splinters = HollowVfx.Emitter(fx, "Splinters", "trace_06", 24, true);
                HollowVfx.Burst(splinters, 14, new Color(.85f, .75f, .6f), new Color(1f, .5f, .3f), 2.5f, 6f, .04f, .08f, .12f, .3f, 1.4f);
                HollowVfx.Sprite(fx, "Spark", "star_06", new Color(1f, .6f, .35f), new Vector2(.5f, .5f), VfxSprite.Facing.Billboard).Life(.1f, 1.5f);
                return;
            }
            HollowVfx.Sprite(fx, "Burst", "scorch_01", new Color(.55f, .85f, 1f), new Vector2(1.1f, 1.1f), VfxSprite.Facing.Billboard).Spin(200).Life(.28f, 1.9f);
            HollowVfx.Sprite(fx, "Shock", "light_02", new Color(.45f, .55f, 1f, .9f), new Vector2(.8f, .8f), VfxSprite.Facing.Billboard).Life(.4f, 3.2f);
            HollowVfx.Sprite(fx, "Core", "star_06", Color.white, new Vector2(.9f, .9f), VfxSprite.Facing.Billboard).Life(.14f, .4f);
            var shards = HollowVfx.Emitter(fx, "Shards", "trace_06", 40, true);
            HollowVfx.Burst(shards, 22, new Color(.65f, .9f, 1f), new Color(.45f, .45f, 1f), 3f, 7.5f, .05f, .1f, .15f, .4f, .4f);
            var motes = HollowVfx.Emitter(fx, "Motes", "star_06", 30, false);
            HollowVfx.Burst(motes, 16, new Color(.8f, .95f, 1f), new Color(.5f, .6f, 1f), .3f, 1.4f, .06f, .14f, .4f, .9f, -.15f);
            var light = HollowVfx.Glow(fx, new Color(.5f, .75f, 1f), 4.5f, 4f); fx.gameObject.AddComponent<LightFade>().Bind(light, .35f);
        }

        // ---- crossbow bolt mesh: 6-sided shaft, 4-sided iron head, three fletching vanes (submesh 0 wood, 1 iron, 2 vanes)
        private static Mesh boltMesh;
        private static Material[] boltMaterials;
        private static Mesh BoltMesh()
        {
            if (boltMesh != null) return boltMesh;
            var v = new List<Vector3>(); var n = new List<Vector3>(); var t0 = new List<int>(); var t1 = new List<int>(); var t2 = new List<int>();
            void Tri(List<int> list, Vector3 a, Vector3 b, Vector3 c)
            {
                var nn = Vector3.Cross(b - a, c - a).normalized; int s = v.Count;
                v.Add(a); v.Add(b); v.Add(c); n.Add(nn); n.Add(nn); n.Add(nn); list.Add(s); list.Add(s + 1); list.Add(s + 2);
            }
            const float r = .013f, back = -.28f, front = .26f;
            for (int i = 0; i < 6; i++)
            {
                float a0 = i * Mathf.PI / 3, a1 = (i + 1) * Mathf.PI / 3;
                var p0 = new Vector3(Mathf.Cos(a0) * r, Mathf.Sin(a0) * r, 0); var p1 = new Vector3(Mathf.Cos(a1) * r, Mathf.Sin(a1) * r, 0);
                Tri(t0, p0 + Vector3.forward * back, p1 + Vector3.forward * back, p1 + Vector3.forward * front);
                Tri(t0, p0 + Vector3.forward * back, p1 + Vector3.forward * front, p0 + Vector3.forward * front);
                Tri(t0, Vector3.forward * back, p1 + Vector3.forward * back, p0 + Vector3.forward * back);
            }
            // Head: a socket ring then a sharp pyramid.
            var tip = Vector3.forward * (front + .1f); const float hr = .03f;
            var ring = new Vector3[4]; for (int i = 0; i < 4; i++) { float a = i * Mathf.PI / 2 + Mathf.PI / 4; ring[i] = new Vector3(Mathf.Cos(a) * hr, Mathf.Sin(a) * hr, front); }
            for (int i = 0; i < 4; i++)
            {
                Tri(t1, ring[i], ring[(i + 1) % 4], tip);
                Tri(t1, ring[(i + 1) % 4], ring[i], Vector3.forward * (front - .02f));
            }
            // Vanes: three thin double-sided blades at the tail, 120° apart.
            for (int i = 0; i < 3; i++)
            {
                var dir = Quaternion.AngleAxis(i * 120 + 90, Vector3.forward) * Vector3.right;
                Vector3 a = Vector3.forward * (back + .01f) + dir * r, b = Vector3.forward * (back + .13f) + dir * r, c = Vector3.forward * (back + .02f) + dir * .045f;
                Tri(t2, a, b, c); Tri(t2, a, c, b);
            }
            boltMesh = new Mesh { name = "CrossbowBolt", subMeshCount = 3 };
            boltMesh.SetVertices(v); boltMesh.SetNormals(n); boltMesh.SetTriangles(t0, 0); boltMesh.SetTriangles(t1, 1); boltMesh.SetTriangles(t2, 2);
            boltMesh.RecalculateBounds(); return boltMesh;
        }
        private static Material[] BoltMaterials()
        {
            if (boltMaterials != null && boltMaterials[0] != null) return boltMaterials;
            Material Lit(Color c, float metal, float smooth, Color emission)
            {
                var m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.SetColor("_BaseColor", c); m.SetFloat("_Metallic", metal); m.SetFloat("_Smoothness", smooth);
                if (emission.maxColorComponent > 0) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", emission); }
                return m;
            }
            boltMaterials = new[] { Lit(new Color(.36f, .26f, .17f), 0, .25f, Color.black), Lit(new Color(.3f, .31f, .33f), .6f, .5f, Color.black), Lit(new Color(.45f, .1f, .08f), 0, .1f, Color.black) };
            boltMaterials[2].SetFloat("_Cull", 0);
            return boltMaterials;
        }
    }

    // Short light flash that decays to nothing (impact presentation).
    public sealed class LightFade : MonoBehaviour
    {
        private Light target; private float peak, duration, start;
        public void Bind(Light light, float seconds) { target = light; peak = light.intensity; duration = seconds; start = Time.time; }
        private void Update() { if (target != null) target.intensity = peak * Mathf.Clamp01(1 - (Time.time - start) / duration); }
    }
}

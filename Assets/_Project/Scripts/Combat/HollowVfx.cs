using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace TheHollowBelow.Combat
{
    // Shared presentation kit for shaped effects: camera-facing sprites, travel-aligned streaks and burst emitters built
    // from Kenney Particle Pack textures (CC0, Art/VFX23/Resources/HollowVFX23). Presentation only: no colliders,
    // no gameplay state. Missing textures fall back to the soft glow material so nothing ever renders magenta.
    public static class HollowVfx
    {
        private static readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();
        private static Mesh quad;

        public static Material Additive(string texture)
        {
            if (materials.TryGetValue(texture, out var cached) && cached != null) return cached;
            var source = Resources.Load<Material>("HollowVFX/VfxAdditive");
            if (source == null) return null;
            var m = new Material(source) { name = "Vfx " + texture };
            var tex = Resources.Load<Texture2D>("HollowVFX23/" + texture);
            if (tex != null) m.SetTexture("_BaseMap", tex);
            materials[texture] = m; return m;
        }

        // Unit quad in XY, centred, facing -Z (the material renders both sides).
        public static Mesh Quad
        {
            get
            {
                if (quad != null) return quad;
                quad = new Mesh { name = "VfxQuad" };
                quad.vertices = new[] { new Vector3(-.5f, -.5f, 0), new Vector3(.5f, -.5f, 0), new Vector3(-.5f, .5f, 0), new Vector3(.5f, .5f, 0) };
                quad.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) };
                quad.triangles = new[] { 0, 2, 1, 2, 3, 1 };
                quad.RecalculateNormals(); quad.RecalculateBounds();
                return quad;
            }
        }

        public static VfxSprite Sprite(Transform parent, string name, string texture, Color color, Vector2 size, VfxSprite.Facing facing)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = Quad;
            var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = Additive(texture);
            r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off;
            var s = go.AddComponent<VfxSprite>(); s.Init(r, color, size, facing); return s;
        }

        public static ParticleSystem Emitter(Transform parent, string name, string texture, int max, bool stretched)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var ps = go.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.playOnAwake = false; main.loop = false; main.maxParticles = max; main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            var emission = ps.emission; emission.enabled = false;
            var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Sphere; shape.radius = .05f;
            var col = ps.colorOverLifetime; col.enabled = true;
            var fade = new Gradient(); fade.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(.8f, .4f), new GradientAlphaKey(0, 1) });
            col.color = fade;
            var renderer = go.GetComponent<ParticleSystemRenderer>(); renderer.sharedMaterial = Additive(texture); renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.renderMode = stretched ? ParticleSystemRenderMode.Stretch : ParticleSystemRenderMode.Billboard;
            if (stretched) { renderer.velocityScale = .05f; renderer.lengthScale = 1.6f; }
            return ps;
        }

        public static void Burst(ParticleSystem ps, int count, Color a, Color b, float speedMin, float speedMax, float sizeMin, float sizeMax, float lifeMin, float lifeMax, float gravity = 0)
        {
            if (ps == null) return;
            var main = ps.main; main.startColor = new ParticleSystem.MinMaxGradient(a, b);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speedMin, speedMax); main.startSize = new ParticleSystem.MinMaxCurve(sizeMin, sizeMax);
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifeMin, lifeMax); main.gravityModifier = gravity;
            main.startRotation = new ParticleSystem.MinMaxCurve(0, Mathf.PI * 2);
            ps.Emit(count);
        }

        // A self-destroying holder for fire-and-forget effects (survives the projectile or caster that spawned it).
        public static Transform OneShot(string name, Vector3 at, Quaternion rotation, float seconds)
        {
            var go = new GameObject(name); go.transform.SetPositionAndRotation(at, rotation);
            if (Application.isPlaying) Object.Destroy(go, seconds);
            return go.transform;
        }

        public static Light Glow(Transform parent, Color color, float range, float intensity)
        {
            var light = new GameObject("Glow").AddComponent<Light>(); light.transform.SetParent(parent, false);
            light.type = LightType.Point; light.color = color; light.range = range; light.intensity = intensity; light.shadows = LightShadows.None;
            light.renderMode = LightRenderMode.ForceVertex;
            return light;
        }
    }

    // A textured quad that faces the camera: fully (billboard), around its own forward axis (streak along travel),
    // or not at all (flat decal/fan). Optional spin, pulse and fade over a lifetime.
    public sealed class VfxSprite : MonoBehaviour
    {
        public enum Facing { Billboard, Axial, Fixed, Upright }
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private MeshRenderer view;
        private MaterialPropertyBlock block;
        private Facing facing;
        private Vector2 size;
        private Color color;
        private float born, spin, angle, pulse, life, grow = 1;
        public float Alpha = 1, Scale = 1;
        public void Init(MeshRenderer renderer, Color tint, Vector2 dimensions, Facing mode)
        { view = renderer; color = tint; size = dimensions; facing = mode; born = Time.time; block = new MaterialPropertyBlock(); Apply(); }
        public VfxSprite Spin(float degreesPerSecond) { spin = degreesPerSecond; angle = Random.value * 360; return this; }
        public VfxSprite Pulse(float amount) { pulse = amount; return this; }
        // Fades out (and grows by the given factor) over its lifetime, then destroys itself.
        public VfxSprite Life(float seconds, float growTo = 1) { life = seconds; grow = growTo; return this; }
        public void SetColor(Color tint) { color = tint; }
        private void Apply()
        {
            if (view == null) return;
            var c = color; c.a *= Mathf.Clamp01(Alpha); block.SetColor(BaseColor, c); view.SetPropertyBlock(block);
        }
        private void LateUpdate() => Refresh();
        // Editor previews (no LateUpdate outside Play mode) orient every sprite toward the main camera once.
        public static void RefreshAll() { foreach (var s in Object.FindObjectsByType<VfxSprite>(FindObjectsSortMode.None)) s.Refresh(); }
        public void Refresh()
        {
            float age = Time.time - born;
            if (life > 0)
            {
                float t = Mathf.Clamp01(age / life);
                Alpha = 1 - t * t; Scale = Mathf.Lerp(1, grow, 1 - (1 - t) * (1 - t));
                if (t >= 1 && Application.isPlaying) { Destroy(gameObject); return; }
            }
            angle += spin * Time.deltaTime;
            float s = Scale * (1 + pulse * Mathf.Sin(age * 22f));
            var cam = Camera.main;
            if (facing == Facing.Billboard && cam != null)
                transform.rotation = Quaternion.LookRotation(cam.transform.forward, cam.transform.up) * Quaternion.Euler(0, 0, angle);
            else if (facing == Facing.Upright && cam != null)
            {
                // Stays vertical (flames, torches) and only turns about world up toward the camera.
                Vector3 to = Vector3.ProjectOnPlane(transform.position - cam.transform.position, Vector3.up);
                if (to.sqrMagnitude > 1e-5f) transform.rotation = Quaternion.LookRotation(to, Vector3.up);
            }
            else if (facing == Facing.Axial && cam != null && transform.parent != null)
            {
                // The quad's long (local Y) axis follows the parent's travel direction; it rolls to face the camera.
                Vector3 axis = transform.parent.forward, toCam = cam.transform.position - transform.position;
                Vector3 normal = Vector3.ProjectOnPlane(toCam, axis); if (normal.sqrMagnitude < 1e-5f) normal = Vector3.up;
                transform.rotation = Quaternion.LookRotation(-normal.normalized, axis);
            }
            transform.localScale = new Vector3(size.x * s, size.y * s, 1);
            Apply();
        }
    }
}

using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace TheHollowBelow.Memory
{
    // Makes an unrecovered Memory Echo felt before it is seen: a spatial ethereal hum that swells as you near,
    // a breathing cold light and drifting motes. Recovering it raises a brief "vision" (see HUD) and a burst.
    [DisallowMultipleComponent]
    public sealed class MemoryEchoPresence : MonoBehaviour
    {
        public static event Action<MemoryEchoDefinition, Vector3> OnRecovered;
        private MemoryEchoPickup pickup;
        private AudioSource hum;
        private Light glow;
        private ParticleSystem motes;
        private bool wasAvailable;
        private float seed;
        private static AudioClip humClip;

        private Transform crystal;
        private static Mesh crystalMesh;
        private static Material crystalMaterial;

        // Elongated eight-faced shard (flat-shaded) replacing the placeholder sphere.
        private static Mesh CrystalMesh()
        {
            if (crystalMesh != null) return crystalMesh;
            var top = new Vector3(0, .55f, 0); var bottom = new Vector3(0, -.42f, 0);
            var ring = new Vector3[6]; for (int i = 0; i < 6; i++) { float a = i * Mathf.PI / 3; ring[i] = new Vector3(Mathf.Cos(a) * .17f, (i % 2 == 0 ? .04f : -.03f), Mathf.Sin(a) * .17f); }
            var verts = new System.Collections.Generic.List<Vector3>(); var tris = new System.Collections.Generic.List<int>();
            for (int i = 0; i < 6; i++)
            {
                var a = ring[i]; var b = ring[(i + 1) % 6];
                foreach (var tri in new[] { new[] { top, b, a }, new[] { bottom, a, b } }) { int s = verts.Count; verts.AddRange(tri); tris.Add(s); tris.Add(s + 1); tris.Add(s + 2); }
            }
            crystalMesh = new Mesh { name = "EchoCrystal" }; crystalMesh.SetVertices(verts); crystalMesh.SetTriangles(tris, 0); crystalMesh.RecalculateNormals(); crystalMesh.RecalculateBounds();
            return crystalMesh;
        }
        private static Material CrystalMaterial()
        {
            if (crystalMaterial != null) return crystalMaterial;
            crystalMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "EchoCrystal" };
            crystalMaterial.SetColor("_BaseColor", new Color(.55f, .85f, 1f)); crystalMaterial.SetFloat("_Smoothness", .92f); crystalMaterial.SetFloat("_Metallic", .1f);
            crystalMaterial.EnableKeyword("_EMISSION"); crystalMaterial.SetColor("_EmissionColor", new Color(.25f, .75f, 1.1f) * 1.6f);
            return crystalMaterial;
        }

        private void Awake()
        {
            pickup = GetComponent<MemoryEchoPickup>(); seed = UnityEngine.Random.value * 10;
            // Hide the authored placeholder sphere; a floating memory shard takes its place.
            var placeholder = transform.Find("EchoVisual");
            if (placeholder != null && placeholder.TryGetComponent<Renderer>(out var sphere)) sphere.enabled = false;
            crystal = new GameObject("Echo crystal").transform; crystal.SetParent(transform, false); crystal.localPosition = Vector3.up * 1.15f;
            crystal.gameObject.AddComponent<MeshFilter>().sharedMesh = CrystalMesh();
            var cr = crystal.gameObject.AddComponent<MeshRenderer>(); cr.sharedMaterial = CrystalMaterial(); cr.shadowCastingMode = ShadowCastingMode.Off;
            var anchor = new GameObject("Echo presence").transform; anchor.SetParent(transform, false); anchor.localPosition = Vector3.up * 1.1f;
            hum = anchor.gameObject.AddComponent<AudioSource>(); hum.clip = HumClip(); hum.loop = true; hum.playOnAwake = false;
            hum.spatialBlend = 1; hum.rolloffMode = AudioRolloffMode.Logarithmic; hum.minDistance = 1.5f; hum.maxDistance = 24; hum.dopplerLevel = 0; hum.priority = 150;
            glow = anchor.gameObject.AddComponent<Light>(); glow.type = LightType.Point; glow.color = new Color(.45f, .8f, 1f); glow.range = 4.5f; glow.shadows = LightShadows.None;
            var material = Resources.Load<Material>("HollowVFX/VfxAdditive");
            if (material != null)
            {
                motes = anchor.gameObject.AddComponent<ParticleSystem>(); motes.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                var main = motes.main; main.loop = true; main.playOnAwake = false; main.startLifetime = new ParticleSystem.MinMaxCurve(1.6f, 3f); main.startSpeed = new ParticleSystem.MinMaxCurve(.05f, .25f);
                main.startSize = new ParticleSystem.MinMaxCurve(.04f, .1f); main.startColor = new ParticleSystem.MinMaxGradient(new Color(.6f, .9f, 1f, .9f), new Color(.85f, .95f, 1f, .6f));
                main.gravityModifier = -.03f; main.maxParticles = 80; main.simulationSpace = ParticleSystemSimulationSpace.World;
                var emission = motes.emission; emission.rateOverTime = 9;
                var shape = motes.shape; shape.shapeType = ParticleSystemShapeType.Sphere; shape.radius = .55f;
                var color = motes.colorOverLifetime; color.enabled = true; var g = new Gradient();
                g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .3f), new GradientAlphaKey(0, 1) }); color.color = g;
                var renderer = motes.GetComponent<ParticleSystemRenderer>(); renderer.sharedMaterial = material; renderer.shadowCastingMode = ShadowCastingMode.Off;
            }
        }

        // Procedural seamless pad (whole cycles in 4 s): a cold minor triad with slow shimmer — no external file needed.
        private static AudioClip HumClip()
        {
            if (humClip != null) return humClip;
            const int rate = 22050, seconds = 4; var data = new float[rate * seconds];
            float[] freqs = { 196f, 233.25f, 293.5f, 392f }; float[] gains = { .32f, .22f, .2f, .08f };
            for (int i = 0; i < data.Length; i++)
            {
                float t = i / (float)rate, s = 0;
                for (int k = 0; k < freqs.Length; k++) s += Mathf.Sin(2 * Mathf.PI * freqs[k] * t + k) * gains[k] * (.75f + .25f * Mathf.Sin(2 * Mathf.PI * (k + 1) * .25f * t));
                data[i] = s * .5f;
            }
            humClip = AudioClip.Create("EchoHum", data.Length, 1, rate, false); humClip.SetData(data, 0); return humClip;
        }

        private void Update()
        {
            bool available = pickup != null && pickup.IsAvailable;
            if (wasAvailable && !available && pickup.Definition != null && Recovering()) { Burst(); OnRecovered?.Invoke(pickup.Definition, transform.position); }
            wasAvailable = available;
            bool live = available && Time.timeScale > 0;
            if (live && !hum.isPlaying) hum.Play(); else if (!live && hum.isPlaying) hum.Pause();
            hum.volume = .22f * TheHollowBelow.UI.PresentationSettings.Sfx;
            glow.enabled = available;
            if (crystal != null)
            {
                crystal.gameObject.SetActive(available);
                if (available) { crystal.localPosition = Vector3.up * (1.15f + .09f * Mathf.Sin(Time.time * 1.4f + seed)); crystal.localRotation = Quaternion.Euler(0, Time.time * 40 + seed * 30, 8 * Mathf.Sin(Time.time * .7f + seed)); }
            }
            if (available) glow.intensity = 1.1f + .6f * Mathf.Sin(Time.time * 1.7f + seed);
            if (motes != null) { if (available && !motes.isPlaying) motes.Play(); else if (!available && motes.isPlaying) motes.Stop(true, ParticleSystemStopBehavior.StopEmitting); }
        }

        // Only a hands-on recovery (Ethan beside it) raises the vision; save restores stay silent.
        private bool Recovering()
        {
            var player = FindAnyObjectByType<PlayerMemory>();
            return player != null && Vector3.Distance(player.transform.position, transform.position) < 5f;
        }
        private void Burst()
        {
            if (motes == null) return;
            var main = motes.main; var speed = main.startSpeed; main.startSpeed = new ParticleSystem.MinMaxCurve(1.2f, 3.2f); motes.Emit(70); main.startSpeed = speed;
        }
    }
}

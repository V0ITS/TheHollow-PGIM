using System.Linq;
using TheHollowBelow.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace TheHollowBelow.Stage
{
    // Old iron-bound chest that holds the Forsaken Gate key. Interacting plays the opening: the lid creaks, kicks
    // open on its hinge, a warm glow spills out and the key rises before it is collected. The chest stays open while
    // the key is taken (also after a load) and closes again if the stage restarts and the key returns.
    public sealed class KeyChest : MonoBehaviour
    {
        private const float Width = .95f, Depth = .6f, Height = .5f, LidRise = .2f;
        private const float RattleTime = .25f, OpenTime = .85f, RiseStart = .55f, RiseTime = .8f, CollectAt = 1.45f;
        private Transform lid, keyRoot;
        private Light glow;
        private ParticleSystem motes;
        private GameObject key;
        private System.Func<bool> collect;
        private Vector3 keyRest, keyScale;
        private float started = -1;
        private bool open;
        public bool Opening => started >= 0;

        public static KeyChest Create(GameObject key, System.Func<bool> collect)
        {
            var go = new GameObject("KeyChest");
            go.transform.SetParent(key.transform.parent, false);
            var c = go.AddComponent<KeyChest>(); c.key = key; c.collect = collect; c.Build(); return c;
        }

        private void Build()
        {
            var floorPos = key.transform.position;
            if (Physics.Raycast(floorPos + Vector3.up, Vector3.down, out var ground, 3f, ~0, QueryTriggerInteraction.Ignore)) floorPos = ground.point;
            // Face the most open direction (the room), back toward the nearest wall.
            Vector3 best = Vector3.back; float bestFree = -1;
            foreach (var d in new[] { Vector3.forward, Vector3.back, Vector3.left, Vector3.right })
            {
                float free = Physics.Raycast(floorPos + Vector3.up * .5f, d, out var hit, 12f, ~0, QueryTriggerInteraction.Ignore) ? hit.distance : 12f;
                if (free > bestFree) { bestFree = free; best = d; }
            }
            transform.SetPositionAndRotation(floorPos, Quaternion.LookRotation(best));

            var wood = FindMaterial("OldWood") ?? Fallback(new Color(.3f, .19f, .1f), .18f, 0);
            var iron = key.GetComponentsInChildren<Renderer>(true).Select(r => r.sharedMaterial).FirstOrDefault(m => m != null && m.name.Contains("Iron")) ?? Fallback(new Color(.16f, .15f, .14f), .4f, .7f);

            // Body: planked box with iron corner bands; the inside is dark.
            var body = new MeshBuilder(3);
            float t = .05f;
            body.Box(new Vector3(0, .03f, 0), new Vector3(Width, .06f, Depth), Quaternion.identity, 0);
            foreach (int side in new[] { -1, 1 })
            {
                body.Box(new Vector3(side * (Width / 2 - t / 2), Height / 2, 0), new Vector3(t, Height, Depth), Quaternion.identity, 0);
                body.Box(new Vector3(0, Height / 2, side * (Depth / 2 - t / 2)), new Vector3(Width - 2 * t, Height, t), Quaternion.identity, 0);
            }
            for (int p = 1; p < 4; p++)                                     // plank seams on the front
                body.Box(new Vector3(0, p * Height / 4, -Depth / 2 - .004f), new Vector3(Width - .02f, .012f, .01f), Quaternion.identity, 2);
            foreach (float x in new[] { -Width / 2 + .12f, Width / 2 - .12f })
            {
                body.Box(new Vector3(x, Height / 2, -Depth / 2 - .01f), new Vector3(.07f, Height + .01f, .02f), Quaternion.identity, 1);
                body.Box(new Vector3(x, Height / 2, Depth / 2 + .01f), new Vector3(.07f, Height + .01f, .02f), Quaternion.identity, 1);
            }
            body.Box(new Vector3(0, Height - .09f, -Depth / 2 - .02f), new Vector3(.13f, .16f, .03f), Quaternion.identity, 1);   // lock plate
            body.Box(new Vector3(0, .07f, 0), new Vector3(Width - 2 * t - .01f, .02f, Depth - 2 * t - .01f), Quaternion.identity, 2); // dark floor
            Emit("Body", transform, body, new[] { wood, iron, Fallback(new Color(.05f, .04f, .03f), .1f, 0) });

            // Lid: barrel-vaulted planks around a hinge at the back top edge.
            lid = new GameObject("Lid").transform; lid.SetParent(transform, false); lid.localPosition = new Vector3(0, Height, Depth / 2);
            var top = new MeshBuilder(2);
            const int planks = 6;
            for (int i = 0; i < planks; i++)
            {
                float a0 = Mathf.PI * i / planks, a1 = Mathf.PI * (i + 1) / planks, am = (a0 + a1) / 2;
                var mid = new Vector3(0, Mathf.Sin(am) * LidRise, -Depth / 2 + Mathf.Cos(am) * Depth / 2);
                float chord = Mathf.Sqrt(Mathf.Pow(Depth / 2 * (Mathf.Cos(a0) - Mathf.Cos(a1)), 2) + Mathf.Pow(LidRise * (Mathf.Sin(a1) - Mathf.Sin(a0)), 2));
                var tangent = new Vector3(0, Mathf.Cos(am) * LidRise, -Mathf.Sin(am) * Depth / 2).normalized;
                var rot = Quaternion.LookRotation(tangent, Vector3.Cross(tangent, Vector3.right) * -1);
                top.Box(mid, new Vector3(Width, .045f, chord + .012f), rot, 0);
            }
            foreach (int side in new[] { -1, 1 })                                     // end caps of the vault
                for (int i = 0; i < planks; i++)
                {
                    float a = Mathf.PI * (i + .5f) / planks;
                    var p = new Vector3(side * (Width / 2 - .025f), Mathf.Sin(a) * LidRise / 2, -Depth / 2 + Mathf.Cos(a) * Depth / 2);
                    top.Box(p, new Vector3(.05f, Mathf.Sin(a) * LidRise + .02f, Depth / planks + .02f), Quaternion.identity, 0);
                }
            foreach (float x in new[] { -Width / 2 + .12f, Width / 2 - .12f })     // iron bands over the lid
                for (int i = 0; i < planks; i++)
                {
                    float am = Mathf.PI * (i + .5f) / planks;
                    var mid = new Vector3(x, Mathf.Sin(am) * (LidRise + .03f), -Depth / 2 + Mathf.Cos(am) * (Depth / 2 + .02f));
                    var tangent = new Vector3(0, Mathf.Cos(am) * LidRise, -Mathf.Sin(am) * Depth / 2).normalized;
                    top.Box(mid, new Vector3(.075f, .02f, Depth / planks + .03f), Quaternion.LookRotation(tangent, Vector3.Cross(tangent, Vector3.right) * -1), 1);
                }
            top.Box(new Vector3(0, .02f, -Depth - .015f), new Vector3(.1f, .12f, .03f), Quaternion.identity, 1);      // hasp
            Emit("LidMesh", lid, top, new[] { wood, iron });

            // The key lies inside, smaller, its blue marker gone and the bow re-forged in iron.
            keyRoot = key.transform;
            foreach (var r in key.GetComponentsInChildren<Renderer>(true))
            {
                if (r.name == "KeyMarker") { r.gameObject.SetActive(false); continue; }
                if (r.sharedMaterial != null && r.sharedMaterial.name.Contains("MagicalBlue")) r.sharedMaterial = iron;
            }
            keyScale = keyRoot.localScale;
            keyRest = transform.position + Vector3.up * .12f;
            keyRoot.SetPositionAndRotation(keyRest, transform.rotation * Quaternion.Euler(0, 90, 0));
            keyRoot.localScale = keyScale * .6f;

            var glowGo = new GameObject("Glow"); glowGo.transform.SetParent(transform, false); glowGo.transform.localPosition = new Vector3(0, .45f, 0);
            glow = glowGo.AddComponent<Light>(); glow.type = LightType.Point; glow.color = new Color(1f, .72f, .38f); glow.range = 3.2f; glow.intensity = 0; glow.shadows = LightShadows.None; glow.enabled = false;
            motes = Motes(glowGo.transform);
            SetOpen(!key.activeSelf, true);
        }

        private void Update()
        {
            if (started < 0)
            {
                // Follow the stage: open once the key is gone (also restored from a save), closed when it comes back.
                bool shouldBeOpen = !key.activeSelf;
                if (shouldBeOpen != open) SetOpen(shouldBeOpen, true);
                return;
            }
            float e = Time.time - started;
            // Rattle, then the lid kicks open with a slight overshoot and settles.
            float lidAngle;
            if (e < RattleTime) lidAngle = Mathf.Sin(e * 70f) * 2.5f * (e / RattleTime);
            else { float p = Mathf.Clamp01((e - RattleTime) / OpenTime); lidAngle = 112f * EaseOutBack(p); }
            lid.localRotation = Quaternion.Euler(lidAngle, 0, 0);
            float glowP = Mathf.Clamp01((e - RattleTime) / .5f);
            glow.enabled = true; glow.intensity = Mathf.Lerp(0, 2.6f, glowP) * (1 + .08f * Mathf.Sin(Time.time * 13));
            if (e > RattleTime && !motes.isPlaying) motes.Play();
            // The key lifts out, turning slowly.
            float r = Mathf.SmoothStep(0, 1, Mathf.Clamp01((e - RiseStart) / RiseTime));
            if (key.activeSelf)
            {
                keyRoot.position = keyRest + Vector3.up * (r * .62f + Mathf.Sin(Time.time * 3) * .02f * r);
                keyRoot.rotation = transform.rotation * Quaternion.Euler(r * 25f, 90 + r * 200f, 0);
                keyRoot.localScale = keyScale * Mathf.Lerp(.6f, .8f, r);
            }
            if (e >= CollectAt)
            {
                started = -1;
                if (collect != null && collect()) { open = true; RestoreKeyPose(); FadeGlow(); }
                else SetOpen(false, true);   // collection refused (paused, dead): close up again
            }
        }

        public void BeginOpening()
        {
            if (started >= 0 || open) return;
            started = Time.time;
        }

        private void SetOpen(bool value, bool instant)
        {
            open = value; started = -1;
            lid.localRotation = Quaternion.Euler(value ? 108f : 0, 0, 0);
            glow.enabled = false; glow.intensity = 0;
            if (motes != null) motes.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            RestoreKeyPose();
        }
        // Back to resting inside the chest (the key object itself is hidden by the stage once collected).
        private void RestoreKeyPose()
        {
            keyRoot.SetPositionAndRotation(keyRest, transform.rotation * Quaternion.Euler(0, 90, 0));
            keyRoot.localScale = keyScale * .6f;
        }
        private void FadeGlow() { glow.enabled = false; if (motes != null) motes.Stop(true, ParticleSystemStopBehavior.StopEmitting); }

        private static float EaseOutBack(float x) { const float c1 = 1.4f, c3 = c1 + 1; return 1 + c3 * Mathf.Pow(x - 1, 3) + c1 * Mathf.Pow(x - 1, 2); }

        private Material FindMaterial(params string[] names)
        {
            var region = transform.root;
            foreach (var r in region.GetComponentsInChildren<MeshRenderer>(true))
            {
                var m = r.sharedMaterial; if (m == null) continue;
                if (names.Any(n => m.name.Contains(n))) return m;
            }
            return null;
        }
        private static Material Fallback(Color c, float smooth, float metal)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", smooth); m.SetFloat("_Metallic", metal); return m;
        }
        private static void Emit(string name, Transform parent, MeshBuilder mb, Material[] mats)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mb.ToMesh(name);
            var r = go.AddComponent<MeshRenderer>(); r.sharedMaterials = mats; r.shadowCastingMode = ShadowCastingMode.On;
        }
        private static ParticleSystem Motes(Transform parent)
        {
            var mat = Resources.Load<Material>("HollowVFX/VfxAdditive");
            var go = new GameObject("Motes"); go.transform.SetParent(parent, false);
            var ps = go.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.startLifetime = new ParticleSystem.MinMaxCurve(.8f, 1.6f); main.startSpeed = new ParticleSystem.MinMaxCurve(.2f, .5f);
            main.startSize = new ParticleSystem.MinMaxCurve(.02f, .05f); main.startColor = new Color(1f, .78f, .42f, .9f);
            main.gravityModifier = -.05f; main.maxParticles = 40; main.simulationSpace = ParticleSystemSimulationSpace.World;
            var em = ps.emission; em.rateOverTime = 22;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(.7f, .05f, .4f);
            var r = go.GetComponent<ParticleSystemRenderer>(); if (mat != null) r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off;
            return ps;
        }
    }
}

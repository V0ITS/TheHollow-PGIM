using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace TheHollowBelow.World
{
    // Encloses each region in a cave (see DungeonCave): natural rock walls and a low rock ceiling, masonry wall tops
    // sealed into the rock so rooms become corridors, stalactites, light through ceiling cracks, a dark chasm floor
    // beyond the parapets, plus sconces, chains, boulders and props along the walls.
    // Pure presentation: no colliders, no NavMesh change, built once when the region places its shrines.
    public static class DungeonEnclosure
    {
        private static readonly string[] Clutter = { "barrel", "crate", "rubble", "bone", "skull", "debris", "pot", "urn", "candle", "sack", "bucket" };
        private static readonly string[] NotClutter = { "plank", "board", "shelf", "bench", "table", "rack", "wall", "floor", "beam", "stair", "door", "large", "big", "stack" };
        private static readonly string[] Avoid = { "rune", "echo", "shrine", "gate", "lever", "key", "reward", "pedestal", "memory", "glyph", "door", "trigger", "checkpoint", "keeper", "fragment", "sigil" };

        // Regions load one after another, so when a region is built its next neighbour may not exist yet and the
        // walkway towards it looks like a dead end. Building a region therefore also rebuilds every already-built
        // neighbour close to it, so the walls and end caps between them open onto the now-loaded walkway.
        private static readonly Dictionary<WorldRegion, Bounds> extents = new Dictionary<WorldRegion, Bounds>();
        public static void Build(WorldRegion region)
        {
            if (region == null || region.transform.Find("Enclosure") != null) return;
            BuildOne(region);
            if (!extents.TryGetValue(region, out var mine)) return;
            foreach (var other in Object.FindObjectsByType<WorldRegion>(FindObjectsSortMode.None))
            {
                if (other == region || !other.gameObject.activeInHierarchy || !extents.TryGetValue(other, out var theirs)) continue;
                var near = mine; near.Expand(new Vector3(8f, 30f, 14f));
                if (!near.Intersects(theirs)) continue;
                var old = other.transform.Find("Enclosure"); if (old == null) continue;
                old.name = "Enclosure (rebuilt)"; old.gameObject.SetActive(false);
                if (Application.isPlaying) Object.Destroy(old.gameObject); else Object.DestroyImmediate(old.gameObject);
                BuildOne(other);
            }
        }

        private static bool UnderEnclosure(Transform t) { for (; t != null; t = t.parent) if (t.name.StartsWith("Enclosure")) return true; return false; }
        private static readonly string[] OpenWords = { "gate", "exit", "boundary", "descent" };
        private static void BuildOne(WorldRegion region)
        {
            var all = region.GetComponentsInChildren<Renderer>(false).Where(r => r.enabled && r.GetComponentInParent<Animator>() == null && !(r is ParticleSystemRenderer)).ToArray();
            var floors = all.Where(r => r is MeshRenderer && r.bounds.size.y < .8f && Mathf.Min(r.bounds.size.x, r.bounds.size.z) >= 1.5f && r.bounds.size.x * r.bounds.size.z >= 4f).ToArray();
            if (floors.Length == 0) return;
            var b = floors[0].bounds; foreach (var f in floors) b.Encapsulate(f.bounds);
            float top = floors.Max(f => f.bounds.max.y), low = floors.Min(f => f.bounds.max.y);
            var wall = all.Where(r => r is MeshRenderer && r.bounds.size.y > 2.5f && r.sharedMaterial != null).OrderByDescending(r => r.bounds.size.y * (r.bounds.size.x + r.bounds.size.z)).FirstOrDefault();
            var stone = wall != null ? wall.sharedMaterial : floors[0].sharedMaterial;

            Underground();
            var root = new GameObject("Enclosure").transform; root.SetParent(region.transform, false);
            float pit = low - 9f;
            var dark = Darkened(stone);
            // Stable seed per region (string.GetHashCode is not stable across runtimes).
            int seed = 7919; foreach (char ch in region.name) seed = seed * 31 + ch;
            var rng = new System.Random(seed);
            extents[region] = b;
            // Walkable ground of the other loaded regions, and the transition zones (gates, exits, boundary
            // passages) of this region that must never be walled over.
            var neighbourWalk = new List<Bounds>();
            foreach (var other in Object.FindObjectsByType<WorldRegion>(FindObjectsSortMode.None))
                if (other != region && other.gameObject.activeInHierarchy)
                    foreach (var r in other.GetComponentsInChildren<Renderer>(false))
                        if (r is MeshRenderer && r.enabled && r.bounds.size.y < 1.3f && Mathf.Max(r.bounds.size.x, r.bounds.size.z) >= 1f && r.GetComponentInParent<Animator>() == null
                            && !UnderEnclosure(r.transform) && r.name != "WallBody" && r.name != "Coping" && r.name != "Base")
                            neighbourWalk.Add(r.bounds);
            var keepOpen = new List<Bounds>();
            foreach (Transform t in region.GetComponentsInChildren<Transform>(false))
            {
                string n = t.name.ToLowerInvariant();
                if (!OpenWords.Any(n.Contains) || n.Contains("rune") || (t.parent != null && OpenWords.Any(t.parent.name.ToLowerInvariant().Contains))) continue;
                Bounds zb = new Bounds(t.position, Vector3.zero);
                foreach (var r in t.GetComponentsInChildren<Renderer>(false)) zb.Encapsulate(r.bounds);
                foreach (var c in t.GetComponentsInChildren<Collider>(false)) zb.Encapsulate(c.bounds);
                if (zb.size.x > 30f || zb.size.z > 30f) continue; // whole-room containers are not transitions
                zb.Expand(new Vector3(3f, 2f, 3f));
                keepOpen.Add(zb);
            }
            var shell = DungeonCave.Build(root, b, top, low, pit, all, floors, neighbourWalk, keepOpen, rng);
            TheHollowBelow.Player.ThirdPersonCamera.RegisterBlockers(root.gameObject, shell.CameraBlockers);
            Underpin(root, all, floors, pit, dark);
            Torches(region, root, floors, shell, rng);
            Chains(root, floors, shell, rng);
            DungeonCave.Shafts(root, shell);
            var keepClear = region.GetComponentsInChildren<Transform>().Where(t => { string n = t.name.ToLowerInvariant(); return Avoid.Any(n.Contains); }).Select(t => t.position).ToList();
            var occupied = Occupied(region, all, floors);
            DungeonCave.Boulders(root, shell, floors, keepClear, rng, occupied);
            Scatter(region, root, all, floors, occupied);
        }

        // Space already taken by the region's own props and residents. Most decoration has no collider, so the old
        // CheckSphere test let clutter and boulders spawn inside crates, tables, statues and skeletons.
        private static List<Bounds> Occupied(WorldRegion region, Renderer[] all, Renderer[] floors)
        {
            var floorSet = new HashSet<Renderer>(floors);
            var list = new List<Bounds>();
            foreach (var r in all)
            {
                if (floorSet.Contains(r) || !(r is MeshRenderer || r is SkinnedMeshRenderer)) continue;
                var s = r.bounds.size;
                if (s.y > 3.6f || Mathf.Max(s.x, s.z) > 4f || s.magnitude < .15f) continue; // walls, slabs, specks
                list.Add(r.bounds);
            }
            foreach (var a in region.GetComponentsInChildren<Animator>(false))
                list.Add(new Bounds(a.transform.position + Vector3.up * .9f, new Vector3(1.4f, 1.8f, 1.4f)));
            return list;
        }

        public static bool Blocked(List<Bounds> occupied, Bounds candidate)
        {
            if (occupied == null) return false;
            foreach (var o in occupied) if (o.Intersects(candidate)) return true;
            return false;
        }

        // Underground there is no sky: cameras clear to near-black (cracks and shaft holes open onto darkness, not a
        // daylight skybox) and water/metal stop mirroring the sky.
        public static readonly Color CaveDark = new Color(.008f, .009f, .012f);
        private static void Underground()
        {
            RenderSettings.reflectionIntensity = Mathf.Min(RenderSettings.reflectionIntensity, .18f);
            foreach (var cam in Camera.allCameras)
                if (cam.clearFlags == CameraClearFlags.Skybox) { cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = CaveDark; }
        }

        // Wall panels whose base hangs in the air (nothing solid below) get a footing down to the floor or the chasm,
        // so no slab reads as floating over the void.
        private static void Underpin(Transform root, Renderer[] all, Renderer[] floors, float pit, Material dark)
        {
            var holder = new GameObject("Footings").transform; holder.SetParent(root, false); int count = 0;
            foreach (var r in all)
            {
                if (!(r is MeshRenderer) || floors.Contains(r)) continue;
                var b = r.bounds; float thin = Mathf.Min(b.size.x, b.size.z), wide = Mathf.Max(b.size.x, b.size.z);
                if (b.size.y < 1.2f || wide < 1.5f || thin > 1.6f) continue;
                string n = r.name.ToLowerInvariant(); if (n.Contains("door") || n.Contains("gate") || n.Contains("arch") || n.Contains("window") || n.Contains("banner")) continue;
                // Probe three points under the base; a footing is needed only over a real void (nothing within 3 m), never for wall hangings above a floor.
                bool supported = false; float lowest = pit;
                foreach (float u in new[] { .15f, .5f, .85f })
                {
                    var o = new Vector3(Mathf.Lerp(b.min.x, b.max.x, u), b.min.y - .05f, Mathf.Lerp(b.min.z, b.max.z, u));
                    if (Physics.Raycast(o, Vector3.down, out var hit, 60f, ~0, QueryTriggerInteraction.Ignore))
                    { if (hit.distance < 3f) { supported = true; break; } lowest = Mathf.Max(lowest, hit.point.y); }
                }
                if (supported || b.min.y - lowest < 1.2f) continue;
                float height = b.min.y - lowest + .1f;
                Slab(holder, "Footing", new Vector3(b.center.x, lowest + height / 2, b.center.z), new Vector3(b.size.x, height, b.size.z), dark);
                count++;
            }
            if (count > 0) Debug.Log($"DungeonEnclosure {root.parent.name}: {count} floating wall panels underpinned");
        }

        private static Bounds Bounds(Transform t)
        {
            var rs = t.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) return new Bounds(t.position, Vector3.zero);
            var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b;
        }

        // Pools of warm light against deep shadow (torch-lit dungeon readability): sconces along walls, flickering, no shadows.
        private static void Torches(WorldRegion region, Transform root, Renderer[] floors, DungeonCave.Shell shell, System.Random rng)
        {
            var existing = Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Where(l => l.type == LightType.Point).Select(l => l.transform.position).ToList();
            var holder = new GameObject("Sconces").transform; holder.SetParent(root, false);
            var mat = Resources.Load<Material>("HollowVFX/VfxAdditive");
            int placed = 0;
            // Corridor walls first (they have no colliders for the raycast below), so long rock runs are not left dark.
            foreach (var (p, n) in shell.WallFaces)
            {
                if (placed >= 22) break;
                if (existing.Any(e => (e - p).sqrMagnitude < 42f) || !SconceClear(p + n * .18f)) continue;
                Sconce(holder, p + n * .18f, n, mat); existing.Add(p); placed++;
            }
            foreach (var f in floors.OrderByDescending(f => f.bounds.size.x * f.bounds.size.z))
            {
                var b = f.bounds;
                for (int k = 0; k < 6 && placed < 14; k++)
                {
                    var p = new Vector3(Mathf.Lerp(b.min.x, b.max.x, (float)rng.NextDouble()), b.max.y + 2.3f, Mathf.Lerp(b.min.z, b.max.z, (float)rng.NextDouble()));
                    if (existing.Any(e => (e - p).sqrMagnitude < 49f)) continue;
                    foreach (var d in new[] { Vector3.left, Vector3.right, Vector3.forward, Vector3.back })
                    {
                        if (!Physics.Raycast(p, d, out var wall, 2.2f, ~0, QueryTriggerInteraction.Ignore) || Mathf.Abs(wall.normal.y) > .2f) continue;
                        var pos = wall.point + wall.normal * .18f;
                        if (wall.collider.bounds.size.y < 2.5f || !SconceClear(pos)) continue;
                        Sconce(holder, pos, wall.normal, mat);
                        existing.Add(pos); placed++; break;
                    }
                }
            }
        }

        // A sconce belongs on bare wall: nothing solid around the bracket (a bookcase front, a pillar) and nothing
        // just beneath it (the top of a low parapet or of furniture), which made torches look stuck onto props.
        private static bool SconceClear(Vector3 pos) =>
            !Physics.CheckSphere(pos, .3f, ~0, QueryTriggerInteraction.Ignore) &&
            !Physics.Raycast(pos, Vector3.down, 1.9f, ~0, QueryTriggerInteraction.Ignore);

        private static void Sconce(Transform holder, Vector3 pos, Vector3 normal, Material embers)
        {
            var go = new GameObject("Sconce"); go.transform.SetParent(holder, false); go.transform.position = pos; go.transform.rotation = Quaternion.LookRotation(normal);
            var bracket = GameObject.CreatePrimitive(PrimitiveType.Cylinder); Object.DestroyImmediate(bracket.GetComponent<Collider>());
            bracket.transform.SetParent(go.transform, false); bracket.transform.localPosition = new Vector3(0, -.12f, -.08f); bracket.transform.localRotation = Quaternion.Euler(35, 0, 0); bracket.transform.localScale = new Vector3(.05f, .16f, .05f);
            bracket.GetComponent<Renderer>().sharedMaterial = SconceIron();
            // Iron cup on the bracket, a textured upright flame (was a flat yellow ellipsoid) and a soft halo.
            var cup = GameObject.CreatePrimitive(PrimitiveType.Cylinder); Object.DestroyImmediate(cup.GetComponent<Collider>());
            cup.transform.SetParent(go.transform, false); cup.transform.localPosition = new Vector3(0, -.01f, 0); cup.transform.localScale = new Vector3(.13f, .035f, .13f);
            cup.GetComponent<Renderer>().sharedMaterial = SconceIron();
            var flame = new GameObject("Flame").transform; flame.SetParent(go.transform, false); flame.localPosition = new Vector3(0, .02f, 0);
            if (TheHollowBelow.Combat.HollowVfx.Additive("muzzle_01") != null)
            {
                TheHollowBelow.Combat.HollowVfx.Sprite(flame, "Tongue", "muzzle_01", new Color(1f, .58f, .22f), new Vector2(.26f, .4f), TheHollowBelow.Combat.VfxSprite.Facing.Upright).transform.localPosition = new Vector3(0, .17f, 0);
                TheHollowBelow.Combat.HollowVfx.Sprite(flame, "Core", "muzzle_01", new Color(1f, .9f, .6f, .8f), new Vector2(.13f, .22f), TheHollowBelow.Combat.VfxSprite.Facing.Upright).transform.localPosition = new Vector3(0, .1f, .005f);
                TheHollowBelow.Combat.HollowVfx.Sprite(flame, "Halo", "star_06", new Color(1f, .55f, .2f, .22f), new Vector2(.5f, .5f), TheHollowBelow.Combat.VfxSprite.Facing.Billboard).transform.localPosition = new Vector3(0, .14f, 0);
            }
            else
            {
                var blob = GameObject.CreatePrimitive(PrimitiveType.Sphere); Object.DestroyImmediate(blob.GetComponent<Collider>());
                blob.transform.SetParent(flame, false); blob.transform.localPosition = new Vector3(0, .05f, 0); blob.transform.localScale = new Vector3(.09f, .17f, .09f);
                var fr = blob.GetComponent<Renderer>(); fr.sharedMaterial = FlameMaterial(); fr.shadowCastingMode = ShadowCastingMode.Off;
            }
            var light = go.AddComponent<Light>(); light.type = LightType.Point; light.color = new Color(1f, .58f, .28f); light.range = 7.5f; light.intensity = 2.4f; light.shadows = LightShadows.None;
            if (embers != null) Embers(go.transform, embers);
            go.AddComponent<SconceFlicker>().Bind(light, flame); // after Embers: the distance cull collects the ember particles
        }
        private static Material ironMat, flameMat;
        private static Material SconceIron() { if (ironMat == null) { ironMat = new Material(Shader.Find("Universal Render Pipeline/Lit")); ironMat.SetColor("_BaseColor", new Color(.12f, .11f, .1f)); ironMat.SetFloat("_Metallic", .6f); ironMat.SetFloat("_Smoothness", .35f); } return ironMat; }
        private static Material FlameMaterial()
        {
            if (flameMat != null) return flameMat;
            flameMat = new Material(Shader.Find("Universal Render Pipeline/Unlit")); flameMat.SetColor("_BaseColor", new Color(1f, .62f, .25f) * 2.2f); return flameMat;
        }
        private static void Embers(Transform parent, Material mat)
        {
            var ps = parent.gameObject.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.startLifetime = new ParticleSystem.MinMaxCurve(.6f, 1.4f); main.startSpeed = new ParticleSystem.MinMaxCurve(.15f, .45f); main.startSize = new ParticleSystem.MinMaxCurve(.015f, .04f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, .6f, .2f), new Color(1f, .35f, .1f)); main.gravityModifier = -.12f; main.maxParticles = 24; main.simulationSpace = ParticleSystemSimulationSpace.World;
            var em = ps.emission; em.rateOverTime = 5; var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = .05f;
            var r = ps.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off; ps.Play();
        }

        // Chains hanging from the vault over the hall edges: vertical scale and a sense of something above.
        // All links of a region are one merged mesh (was hundreds of cube GameObjects).
        private static void Chains(Transform root, Renderer[] floors, DungeonCave.Shell shell, System.Random rng)
        {
            var mb = new MeshBuilder(1);
            for (int i = 0; i < 8; i++)
            {
                var b = floors[rng.Next(floors.Length)].bounds;
                var x = (float)rng.NextDouble() < .5f ? b.min.x + .6f : b.max.x - .6f;
                var p = new Vector3(x, shell.CeilingY(x) - .5f, Mathf.Lerp(b.min.z, b.max.z, (float)rng.NextDouble()));
                float length = 1.6f + (float)rng.NextDouble() * 2.4f;
                if (Physics.Raycast(p, Vector3.down, out var hit, length + 2.6f, ~0, QueryTriggerInteraction.Ignore)) length = Mathf.Min(length, hit.distance - 2.6f);
                if (length < .8f) continue;
                int links = Mathf.RoundToInt(length / .14f);
                for (int l = 0; l < links; l++)
                    mb.Box(p + Vector3.down * (l * .14f), new Vector3(.07f, .13f, .018f), Quaternion.Euler(0, l % 2 == 0 ? 0 : 90, 0), 0);
            }
            if (mb.Empty) return;
            var go = new GameObject("Chains");
            go.AddComponent<MeshFilter>().sharedMesh = mb.ToMesh("Chains");
            var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = SconceIron(); r.shadowCastingMode = ShadowCastingMode.Off;
            go.transform.SetParent(root, true);
        }

        private static Material Darkened(Material source, float factor = .55f)
        {
            var m = new Material(source) { name = source.name + " (enclosure)" };
            foreach (var p in new[] { "_BaseColor", "_Color", "_Tint" }) if (m.HasProperty(p)) m.SetColor(p, m.GetColor(p) * factor);
            return m;
        }

        private static void Slab(Transform parent, string name, Vector3 position, Vector3 size, Material material)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = name;
            if (Application.isPlaying) Object.Destroy(go.GetComponent<Collider>()); else Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, true); go.transform.position = position; go.transform.localScale = size;
            var r = go.GetComponent<MeshRenderer>(); r.sharedMaterial = material;
            r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = true;
        }

        // Copies small props the region already owns and settles them against walls on open floor.
        private static void Scatter(WorldRegion region, Transform root, Renderer[] all, Renderer[] floors, List<Bounds> occupied)
        {
            var props = all.Where(r => r is MeshRenderer)
                .Select(r => r.transform.parent != null && r.transform.parent.GetComponentsInChildren<Renderer>().Length <= 4 ? r.transform.parent : r.transform)
                .Distinct()
                .Where(t => { string n = t.name.ToLowerInvariant(); return Clutter.Any(n.Contains) && !Avoid.Any(n.Contains) && !NotClutter.Any(n.Contains); })
                .Where(t => { var b = Bounds(t); return b.size.magnitude > .25f && b.size.magnitude < 1.4f && b.size.y < 1.1f; })
                .Take(24).ToList();
            if (props.Count == 0) return;
            var keepClear = region.GetComponentsInChildren<Transform>().Where(t => { string n = t.name.ToLowerInvariant(); return Avoid.Any(n.Contains); }).Select(t => t.position).ToList();
            var rng = new System.Random(region.name.GetHashCode());
            var clutter = new GameObject("Clutter").transform; clutter.SetParent(root, false);
            int placed = 0, budget = Mathf.Clamp(floors.Sum(f => Mathf.RoundToInt(f.bounds.size.x * f.bounds.size.z / 30f)), 10, 70);
            for (int attempt = 0; attempt < budget * 8 && placed < budget; attempt++)
            {
                var f = floors[rng.Next(floors.Length)].bounds;
                var p = new Vector3(Mathf.Lerp(f.min.x, f.max.x, (float)rng.NextDouble()), f.max.y + 1.2f, Mathf.Lerp(f.min.z, f.max.z, (float)rng.NextDouble()));
                if (!Physics.Raycast(p, Vector3.down, out var ground, 2.5f, ~0, QueryTriggerInteraction.Ignore)) continue;
                if (keepClear.Any(k => (k - ground.point).sqrMagnitude < 9f)) continue;
                // Only along walls: something solid within 1.3 m to one side.
                Vector3 wallDir = Vector3.zero;
                foreach (var d in new[] { Vector3.left, Vector3.right, Vector3.forward, Vector3.back })
                    if (Physics.Raycast(ground.point + Vector3.up * .4f, d, 1.3f, ~0, QueryTriggerInteraction.Ignore)) { wallDir = d; break; }
                if (wallDir == Vector3.zero) continue;
                if (Physics.CheckSphere(ground.point + Vector3.up * .5f, .35f, ~0, QueryTriggerInteraction.Ignore)) continue;
                var src = props[rng.Next(props.Count)];
                // Footprint of the copy at any yaw, plus a hand's width so neighbours never touch.
                var sb = Bounds(src); float reach = Mathf.Max(sb.extents.x, sb.extents.z) + .08f;
                var footprint = new Bounds(ground.point + Vector3.up * (sb.size.y * .5f + .02f), new Vector3(reach * 2, Mathf.Max(.1f, sb.size.y - .04f), reach * 2));
                if (Blocked(occupied, footprint)) continue;
                var copy = Object.Instantiate(src.gameObject, clutter);
                foreach (var c in copy.GetComponentsInChildren<Collider>()) Object.Destroy(c);
                foreach (var mb in copy.GetComponentsInChildren<MonoBehaviour>()) Object.Destroy(mb);
                copy.transform.rotation = Quaternion.Euler(0, rng.Next(360), 0) * Quaternion.Inverse(Quaternion.Euler(0, src.eulerAngles.y, 0)) * src.rotation;
                copy.transform.position = ground.point;
                // Settle the whole copy (all parts) on the floor, upright.
                var rb = Bounds(copy.transform); copy.transform.position += Vector3.up * (ground.point.y - rb.min.y + .005f);
                occupied.Add(footprint);
                placed++;
            }
            Debug.Log($"DungeonEnclosure {region.name}: clutter {placed}/{budget} from {props.Count} prop types");
        }
    }
}

namespace TheHollowBelow.World
{
    // Irregular torch flicker: two noise octaves on intensity and a slight flame sway.
    public sealed class SconceFlicker : MonoBehaviour
    {
        private Light glow; private Transform flame; private float seed, baseIntensity; private Vector3 baseScale;
        private LightDistanceCull cull;
        public void Bind(Light light, Transform flameTransform) { glow = light; flame = flameTransform; baseIntensity = light.intensity; baseScale = flameTransform.localScale; seed = Random.value * 100; cull = LightDistanceCull.Attach(gameObject, light, 30f); }
        private void Update()
        {
            if (glow == null || (cull != null && !cull.Near)) return;
            float n = Mathf.PerlinNoise(seed, Time.time * 3.1f) * .7f + Mathf.PerlinNoise(seed + 9, Time.time * 11f) * .3f;
            glow.intensity = baseIntensity * (.72f + .5f * n);
            if (flame != null) flame.localScale = new Vector3(baseScale.x, baseScale.y * (.85f + .35f * n), baseScale.z);
        }
    }

    // Performance: all five regions stay resident, so up to ~22 sconce lights per region (plus ceiling shafts) were
    // lit and their embers simulated everywhere at once. Beyond the cull distance the light and the particles of the
    // object are switched off; the flame sprites stay visible, so a far torch still reads as a torch in the dark.
    // Checks run a few times a second, staggered so they never all land on one frame.
    public sealed class LightDistanceCull : MonoBehaviour
    {
        private Light target; private ParticleSystem[] particles; private float radius, next;
        public bool Near { get; private set; } = true;
        public static LightDistanceCull Attach(GameObject go, Light light, float distance)
        {
            var c = go.AddComponent<LightDistanceCull>(); c.target = light; c.radius = distance;
            c.particles = go.GetComponentsInChildren<ParticleSystem>(true); c.next = Time.time + Random.value * .3f; return c;
        }
        private void Update()
        {
            if (Time.time < next) return; next = Time.time + .3f;
            var view = Camera.main; if (view == null || target == null) return;
            // Hysteresis so a light on the boundary does not blink while the camera sways.
            float d2 = (view.transform.position - transform.position).sqrMagnitude, r = Near ? radius + 3f : radius;
            bool near = d2 < r * r;
            if (near == Near) return;
            Near = near; target.enabled = near;
            foreach (var ps in particles)
            {
                if (ps == null) continue;
                if (near) ps.Play(false); else ps.Stop(false, ParticleSystemStopBehavior.StopEmitting);
            }
        }
    }
}

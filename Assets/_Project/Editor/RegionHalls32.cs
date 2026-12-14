using System.Collections.Generic;
using System.Linq;
using System.Text;
using TheHollowBelow.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheHollowBelow.EditorTools
{
    // Playtest feedback: the passages between regions were 4.6 m corridors ending in a barred arch with a glowing
    // translucent veil. Each connector (region exit gate → seal → descent → arrival room) becomes a threshold hall
    // about three times as wide: floor pieces and arches are repeated either side, side walls and their colliders move
    // out, and the arrival room's front wall opens to the full width. The seal is dressed as a carved stone facade with
    // a two-leaf door, a sigil in the colour of the region beyond and two braziers (RegionGate animates it).
    // References: soulslike "gates" that read as architecture and landmarks framed at the end of a space, rather than a
    // fog/veil wall. Run once; a "Gate32_" sibling marks a converted seal.
    public static class RegionHalls32
    {
        const string World = "Assets/_Project/World14E/FiveRegions.unity";
        static readonly string[] Regions =
        {
            "Assets/_Project/World14B/ForsakenRegion.unity", "Assets/_Project/World14C/DrownedThroughRegion.unity",
            "Assets/_Project/World14D/ArchiveThroughRegion.unity", "Assets/_Project/World14E/SanctumThroughRegion.unity",
            "Assets/_Project/World14E/HeartRegion.unity",
        };
        const string Art = "Assets/_Project/Art/", Mats = "Assets/_Project/Art/Enemies22/";

        struct Connector
        {
            public string seal; public float cx, zGate, zSeal, zArrival; public Color color;
            public Connector(string seal, float cx, float zGate, float zSeal, float zArrival, Color color) { this.seal = seal; this.cx = cx; this.zGate = zGate; this.zSeal = zSeal; this.zArrival = zArrival; this.color = color; }
        }
        static readonly Connector[] Connectors =
        {
            new Connector("PassageSeal", 0, 46, 61, 82, new Color(.35f, .85f, .9f)),
            new Connector("ArchiveProgressionSeal", 12, 150, 165, 188, new Color(1f, .72f, .3f)),
            new Connector("SanctumProgressionSeal", 12, 272, 287, 308, new Color(1f, .45f, .2f)),
            new Connector("HeartProgressionSeal", 12, 352, 367, 388, new Color(.68f, .45f, 1f)),
        };

        const float HalfCorridor = 2.3f, ZoneHalf = 3.6f;

        public static string Run()
        {
            var log = new StringBuilder();
            var world = EditorSceneManager.OpenScene(World, OpenSceneMode.Single);
            var scenes = new List<Scene> { world };
            foreach (var p in Regions) scenes.Add(EditorSceneManager.OpenScene(p, OpenSceneMode.Additive));
            var woken = new List<GameObject>();
            foreach (var s in scenes) foreach (var r in s.GetRootGameObjects()) if (!r.activeSelf) { r.SetActive(true); woken.Add(r); }
            try
            {
                Physics.SyncTransforms();
                foreach (var c in Connectors) Convert(c, scenes, log);
            }
            finally { foreach (var g in woken) if (g != null) g.SetActive(false); }
            foreach (var s in scenes) { EditorSceneManager.MarkSceneDirty(s); EditorSceneManager.SaveScene(s); }
            AssetDatabase.SaveAssets();
            return log.ToString();
        }

        // ------------------------------------------------------------------ bounds helpers
        static readonly Dictionary<Transform, Bounds?> boundsCache = new Dictionary<Transform, Bounds?>();
        static Bounds? BoundsOf(Transform t)
        {
            if (boundsCache.TryGetValue(t, out var cached)) return cached;
            Bounds? b = null;
            foreach (var r in t.GetComponentsInChildren<Renderer>(false)) if (r.enabled && !(r is ParticleSystemRenderer)) b = Add(b, r.bounds);
            foreach (var c in t.GetComponentsInChildren<Collider>(false)) if (c.enabled) b = Add(b, c.bounds);
            boundsCache[t] = b; return b;
        }
        static Bounds Add(Bounds? a, Bounds b) { if (a == null) return b; var x = a.Value; x.Encapsulate(b); return x; }
        static bool Skip(Transform t)
        {
            for (; t != null; t = t.parent)
            {
                string n = t.name;
                if (n == "PassageSeal" || n.EndsWith("ProgressionSeal") || n.StartsWith("Gate31_") || n.StartsWith("Gate32_") || n.StartsWith("Hall32_") || n.StartsWith("Enclosure") || n.StartsWith("EmberShrine") || n.EndsWith("Checkpoint")) return true;
            }
            return false;
        }

        // Highest ancestor that is still one object (not a run of wall or the whole corridor) inside the zone.
        static Transform UnitOf(Transform t, Bounds zone)
        {
            var unit = t;
            for (var p = t.parent; p != null && p.parent != null; p = p.parent)
            {
                var b = BoundsOf(p); if (b == null) break;
                var v = b.Value;
                if (p.childCount > 12 || v.size.x > 4.3f || v.size.z > 6f || !zone.Contains(v.min) || !zone.Contains(v.max)) break;
                unit = p;
            }
            return unit;
        }

        static void Convert(Connector c, List<Scene> scenes, StringBuilder log)
        {
            var seal = scenes.SelectMany(s => s.GetRootGameObjects()).SelectMany(r => r.GetComponentsInChildren<Collider>(true)).FirstOrDefault(x => x.name == c.seal);
            if (seal == null) { log.AppendLine(c.seal + " not found"); return; }
            if (seal.transform.parent.Find("Gate32_" + c.seal) != null) { log.AppendLine(c.seal + " already converted"); return; }
            var old = seal.transform.parent.Find("Gate31_" + c.seal); if (old != null) Object.DestroyImmediate(old.gameObject);
            boundsCache.Clear(); Physics.SyncTransforms();
            float floorY = seal.bounds.center.y - 1.5f;

            // Collect units in the connector zone, per scene (the seal's world scene holds the descent, the region scene the corridor).
            var zone = new Bounds(new Vector3(c.cx, floorY, (c.zGate + c.zArrival) / 2), new Vector3(ZoneHalf * 2 + .4f, 60, c.zArrival - c.zGate - .9f));
            var units = new Dictionary<Transform, Bounds>();
            foreach (var s in scenes)
                foreach (var root in s.GetRootGameObjects())
                {
                    if (!root.activeInHierarchy) continue;
                    var parts = root.GetComponentsInChildren<Renderer>(false).Select(r => r.transform).Concat(root.GetComponentsInChildren<Collider>(false).Select(x => x.transform)).Distinct();
                    foreach (var t in parts)
                    {
                        if (Skip(t) || t.GetComponentInParent<Animator>() != null) continue;
                        var b = BoundsOf(t); if (b == null || !zone.Contains(b.Value.center)) continue;
                        var u = UnitOf(t, zone); if (Skip(u) || units.ContainsKey(u)) continue;
                        var ub = BoundsOf(u); if (ub != null) units[u] = ub.Value;
                    }
                }
            // Drop units nested inside another unit.
            foreach (var u in units.Keys.ToArray()) for (var p = u.parent; p != null; p = p.parent) if (units.ContainsKey(p)) { units.Remove(u); break; }

            bool IsFloor(Transform u, Bounds b)
            {
                string n = u.name.ToLowerInvariant();
                bool named = n.Contains("floor") || n.Contains("ramp") || n.Contains("slab") || n.Contains("tile") || n.Contains("step");
                return Mathf.Abs(b.center.x - c.cx) < 1.6f && b.size.x >= 2.5f && (named || b.size.y < 1.3f) && !n.Contains("wall");
            }
            // Repeat distance per scene = the widest floor piece of that scene's stretch.
            var step = new Dictionary<Scene, float>();
            foreach (var kv in units) if (IsFloor(kv.Key, kv.Value)) { var s = kv.Key.gameObject.scene; step[s] = Mathf.Max(step.TryGetValue(s, out var v) ? v : 0, Mathf.Min(kv.Value.size.x, 4.8f)); }
            int floors = 0, arches = 0, sides = 0;
            float widest = 0;
            foreach (var kv in units.ToArray())
            {
                var u = kv.Key; var b = kv.Value; var s = u.gameObject.scene;
                float p = step.TryGetValue(s, out var v) ? v : 4.6f; widest = Mathf.Max(widest, p);
                float dx = b.center.x - c.cx;
                bool arch = Mathf.Abs(dx) < 1f && b.size.x >= 3f && b.size.y >= 2f && !u.name.ToLowerInvariant().Contains("gate");
                if (IsFloor(u, b) || arch)
                {
                    foreach (int sign in new[] { -1, 1 })
                    {
                        var copy = Object.Instantiate(u.gameObject, u.parent); copy.name = u.name + "_W32";
                        copy.transform.SetPositionAndRotation(u.position + Vector3.right * sign * p, u.rotation); copy.transform.localScale = u.localScale;
                    }
                    if (arch) arches++; else floors++;
                }
                else if (Mathf.Abs(dx) >= 1.2f) { Undo.RecordObject(u, "widen"); u.position += Vector3.right * Mathf.Sign(dx) * p; sides++; }
            }
            float hw = HalfCorridor + widest + .2f;

            // Open the arrival room's front wall to the hall's width, closing the nook beside the room with stone.
            int opened = 0;
            foreach (var s in scenes)
                foreach (var root in s.GetRootGameObjects())
                    foreach (var r in root.GetComponentsInChildren<Collider>(false))
                    {
                        var b = r.bounds; float dx = Mathf.Abs(b.center.x - c.cx);
                        if (Skip(r.transform) || Mathf.Abs(b.center.z - c.zArrival) > .7f || b.size.z > 1.2f || b.size.x < 1.5f || dx < 1.5f || dx > hw + .5f) continue;
                        if (b.center.y < floorY - 6 || b.center.y > floorY + 2) continue;
                        r.gameObject.SetActive(false); opened++;
                    }
            Transform hallRoot = new GameObject("Hall32_" + c.seal).transform; hallRoot.SetParent(seal.transform.parent, true);
            var stone = StoneMaterial(seal);
            float arrivalFloor = floorY - 0f;
            foreach (int sign in new[] { -1, 1 })
            {
                // Measure the arrival floor height under the nook.
                float y = Physics.Raycast(new Vector3(c.cx + sign * 5.8f, floorY + 10, c.zArrival + 1.5f), Vector3.down, out var hit, 40) ? hit.point.y : floorY - 2;
                float inner = 6.0f, width = hw + .5f - inner;
                Block(hallRoot, "Nook", new Vector3(c.cx + sign * (inner + width / 2), y + 1.8f, c.zArrival), new Vector3(width, 3.8f, .6f), stone, true);
            }

            // Seal across the full hall; the facade replaces the old arch.
            if (seal is BoxCollider box) { var ls = seal.transform.lossyScale; box.size = new Vector3((hw * 2 + .4f) / Mathf.Max(.001f, ls.x), Mathf.Max(box.size.y, 4.5f / Mathf.Max(.001f, ls.y)), box.size.z); box.center = new Vector3((c.cx - seal.transform.position.x) / Mathf.Max(.001f, ls.x), box.center.y, box.center.z); }
            BuildFacade(c, seal, floorY, hw, stone);
            log.AppendLine($"{c.seal}: units={units.Count} floors={floors} arches={arches} sides={sides} step={string.Join("/", step.Values.Select(v => v.ToString("F1")))} halfWidth={hw:F1} arrivalWallsOpened={opened}");
        }

        // Re-creates the jamb columns of already converted seals (the first pass stood them on their side).
        public static string FixColumns()
        {
            var world = EditorSceneManager.OpenScene(World, OpenSceneMode.Single);
            var log = new StringBuilder();
            var face = AssetDatabase.LoadAssetAtPath<Material>(Mats + "Gate32_FacadeStone.mat");
            foreach (var root in world.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Where(t => t.name.StartsWith("Gate32_")).ToArray())
            {
                bool was = root.gameObject.activeInHierarchy;
                var cols = root.Cast<Transform>().Where(t => t.name.StartsWith("Column_Round")).ToArray();
                foreach (var col in cols) Object.DestroyImmediate(col.gameObject);
                var O = root.position;
                foreach (int sign in new[] { -1, 1 })
                {
                    var g = Model(Art + "LivingDungeon/Ruins/Column_Round.fbx", root, O + new Vector3(sign * 3.45f, 0, -.85f), Quaternion.identity, 5.2f, face);
                    if (g != null) { var rs = g.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); log.AppendLine(root.name + " column " + b.size.ToString("F1")); }
                }
            }
            EditorSceneManager.MarkSceneDirty(world); EditorSceneManager.SaveScene(world);
            return log.ToString();
        }

        static Material StoneMaterial(Collider seal)
        {
            var near = Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude).Where(r => r.name.Contains("StoneWall") || r.transform.parent != null && r.transform.parent.name.Contains("StoneWall"))
                .OrderBy(r => (r.bounds.center - seal.bounds.center).sqrMagnitude).FirstOrDefault();
            return near != null ? near.sharedMaterial : AssetDatabase.LoadAssetAtPath<Material>(Art + "LivingDungeon/OldIron.mat");
        }

        static GameObject Block(Transform parent, string name, Vector3 center, Vector3 size, Material mat, bool collider)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = name; g.transform.SetParent(parent, true);
            g.transform.position = center; g.transform.localScale = size;
            if (!collider) Object.DestroyImmediate(g.GetComponent<Collider>());
            var r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = mat;
            return g;
        }

        static GameObject Model(string path, Transform parent, Vector3 pos, Quaternion rot, float height, Material mat = null)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path); if (asset == null) return null;
            var g = (GameObject)PrefabUtility.InstantiatePrefab(asset); PrefabUtility.UnpackPrefabInstance(g, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            foreach (var col in g.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(col);
            g.transform.SetParent(parent, true); g.transform.SetPositionAndRotation(pos, rot); g.transform.localScale = Vector3.one;
            var rs = g.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            // Some models are authored lying down (long axis z or x): stand them up before sizing.
            if (b.size.z > b.size.y * 1.5f) g.transform.rotation = rot * Quaternion.Euler(-90, 0, 0);
            else if (b.size.x > b.size.y * 1.5f) g.transform.rotation = rot * Quaternion.Euler(0, 0, 90);
            b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            float s = height / Mathf.Max(.01f, b.size.y); g.transform.localScale = Vector3.one * s;
            b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            g.transform.position += new Vector3(pos.x - b.center.x, pos.y - b.min.y, pos.z - b.center.z);
            if (mat != null) foreach (var r in rs) r.sharedMaterials = r.sharedMaterials.Select(_ => mat).ToArray();
            return g;
        }

        static Material Derived(string file, Material source, Color tint)
        {
            string p = Mats + file + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p);
            if (m == null) { m = new Material(source); AssetDatabase.CreateAsset(m, p); } else m.CopyPropertiesFromMaterial(source);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", m.GetColor("_BaseColor") * tint);
            m.SetColor("_EmissionColor", Color.black); m.DisableKeyword("_EMISSION");
            EditorUtility.SetDirty(m); return m;
        }

        static void BuildFacade(Connector c, Collider seal, float floorY, float hw, Material stone)
        {
            var root = new GameObject("Gate32_" + c.seal).transform; root.SetParent(seal.transform.parent, true);
            root.position = new Vector3(c.cx, floorY, c.zSeal);
            var face = Derived("Gate32_FacadeStone", stone, new Color(.78f, .76f, .74f));
            var door = Derived("Gate32_DoorStone", stone, new Color(.46f, .44f, .43f));
            var iron = AssetDatabase.LoadAssetAtPath<Material>(Art + "LivingDungeon/OldIron.mat");
            const float doorHalf = 3f, doorHeight = 4.6f, height = 6.6f;
            Vector3 O = root.position;
            // Walls either side of the door (carry their own colliders) and the lintel above it.
            foreach (int sign in new[] { -1, 1 })
            {
                float w = hw + .4f - doorHalf - .3f;
                Block(root, "FacadeWall", O + new Vector3(sign * (doorHalf + .3f + w / 2), height / 2, 0), new Vector3(w, height, 1.2f), face, true);
                // Buttress steps at the foot and a cornice line give the facade depth.
                Block(root, "Plinth", O + new Vector3(sign * (doorHalf + .3f + w / 2), .3f, -.75f), new Vector3(w, .6f, .5f), face, false);
                Block(root, "Cornice", O + new Vector3(sign * (doorHalf + .3f + w / 2), height - .35f, -.7f), new Vector3(w, .4f, .4f), face, false);
                Model(Art + "LivingDungeon/Ruins/Column_Round.fbx", root, O + new Vector3(sign * (doorHalf + .45f), 0, -.85f), Quaternion.identity, doorHeight + .6f, face);
            }
            Block(root, "Lintel", O + new Vector3(0, doorHeight + (height - doorHeight) / 2, 0), new Vector3(doorHalf * 2 + .6f, height - doorHeight, 1.3f), face, false);
            Block(root, "LintelCornice", O + new Vector3(0, height - .35f, -.75f), new Vector3(doorHalf * 2 + .9f, .4f, .4f), face, false);

            // Door leaves on hinges at the jambs; each swings away from the player (into the next region).
            var gate = seal.GetComponent<RegionGate>() ?? seal.gameObject.AddComponent<RegionGate>();
            var runeMat = AssetDatabase.LoadAssetAtPath<Material>(Mats + "Gate31_Rune.mat");
            var sigils = new List<Renderer>();
            Transform Leaf(int sign)
            {
                var hinge = new GameObject(sign < 0 ? "LeftLeaf" : "RightLeaf").transform; hinge.SetParent(root, false);
                hinge.position = O + new Vector3(sign * doorHalf, 0, .1f);
                float half = doorHalf / 2;
                Block(hinge, "Slab", hinge.position + new Vector3(-sign * half, doorHeight / 2, 0), new Vector3(doorHalf - .04f, doorHeight, .32f), door, false);
                foreach (float y in new[] { .7f, 2.3f, 3.9f })
                    Block(hinge, "Band", hinge.position + new Vector3(-sign * half, y, -.19f), new Vector3(doorHalf - .2f, .16f, .06f), iron, false);
                Block(hinge, "Stile", hinge.position + new Vector3(-sign * (doorHalf - .12f), doorHeight / 2, -.19f), new Vector3(.14f, doorHeight - .2f, .06f), iron, false);
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad); q.name = "Sigil"; Object.DestroyImmediate(q.GetComponent<Collider>());
                q.transform.SetParent(hinge, true); q.transform.position = hinge.position + new Vector3(-sign * half, 2.55f, -.23f);
                q.transform.rotation = Quaternion.identity; q.transform.localScale = Vector3.one * 1.7f;
                var qr = q.GetComponent<MeshRenderer>(); qr.sharedMaterial = runeMat; qr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; sigils.Add(qr);
                return hinge;
            }
            gate.leftLeaf = Leaf(-1); gate.rightLeaf = Leaf(1);
            gate.sigils = sigils.ToArray();

            // Floor rune in front of the door.
            var rune = GameObject.CreatePrimitive(PrimitiveType.Quad); rune.name = "Rune"; Object.DestroyImmediate(rune.GetComponent<Collider>());
            rune.transform.SetParent(root, true); rune.transform.position = O + new Vector3(0, .03f, -2.4f); rune.transform.rotation = Quaternion.Euler(90, 0, 0); rune.transform.localScale = Vector3.one * 3.2f;
            var rr = rune.GetComponent<MeshRenderer>(); rr.sharedMaterial = runeMat; rr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; gate.rune = rr;

            // Light over the door, braziers on pedestals either side.
            var glowGo = new GameObject("DoorLight"); glowGo.transform.SetParent(root, false); glowGo.transform.position = O + new Vector3(0, 3.6f, -2.2f);
            var glow = glowGo.AddComponent<Light>(); glow.type = LightType.Point; glow.range = 9; glow.intensity = 1.6f; glow.shadows = LightShadows.None; glow.color = c.color; gate.glow = glow;
            var lights = new List<Light>(); var flames = new List<ParticleSystem>();
            var spark = AssetDatabase.LoadAssetAtPath<Material>(Mats + "Boss30_AuraParticle.mat");
            foreach (int sign in new[] { -1, 1 })
            {
                var basePos = O + new Vector3(sign * (doorHalf + 1.9f), 0, -1.9f);
                var ped = Model(Art + "LivingDungeon/Keep/Pedestal.fbx", root, basePos, Quaternion.identity, 1.05f, face);
                float top = ped != null ? ped.GetComponentsInChildren<Renderer>().Max(r => r.bounds.max.y) : basePos.y + 1.05f;
                Model(Art + "LivingDungeon/Keep/Woodfire.fbx", root, new Vector3(basePos.x, top, basePos.z), Quaternion.Euler(0, sign * 30, 0), .45f);
                var lg = new GameObject("BrazierLight"); lg.transform.SetParent(root, false); lg.transform.position = new Vector3(basePos.x, top + .8f, basePos.z);
                var l = lg.AddComponent<Light>(); l.type = LightType.Point; l.range = 7; l.intensity = .4f; l.shadows = LightShadows.None; lights.Add(l);
                var fg = new GameObject("BrazierFlame", typeof(ParticleSystem)); fg.transform.SetParent(root, false); fg.transform.position = new Vector3(basePos.x, top + .2f, basePos.z);
                var ps = fg.GetComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                var main = ps.main; main.startLifetime = new ParticleSystem.MinMaxCurve(.5f, 1.1f); main.startSpeed = new ParticleSystem.MinMaxCurve(.4f, 1.1f); main.startSize = new ParticleSystem.MinMaxCurve(.18f, .42f);
                main.simulationSpace = ParticleSystemSimulationSpace.World; main.gravityModifier = -.25f; main.maxParticles = 120; main.playOnAwake = true;
                var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Circle; sh.radius = .22f; sh.rotation = new Vector3(-90, 0, 0);
                var em = ps.emission; em.rateOverTime = 4;
                var col = ps.colorOverLifetime; col.enabled = true; var g = new Gradient();
                g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .15f), new GradientAlphaKey(0, 1) }); col.color = g;
                var size = ps.sizeOverLifetime; size.enabled = true; size.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.EaseInOut(0, 1, 1, .2f));
                var pr = fg.GetComponent<ParticleSystemRenderer>(); pr.sharedMaterial = spark; pr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                flames.Add(ps);
            }
            gate.braziers = lights.ToArray(); gate.flames = flames.ToArray(); gate.color = c.color;
            foreach (var mr in seal.GetComponents<MeshRenderer>()) mr.enabled = false;
            EditorUtility.SetDirty(gate);
        }
    }
}

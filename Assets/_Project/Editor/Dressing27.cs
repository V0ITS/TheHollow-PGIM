using System;
using System.Collections.Generic;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Stage;
using TheHollowBelow.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    // Phase 27 room dressing with the props imported by AssetExpansion27. Each Remodel26 room gets a themed recipe
    // placed against real walls (a wall collider must be behind the slot), away from doorways and gameplay objects;
    // every region also gets corner cobwebs, a few wall banners and floor bones. Large furniture gets a box collider
    // and the region NavMesh is re-baked. Idempotent: the "Dressing27" group is rebuilt on every run.
    public static class Dressing27
    {
        enum Kind { Wall, WallLong, Mount, Corner, Center, Scatter }
        struct Item
        {
            public string id; public float width; public Kind kind; public float height; public bool solid; public int count;
            public Item(string id, float width, Kind kind, int count = 1, bool solid = false, float height = 0) { this.id = id; this.width = width; this.kind = kind; this.count = count; this.solid = solid; this.height = height; }
        }
        static Item W(string id, float w, int n = 1, bool solid = false) => new Item(id, w, Kind.Wall, n, solid);
        static Item L(string id, float w, int n = 1) => new Item(id, w, Kind.WallLong, n, true);
        static Item M(string id, float w, float h, int n = 1) => new Item(id, w, Kind.Mount, n, false, h);
        static Item C(string id, float w, int n = 1, bool solid = false) => new Item(id, w, Kind.Center, n, solid);
        static Item S(string id, float w, int n = 1) => new Item(id, w, Kind.Scatter, n);

        static readonly Dictionary<string, Item[]> Recipes = new Dictionary<string, Item[]>
        {
            { "Barracks", new[] { L("Fantasy_Bed_Twin1", 2.1f), L("Fantasy_Bed_Twin2", 2.1f), L("Fantasy_Bed_Twin1", 2.1f), W("Fantasy_Nightstand_Shelf", .55f, 2, true),
                M("Fantasy_Peg_Rack", 1.3f, 1.75f), M("Fantasy_Shield_Wooden", .75f, 1.6f), W("Fantasy_Dummy", .8f, 1, true), W("Fantasy_Chest_Wood", 1f, 1, true),
                W("Fantasy_Stool", .45f, 2), W("Fantasy_Whetstone", .8f, 1, true), M("Fantasy_Lantern_Wall", .5f, 2.1f, 2), S("Fantasy_Mug", .14f, 2) } },
            { "ShortcutTunnel", new[] { S("Crypt_Bones", .8f), S("Crypt_Bones2", .7f), W("Fantasy_Rope_1", .6f), W("Fantasy_Bucket_Wooden_1", .45f), W("Ruins_BearTrap_Open", .6f), W("KayKit_rubble_large", 1.1f) } },
            { "WatchVault", new[] { W("Fantasy_Crate_Metal", .9f, 1, true), W("Fantasy_Coin_Pile", .7f), W("Keep_Coin_Pile", .6f), W("Keep_Bag_Coins", .5f),
                M("KayKit_keyring_hanging", .3f, 1.5f), W("Fantasy_Barrel_Holder", 1.2f, 1, true) } },
            { "DrainGallery", new[] { M("Crypt_Bars", 1.4f, .05f, 2), W("Keep_Bucket", .45f), W("Ruins_Pot2_Broken", .55f), S("Crypt_Bones", .8f), W("Fantasy_Rope_2", .7f),
                W("KayKit_rubble_large", 1.2f), W("Fantasy_Cage_Small", .7f, 1, true), W("Crypt_Rock1", .9f) } },
            { "InletCistern", new[] { W("KayKit_barrel_small_stack", 1.2f, 1, true), W("KayKit_keg", .9f, 1, true), W("KayKit_crates_stacked", 1.2f, 1, true),
                W("Fantasy_Barrel_Holder", 1.2f, 1, true), W("Fantasy_Rope_1", .6f), W("Ruins_Pot3", .45f), W("Keep_Bucket", .45f) } },
            { "HiddenStacks", new[] { L("Ruins_Bookcase_Full", 1.9f, 4), L("Ruins_Bookcase_Empty", 1.9f), C("Crypt_Carpet", 2.6f), C("Keep_Pedestal", .7f, 1, true),
                W("Crypt_Candelabrum_tall", .55f, 2, true), W("Fantasy_BookGroup_Medium_1", .8f), W("Fantasy_BookGroup_Medium_3", .8f), S("Fantasy_BookGroup_Small_1", .35f, 2), S("Fantasy_Scroll_2", .45f) } },
            { "EastReadingAlcove", new[] { L("Fantasy_Shelf_Arch", 1.5f), L("Fantasy_Cabinet", 1.4f), W("Fantasy_CandleStick_Stand", .5f, 1, true), W("Fantasy_Stool", .45f),
                C("Crypt_Carpet", 2.2f), W("Fantasy_BookGroup_Medium_2", .8f), S("Fantasy_Scroll_2", .45f) } },
            { "WestChapel", new[] { C("Crypt_Carpet", 2.4f), W("Crypt_Candelabrum_tall", .55f, 2, true), W("Ruins_Candles_1", .55f), W("Ruins_Candles_2", .55f),
                W("Graveyard_coffin-old", 1.9f, 1, true), W("Keep_Pedestal2", .7f, 1, true), S("Fantasy_Chalice", .16f) } },
            { "EastChapel", new[] { C("Crypt_Carpet", 2.4f), W("Crypt_Candelabrum_tall", .55f, 2, true), W("Graveyard_candle-multiple", .5f, 2), W("Ruins_Statue_Fox", .8f, 1, true),
                W("Keep_Pedestal", .7f, 1, true), W("Ruins_Candles_2", .55f) } },
        };
        static readonly string[] Regions = {
            "Assets/_Project/World14B/ForsakenRegion.unity", "Assets/_Project/World14C/DrownedThroughRegion.unity", "Assets/_Project/World14D/ArchiveThroughRegion.unity",
            "Assets/_Project/World14E/SanctumThroughRegion.unity", "Assets/_Project/World14E/HeartRegion.unity" };
        static readonly string[] KitNames = { "StoneFloor", "StoneWall", "StoneWallLow", "StonePillar", "StoneArchway", "StoneCeiling" };
        static readonly Vector2Int[] Dirs = { new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1) };

        static Transform root, group;
        static HashSet<Vector2Int> floor;
        static List<Bounds> occupied;
        static List<(Vector3 p, float r)> keepOut;
        static List<Collider> walls;
        static System.Random rng;
        static List<string> log;
        static int placed, solids;

        [MenuItem("Tools/The Hollow Below/Dressing 27")]
        public static string Run()
        {
            log = new List<string>();
            foreach (var path in Regions) Region(path);
            return string.Join("\n", log);
        }
        static void Region(string path)
        {
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            root = scene.GetRootGameObjects().Single(r => r.GetComponent<WorldRegion>() != null).transform;
            bool active = root.gameObject.activeSelf; root.gameObject.SetActive(true);
            var old = root.Find("Dressing27"); if (old != null) UnityEngine.Object.DestroyImmediate(old.gameObject);
            Physics.SyncTransforms();
            group = new GameObject("Dressing27").transform; group.SetParent(root, false);
            rng = new System.Random(path.GetHashCode() & 0x7fffffff); placed = solids = 0;
            floor = new HashSet<Vector2Int>(Kit("StoneFloor").Select(t => Cell(root.InverseTransformPoint(t.position))));
            walls = root.GetComponentsInChildren<Collider>(true).Where(c => c.enabled && !c.isTrigger && c.bounds.size.y > 1.2f && c.GetComponentInParent<StageGate>(true) == null && c.GetComponentInParent<Health>(true) == null).ToList();
            CollectObstacles();
            var remodel = root.Find("Remodel26");
            if (remodel != null)
                foreach (Transform room in remodel)
                {
                    if (!Recipes.TryGetValue(room.name, out var recipe)) continue;
                    var cells = new HashSet<Vector2Int>(room.GetComponentsInChildren<Transform>(true).Where(IsKit("StoneFloor")).Select(t => Cell(root.InverseTransformPoint(t.position))));
                    if (cells.Count == 0) continue;
                    int before = placed; DressRoom(room.name, cells, recipe); log.Add("  " + room.name + ": " + (placed - before) + " props");
                }
            Ambient();
            root.gameObject.SetActive(active);
            if (solids > 0) Rebake();
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            log.Add(System.IO.Path.GetFileNameWithoutExtension(path) + ": " + placed + " props (" + solids + " solid)");
        }

        // ------------------------------------------------------------------ obstacles
        static void CollectObstacles()
        {
            occupied = new List<Bounds>(); keepOut = new List<(Vector3, float)>();
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                if (!r.enabled || r is ParticleSystemRenderer || r.GetComponentInParent<TextMesh>(true) != null) continue;
                var b = r.bounds; if (b.size.y < .08f || b.size.x > 7 || b.size.z > 7) continue;      // slabs, water, big shells
                if (UnderKit(r.transform)) continue;
                occupied.Add(b);
            }
            foreach (var i in root.GetComponentsInChildren<StageInteractable>(true)) keepOut.Add((i.transform.position, 1.8f));
            foreach (var g in root.GetComponentsInChildren<StageGate>(true)) keepOut.Add((g.transform.position, 3f));
            foreach (var e in root.GetComponentsInChildren<EnemyBrain>(true)) keepOut.Add((e.transform.position, 1.3f));
            foreach (var t in root.GetComponentsInChildren<TextMesh>(true)) keepOut.Add((t.transform.position, 1.1f));
            foreach (var l in root.GetComponentsInChildren<Light>(true)) if (l.type == LightType.Point) keepOut.Add((l.transform.position, .7f));
            foreach (var mb in root.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (mb == null) continue; string n = mb.GetType().Name;
                if (n.Contains("Shrine") || n.Contains("Checkpoint") || n.Contains("Echo") || n.Contains("Npc") || n.Contains("Keeper")) keepOut.Add((mb.transform.position, 2f));
            }
            var pop = root.GetComponentInChildren<DungeonPopulation>(true);
            if (pop != null)
            {
                var residents = new SerializedObject(pop).FindProperty("residents");
                for (int i = 0; residents != null && i < residents.arraySize; i++)
                    keepOut.Add((residents.GetArrayElementAtIndex(i).FindPropertyRelative("position").vector3Value, 1.4f));
            }
        }
        static bool Free(Bounds b, bool againstWall, Vector3 wallNormal)
        {
            var shrunk = new Bounds(b.center, b.size - new Vector3(.04f, .04f, .04f));
            foreach (var o in occupied) if (o.Intersects(shrunk)) return false;
            foreach (var k in keepOut)
            {
                var p = new Vector2(k.p.x, k.p.z); var c = new Vector2(Mathf.Clamp(p.x, b.min.x, b.max.x), Mathf.Clamp(p.y, b.min.z, b.max.z));
                if ((p - c).magnitude < k.r && Mathf.Abs(k.p.y - b.center.y) < 3) return false;
            }
            foreach (var w in walls) if (w.bounds.Intersects(shrunk)) return false;
            return true;
        }

        // ------------------------------------------------------------------ room recipes
        struct Slot { public Vector3 face; public Vector3 inward; public Vector3 along; public float y; }
        static void DressRoom(string name, HashSet<Vector2Int> cells, Item[] recipe)
        {
            var slots = WallSlots(cells, true).OrderBy(_ => rng.Next()).ToList();
            Vector3 center = Vector3.zero; foreach (var c in cells) center += new Vector3(c.x * 4, 0, c.y * 4); center /= cells.Count;
            var anyCell = cells.First(); float y = FloorY(new Vector3(anyCell.x * 4, 0, anyCell.y * 4));
            foreach (var item in recipe)
                for (int n = 0; n < item.count; n++)
                {
                    if (item.kind == Kind.Center) { PlaceCenter(item, center, y, n); continue; }
                    if (item.kind == Kind.Scatter) { PlaceScatter(item, cells); continue; }
                    for (int s = 0; s < slots.Count; s++)
                        if (PlaceAtSlot(item, slots[s])) { slots.RemoveAt(s); break; }
                }
        }
        // Points 1.2 m apart along every wall face of the cells; a real wall collider must be behind each point and
        // no doorway (an edge whose neighbour is floor of another space) within 2 m.
        static List<Slot> WallSlots(HashSet<Vector2Int> cells, bool room)
        {
            var openings = new List<Vector3>();
            foreach (var c in cells) foreach (var d in Dirs)
                    if (floor.Contains(c + d) && !cells.Contains(c + d)) openings.Add(new Vector3(c.x * 4 + d.x * 2, 0, c.y * 4 + d.y * 2));
            var list = new List<Slot>();
            foreach (var c in cells) foreach (var d in Dirs)
                {
                    if (floor.Contains(c + d)) continue;
                    var inward = new Vector3(-d.x, 0, -d.y); var along = new Vector3(d.y, 0, d.x);
                    var mid = new Vector3(c.x * 4 + d.x * 2, 0, c.y * 4 + d.y * 2);
                    float fy = FloorY(new Vector3(c.x * 4, 0, c.y * 4));
                    if (!WallFace(new Vector3(c.x * 4, fy, c.y * 4), -inward, out float faceDist)) continue;
                    foreach (float t in new[] { -1.2f, 0f, 1.2f })
                    {
                        var p = new Vector3(c.x * 4, 0, c.y * 4) + -inward * faceDist + along * t;
                        if (openings.Any(o => Vector2.Distance(new Vector2(o.x, o.z), new Vector2(p.x, p.z)) < 2.1f)) continue;
                        list.Add(new Slot { face = p, inward = inward, along = along, y = fy });
                    }
                }
            return list;
        }
        static bool WallFace(Vector3 cellCenterLocal, Vector3 dir, out float dist)
        {
            dist = 0; var origin = root.TransformPoint(cellCenterLocal + Vector3.up * 1.1f); var wdir = root.TransformDirection(dir);
            foreach (var h in Physics.RaycastAll(origin, wdir, 2.6f, ~0, QueryTriggerInteraction.Ignore).OrderBy(h => h.distance))
            {
                if (!walls.Contains(h.collider)) continue;
                dist = h.distance; return dist > 1.2f;
            }
            return false;
        }
        static float FloorY(Vector3 local)
        {
            var o = root.TransformPoint(local + Vector3.up * 2.5f);
            foreach (var h in Physics.RaycastAll(o, Vector3.down, 6f, ~0, QueryTriggerInteraction.Ignore).OrderBy(h => h.distance))
                if (!h.collider.isTrigger && h.collider.bounds.size.y < 1.2f) return root.InverseTransformPoint(h.point).y;
            return local.y;
        }
        static bool PlaceAtSlot(Item item, Slot s)
        {
            var o = Spawn(item.id); if (o == null) return false;
            // Most props face +Z; long pieces (beds) run along X with the head at -X, which goes against the wall.
            bool bed = item.id.Contains("Bed");
            var forward = bed ? Vector3.Cross(Vector3.up, s.inward) : s.inward;
            o.transform.localRotation = Quaternion.LookRotation(forward, Vector3.up);
            o.transform.localScale = Vector3.one * item.width;
            float lift = item.kind == Kind.Mount ? item.height : 0;
            o.transform.localPosition = s.face + Vector3.up * (s.y + .02f + lift);
            Physics.SyncTransforms();
            var b = LivingDungeonSetup.BoundsOf(o);
            // pull off the wall by the prop's depth along the wall normal
            var wn = root.TransformDirection(s.inward); float depth = Mathf.Abs(Vector3.Dot(b.size, new Vector3(Mathf.Abs(wn.x), 0, Mathf.Abs(wn.z))));
            o.transform.localPosition += s.inward * (depth * .5f + (item.kind == Kind.Mount ? .03f : .08f));
            if (item.kind == Kind.Mount && item.id.Contains("Bars")) o.transform.localPosition = new Vector3(o.transform.localPosition.x, s.y + .02f, o.transform.localPosition.z);
            if (item.height > 0 && item.kind != Kind.Mount) o.transform.localPosition += Vector3.up * item.height;
            if (Cap(o, item, 3.1f)) { }
            return Commit(o, item);
        }
        static void PlaceCenter(Item item, Vector3 center, float y, int n)
        {
            var o = Spawn(item.id); if (o == null) return;
            o.transform.localScale = Vector3.one * item.width; o.transform.localRotation = Quaternion.Euler(0, rng.Next(2) * 90, 0);
            o.transform.localPosition = new Vector3(center.x, y + .02f, center.z) + (item.id.Contains("Carpet") ? Vector3.zero : new Vector3(0, 0, 1.6f));
            if (item.id.Contains("Carpet"))
            {
                // carpets lie under everything: only gameplay keep-outs matter, never other props
                Physics.SyncTransforms(); var b = LivingDungeonSetup.BoundsOf(o);
                if (keepOut.Any(k => Vector2.Distance(new Vector2(k.p.x, k.p.z), new Vector2(b.center.x, b.center.z)) < k.r * .6f)) { UnityEngine.Object.DestroyImmediate(o); return; }
                placed++; return;
            }
            Commit(o, item);
        }
        static void PlaceScatter(Item item, HashSet<Vector2Int> cells)
        {
            var cl = cells.ToList();
            for (int tries = 0; tries < 12; tries++)
            {
                var c = cl[rng.Next(cl.Count)];
                var local = new Vector3(c.x * 4 + (float)(rng.NextDouble() * 2.6 - 1.3), 0, c.y * 4 + (float)(rng.NextDouble() * 2.6 - 1.3));
                // scatter hugs the edge of the walkway: snap toward the nearest wall of the cell
                var o = Spawn(item.id); o.transform.localScale = Vector3.one * item.width; o.transform.localRotation = Quaternion.Euler(0, rng.Next(360), 0);
                o.transform.localPosition = local + Vector3.up * (FloorY(local) + .02f);
                if (Commit(o, item)) return;
            }
        }

        // ------------------------------------------------------------------ region-wide ambience
        static void Ambient()
        {
            var cells = floor.ToList();
            int webs = 0, banners = 0, bones = 0;
            int webTarget = Mathf.Clamp(cells.Count / 6, 6, 14), bannerTarget = Mathf.Clamp(cells.Count / 18, 2, 5), boneTarget = Mathf.Clamp(cells.Count / 12, 3, 8);
            foreach (var c in cells.OrderBy(_ => rng.Next()))
            {
                if (webs >= webTarget) break;
                var wallDirs = Dirs.Where(d => !floor.Contains(c + d)).ToList();
                for (int i = 0; i < wallDirs.Count && webs < webTarget; i++)
                    for (int j = i + 1; j < wallDirs.Count; j++)
                    {
                        var a = wallDirs[i]; var b = wallDirs[j]; if (a + b == Vector2Int.zero) continue;
                        if (Web(c, a, b)) { webs++; break; }
                    }
            }
            var slots = WallSlots(new HashSet<Vector2Int>(cells), false).OrderBy(_ => rng.Next()).ToList();
            string[] hang = { "Keep_Banner_wall", "Ruins_Flag_Wall", "Keep_Sword_WallMount" };
            for (int s = 0; s < slots.Count && banners < bannerTarget; s++)
            {
                var id = hang[banners % hang.Length];
                if (PlaceAtSlot(new Item(id, id.Contains("Sword") ? 1f : 1.1f, Kind.Mount, 1, false, id.Contains("Sword") ? 1.5f : 1.9f), slots[s])) { banners++; slots.RemoveAt(s); s--; }
            }
            string[] floorBits = { "Crypt_Bones", "Crypt_Bones2", "Ruins_Skull", "Crypt_Rock3", "KayKit_rubble_large" };
            for (int s = 0; s < slots.Count && bones < boneTarget; s++)
            {
                var id = floorBits[bones % floorBits.Length]; float w = id.Contains("Skull") ? .3f : id.Contains("rubble") ? 1f : .75f;
                if (PlaceAtSlot(new Item(id, w, Kind.Wall), slots[s])) { bones++; slots.RemoveAt(s); s--; }
            }
            log.Add("  ambience: " + webs + " cobwebs, " + banners + " wall hangings, " + bones + " floor remains");
        }
        static bool Web(Vector2Int c, Vector2Int a, Vector2Int b)
        {
            var center = new Vector3(c.x * 4, 0, c.y * 4); float fy = FloorY(center);
            if (!WallFace(center + Vector3.up * fy, new Vector3(a.x, 0, a.y), out float da) || !WallFace(center + Vector3.up * fy, new Vector3(b.x, 0, b.y), out float db)) return false;
            var o = Spawn(rng.Next(2) == 0 ? "Keep_Cobweb" : "Keep_Cobweb2");
            var diag = new Vector3(a.x + b.x, 0, a.y + b.y).normalized;
            o.transform.localScale = Vector3.one * 1.2f;
            o.transform.localRotation = Quaternion.LookRotation(-diag, Vector3.up);
            o.transform.localPosition = center + new Vector3(a.x, 0, a.y) * (da - .35f) + new Vector3(b.x, 0, b.y) * (db - .35f) + Vector3.up * (fy + 2.55f);
            // webs live in the air above everything; only keep them clear of lights
            Physics.SyncTransforms(); var bb = LivingDungeonSetup.BoundsOf(o);
            if (keepOut.Any(k => Vector3.Distance(k.p, bb.center) < 1.0f) || occupied.Any(x => x.Intersects(bb))) { UnityEngine.Object.DestroyImmediate(o); return false; }
            occupied.Add(bb); placed++; return true;
        }

        // ------------------------------------------------------------------ helpers
        static GameObject Spawn(string id)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(LivingDungeonSetup.Prefabs + "/" + id + ".prefab");
            if (prefab == null) throw new Exception("Missing prefab " + id);
            var o = (GameObject)PrefabUtility.InstantiatePrefab(prefab); o.transform.SetParent(group, false); return o;
        }
        static bool Cap(GameObject o, Item item, float maxHeight)
        {
            var b = LivingDungeonSetup.BoundsOf(o); if (b.size.y <= maxHeight) return false;
            var s = o.transform.localScale; o.transform.localScale = new Vector3(s.x, s.y * maxHeight / b.size.y, s.z); return true;
        }
        static bool Commit(GameObject o, Item item)
        {
            Physics.SyncTransforms(); var b = LivingDungeonSetup.BoundsOf(o);
            if (!Free(b, true, Vector3.zero)) { UnityEngine.Object.DestroyImmediate(o); return false; }
            occupied.Add(b); placed++;
            if (item.solid)
            {
                var box = o.AddComponent<BoxCollider>(); var local = new Bounds(o.transform.InverseTransformPoint(b.center), Vector3.zero);
                foreach (var r in o.GetComponentsInChildren<Renderer>()) { var rb = r.bounds; for (int i = 0; i < 8; i++) local.Encapsulate(o.transform.InverseTransformPoint(new Vector3(i % 2 == 0 ? rb.min.x : rb.max.x, (i / 2) % 2 == 0 ? rb.min.y : rb.max.y, i / 4 == 0 ? rb.min.z : rb.max.z))); }
                box.center = local.center; box.size = local.size; solids++;
            }
            return true;
        }
        static GameObject NearestRoot(Transform t) { var r = PrefabUtility.GetNearestPrefabInstanceRoot(t.gameObject); return r != null ? r : t.gameObject; }
        static IEnumerable<Transform> Kit(string name) => root.GetComponentsInChildren<Transform>(true).Where(IsKit(name));
        // Remodel26 clones kit pieces (plain objects named after the kit), so match by name as well as by prefab.
        static Func<Transform, bool> IsKit(string name) => t => t.name == name || (PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject) && System.IO.Path.GetFileNameWithoutExtension(PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(t.gameObject)) == name);
        static bool UnderKit(Transform t) { for (; t != null && t != root; t = t.parent) if (KitNames.Contains(t.name) || KitNames.Any(k => IsKit(k)(t))) return true; return false; }
        static Func<GameObject, bool> IsKitGo(string name) => g => g != null && IsKit(name)(g.transform);
        static Vector2Int Cell(Vector3 local) => new Vector2Int(Mathf.RoundToInt(local.x / 4), Mathf.RoundToInt(local.z / 4));
        static void Rebake()
        {
            var t = typeof(DungeonRemodel26);
            t.GetField("root", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).SetValue(null, root);
            var logField = t.GetField("log", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            if (logField.GetValue(null) == null) logField.SetValue(null, new List<string>());
            bool active = root.gameObject.activeSelf; root.gameObject.SetActive(true);
            t.GetMethod("Rebake", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).Invoke(null, null);
            root.gameObject.SetActive(active);
            log.Add("  nav rebaked (" + solids + " solid props)");
        }
    }
}

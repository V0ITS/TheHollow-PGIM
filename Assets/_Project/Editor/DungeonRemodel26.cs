using System;
using System.Collections.Generic;
using System.Linq;
using TheHollowBelow.AI;
using TheHollowBelow.Combat;
using TheHollowBelow.Stage;
using TheHollowBelow.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    // Remodel26: breaks the five regions out of "rectangles on a line". Every region gains side spaces built from
    // the same 4 m StoneFloor/StoneWall kit the stage generators used (so DungeonEnclosure caves, sconces and clutter
    // adapt by themselves), doorways framed by archways, and puzzles that use the new space:
    //   Forsaken  - Barracks wing + shortcut tunnel (barred, one-way) + watch vault behind a two-counterweight portcullis.
    //   Drowned   - levers spread over a Drain Gallery (I), an Inlet Cistern (II) and the hoist chamber (III); the water
    //               reacts (DrownedSluiceWater).
    //   Archive   - an east reading alcove (Eye fragment) and secret Hidden Stacks behind a swinging bookcase opened by
    //               a misplaced ledger (Flame fragment).
    //   Sanctum / Heart - side chapels around the approach hold seal readings / the witness Echo; boss arenas untouched.
    // Idempotent per scene (skips a region that already has "Remodel26"); navigation is re-baked into the region's
    // existing NavMeshData asset with the same settings as FourRegionSetup.
    public static class DungeonRemodel26
    {
        const string Kit = ProjectPaths.DungeonPrefabs + "/";
        const string Living = "Assets/_Project/Prefabs/Dungeon/LivingDungeon/";
        static Transform root, group, dress;
        static HashSet<Vector2Int> floor;
        static Dictionary<Vector2Int, string> added;
        static HashSet<long> openings;
        static List<(Vector2Int a, Vector2Int b, bool frame)> doorways;
        static List<string> log;
        static float floorY, wallY;
        static Material stone, iron, wood, ledger;

        [MenuItem("Tools/The Hollow Below/Dungeon Remodel 26")]
        public static string Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Edit Mode required.");
            log = new List<string>();
            Region("Assets/_Project/World14B/ForsakenRegion.unity", Forsaken);
            Region("Assets/_Project/World14C/DrownedThroughRegion.unity", Drowned);
            Region("Assets/_Project/World14D/ArchiveThroughRegion.unity", Archive);
            Region("Assets/_Project/World14E/SanctumThroughRegion.unity", Sanctum);
            Region("Assets/_Project/World14E/HeartRegion.unity", Heart);
            AssetDatabase.SaveAssets();
            string report = "REMODEL26\n" + string.Join("\n", log);
            Debug.Log(report); return report;
        }

        // ---------------------------------------------------------------- regions
        static void Forsaken()
        {
            Room("Barracks", Rect(-5, 8, 3, 3).Append(new Vector2Int(-5, 11)));
            Room("ShortcutTunnel", new[] { V(-4, 7), V(-4, 6), V(-4, 5), V(-3, 5), V(-2, 5), V(-1, 5) });
            Room("WatchVault", new[] { V(7, 12) });
            Door(V(-3, 9), V(-2, 9)); Door(V(-4, 7), V(-4, 8)); Door(V(-1, 5), V(0, 5), false); Door(V(7, 11), V(7, 12), false);
            Build();
            var shortcut = CloneGate("ShortcutGate", V(-1, 5), V(0, 5));
            var vault = CloneGate("WatchVaultGate", V(7, 11), V(7, 12));
            var west = Lever("CounterweightWest", new Vector3(-20.9f, 0, 44.6f), 90 + 180, "forsaken.counterweight.west", "Release the west counterweight");
            var east = Lever("CounterweightEast", new Vector3(32.9f, 0, 37.5f), 90, "forsaken.counterweight.east", "Release the east counterweight");
            Wire(west, new[] { east }, new[] { vault }, "A counterweight crashes down in the barracks. The watch vault portcullis strains — one chain still holds it.",
                "Both counterweights fall. Across the storeroom, the watch vault portcullis rises.");
            Wire(east, new[] { west }, new[] { vault }, "The counterweight drops and the vault portcullis shudders. Its twin chain hangs somewhere across the hall.",
                "Both counterweights fall. The watch vault portcullis rises.");
            var bar = Bar("ShortcutBar", shortcut, new Vector3(-1, 0, 0), "forsaken.shortcut", "Lift the bar",
                "The bar falls away. A shortcut now links the barracks to the awakening corridor.", "Barred from the other side.");
            Label(shortcut.transform.position + new Vector3(.9f, 2.1f, 0), "Barred from the far side");
            Label(vault.transform.position + new Vector3(0, 2.3f, -.8f), "Watch vault - two chains");
            Move("ForsakenGateKey", new Vector3(28, 0, 49.4f), 1.7f);
            Clue("Keeper's inventory", "Supplies were counted here. The keeper locked the lock's twin in the watch vault. Its portcullis answers two counterweights: one by this storeroom, one in the barracks across the hall.");
            foreach (var p in new[] { V3(-5, 32), V3(5, 32), V3(-5, 40.5f), V3(5, 40.5f) }) Kit_("StonePillar", p, 0);
            Cue(new Vector3(-20, 2.4f, 44), new Color(1f, .62f, .32f), 2.6f, 5); Cue(new Vector3(28, 2.6f, 49), new Color(1f, .7f, .4f), 2.2f, 5);
            // Barracks: the watch's last night - bunks, a cold meal, racked arms.
            Prop("Fantasy_Bench", -21, 34, 1.5f, 270); Prop("Fantasy_Bench", -21, 38.5f, 1.5f, 270);
            Prop("Fantasy_Table_Large", -15.5f, 41.8f, 1.8f, 0); Prop("Fantasy_Chair_1", -15.5f, 40.6f, .55f, 180);
            Prop("Fantasy_WeaponStand", -11.4f, 31f, 1.4f, 180); Prop("Fantasy_Barrel", -13.4f, 30.9f, .8f, 0);
            Prop("Fantasy_Crate_Wooden", -19.6f, 31f, .75f, 15); Prop("Ruins_Skull", -17.2f, 36.2f, .35f, 40);
            Prop("Graveyard_rocks", -17.2f, 24f, 1.1f, 0); Prop("Ruins_Bricks", -11.5f, 18.9f, 1.1f, 90); Prop("Fantasy_Chain_Coil", 26.6f, 49.6f, .55f, 0);
        }
        static void Drowned()
        {
            Room("DrainGallery", Rect(-5, 9, 3, 3));
            Room("InletCistern", Rect(5, 8, 3, 3));
            Door(V(-3, 10), V(-2, 10)); Door(V(4, 9), V(5, 9));
            Build();
            Move("Lever1", new Vector3(-20.8f, 0, 40), .8f, 270);
            Move("Lever2", new Vector3(28.8f, 0, 36), .8f, 90);
            var water = Material("Assets/_Project/Materials/Dungeon/ShallowWater.mat");
            var cisternWater = new List<Renderer>();
            foreach (var c in Rect(5, 8, 3, 3)) cisternWater.Add(Slab(group.Find("InletCistern"), "CisternWater", new Vector3(c.x * 4, floorY + .025f, c.y * 4), new Vector3(3.9f, .025f, 3.9f), water));
            foreach (var c in new[] { V(-4, 10), V(-4, 9) }) Prop("KayKit_floor_tile_big_grate", c.x * 4, c.y * 4, 1.2f, 0, .04f);
            var stream = Stream(new Vector3(29.5f, 3.4f, 40.2f)); var glow = Cue(new Vector3(28.5f, 1.4f, 40), new Color(.45f, .8f, .9f), 1.6f, 6);
            var basin = root.GetComponentsInChildren<Renderer>(true).Where(r => r.name == "ShallowWater").ToList();
            var sluice = root.GetComponentInChildren<Stage02Progress>(true).gameObject.AddComponent<DrownedSluiceWater>();
            Set(sluice, "stage", root.GetComponentInChildren<Stage02Progress>(true)); SetArray(sluice, "basin", basin.Cast<Object>().ToArray());
            SetArray(sluice, "inletStreams", new Object[] { stream }); Set(sluice, "inletGlow", glow);
            Cue(new Vector3(-20, 2.4f, 40), new Color(.5f, .75f, .85f), 2f, 5);
            Label(new Vector3(26, 2.6f, 40.5f), "Inlet - water still pours in");
            Label(new Vector3(-17, 2.4f, 40), "Drain gallery");
            Prop("Ruins_Wall_Broken", 22.5f, 31.4f, 1.6f, 180); Prop("Nature_Rock_Medium_1", 20.2f, 41, 1.1f, 0); Prop("Nature_Fern_1", 27.6f, 31.6f, .8f, 0);
            Prop("Graveyard_rocks", -12.8f, 44.6f, 1.2f, 0); Prop("Nature_Fern_1", -21.2f, 35.2f, .7f, 0); Prop("Fantasy_Chain_Coil", -19.2f, 44.8f, .5f, 0);
        }
        static void Archive()
        {
            Room("HiddenStacks", Rect(-4, 14, 3, 3));
            Room("EastReadingAlcove", Rect(4, 9, 2, 3));
            Door(V(-2, 15), V(-1, 15), false); Door(V(3, 10), V(4, 10));
            Build();
            var shelfDoor = BookcaseDoor("HiddenStacksDoor", V(-2, 15), V(-1, 15));
            var ledgerSwitch = LedgerLectern("MisplacedLedger", new Vector3(-4.3f, 0, 55.4f), 270, shelfDoor);
            Move("FlameMemory", new Vector3(-15.8f, 0, 60), .8f);
            Move("EyeMemory", new Vector3(20.4f, 0, 40), .8f);
            Clue("Archivist's note", "The fragments were scattered after the records fell. One misplaced ledger in the Chamber of Names still works the old hidden stacks. Shelf position and discovery order are not chronology. Compare the three witnesses in the Memory Journal.");
            Label(new Vector3(-4.3f, 1.9f, 55.4f), "A ledger shelved backwards");
            Cue(new Vector3(-3.6f, 2.2f, 55.4f), new Color(1f, .74f, .45f), 1.8f, 4);
            Cue(new Vector3(-13.5f, 2.6f, 60), new Color(1f, .55f, .3f), 2.2f, 6); Cue(new Vector3(19, 2.6f, 40), new Color(.6f, .7f, 1f), 1.6f, 5);
            foreach (float z in new[] { 55.2f, 64.8f }) { Prop("Fantasy_Bookcase_2", -14, z, 1.6f, z < 60 ? 180 : 0); Prop("Fantasy_Bookcase_2", -9.6f, z, 1.6f, z < 60 ? 180 : 0); }
            var desk = Prop("Fantasy_Table_Large", -11.4f, 63.2f, 1.6f, 0); float top = Bounds(desk).max.y - root.position.y - floorY;
            Prop("Fantasy_Scroll_1", -11.8f, 63.2f, .4f, 30, top + .01f); Prop("Fantasy_Book_Stack_1", -10.8f, 63.1f, .35f, 10, top + .01f);
            Prop("Fantasy_Bookcase_2", 21.6f, 35.8f, 1.5f, 90); Prop("Fantasy_Bookcase_2", 21.6f, 44.2f, 1.5f, 90);
            Prop("Fantasy_BookStand", 17.2f, 44.4f, 1, 0); Prop("Fantasy_Chair_1", 17.4f, 35.9f, .55f, 200);
        }
        static void Sanctum()
        {
            Chapels();
            Move("ReadingShield", new Vector3(-11, 0, 14), .8f); Move("ReadingFlame", new Vector3(11, 0, 14), .8f);
        }
        static void Heart()
        {
            Chapels();
            Move("ReadingShield", new Vector3(-11, 0, 12.6f), .8f); Move("HeartWitnessEcho", new Vector3(-11, 0, 16.4f), .8f);
            Move("ReadingFlame", new Vector3(11, 0, 13.4f), .8f);
        }
        static void Chapels()
        {
            Room("WestChapel", Rect(-3, 3, 2, 2)); Room("EastChapel", Rect(2, 3, 2, 2));
            Door(V(-2, 4), V(-1, 4)); Door(V(2, 4), V(1, 4));
            Build();
            foreach (int s in new[] { -1, 1 })
            {
                Prop("Graveyard_altar-stone", s * 13, 14, 1.3f, s < 0 ? 270 : 90);
                Candle(s * 12.8f, 11.2f); Candle(s * 12.8f, 16.8f);
                Prop("Graveyard_pillar-obelisk", s * 7.6f, 10.8f, .9f, 0);
                Cue(new Vector3(s * 12, 2.2f, 14), new Color(1f, .62f, .38f), 1.8f, 5);
            }
        }

        // ---------------------------------------------------------------- scene loop
        // Second pass (also safe on remodelled scenes): unsolved-only hints hide when solved, the Archive secret
        // shelves show their fronts to the Chamber of Names, and the Drowned inlet reads as falling water.
        public static string PolishAll()
        {
            log = new List<string>();
            foreach (var path in new[] { "Assets/_Project/World14B/ForsakenRegion.unity", "Assets/_Project/World14C/DrownedThroughRegion.unity", "Assets/_Project/World14D/ArchiveThroughRegion.unity" })
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                root = scene.GetRootGameObjects().Single(r => r.GetComponent<WorldRegion>() != null).transform; group = root.Find("Remodel26"); dress = root.Find("Remodel26Dressing");
                if (group == null) continue; bool active = root.gameObject.activeSelf; root.gameObject.SetActive(true);
                stone = KitInstances("StoneWall").SelectMany(t => t.GetComponentsInChildren<Renderer>()).First().sharedMaterial;
                Polish(); root.gameObject.SetActive(active);
                EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); log.Add(path + ": polished");
            }
            return string.Join("\n", log);
        }
        static GameObject LabelText(string text) => dress.GetComponentsInChildren<TextMesh>(true).FirstOrDefault(t => t.text == text)?.gameObject;
        static PuzzleSwitch Switch(string name) => group.GetComponentsInChildren<PuzzleSwitch>(true).FirstOrDefault(s => s.name == name);
        static void Polish()
        {
            var bar = Switch("ShortcutBar");
            if (bar != null)
            {
                SetArray(bar, "hideWhenDone", new Object[] { LabelText("Barred from the far side") });
                var vaultHint = LabelText("Watch vault - two chains");
                SetArray(Switch("CounterweightWest"), "hideWhenDone", new Object[] { vaultHint }); SetArray(Switch("CounterweightEast"), "hideWhenDone", new Object[] { vaultHint });
                log.Add("  forsaken hints wired");
            }
            var ledgerSwitch = Switch("MisplacedLedger");
            if (ledgerSwitch != null)
            {
                SetArray(ledgerSwitch, "hideWhenDone", new Object[] { LabelText("A ledger shelved backwards") });
                foreach (var hinge in group.Find("HiddenStacksDoor").Cast<Transform>())
                {
                    var shelf = hinge.GetChild(0); int side = hinge.name.StartsWith("Left") ? -1 : 1;
                    shelf.localRotation = Quaternion.identity; shelf.localPosition = Vector3.zero; Physics.SyncTransforms();
                    var b1 = Bounds(shelf.gameObject); var lc = hinge.InverseTransformPoint(b1.center); float bottom = hinge.InverseTransformPoint(b1.min).y;
                    shelf.localPosition = new Vector3(-side * 1f - lc.x, -bottom, -lc.z);
                }
                log.Add("  archive shelves face the chamber");
            }
            var sluice = root.GetComponentInChildren<DrownedSluiceWater>(true);
            var stream = dress != null ? dress.Find("InletStream") : null;
            if (sluice != null && stream != null)
            {
                Set(sluice, "inletHint", LabelText("Inlet - water still pours in"));
                var ps = stream.GetComponent<ParticleSystem>(); var main = ps.main; main.startSize = new ParticleSystem.MinMaxCurve(.035f, .07f);
                main.gravityModifier = 1.4f; main.startColor = new Color(.78f, .92f, 1f, .85f); main.startLifetime = .74f; main.maxParticles = 600;
                var em = ps.emission; em.rateOverTime = 280; var sh = ps.shape; sh.scale = new Vector3(.12f, .04f, 1.3f);
                var pr = stream.GetComponent<ParticleSystemRenderer>(); pr.lengthScale = 6; pr.velocityScale = .15f;
                if (stream.Find("Spout") == null)
                {
                    var spout = Part(stream, "Spout", new Vector3(.15f, .12f, 0), new Vector3(.5f, .22f, 1.7f), stone); spout.transform.localRotation = Quaternion.identity;
                    var splashGo = new GameObject("InletSplash"); splashGo.transform.SetParent(stream, false); splashGo.transform.localPosition = new Vector3(-.15f, -3.33f, 0);
                    splashGo.transform.localRotation = Quaternion.Euler(-90, 0, 0);
                    var splash = splashGo.AddComponent<ParticleSystem>(); var sm = splash.main; sm.startLifetime = .45f; sm.startSpeed = new ParticleSystem.MinMaxCurve(.8f, 1.6f);
                    sm.startSize = new ParticleSystem.MinMaxCurve(.03f, .07f); sm.gravityModifier = 1f; sm.startColor = new Color(.8f, .93f, 1f, .7f); sm.simulationSpace = ParticleSystemSimulationSpace.World;
                    var se = splash.emission; se.rateOverTime = 90; var ss = splash.shape; ss.shapeType = ParticleSystemShapeType.Cone; ss.angle = 30; ss.radius = .5f;
                    var sr = splashGo.GetComponent<ParticleSystemRenderer>(); sr.sharedMaterial = pr.sharedMaterial; sr.shadowCastingMode = ShadowCastingMode.Off;
                    SetArray(sluice, "inletStreams", new Object[] { ps, splash });
                }
                log.Add("  drowned inlet polished");
            }
        }
        // Existing kit pieces carry per-region material overrides and carved replacements (CarvedArch19,
        // CarvedPillar19); fresh prefab copies would look like grey placeholders, so each new piece becomes a copy of
        // an existing piece of the same kind in the same region.
        public static string Reskin()
        {
            log = new List<string>();
            foreach (var path in new[] { "Assets/_Project/World14B/ForsakenRegion.unity", "Assets/_Project/World14C/DrownedThroughRegion.unity",
                "Assets/_Project/World14D/ArchiveThroughRegion.unity", "Assets/_Project/World14E/SanctumThroughRegion.unity", "Assets/_Project/World14E/HeartRegion.unity" })
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                root = scene.GetRootGameObjects().Single(r => r.GetComponent<WorldRegion>() != null).transform; group = root.Find("Remodel26");
                if (group == null) continue; int before = log.Count; Skin();
                EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); log.Add(path + ": reskinned " + (log.Count - before));
            }
            return string.Join("\n", log);
        }
        static void Skin()
        {
            foreach (var kit in new[] { "StoneFloor", "StoneWall", "StoneWallLow", "StoneArchway", "StonePillar" })
            {
                var reference = KitInstances(kit).FirstOrDefault(t => !t.IsChildOf(group));
                if (reference == null) { log.Add("  no reference " + kit); continue; }
                foreach (var fresh in KitInstances(kit).Where(t => t.IsChildOf(group)).ToList())
                {
                    var copy = Object.Instantiate(reference.gameObject, fresh.parent); copy.name = fresh.name;
                    copy.transform.localPosition = fresh.localPosition; copy.transform.localRotation = fresh.localRotation; copy.transform.localScale = fresh.localScale;
                    copy.transform.SetSiblingIndex(fresh.GetSiblingIndex()); Object.DestroyImmediate(fresh.gameObject);
                }
            }
        }
        static void Region(string path, Action build)
        {
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            root = scene.GetRootGameObjects().Single(r => r.GetComponent<WorldRegion>() != null).transform;
            if (root.Find("Remodel26") != null) { log.Add(path + ": already remodelled, skipped"); return; }
            bool active = root.gameObject.activeSelf; root.gameObject.SetActive(true); Physics.SyncTransforms();
            group = new GameObject("Remodel26").transform; group.SetParent(root, false);
            dress = new GameObject("Remodel26Dressing").transform; dress.SetParent(root, false);
            floor = new HashSet<Vector2Int>(); added = new Dictionary<Vector2Int, string>(); openings = new HashSet<long>();
            doorways = new List<(Vector2Int, Vector2Int, bool)>();
            var floors = KitInstances("StoneFloor").ToList(); floorY = floors[0].localPosition.y;
            foreach (var f in floors) floor.Add(Cell(root.InverseTransformPoint(f.position)));
            wallY = KitInstances("StoneWall").First().localPosition.y;
            stone = KitInstances("StonePillar").Concat(KitInstances("StoneWall")).SelectMany(t => t.GetComponentsInChildren<Renderer>()).First().sharedMaterial;
            iron = Material("Assets/_Project/Art/VisualPolish19/ForgedIron.mat") ?? stone;
            wood = Material("Assets/_Project/Art/VisualPolish19/AgedBronze.mat") ?? stone;
            ledger = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "Remodel26Ledger" }; ledger.SetColor("_BaseColor", new Color(.42f, .09f, .07f));
            log.Add(path + ": " + floor.Count + " floor cells before");
            build();
            Skin(); Polish();
            root.gameObject.SetActive(active);
            Rebake();
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            log.Add(path + ": +" + added.Count + " cells, saved");
        }
        static IEnumerable<Transform> KitInstances(string prefab) => root.GetComponentsInChildren<Transform>(true).Where(t =>
            PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject) && System.IO.Path.GetFileNameWithoutExtension(PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(t.gameObject)) == prefab);
        static Vector2Int Cell(Vector3 local) => new Vector2Int(Mathf.RoundToInt(local.x / 4), Mathf.RoundToInt(local.z / 4));
        static Vector2Int V(int x, int z) => new Vector2Int(x, z);
        static Vector3 V3(float x, float z) => new Vector3(x, 0, z);
        static IEnumerable<Vector2Int> Rect(int x, int z, int w, int h) { for (int i = x; i < x + w; i++) for (int j = z; j < z + h; j++) yield return new Vector2Int(i, j); }
        static long Key(Vector2Int a, Vector2Int b) { if (a.x > b.x || (a.x == b.x && a.y > b.y)) (a, b) = (b, a); return ((long)(a.x + 500) << 48) | ((long)(a.y + 500) << 32) | ((long)(b.x + 500) << 16) | (long)(b.y + 500); }
        static void Room(string name, IEnumerable<Vector2Int> cells)
        {
            var parent = new GameObject(name).transform; parent.SetParent(group, false);
            foreach (var c in cells)
            {
                if (floor.Contains(c) || added.ContainsKey(c)) throw new Exception(name + " overlaps existing floor at " + c);
                added.Add(c, name); Kit_("StoneFloor", new Vector3(c.x * 4, floorY, c.y * 4), 0, parent);
            }
        }
        static void Door(Vector2Int a, Vector2Int b, bool frame = true)
        {
            if (Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y) != 1) throw new Exception("Door cells not adjacent " + a + b);
            openings.Add(Key(a, b)); doorways.Add((a, b, frame));
        }
        static Vector3 Edge(Vector2Int a, Vector2Int b) => new Vector3((a.x + b.x) * 2f, 0, (a.y + b.y) * 2f);
        static void Build()
        {
            var all = new HashSet<Vector2Int>(floor.Concat(added.Keys));
            var walls = KitInstances("StoneWall").Concat(KitInstances("StoneWallLow")).ToList();
            var dirs = new[] { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };
            foreach (var pair in added)
            {
                var c = pair.Key; var parent = group.Find(pair.Value);
                foreach (var d in dirs)
                {
                    var n = c + d; var mid = new Vector3(c.x * 4 + d.x * 2, wallY, c.y * 4 + d.y * 2);
                    bool newNeighbour = added.TryGetValue(n, out var other);
                    bool open = (newNeighbour && other == pair.Value) || openings.Contains(Key(c, n));
                    var existing = walls.Where(w => w != null && Flat(root.InverseTransformPoint(w.position) - mid) < .7f).ToList();
                    if (open)
                    {
                        foreach (var w in existing) { log.Add("  opened wall " + w.name + " at " + mid); walls.Remove(w); Object.DestroyImmediate(w.gameObject); }
                        continue;
                    }
                    if (existing.Count > 0) continue;
                    if (newNeighbour && (c.x > n.x || (c.x == n.x && c.y > n.y))) continue; // one wall per shared edge
                    var wall = Kit_(d.x < 0 || d.y < 0 ? "StoneWallLow" : "StoneWall", mid, d.x != 0 ? 90 : 0, parent);
                    walls.Add(wall.transform);
                }
            }
            foreach (var door in doorways)
            {
                ClearOpening(door.a, door.b);
                if (door.frame) Kit_("StoneArchway", Edge(door.a, door.b) + Vector3.up * floorY, door.a.x != door.b.x ? 90 : 0, group);
            }
        }
        static float Flat(Vector3 v) => new Vector2(v.x, v.z).magnitude;
        // Props or torches standing in a new doorway would block or float; decorative ones go, gameplay ones are reported.
        static void ClearOpening(Vector2Int a, Vector2Int b)
        {
            var mid = root.TransformPoint(Edge(a, b)); bool alongX = a.y != b.y;
            var box = new Bounds(mid + Vector3.up * 1.6f, alongX ? new Vector3(3.6f, 3.2f, 3.2f) : new Vector3(3.2f, 3.2f, 3.6f));
            var decorGroups = root.Cast<Transform>().Where(t => t.name.Contains("Details") || t.name.Contains("LivingDungeon") || t.name.Contains("ConnectedWorld") || t.name.Contains("Atmosphere") || t.name.Contains("Phase12")).ToList();
            foreach (var g in decorGroups)
                foreach (var item in g.Cast<Transform>().SelectMany(c => c.childCount > 0 && PrefabUtility.GetPrefabInstanceHandle(c.gameObject) == null && c.GetComponent<Renderer>() == null ? c.Cast<Transform>() : new[] { c }).ToList())
                {
                    if (item == null) continue;
                    var rs = item.GetComponentsInChildren<Renderer>(true); if (rs.Length == 0) continue;
                    var bb = rs[0].bounds; foreach (var r in rs) bb.Encapsulate(r.bounds);
                    if (!box.Intersects(bb)) continue;
                    bool gameplay = item.GetComponentsInChildren<MonoBehaviour>(true).Any(m => m != null && (m.GetType().Namespace ?? "").StartsWith("TheHollowBelow") && !(m is WorldLabel) && !(m is AtmosphereOcclusion));
                    if (gameplay || item.GetComponent<WorldLabel>() != null) { log.Add("  CONFLICT kept in doorway: " + item.name + " at " + item.position); continue; }
                    log.Add("  cleared doorway prop " + g.name + "/" + item.name); Object.DestroyImmediate(item.gameObject);
                }
        }

        // ---------------------------------------------------------------- builders
        static GameObject Kit_(string prefab, Vector3 local, float yaw, Transform parent = null)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Kit + prefab + ".prefab"); if (asset == null) throw new Exception("Missing kit " + prefab);
            var go = (GameObject)PrefabUtility.InstantiatePrefab(asset, root.gameObject.scene); go.transform.SetParent(parent ?? group, false);
            go.transform.localPosition = local; go.transform.localRotation = Quaternion.Euler(0, yaw, 0); return go;
        }
        static GameObject Prop(string id, float x, float z, float width, float yaw, float y = .035f)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Living + id + ".prefab"); if (asset == null) throw new Exception("Missing prop " + id);
            var o = (GameObject)PrefabUtility.InstantiatePrefab(asset, root.gameObject.scene); o.transform.SetParent(dress, false);
            o.transform.localPosition = new Vector3(x, floorY + y, z); o.transform.localRotation = Quaternion.Euler(0, yaw, 0); o.transform.localScale = Vector3.one * width;
            var b = Bounds(o); if (b.size.y > 3) o.transform.localScale = new Vector3(width, width * 3 / b.size.y, width);
            return o;
        }
        static void Candle(float x, float z)
        { var holder = Prop("Fantasy_CandleStick", x, z, .32f, 0); Prop("Fantasy_Candle_1", x, z, .12f, 0, Bounds(holder).max.y - root.position.y - floorY); }
        static Bounds Bounds(GameObject o)
        { var rs = o.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) return new Bounds(o.transform.position, Vector3.zero); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b; }
        static Material Material(string path) => AssetDatabase.LoadAssetAtPath<Material>(path);
        static Renderer Slab(Transform parent, string name, Vector3 local, Vector3 size, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = name; go.transform.SetParent(parent, false);
            go.transform.localPosition = local; go.transform.localScale = size; Object.DestroyImmediate(go.GetComponent<Collider>());
            var r = go.GetComponent<Renderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off; return r;
        }
        static GameObject Part(Transform parent, string name, Vector3 local, Vector3 size, Material mat, PrimitiveType type = PrimitiveType.Cube)
        {
            var go = GameObject.CreatePrimitive(type); go.name = name; go.transform.SetParent(parent, false);
            go.transform.localPosition = local; go.transform.localScale = size; Object.DestroyImmediate(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = mat; return go;
        }
        static Light Cue(Vector3 local, Color color, float intensity, float range)
        {
            var go = new GameObject("Remodel26Cue"); go.transform.SetParent(dress, false); go.transform.localPosition = local + Vector3.up * floorY;
            var l = go.AddComponent<Light>(); l.type = LightType.Point; l.color = color; l.intensity = intensity; l.range = range; l.shadows = LightShadows.None; return l;
        }
        static void Label(Vector3 local, string text)
        {
            var source = root.GetComponentsInChildren<WorldLabel>(true).FirstOrDefault(l => l.name == "ClueLabel") ?? root.GetComponentsInChildren<WorldLabel>(true).First();
            var go = Object.Instantiate(source.gameObject, dress); go.name = "ClueLabel"; go.transform.localPosition = local + Vector3.up * floorY;
            go.GetComponent<TextMesh>().text = text;
        }
        static void Clue(string title, string text)
        {
            var clue = root.GetComponentsInChildren<StageClue>(true).Single(c => new SerializedObject(c).FindProperty("title").stringValue == title);
            var so = new SerializedObject(clue); so.FindProperty("text").stringValue = text; so.ApplyModifiedPropertiesWithoutUndo(); log.Add("  clue text updated: " + title);
        }
        static void Move(string name, Vector3 local, float labelRadius, float? yaw = null)
        {
            var hits = root.GetComponentsInChildren<Transform>(true).Where(t => t.name == name).ToList();
            if (hits.Count != 1) throw new Exception("Expected one " + name + ", found " + hits.Count);
            var t = hits[0]; var old = t.position; var target = root.TransformPoint(local); target.y = old.y;
            var delta = target - old;
            foreach (var label in root.GetComponentsInChildren<WorldLabel>(true))
                if (!label.transform.IsChildOf(t) && Flat(label.transform.position - old) < labelRadius) { label.transform.position += delta; log.Add("  moved label '" + label.GetComponent<TextMesh>().text + "' with " + name); }
            t.position = target; if (yaw.HasValue) t.rotation = Quaternion.Euler(0, yaw.Value, 0) * t.rotation;
            log.Add("  moved " + name + " " + root.InverseTransformPoint(old).ToString("F1") + " -> " + local.ToString("F1"));
        }
        static StageGate CloneGate(string name, Vector2Int a, Vector2Int b)
        {
            var source = root.GetComponentsInChildren<StageGate>(true).First();
            var go = Object.Instantiate(source.gameObject, group); go.name = name;
            go.transform.localPosition = Edge(a, b) + Vector3.up * floorY;
            go.transform.localRotation = Quaternion.Euler(0, a.x != b.x ? 90 : 0, 0) * Quaternion.Inverse(root.rotation) * source.transform.rotation;
            var gate = go.GetComponent<StageGate>(); log.Add("  gate " + name + " cloned from " + source.name);
            return gate;
        }
        static StageGate BookcaseDoor(string name, Vector2Int a, Vector2Int b)
        {
            var go = new GameObject(name, typeof(StageGate), typeof(BoxCollider), typeof(NavMeshObstacle)); go.transform.SetParent(group, false);
            go.transform.localPosition = Edge(a, b) + Vector3.up * floorY; go.transform.localRotation = Quaternion.Euler(0, a.x != b.x ? 90 : 0, 0);
            var barrier = go.GetComponent<BoxCollider>(); barrier.center = Vector3.up * 1.8f; barrier.size = new Vector3(4, 3.6f, .5f);
            var obstacle = go.GetComponent<NavMeshObstacle>(); obstacle.shape = NavMeshObstacleShape.Box; obstacle.center = barrier.center; obstacle.size = barrier.size; obstacle.carving = true;
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Living + "Fantasy_Bookcase_2.prefab");
            var leaves = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                int side = i == 0 ? -1 : 1; var hinge = new GameObject(side < 0 ? "LeftHinge" : "RightHinge").transform; hinge.SetParent(go.transform, false);
                hinge.localPosition = new Vector3(side * 2f, 0, 0);
                var shelf = (GameObject)PrefabUtility.InstantiatePrefab(asset, root.gameObject.scene); shelf.transform.SetParent(hinge, false);
                // Front faces the chamber (door local +z); long side spans half the 4 m doorway.
                shelf.transform.localRotation = Quaternion.identity; shelf.transform.localScale = Vector3.one;
                var b0 = Bounds(shelf); var right = hinge.right; float along = Mathf.Abs(right.x) * b0.size.x + Mathf.Abs(right.z) * b0.size.z;
                float s = 1.95f / Mathf.Max(.01f, along); shelf.transform.localScale = Vector3.one * s;
                var b1 = Bounds(shelf); if (b1.size.y > 3.4f) { shelf.transform.localScale = new Vector3(s, s * 3.4f / b1.size.y, s); b1 = Bounds(shelf); }
                var lc = hinge.InverseTransformPoint(b1.center); float bottom = hinge.InverseTransformPoint(b1.min).y;
                shelf.transform.localPosition += new Vector3(-side * 1f - lc.x, -bottom, -lc.z);
                foreach (var c in shelf.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
                leaves[i] = hinge;
            }
            var gate = go.GetComponent<StageGate>(); gate.Configure(leaves[0], barrier, obstacle);
            Set(gate, "leftLeaf", leaves[0]); Set(gate, "rightLeaf", leaves[1]); return gate;
        }
        static PuzzleSwitch Lever(string name, Vector3 local, float yaw, string key, string action)
        {
            var go = new GameObject(name); go.transform.SetParent(group, false); go.transform.localPosition = local + Vector3.up * floorY; go.transform.localRotation = Quaternion.Euler(0, yaw, 0);
            Part(go.transform, "Plinth", new Vector3(0, .45f, .15f), new Vector3(.7f, .9f, .4f), stone);
            Part(go.transform, "ChainDrum", new Vector3(0, 1.25f, .2f), new Vector3(.34f, .22f, .34f), iron, PrimitiveType.Cylinder).transform.localRotation = Quaternion.Euler(0, 0, 90);
            for (int i = 0; i < 6; i++) Part(go.transform, "Chain", new Vector3(0, 1.5f + i * .28f, .2f), new Vector3(.07f, .14f, .07f), iron, PrimitiveType.Capsule);
            var pivot = new GameObject("Handle").transform; pivot.SetParent(go.transform, false); pivot.localPosition = new Vector3(0, .95f, -.05f);
            Part(pivot, "Shaft", new Vector3(0, .38f, 0), new Vector3(.08f, .76f, .08f), iron);
            Part(pivot, "Grip", new Vector3(0, .8f, 0), new Vector3(.16f, .16f, .16f), wood, PrimitiveType.Sphere);
            var sw = go.AddComponent<PuzzleSwitch>(); Set(sw, "stateKey", key); Set(sw, "action", action); Set(sw, "handle", pivot);
            return sw;
        }
        static void Wire(PuzzleSwitch sw, PuzzleSwitch[] partners, StageGate[] gates, string pulled, string complete)
        {
            SetArray(sw, "partners", partners); SetArray(sw, "opens", gates); Set(sw, "pulledMessage", pulled); Set(sw, "completeMessage", complete);
            var cue = Cue(sw.transform.localPosition - Vector3.up * floorY + Vector3.up * 1.9f + sw.transform.localRotation * new Vector3(0, 0, -.8f), new Color(1f, .6f, .3f), 1.4f, 3.5f);
            Set(sw, "cue", cue);
        }
        static PuzzleSwitch Bar(string name, StageGate gate, Vector3 farSide, string key, string action, string done, string wrongSide)
        {
            var go = new GameObject(name); go.transform.SetParent(group, false);
            go.transform.position = gate.transform.position + root.rotation * farSide * .55f; go.transform.rotation = gate.transform.rotation;
            var pivot = new GameObject("Bar").transform; pivot.SetParent(go.transform, false); pivot.localPosition = new Vector3(0, 1.15f, 0);
            Part(pivot, "Beam", Vector3.zero, new Vector3(3.7f, .2f, .2f), wood);
            foreach (int s in new[] { -1, 1 }) Part(go.transform, "Bracket", new Vector3(s * 1.6f, 1.15f, 0), new Vector3(.12f, .32f, .3f), iron);
            var sw = go.AddComponent<PuzzleSwitch>(); Set(sw, "stateKey", key); Set(sw, "action", action); Set(sw, "handle", pivot);
            Set(sw, "handleOff", Vector3.zero); Set(sw, "handleOn", new Vector3(0, 0, 70)); Set(sw, "handleSlide", new Vector3(-1.2f, .5f, 0));
            Set(sw, "onlyFrom", root.rotation * farSide); Set(sw, "wrongSideMessage", wrongSide); Set(sw, "completeMessage", done);
            SetArray(sw, "opens", new Object[] { gate }); Set(sw, "interactionRadius", 2.6f);
            return sw;
        }
        static PuzzleSwitch LedgerLectern(string name, Vector3 local, float yaw, StageGate door)
        {
            var go = new GameObject(name); go.transform.SetParent(group, false); go.transform.localPosition = local + Vector3.up * floorY; go.transform.localRotation = Quaternion.Euler(0, yaw, 0);
            var stand = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Living + "Fantasy_BookStand.prefab"), root.gameObject.scene);
            stand.transform.SetParent(go.transform, false); stand.transform.localScale = Vector3.one; float top = Bounds(stand).max.y - go.transform.position.y;
            var pivot = new GameObject("Ledger").transform; pivot.SetParent(go.transform, false); pivot.localPosition = new Vector3(0, top + .02f, 0);
            Part(pivot, "Cover", new Vector3(0, .05f, 0), new Vector3(.42f, .1f, .3f), ledger);
            var sw = go.AddComponent<PuzzleSwitch>(); Set(sw, "stateKey", "archive.hidden-stacks"); Set(sw, "action", "Pull the misplaced ledger"); Set(sw, "handle", pivot);
            Set(sw, "handleOff", Vector3.zero); Set(sw, "handleOn", new Vector3(-75, 0, 0)); Set(sw, "handleSlide", new Vector3(0, .12f, -.1f));
            Set(sw, "completeMessage", "Behind you, a mechanism groans. A section of the stacks swings open on hidden hinges.");
            SetArray(sw, "opens", new Object[] { door }); return sw;
        }
        static ParticleSystem Stream(Vector3 local)
        {
            var go = new GameObject("InletStream"); go.transform.SetParent(dress, false); go.transform.localPosition = local + Vector3.up * floorY;
            var ps = go.AddComponent<ParticleSystem>(); var main = ps.main; main.startLifetime = .7f; main.startSpeed = 0; main.startSize = new ParticleSystem.MinMaxCurve(.05f, .12f);
            main.gravityModifier = 1.1f; main.startColor = new Color(.6f, .82f, .9f, .55f); main.maxParticles = 400; main.simulationSpace = ParticleSystemSimulationSpace.World;
            var em = ps.emission; em.rateOverTime = 140; var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(.15f, .05f, 1.6f);
            var r = go.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = Material("Assets/_Project/Art/Atmosphere12C5/SoftMotesStage2.mat");
            r.renderMode = ParticleSystemRenderMode.Stretch; r.lengthScale = 3; r.shadowCastingMode = ShadowCastingMode.Off;
            return ps;
        }

        // ---------------------------------------------------------------- navigation
        // Reused by later layout passes (ArchTidy28) on a region root that was already remodelled.
        internal static string RebakeRegion(Transform region) { root = region; log = new List<string>(); Rebake(); return string.Join(System.Environment.NewLine, log); }
        static void Rebake()
        {
            var nav = root.GetComponentsInChildren<EncounterNavigation>(true).Single(n => n.transform.parent == root);
            var asset = new SerializedObject(nav).FindProperty("data").objectReferenceValue as NavMeshData;
            if (asset == null) throw new Exception("Region navigation missing");
            var saved = root.position; var savedRot = root.rotation; root.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            var sources = new List<NavMeshBuildSource>(); Bounds bounds = new Bounds(); bool first = true;
            foreach (var c in root.GetComponentsInChildren<BoxCollider>(true))
                if (c.enabled && !c.isTrigger && c.GetComponentInParent<Health>(true) == null && c.GetComponentInParent<StageGate>(true) == null)
                {
                    sources.Add(new NavMeshBuildSource { shape = NavMeshBuildSourceShape.Box, transform = c.transform.localToWorldMatrix * Matrix4x4.Translate(c.center), size = c.size, area = 0 });
                    var b = new Bounds(c.transform.TransformPoint(c.center), Vector3.Scale(c.size, c.transform.lossyScale)); if (first) { bounds = b; first = false; } else bounds.Encapsulate(b);
                }
            bounds.Expand(new Vector3(4, 12, 4)); var settings = NavMesh.GetSettingsByIndex(0); settings.agentRadius = .5f; settings.agentHeight = 1.8f; settings.agentClimb = .15f; settings.overrideVoxelSize = true; settings.voxelSize = .05f;
            var data = NavMeshBuilder.BuildNavMeshData(settings, sources, bounds, Vector3.zero, Quaternion.identity);
            root.SetPositionAndRotation(saved, savedRot);
            if (data == null) throw new Exception("Navigation bake failed");
            EditorUtility.CopySerialized(data, asset); EditorUtility.SetDirty(asset); Object.DestroyImmediate(data);
            log.Add("  nav rebaked into " + AssetDatabase.GetAssetPath(asset) + " (" + sources.Count + " sources)");
        }

        // ---------------------------------------------------------------- serialized helpers
        static void Set(Object target, string field, object value)
        {
            var so = new SerializedObject(target); var p = so.FindProperty(field); if (p == null) throw new Exception("No field " + field + " on " + target.GetType().Name);
            switch (value)
            {
                case Object o: p.objectReferenceValue = o; break;
                case string s: p.stringValue = s; break;
                case float f: p.floatValue = f; break;
                case Vector3 v: p.vector3Value = v; break;
                case bool b: p.boolValue = b; break;
                default: throw new Exception("Unsupported " + field);
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        static void SetArray(Object target, string field, Object[] values)
        {
            var so = new SerializedObject(target); var p = so.FindProperty(field); p.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}

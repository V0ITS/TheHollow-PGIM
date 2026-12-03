using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheHollowBelow.AI;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using TheHollowBelow.Stage;
using TheHollowBelow.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace TheHollowBelow.Editor
{
    public static class Stage02Generator
    {
        public const string ScenePath = StageTravel.Stage02Path;
        public const string CluePath = "Assets/_Project/ScriptableObjects/Memories/DrownedBells.asset";
        public static Dictionary<Vector2Int, string> Layout()
        {
            var cells = new Dictionary<Vector2Int, string>();
            Add(cells, "FloodedEntrance", -1, 0, 3, 3);
            Add(cells, "SubmergedCorridor", 0, 3, 2, 4);
            Add(cells, "BrokenReservoir", -2, 7, 7, 6);
            Add(cells, "ThreeLeverChamber", 2, 13, 3, 4);
            Add(cells, "DrainagePassage", 3, 17, 1, 4);
            return cells;
        }
        private static void Add(Dictionary<Vector2Int, string> cells, string name, int x, int z, int w, int h)
        { for (int i = x; i < x + w; i++) for (int j = z; j < z + h; j++) cells.Add(new Vector2Int(i, j), name); }
        [MenuItem("Tools/The Hollow Below/Generate Stage 2")]
        public static void Generate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Edit Mode required.");
            if (File.Exists(ScenePath)) { Debug.Log("HOLLOW_STAGE02_PRESERVED: existing scene retained."); return; }
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var source = EditorSceneManager.OpenScene(Stage01Generator.ScenePath);
            var original = UnityEngine.Object.FindAnyObjectByType<PlayerCombat>();
            var playerObject = UnityEngine.Object.Instantiate(original.gameObject); playerObject.name = "Ethan";
            var cameraObject = UnityEngine.Object.Instantiate(Camera.main.gameObject); cameraObject.name = "Main Camera";
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.MoveGameObjectToScene(playerObject, scene); SceneManager.MoveGameObjectToScene(cameraObject, scene);
            EditorSceneManager.CloseScene(source, true); SceneManager.SetActiveScene(scene);
            var player = playerObject.GetComponent<PlayerCombat>(); player.transform.SetPositionAndRotation(new Vector3(0, .05f, 0), Quaternion.identity);
            Assign(cameraObject.GetComponent<IsometricCameraFollow>(), "target", player.transform);
            Assign(player.GetComponent<PlayerController>(), "movementCamera", cameraObject.transform); cameraObject.GetComponent<IsometricCameraFollow>().SnapToTarget();
            var stage = new GameObject("Stage02Progress", typeof(Stage02Progress)).GetComponent<Stage02Progress>();
            Assign(stage, "player", player); Assign(stage, "ironSword", AssetDatabase.LoadAssetAtPath<ItemDefinition>(RpgStageSetup.ItemsPath + "/IronSword.asset"));
            Assign(player.GetComponent<PlayerMemory>(), "stage", stage); Assign(player.GetComponent<EchoEnergy>(), "stage", stage);
            var cells = Layout(); var geometry = new GameObject("Stage02Geometry").transform;
            var regions = cells.Values.Distinct().ToDictionary(n => n, n => new GameObject(n).transform);
            foreach (var region in regions.Values) region.SetParent(geometry);
            var directions = new[] { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };
            var water = WaterMaterial();
            foreach (var cell in cells)
            {
                Vector3 p = new Vector3(cell.Key.x * 4, 0, cell.Key.y * 4); var parent = regions[cell.Value];
                Place("StoneFloor", p, parent);
                foreach (var d in directions) if (!cells.ContainsKey(cell.Key + d))
                    Place(d.x < 0 || d.y < 0 ? "StoneWallLow" : "StoneWall", p + new Vector3(d.x * 2, 0, d.y * 2), parent, d.x != 0 ? 90 : 0);
                if (cell.Value == "SubmergedCorridor" || (cell.Value == "BrokenReservoir" && cell.Key.x != 1))
                    Part(parent, "ShallowWater", p + Vector3.up * .025f, new Vector3(3.9f, .025f, 3.9f), water);
            }
            var details = new GameObject("Stage02Details").transform;
            Place("Doorway", new Vector3(0, 0, 10), details);
            Place("StoneArchway", new Vector3(12, 0, 50), details); Place("StoneArchway", new Vector3(12, 0, 66), details);
            foreach (var p in new[] { new Vector3(-4, 0, 34), new Vector3(8, 0, 38), new Vector3(0, 0, 44) }) Place("StonePillar", p, details);
            Place("StoneRubble", new Vector3(-7, 0, 46), details); Place("WoodenCrate", new Vector3(17, 0, 29), details);
            foreach (var p in new[] { new Vector3(4, 1.6f, 9.7f), new Vector3(5.7f, 1.6f, 21), new Vector3(-9.7f, 1.6f, 38), new Vector3(17.7f, 1.6f, 46), new Vector3(17.7f, 1.6f, 62), new Vector3(13.7f, 1.6f, 73) }) Place("WallTorch", p, details);
            var light = new GameObject("DrownedFill", typeof(Light)).GetComponent<Light>(); light.type = LightType.Directional;
            light.color = new Color(.55f, .78f, .8f); light.intensity = 1.1f; light.shadows = LightShadows.Soft; light.transform.rotation = Quaternion.Euler(55, -25, 0);
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(.25f, .34f, .36f); RenderSettings.fog = false;
            var start = Checkpoint("FloodedEntranceCheckpoint", new Vector3(0, .05f, 0));
            Checkpoint("ReservoirCheckpoint", new Vector3(12, .05f, 50));
            Assign(stage, "startingCheckpoint", start); Assign(player.GetComponent<PlayerRespawn>(), "activeCheckpoint", start);
            var enemies = new List<UnityEngine.Object>();
            foreach (var p in new[] { new Vector3(2, .05f, 20), new Vector3(-5, .05f, 32), new Vector3(14, .05f, 43) })
            {
                var enemy = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(EnemyCombatTestGenerator.Root + "/MireCrawler.prefab"));
                enemy.transform.position = p; Assign(enemy.GetComponent<EnemyBrain>(), "target", player.GetComponent<Health>());
                Assign(enemy.AddComponent<EnemyExperienceReward>(), "recipient", player.GetComponent<PlayerRpg>()); enemies.Add(enemy.GetComponent<EnemyBrain>());
            }
            Array(stage, "enemies", enemies.ToArray());
            var gateObj = new GameObject("DrainageGate", typeof(StageGate), typeof(BoxCollider), typeof(NavMeshObstacle)); gateObj.transform.position = new Vector3(12, 0, 66);
            var gateVisual = Place("IronGate", gateObj.transform.position, gateObj.transform);
            foreach (var collider in gateVisual.GetComponentsInChildren<Collider>()) collider.enabled = false;
            var barrier = gateObj.GetComponent<BoxCollider>(); barrier.center = Vector3.up * 1.8f; barrier.size = new Vector3(4, 3.6f, .35f);
            var obstacle = gateObj.GetComponent<NavMeshObstacle>(); obstacle.shape = NavMeshObstacleShape.Box; obstacle.center = barrier.center; obstacle.size = barrier.size; obstacle.carving = true;
            var gate = gateObj.GetComponent<StageGate>(); Assign(gate, "visual", gateVisual.transform); Assign(gate, "barrier", barrier); Assign(gate, "obstacle", obstacle); Assign(stage, "gate", gate);
            var targets = new List<UnityEngine.Object>();
            for (int i = 1; i <= 3; i++)
            {
                var obj = new GameObject("Lever" + i, typeof(Stage02Lever)); obj.transform.position = new Vector3(4 + i * 4, 0, 60);
                var lever = obj.GetComponent<Stage02Lever>(); Assign(lever, "stage", stage); Int(lever, "leverId", i);
                Part(obj.transform, "Base", Vector3.up * .3f, new Vector3(.7f, .6f, .7f), Material("Iron"));
                var handle = Part(obj.transform, "Handle", Vector3.up, new Vector3(.15f, 1, .15f), Material("OldWood")); Assign(lever, "handle", handle.transform);
                var label = new GameObject("LeverLabel", typeof(TextMesh)); label.transform.SetParent(obj.transform, false); label.transform.localPosition = new Vector3(0, 1.8f, 0);
                label.transform.rotation = cameraObject.transform.rotation; var text = label.GetComponent<TextMesh>(); text.text = new[] { "I", "II", "III" }[i - 1]; text.characterSize = .22f; text.fontSize = 40; text.anchor = TextAnchor.MiddleCenter;
                targets.Add(lever);
            }
            var echo = new GameObject("DrownedBellsEcho", typeof(MemoryEchoPickup)); echo.transform.position = new Vector3(8, 0, 54);
            var echoVisual = Part(echo.transform, "EchoVisual", Vector3.up, Vector3.one * .55f, Material("MagicalBlue"));
            Assign(echo.GetComponent<MemoryEchoPickup>(), "definition", Clue()); Assign(echo.GetComponent<MemoryEchoPickup>(), "recipient", player.GetComponent<PlayerMemory>()); Assign(echo.GetComponent<MemoryEchoPickup>(), "visual", echoVisual);
            targets.Add(echo.GetComponent<MemoryEchoPickup>());
            var sword = new GameObject("IronSwordReward", typeof(Stage02Sword)); sword.transform.position = new Vector3(16, 0, 64);
            var swordVisual = Part(sword.transform, "IronBlade", Vector3.up, new Vector3(.2f, .12f, 1.2f), Material("Iron"));
            Assign(sword.GetComponent<Stage02Sword>(), "stage", stage); Assign(sword.GetComponent<Stage02Sword>(), "visual", swordVisual); targets.Add(sword.GetComponent<Stage02Sword>());
            Array(player.GetComponent<StageInteraction>(), "targets", targets.ToArray());
            Zone("CorridorArrival", new Vector3(2, 1, 12), new Vector3(7, 2, 2), stage, 1);
            Zone("ReservoirArrival", new Vector3(2, 1, 28), new Vector3(7, 2, 2), stage, 2);
            Zone("PuzzleArrival", new Vector3(12, 1, 52), new Vector3(11, 2, 2), stage, 3);
            Zone("DrainageExit", new Vector3(12, 1, 78), new Vector3(3.5f, 2, 2), stage, 4, true);
            Assign(new GameObject("Stage02HUD", typeof(Stage01HUD)).GetComponent<Stage01HUD>(), "stage", stage);
            Bake(gateObj);
            if (!PrefabUtility.IsPartOfPrefabInstance(playerObject))
                PrefabUtility.ConvertToPrefabInstance(playerObject, AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Player/Ethan.prefab"),
                    new ConvertToPrefabInstanceSettings { objectMatchMode = ObjectMatchMode.ByHierarchy, componentsNotMatchedBecomesOverride = true, gameObjectsNotMatchedBecomesOverride = true, recordPropertyOverridesOfMatches = true }, InteractionMode.AutomatedAction);
            EditorSceneManager.SaveScene(scene, ScenePath); AssetDatabase.SaveAssets();
            var scenes = EditorBuildSettings.scenes.ToList(); if (!scenes.Any(s => s.path == ScenePath)) scenes.Add(new EditorBuildSettingsScene(ScenePath, true)); EditorBuildSettings.scenes = scenes.ToArray();
            Debug.Log("HOLLOW_STAGE02_GENERATED: five connected areas, three Crawlers, levers, clue, sword, checkpoints, navigation.");
        }
        private static MemoryEchoDefinition Clue()
        {
            var echo = AssetDatabase.LoadAssetAtPath<MemoryEchoDefinition>(CluePath); if (echo != null) return echo;
            echo = ScriptableObject.CreateInstance<MemoryEchoDefinition>(); var data = new SerializedObject(echo);
            data.FindProperty("stableId").stringValue = "echo.drowned-bells"; data.FindProperty("displayName").stringValue = "The Drowned Bells";
            data.FindProperty("description").stringValue = "A sluice keeper recalls the drainage mechanism.";
            data.FindProperty("lore").stringValue = PuzzlePolishSetup.BellsLore;
            data.FindProperty("source").stringValue = "An ancient sluice keeper"; data.FindProperty("category").enumValueIndex = (int)EchoCategory.Puzzle;
            data.FindProperty("narrativeFlag").stringValue = "memory.drowned-bells"; data.ApplyModifiedPropertiesWithoutUndo(); AssetDatabase.CreateAsset(echo, CluePath); return echo;
        }
        private static Material WaterMaterial()
        {
            const string path = "Assets/_Project/Materials/Dungeon/ShallowWater.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path); if (mat != null) return mat;
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); mat.SetColor("_BaseColor", new Color(.08f, .28f, .29f)); mat.SetFloat("_Smoothness", .75f);
            AssetDatabase.CreateAsset(mat, path); return mat;
        }
        private static void Bake(GameObject gate)
        {
            var sources = new List<NavMeshBuildSource>();
            foreach (var c in UnityEngine.Object.FindObjectsByType<BoxCollider>())
                if (c.enabled && !c.isTrigger && c.gameObject != gate && c.GetComponentInParent<Health>() == null)
                    sources.Add(new NavMeshBuildSource { shape = NavMeshBuildSourceShape.Box, transform = c.transform.localToWorldMatrix * Matrix4x4.Translate(c.center), size = c.size, area = 0 });
            var settings = NavMesh.GetSettingsByIndex(0); settings.agentRadius = .5f; settings.agentHeight = 1.8f; settings.agentClimb = .15f; settings.overrideVoxelSize = true; settings.voxelSize = .05f;
            var data = NavMeshBuilder.BuildNavMeshData(settings, sources, new Bounds(new Vector3(4, 2, 40), new Vector3(40, 12, 90)), Vector3.zero, Quaternion.identity);
            if (data == null) throw new InvalidOperationException("Stage2 navigation bake failed.");
            AssetDatabase.CreateAsset(data, AssetDatabase.GenerateUniqueAssetPath("Assets/_Project/Navigation/Stage02NavMesh.asset"));
            Assign(new GameObject("StageNavigation", typeof(EncounterNavigation)).GetComponent<EncounterNavigation>(), "data", data);
        }
        private static Checkpoint Checkpoint(string name, Vector3 p)
        {
            var obj = new GameObject(name, typeof(BoxCollider), typeof(Checkpoint)); obj.transform.position = p;
            var box = obj.GetComponent<BoxCollider>(); box.isTrigger = true; box.center = Vector3.up; box.size = new Vector3(2, 2, 2);
            Part(obj.transform, "CheckpointRune", Vector3.up * .01f, new Vector3(1.5f, .02f, 1.5f), Material("MagicalBlue")); return obj.GetComponent<Checkpoint>();
        }
        private static void Zone(string name, Vector3 p, Vector3 size, Stage02Progress stage, int area, bool exit = false)
        {
            var obj = new GameObject(name, typeof(BoxCollider), typeof(Stage02Zone)); obj.transform.position = p; var c = obj.GetComponent<BoxCollider>(); c.isTrigger = true; c.size = size;
            Assign(obj.GetComponent<Stage02Zone>(), "stage", stage); Int(obj.GetComponent<Stage02Zone>(), "area", area);
            var data = new SerializedObject(obj.GetComponent<Stage02Zone>()); data.FindProperty("exit").boolValue = exit; data.ApplyModifiedPropertiesWithoutUndo();
        }
        private static Material Material(string name) => AssetDatabase.LoadAssetAtPath<Material>(DungeonPrototypeGenerator.MaterialRoot + "/" + name + ".mat");
        private static GameObject Place(string name, Vector3 p, Transform parent, float yaw = 0)
        {
            var obj = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(DungeonPrototypeGenerator.PrefabRoot + "/" + name + ".prefab"));
            obj.transform.SetParent(parent); obj.transform.SetPositionAndRotation(p, Quaternion.Euler(0, yaw, 0)); return obj;
        }
        private static GameObject Part(Transform parent, string name, Vector3 p, Vector3 size, Material material)
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Cube); obj.name = name; obj.transform.SetParent(parent, false); obj.transform.localPosition = p; obj.transform.localScale = size;
            obj.GetComponent<Renderer>().sharedMaterial = material; UnityEngine.Object.DestroyImmediate(obj.GetComponent<Collider>()); return obj;
        }
        private static void Assign(UnityEngine.Object obj, string name, UnityEngine.Object value)
        { var data = new SerializedObject(obj); data.FindProperty(name).objectReferenceValue = value; data.ApplyModifiedPropertiesWithoutUndo(); PrefabUtility.RecordPrefabInstancePropertyModifications(obj); }
        private static void Int(UnityEngine.Object obj, string name, int value)
        { var data = new SerializedObject(obj); data.FindProperty(name).intValue = value; data.ApplyModifiedPropertiesWithoutUndo(); }
        private static void Array(UnityEngine.Object obj, string name, UnityEngine.Object[] values)
        { var data = new SerializedObject(obj); var a = data.FindProperty(name); a.arraySize = values.Length; for (int i = 0; i < values.Length; i++) a.GetArrayElementAtIndex(i).objectReferenceValue = values[i]; data.ApplyModifiedPropertiesWithoutUndo(); }
    }
}

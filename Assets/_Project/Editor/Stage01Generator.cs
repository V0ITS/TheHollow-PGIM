using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheHollowBelow.AI;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Player;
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
    public static class Stage01Generator
    {
        public const string ScenePath = "Assets/_Project/Scenes/Stage01_ForsakenGate.unity";
        public const string NavPath = "Assets/_Project/Navigation/Stage01NavMesh.asset";
        public static Dictionary<Vector2Int, string> Layout()
        {
            var cells = new Dictionary<Vector2Int, string>();
            Add(cells, "AwakeningChamber", -1, 0, 3, 3);
            Add(cells, "FirstCorridor", 0, 3, 2, 4);
            Add(cells, "ForsakenHall", -2, 7, 5, 5);
            Add(cells, "ForgottenStorage", 3, 9, 2, 1);
            Add(cells, "ForgottenStorage", 5, 8, 4, 4);
            Add(cells, "SealedPassage", 0, 12, 1, 4);
            return cells;
        }
        private static void Add(Dictionary<Vector2Int, string> cells, string name, int x, int z, int width, int depth)
        { for (int i = x; i < x + width; i++) for (int j = z; j < z + depth; j++) cells.Add(new Vector2Int(i, j), name); }

        [MenuItem("Tools/The Hollow Below/Generate Stage 1")]
        public static void Generate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Edit Mode required.");
            if (File.Exists(ScenePath)) { Debug.Log("HOLLOW_STAGE01_PRESERVED: existing scene retained without changes."); return; }
            if (!File.Exists(Stage01SceneMigration.LegacyPath)) throw new InvalidOperationException("Complete approved diagnostic migration first.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            // Reuse the assembled prefab instance and camera overrides; never save the source scene.
            var source = EditorSceneManager.OpenScene(EnemyCombatTestGenerator.ScenePath);
            var original = UnityEngine.Object.FindAnyObjectByType<PlayerCombat>();
            var playerObject = UnityEngine.Object.Instantiate(original.gameObject); playerObject.name = "Ethan";
            var cameraObject = UnityEngine.Object.Instantiate(Camera.main.gameObject); cameraObject.name = "Main Camera";
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.MoveGameObjectToScene(playerObject, scene); SceneManager.MoveGameObjectToScene(cameraObject, scene);
            EditorSceneManager.CloseScene(source, true); SceneManager.SetActiveScene(scene);
            var player = playerObject.GetComponent<PlayerCombat>(); player.transform.SetPositionAndRotation(new Vector3(0, .05f, 0), Quaternion.identity);
            Assign(cameraObject.GetComponent<IsometricCameraFollow>(), "target", player.transform);
            Assign(player.GetComponent<PlayerController>(), "movementCamera", cameraObject.transform);
            cameraObject.GetComponent<IsometricCameraFollow>().SnapToTarget();
            player.transform.Find("PracticeSword").name = "RustySword";
            Part(player.transform, "RustySwordGrip", new Vector3(.55f, .95f, -.06f), new Vector3(.09f, .09f, .22f), "OldWood");
            Part(player.transform, "RustySwordGuard", new Vector3(.55f, .95f, .08f), new Vector3(.32f, .08f, .08f), "Iron");
            var geometry = new GameObject("Stage01Geometry").transform;
            var cells = Layout(); var regions = cells.Values.Distinct().ToDictionary(n => n, n => new GameObject(n).transform);
            foreach (var region in regions.Values) region.SetParent(geometry);
            var directions = new[] { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };
            foreach (var entry in cells.OrderBy(e => e.Key.y).ThenBy(e => e.Key.x))
            {
                Vector3 position = new Vector3(entry.Key.x * 4, 0, entry.Key.y * 4);
                Place("StoneFloor", position, regions[entry.Value]);
                foreach (var direction in directions)
                {
                    if (cells.ContainsKey(entry.Key + direction)) continue;
                    Place(direction.x < 0 || direction.y < 0 ? "StoneWallLow" : "StoneWall",
                        position + new Vector3(direction.x * 2, 0, direction.y * 2), regions[entry.Value], direction.x != 0 ? 90 : 0);
                }
            }
            var details = new GameObject("Stage01Details").transform;
            foreach (var p in new[] { new Vector3(-6, 0, 32), new Vector3(6, 0, 40) }) Place("StonePillar", p, details);
            Place("Doorway", new Vector3(0, 0, 10), details);
            Place("StoneArchway", new Vector3(0, 0, 46), details);
            Place("WoodenCrate", new Vector3(22, 0, 32), details);
            Place("WoodenCrate", new Vector3(32, 0, 40), details);
            Place("WoodenBarrel", new Vector3(32, 0, 32), details);
            Place("StoneRubble", new Vector3(22, 0, 42), details);
            Place("AncientRuins", new Vector3(-4, 0, 6), details);
            Place("AncientRuins", new Vector3(1, 0, 60), details);
            foreach (var p in new[] { new Vector3(4, 1.6f, 9.7f), new Vector3(5.7f, 1.6f, 20), new Vector3(-8, 1.6f, 45.7f), new Vector3(8, 1.6f, 45.7f), new Vector3(28, 1.6f, 45.7f), new Vector3(1.7f, 1.6f, 55) })
                Place("WallTorch", p, details);
            var light = new GameObject("Cool Fill", typeof(Light)).GetComponent<Light>(); light.type = LightType.Directional;
            light.intensity = 1.1f; light.color = new Color(.64f, .76f, 1); light.shadows = LightShadows.Soft; light.transform.rotation = Quaternion.Euler(55, -25, 0);
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(.32f, .38f, .49f); RenderSettings.fog = false;
            var start = MakeCheckpoint("AwakeningCheckpoint", new Vector3(0, .05f, 0));
            MakeCheckpoint("HallCheckpoint", new Vector3(4, .05f, 28));
            Assign(player.GetComponent<PlayerRespawn>(), "activeCheckpoint", start);
            var stage = new GameObject("Stage01Progress", typeof(Stage01Progress)).GetComponent<Stage01Progress>();
            Assign(stage, "player", player); Assign(stage, "startingCheckpoint", start);
            var enemies = new List<UnityEngine.Object>();
            foreach (var p in new[] { new Vector3(2, .05f, 20), new Vector3(-4, .05f, 36), new Vector3(28, .05f, 36) })
            {
                var enemy = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(EnemyCombatTestGenerator.Root + "/LostSkeleton.prefab"));
                enemy.transform.position = p; Assign(enemy.GetComponent<EnemyBrain>(), "target", player.GetComponent<Health>()); enemies.Add(enemy.GetComponent<EnemyBrain>());
            }
            AssignArray(stage, "enemies", enemies.ToArray());
            var gateObject = new GameObject("ForsakenGate", typeof(StageGate), typeof(BoxCollider), typeof(NavMeshObstacle));
            gateObject.transform.position = new Vector3(0, 0, 46);
            var visual = Place("IronGate", gateObject.transform.position, gateObject.transform);
            // The stationary full-width blocker remains until the lifting animation has finished.
            foreach (var collider in visual.GetComponentsInChildren<Collider>()) collider.enabled = false;
            var barrier = gateObject.GetComponent<BoxCollider>(); barrier.size = new Vector3(4, 3.6f, .35f); barrier.center = Vector3.up * 1.8f;
            var obstacle = gateObject.GetComponent<NavMeshObstacle>(); obstacle.shape = NavMeshObstacleShape.Box;
            obstacle.center = barrier.center; obstacle.size = barrier.size; obstacle.carving = true; obstacle.carveOnlyStationary = false;
            var gate = gateObject.GetComponent<StageGate>(); Assign(gate, "visual", visual.transform); Assign(gate, "barrier", barrier); Assign(gate, "obstacle", obstacle); Assign(stage, "gate", gate);
            var handle = new GameObject("GateInteraction", typeof(StageGateInteraction)); handle.transform.position = new Vector3(0, 0, 45.5f);
            Assign(handle.GetComponent<StageGateInteraction>(), "stage", stage);
            var key = new GameObject("ForsakenGateKey", typeof(StageKey)); key.transform.position = new Vector3(28, 0, 42);
            Part(key.transform, "KeyShaft", new Vector3(0, 1, 0), new Vector3(.12f, .12f, .7f), "Iron");
            Part(key.transform, "KeyBow", new Vector3(0, 1, -.4f), new Vector3(.4f, .12f, .3f), "MagicalBlue");
            Part(key.transform, "KeyTooth", new Vector3(.13f, 1, .25f), new Vector3(.25f, .12f, .12f), "Iron");
            Part(key.transform, "KeyMarker", new Vector3(0, .04f, 0), new Vector3(.9f, .04f, .9f), "MagicalBlue");
            Assign(key.GetComponent<StageKey>(), "stage", stage); Assign(stage, "key", key);
            var interaction = player.gameObject.AddComponent<StageInteraction>(); AssignArray(interaction, "targets", new UnityEngine.Object[] { handle.GetComponent<StageGateInteraction>(), key.GetComponent<StageKey>() });
            MakeZone("HallArrival", new Vector3(0, 1, 28), new Vector3(19, 2, 3), stage, false);
            MakeZone("StageExit", new Vector3(0, 1, 58), new Vector3(3.5f, 2, 2), stage, true);
            var hud = new GameObject("Stage01HUD", typeof(Stage01HUD)).GetComponent<Stage01HUD>(); Assign(hud, "stage", stage);
            BakeNavigation(gateObject);
            foreach (var renderer in geometry.GetComponentsInChildren<Renderer>()) GameObjectUtility.SetStaticEditorFlags(renderer.gameObject, StaticEditorFlags.BatchingStatic);
            LinkPlayerPrefab(playerObject);
            RpgStageSetup.ConfigureScene();
            MemoryStageSetup.ConfigureScene();
            EditorSceneManager.SaveScene(scene, ScenePath); AssetDatabase.SaveAssets();
            var buildScenes = EditorBuildSettings.scenes.Where(s => s.path != ScenePath).ToList();
            foreach (var item in buildScenes) if (item.path == Stage01SceneMigration.LegacyPath) item.enabled = false;
            buildScenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true)); EditorBuildSettings.scenes = buildScenes.ToArray();
            Debug.Log("HOLLOW_STAGE01_GENERATED: connected stage, three Skeletons, key, gate, checkpoints, UI and NavMesh saved.");
        }
        private static void BakeNavigation(GameObject gate)
        {
            var sources = new List<NavMeshBuildSource>();
            foreach (var collider in UnityEngine.Object.FindObjectsByType<BoxCollider>())
            {
                if (!collider.enabled || collider.isTrigger || collider.gameObject == gate || collider.GetComponentInParent<Health>() != null) continue;
                sources.Add(new NavMeshBuildSource { shape = NavMeshBuildSourceShape.Box, transform = collider.transform.localToWorldMatrix * Matrix4x4.Translate(collider.center), size = collider.size, area = 0 });
            }
            var settings = NavMesh.GetSettingsByIndex(0); settings.agentRadius = .5f; settings.agentHeight = 1.8f; settings.agentClimb = .15f;
            settings.overrideVoxelSize = true; settings.voxelSize = .05f;
            var data = NavMeshBuilder.BuildNavMeshData(settings, sources, new Bounds(new Vector3(12, 2, 30), new Vector3(52, 12, 70)), Vector3.zero, Quaternion.identity);
            if (data == null) throw new InvalidOperationException("Stage NavMesh bake failed.");
            Directory.CreateDirectory(Path.GetDirectoryName(NavPath)); AssetDatabase.Refresh();
            string path = AssetDatabase.GenerateUniqueAssetPath(NavPath); AssetDatabase.CreateAsset(data, path);
            Assign(new GameObject("StageNavigation", typeof(EncounterNavigation)).GetComponent<EncounterNavigation>(), "data", data);
        }
        private static void LinkPlayerPrefab(GameObject player)
        {
            if (PrefabUtility.IsPartOfPrefabInstance(player)) return;
            PrefabUtility.ConvertToPrefabInstance(player, AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Player/Ethan.prefab"),
                new ConvertToPrefabInstanceSettings { objectMatchMode = ObjectMatchMode.ByHierarchy, componentsNotMatchedBecomesOverride = true,
                    gameObjectsNotMatchedBecomesOverride = true, recordPropertyOverridesOfMatches = true }, InteractionMode.AutomatedAction);
        }
        public static void LinkGeneratedPlayerPrefab()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Development batch repair only.");
            var scene = EditorSceneManager.OpenScene(ScenePath);
            var player = UnityEngine.Object.FindAnyObjectByType<PlayerCombat>();
            LinkPlayerPrefab(player.gameObject); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
            Debug.Log("HOLLOW_STAGE01_PREFAB_LINKED: existing Ethan prefab connection restored with scene overrides.");
        }
        private static Checkpoint MakeCheckpoint(string name, Vector3 position)
        {
            var obj = new GameObject(name, typeof(BoxCollider), typeof(Checkpoint)); obj.transform.position = position;
            var trigger = obj.GetComponent<BoxCollider>(); trigger.isTrigger = true; trigger.center = Vector3.up; trigger.size = new Vector3(2, 2, 2);
            Part(obj.transform, "CheckpointRune", Vector3.up * .01f, new Vector3(1.5f, .02f, 1.5f), "MagicalBlue"); return obj.GetComponent<Checkpoint>();
        }
        private static void MakeZone(string name, Vector3 position, Vector3 size, Stage01Progress stage, bool exit)
        {
            var obj = new GameObject(name, typeof(BoxCollider), typeof(StageZone)); obj.transform.position = position;
            var trigger = obj.GetComponent<BoxCollider>(); trigger.isTrigger = true; trigger.size = size;
            Assign(obj.GetComponent<StageZone>(), "stage", stage); var serialized = new SerializedObject(obj.GetComponent<StageZone>());
            serialized.FindProperty("exit").boolValue = exit; serialized.ApplyModifiedPropertiesWithoutUndo();
        }
        private static GameObject Place(string name, Vector3 position, Transform parent, float yaw = 0)
        {
            var obj = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(DungeonPrototypeGenerator.PrefabRoot + "/" + name + ".prefab"));
            obj.transform.SetParent(parent); obj.transform.SetPositionAndRotation(position, Quaternion.Euler(0, yaw, 0)); return obj;
        }
        private static void Part(Transform parent, string name, Vector3 position, Vector3 size, string material)
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Cube); obj.name = name; obj.transform.SetParent(parent, false); obj.transform.localPosition = position; obj.transform.localScale = size;
            obj.GetComponent<Renderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(DungeonPrototypeGenerator.MaterialRoot + "/" + material + ".mat"); UnityEngine.Object.DestroyImmediate(obj.GetComponent<Collider>());
        }
        private static void Assign(UnityEngine.Object obj, string field, UnityEngine.Object value)
        {
            var serialized = new SerializedObject(obj); serialized.FindProperty(field).objectReferenceValue = value; serialized.ApplyModifiedPropertiesWithoutUndo(); PrefabUtility.RecordPrefabInstancePropertyModifications(obj);
        }
        private static void AssignArray(UnityEngine.Object obj, string field, UnityEngine.Object[] values)
        {
            var serialized = new SerializedObject(obj); var array = serialized.FindProperty(field); array.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = values[i]; serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}

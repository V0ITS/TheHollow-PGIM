using System;
using System.Collections.Generic;
using System.IO;
using TheHollowBelow.AI;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Player;
using TheHollowBelow.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

namespace TheHollowBelow.Editor
{
    public static class EnemyCombatTestGenerator
    {
        public const string ScenePath = "Assets/_Project/Scenes/EnemyCombatTest.unity";
        public const string Root = "Assets/_Project/Prefabs/Enemies";
        public const string InputPath = "Assets/_Project/Settings/HollowInputActions.inputactions";

        [MenuItem("Tools/The Hollow Below/Generate Enemy Combat Test")]
        public static void Generate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Generate in Edit Mode.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            AddParryBinding();
            if (File.Exists(ScenePath)) { Debug.Log("HOLLOW_ENEMY_PRESERVED: existing scene retained."); return; }
            if (!File.Exists(CombatTestSceneGenerator.ScenePath)) throw new InvalidOperationException("Generate CombatTest first.");
            Directory.CreateDirectory(Root); AssetDatabase.Refresh();
            // Copy scene contents with Save As; never save modifications back to CombatTest.
            var scene = EditorSceneManager.OpenScene(CombatTestSceneGenerator.ScenePath);
            EditorSceneManager.SaveScene(scene, ScenePath);
            var player = UnityEngine.Object.FindAnyObjectByType<PlayerCombat>();
            player.gameObject.AddComponent<ParrySystem>();
            // Separate parry indicator avoids competing with Phase 4 body flash property blocks.
            var indicator = Part(player.transform, "ParryGuard", new Vector3(0, 1.2f, 0.5f), new Vector3(0.5f, 0.06f, 0.08f), "Iron");
            var playerFeedback = player.gameObject.AddComponent<EncounterFeedback>(); Assign(playerFeedback, "visual", indicator.transform);
            var dummy = UnityEngine.Object.FindAnyObjectByType<TrainingDummy>(); dummy.transform.position = new Vector3(-7, 0, -5);
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube); wall.name = "LineOfSightWall";
            wall.transform.position = new Vector3(-3, 1.8f, 2); wall.transform.localScale = new Vector3(0.5f, 3.6f, 5);
            wall.GetComponent<Renderer>().sharedMaterial = Material("DarkStone");
            var projectile = CreateProjectile();
            var enemies = new EnemyBrain[3];
            Vector3[] positions = { new Vector3(0, 0.05f, 6), new Vector3(7, 0.05f, 4), new Vector3(-6, 0.05f, 7) };
            for (int i = 0; i < enemies.Length; i++)
            {
                var prefab = CreateEnemy((EnemyKind)i, projectile);
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                instance.transform.position = positions[i]; enemies[i] = instance.GetComponent<EnemyBrain>();
                Assign(enemies[i], "target", player.GetComponent<Health>());
                instance.SetActive(i == 0);
            }
            var hud = UnityEngine.Object.FindAnyObjectByType<CombatHUD>().gameObject.AddComponent<EnemyEncounterHUD>();
            Assign(hud, "player", player);
            var serialized = new SerializedObject(hud); var array = serialized.FindProperty("enemies"); array.arraySize = 3;
            for (int i = 0; i < 3; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = enemies[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
            BuildNavigation();
            EditorSceneManager.SaveScene(scene, ScenePath); AssetDatabase.SaveAssets();
            Debug.Log("HOLLOW_ENEMY_GENERATED: three enemy prefabs, projectile, baked navigation, parry and encounter selector.");
        }
        private static void AddParryBinding()
        {
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputPath);
            var map = asset.FindActionMap("Gameplay", true);
            var action = map.FindAction("Parry"); bool changed = false;
            if (action == null) { action = map.AddAction("Parry", InputActionType.Button); changed = true; }
            foreach (var pair in new[] { ("<Keyboard>/f", "KeyboardMouse"), ("<Gamepad>/leftShoulder", "Gamepad") })
            {
                bool exists = false;
                foreach (var binding in action.bindings) if (binding.path == pair.Item1) exists = true;
                if (!exists) { action.AddBinding(pair.Item1, groups: pair.Item2); changed = true; }
            }
            if (changed) { File.WriteAllText(InputPath, asset.ToJson()); AssetDatabase.ImportAsset(InputPath); }
        }
        private static MagicProjectile CreateProjectile()
        {
            string path = Root + "/WispProjectile.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing.GetComponent<MagicProjectile>();
            var obj = new GameObject("WispProjectile"); obj.AddComponent<MagicProjectile>();
            Part(obj.transform, "MagicCore", Vector3.zero, Vector3.one * 0.3f, "MagicalBlue", PrimitiveType.Sphere);
            var result = PrefabUtility.SaveAsPrefabAsset(obj, path); UnityEngine.Object.DestroyImmediate(obj);
            return result.GetComponent<MagicProjectile>();
        }
        private static GameObject CreateEnemy(EnemyKind kind, MagicProjectile projectile)
        {
            string path = Root + "/" + kind + ".prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path); if (existing != null) return existing;
            var root = new GameObject(kind.ToString());
            var health = root.AddComponent<Health>(); Set(health, "maxHP", kind == EnemyKind.LostSkeleton ? 40 : kind == EnemyKind.MireCrawler ? 30 : 25);
            Set(health, "defense", kind == EnemyKind.LostSkeleton ? 2 : kind == EnemyKind.MireCrawler ? 1 : 0);
            var collider = root.AddComponent<CapsuleCollider>(); collider.radius = 0.35f; collider.height = 1.6f; collider.center = Vector3.up * 0.8f;
            var agent = root.AddComponent<NavMeshAgent>(); agent.radius = 0.4f; agent.height = 1.8f; agent.baseOffset = 0;
            root.AddComponent<StaggerSystem>(); var brain = root.AddComponent<EnemyBrain>(); Set(brain, "kind", (int)kind);
            Set(brain, "attackPower", kind == EnemyKind.LostSkeleton ? 12 : kind == EnemyKind.MireCrawler ? 9 : 8);
            Set(brain, "detectionRadius", kind == EnemyKind.LostSkeleton ? 8f : kind == EnemyKind.MireCrawler ? 7f : 10f);
            Set(brain, "attackRange", kind == EnemyKind.LostSkeleton ? 1.8f : kind == EnemyKind.MireCrawler ? 2f : 5f);
            Set(brain, "speed", kind == EnemyKind.MireCrawler ? 3.8f : 2.5f);
            Set(brain, "windup", kind == EnemyKind.MireCrawler ? 0.5f : kind == EnemyKind.ArcaneWisp ? 0.9f : 0.65f);
            Assign(brain, "projectilePrefab", projectile);
            var visual = new GameObject("Visual").transform; visual.SetParent(root.transform, false);
            if (kind == EnemyKind.LostSkeleton)
            {
                Part(visual, "Skull", new Vector3(0, 1.5f, 0), Vector3.one * 0.4f, "AgedStone");
                Part(visual, "Spine", new Vector3(0, 0.95f, 0), new Vector3(0.15f, 0.7f, 0.15f), "AgedStone");
                for (int i = 0; i < 3; i++) Part(visual, "Rib", new Vector3(0, 0.9f + i * 0.15f, 0), new Vector3(0.6f, 0.07f, 0.2f), "AgedStone");
                Part(visual, "Sword", new Vector3(0.5f, 0.8f, 0.4f), new Vector3(0.07f, 0.08f, 1), "Iron");
                for (int sign = -1; sign <= 1; sign += 2) Part(visual, "Leg", new Vector3(sign * 0.18f, 0.35f, 0), new Vector3(0.12f, 0.7f, 0.12f), "AgedStone");
            }
            else if (kind == EnemyKind.MireCrawler)
            {
                Part(visual, "Carapace", new Vector3(0, 0.5f, 0), new Vector3(0.8f, 0.5f, 1), "OldWood", PrimitiveType.Sphere);
                for (int x = -1; x <= 1; x += 2) for (int z = -1; z <= 1; z += 2)
                    Part(visual, "Claw", new Vector3(x * 0.45f, 0.25f, z * 0.35f), new Vector3(0.15f, 0.4f, 0.5f), "Iron");
            }
            else
            {
                Part(visual, "FloatingCore", Vector3.up, Vector3.one * 0.65f, "MagicalBlue", PrimitiveType.Sphere);
                Part(visual, "Rune", new Vector3(0, 1, -0.4f), new Vector3(0.1f, 0.7f, 0.08f), "AgedStone");
            }
            var feedback = root.AddComponent<EncounterFeedback>(); Assign(feedback, "visual", visual);
            var result = PrefabUtility.SaveAsPrefabAsset(root, path); UnityEngine.Object.DestroyImmediate(root); return result;
        }
        private static void BuildNavigation()
        {
            string path = Root + "/EnemyCombatNavMeshClearance.asset";
            var data = AssetDatabase.LoadAssetAtPath<NavMeshData>(path);
            if (data == null)
            {
                var sources = new List<NavMeshBuildSource>();
                foreach (var collider in UnityEngine.Object.FindObjectsByType<BoxCollider>())
                {
                    if (collider.isTrigger || collider.GetComponentInParent<Health>() != null) continue;
                    sources.Add(new NavMeshBuildSource { shape = NavMeshBuildSourceShape.Box,
                        transform = collider.transform.localToWorldMatrix * Matrix4x4.Translate(collider.center), size = collider.size, area = 0 });
                }
                var settings = NavMesh.GetSettingsByIndex(0); settings.agentRadius = 0.5f; settings.agentHeight = 1.8f;
                settings.agentClimb = 0.15f;
                settings.overrideVoxelSize = true; settings.voxelSize = 0.05f;
                data = NavMeshBuilder.BuildNavMeshData(settings, sources, new Bounds(new Vector3(2, 2, 2), new Vector3(30, 12, 30)), Vector3.zero, Quaternion.identity);
                if (data == null) throw new InvalidOperationException("NavMesh build failed.");
                AssetDatabase.CreateAsset(data, path);
            }
            var navigation = UnityEngine.Object.FindAnyObjectByType<EncounterNavigation>();
            if (navigation == null) navigation = new GameObject("EncounterNavigation", typeof(EncounterNavigation)).GetComponent<EncounterNavigation>();
            Assign(navigation, "data", data);
        }
        public static void RepairGeneratedNavigation()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Internal batch repair only; use a new output path for authored scene revisions.");
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Edit Mode required.");
            var scene = EditorSceneManager.OpenScene(ScenePath);
            BuildNavigation(); EditorSceneManager.SaveScene(scene, ScenePath); AssetDatabase.SaveAssets();
            Debug.Log("HOLLOW_NAVIGATION_REPAIRED: precise bake assigned; scene geometry preserved.");
        }
        private static Material Material(string name) => AssetDatabase.LoadAssetAtPath<Material>(DungeonPrototypeGenerator.MaterialRoot + "/" + name + ".mat");
        private static GameObject Part(Transform parent, string name, Vector3 position, Vector3 size, string material, PrimitiveType type = PrimitiveType.Cube)
        {
            var obj = GameObject.CreatePrimitive(type); obj.name = name; obj.transform.SetParent(parent, false);
            obj.transform.localPosition = position; obj.transform.localScale = size; obj.GetComponent<Renderer>().sharedMaterial = Material(material);
            UnityEngine.Object.DestroyImmediate(obj.GetComponent<Collider>()); return obj;
        }
        private static void Assign(UnityEngine.Object component, string field, UnityEngine.Object value)
        {
            var serialized = new SerializedObject(component); serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo(); PrefabUtility.RecordPrefabInstancePropertyModifications(component);
        }
        private static void Set(UnityEngine.Object component, string field, int value)
        { var serialized = new SerializedObject(component); serialized.FindProperty(field).intValue = value; serialized.ApplyModifiedPropertiesWithoutUndo(); }
        private static void Set(UnityEngine.Object component, string field, float value)
        { var serialized = new SerializedObject(component); serialized.FindProperty(field).floatValue = value; serialized.ApplyModifiedPropertiesWithoutUndo(); }
    }
}

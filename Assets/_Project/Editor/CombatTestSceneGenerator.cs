using System;
using System.IO;
using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using TheHollowBelow.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace TheHollowBelow.Editor
{
    public static class CombatTestSceneGenerator
    {
        public const string ScenePath = "Assets/_Project/Scenes/CombatTest.unity";
        public const string DummyPath = "Assets/_Project/Prefabs/Combat/TrainingDummy.prefab";
        [MenuItem("Tools/The Hollow Below/Generate Combat Test")]
        public static void Generate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Generate in Edit Mode.");
            if (File.Exists(ScenePath)) { Debug.Log("HOLLOW_COMBAT_PRESERVED: existing scene retained."); return; }
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var ethan = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Player/Ethan.prefab");
            if (ethan == null || AssetDatabase.LoadAssetAtPath<GameObject>(DungeonPrototypeGenerator.PrefabRoot + "/StoneFloor.prefab") == null)
                throw new InvalidOperationException("Phase 2 player and Phase 3 dungeon modules are required.");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var hall = new GameObject("CombatHall_24x24").transform;
            for (int x = -2; x <= 3; x++) for (int z = -2; z <= 3; z++)
            {
                Place("StoneFloor", new Vector3(x * 4, 0, z * 4), hall);
                if (x == -2) Place("StoneWallLow", new Vector3(-10, 0, z * 4), hall, 90);
                if (x == 3) Place("StoneWall", new Vector3(14, 0, z * 4), hall, 90);
                if (z == -2) Place("StoneWallLow", new Vector3(x * 4, 0, -10), hall);
                if (z == 3) Place("StoneWall", new Vector3(x * 4, 0, 14), hall);
            }
            foreach (var position in new[] { new Vector3(-6, 0, 8), new Vector3(10, 0, 8), new Vector3(10, 0, -6) })
                Place("StonePillar", position, hall);
            Place("WallTorch", new Vector3(-5, 1.6f, 13.7f), hall);
            Place("WallTorch", new Vector3(9, 1.6f, 13.7f), hall);
            var light = new GameObject("Cool Fill", typeof(Light)).GetComponent<Light>();
            light.type = LightType.Directional; light.intensity = 1.1f; light.color = new Color(0.64f, 0.76f, 1);
            light.shadows = LightShadows.Soft; light.transform.rotation = Quaternion.Euler(55, -25, 0);
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.32f, 0.38f, 0.49f);
            RenderSettings.fog = false;

            var checkpoint = new GameObject("EntranceCheckpoint", typeof(BoxCollider), typeof(Checkpoint));
            checkpoint.transform.position = new Vector3(0, 0.05f, -4);
            var trigger = checkpoint.GetComponent<BoxCollider>(); trigger.isTrigger = true;
            trigger.center = Vector3.up; trigger.size = new Vector3(2, 2, 2);
            var marker = Primitive(checkpoint.transform, "CheckpointRune", new Vector3(0, 0.01f, 0), new Vector3(1.5f, 0.02f, 1.5f), "MagicalBlue", false);

            var player = (GameObject)PrefabUtility.InstantiatePrefab(ethan);
            player.transform.position = checkpoint.transform.position;
            var health = player.AddComponent<Health>(); SetInt(health, "defense", 5);
            player.AddComponent<PlayerStats>(); var combat = player.AddComponent<PlayerCombat>();
            var respawn = player.AddComponent<PlayerRespawn>(); Assign(respawn, "activeCheckpoint", checkpoint.GetComponent<Checkpoint>());
            var swing = new GameObject("SwordSwing", typeof(LineRenderer)).GetComponent<LineRenderer>();
            swing.transform.SetParent(player.transform, false); swing.useWorldSpace = true; swing.enabled = false;
            swing.sharedMaterial = Material("MagicalBlue"); swing.shadowCastingMode = ShadowCastingMode.Off; swing.receiveShadows = false;
            var feedback = player.AddComponent<CombatFeedback>(); Assign(feedback, "swing", swing);
            Primitive(player.transform, "PracticeSword", new Vector3(0.55f, 0.95f, 0.45f), new Vector3(0.07f, 0.07f, 0.9f), "Iron", false);

            var dummyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(DummyPath);
            if (dummyPrefab == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(DummyPath)); AssetDatabase.Refresh();
                var root = new GameObject("TrainingDummy");
                Primitive(root.transform, "Post", new Vector3(0, 0.9f, 0), new Vector3(0.5f, 1.8f, 0.5f), "OldWood", true);
                Primitive(root.transform, "Target", new Vector3(0, 1.3f, 0), new Vector3(1.1f, 0.65f, 0.6f), "AgedStone", true);
                var dummyHealth = root.AddComponent<Health>(); SetInt(dummyHealth, "maxHP", 150); SetInt(dummyHealth, "defense", 2);
                root.AddComponent<TrainingDummy>(); root.AddComponent<CombatFeedback>();
                dummyPrefab = PrefabUtility.SaveAsPrefabAsset(root, DummyPath); UnityEngine.Object.DestroyImmediate(root);
            }
            var dummy = (GameObject)PrefabUtility.InstantiatePrefab(dummyPrefab); dummy.transform.position = new Vector3(0, 0, 0);
            var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)); cameraObject.tag = "MainCamera";
            var camera = cameraObject.GetComponent<Camera>(); camera.orthographic = true; camera.orthographicSize = 9;
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(0.025f, 0.03f, 0.045f);
            camera.GetUniversalAdditionalCameraData();
            var follow = cameraObject.AddComponent<IsometricCameraFollow>(); Assign(follow, "target", player.transform);
            Assign(player.GetComponent<PlayerController>(), "movementCamera", camera.transform); follow.SnapToTarget();
            var hud = new GameObject("CombatHUD", typeof(CombatHUD)).GetComponent<CombatHUD>();
            Assign(hud, "player", combat); Assign(hud, "dummy", dummy.GetComponent<TrainingDummy>());
            foreach (var renderer in hall.GetComponentsInChildren<Renderer>()) GameObjectUtility.SetStaticEditorFlags(renderer.gameObject, StaticEditorFlags.BatchingStatic);
            EditorSceneManager.SaveScene(scene, ScenePath); AssetDatabase.SaveAssets();
            Debug.Log("HOLLOW_COMBAT_GENERATED: hall, Ethan, dummy, checkpoint, camera and HUD saved.");
        }
        private static Material Material(string name) => AssetDatabase.LoadAssetAtPath<Material>(DungeonPrototypeGenerator.MaterialRoot + "/" + name + ".mat");
        private static GameObject Primitive(Transform parent, string name, Vector3 position, Vector3 scale, string material, bool collision)
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Cube); obj.name = name; obj.transform.SetParent(parent, false);
            obj.transform.localPosition = position; obj.transform.localScale = scale; obj.GetComponent<Renderer>().sharedMaterial = Material(material);
            if (!collision) UnityEngine.Object.DestroyImmediate(obj.GetComponent<Collider>()); return obj;
        }
        private static void Place(string name, Vector3 position, Transform parent, float yaw = 0)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(DungeonPrototypeGenerator.PrefabRoot + "/" + name + ".prefab");
            var obj = (GameObject)PrefabUtility.InstantiatePrefab(prefab); obj.transform.SetParent(parent); obj.transform.SetPositionAndRotation(position, Quaternion.Euler(0, yaw, 0));
        }
        private static void Assign(UnityEngine.Object component, string field, UnityEngine.Object value)
        {
            var serialized = new SerializedObject(component); serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo(); PrefabUtility.RecordPrefabInstancePropertyModifications(component);
        }
        private static void SetInt(UnityEngine.Object component, string field, int value)
        {
            var serialized = new SerializedObject(component); serialized.FindProperty(field).intValue = value; serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}

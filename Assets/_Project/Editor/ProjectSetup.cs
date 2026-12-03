using System;
using System.IO;
using TheHollowBelow.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace TheHollowBelow.Editor
{
    public static class ProjectSetup
    {
        private const string Root = "Assets/_Project";
        private const string ScenePath = Root + "/Scenes/Phase01_SetupDiagnostics.unity";
        private const string InputPath = Root + "/Settings/HollowInputActions.inputactions";
        private const string PipelinePath = Root + "/Settings/HollowURP.asset";

        [MenuItem("The Hollow Below/Setup/Create Initial Project Assets")]
        public static void CreateInitialAssets()
        {
            // Never replace an existing scene or assets: later iterations own their changes.
            string[] folders =
            {
                "Materials", "Prefabs/Dungeon", "Scenes", "Scripts/Core", "Settings", "Editor"
            };
            foreach (string folder in folders) Directory.CreateDirectory(Root + "/" + folder);
            AssetDatabase.Refresh();

            ConfigurePipeline();
            CreateInput();
            PlayerSettings.companyName = "The Hollow Below";
            PlayerSettings.productName = "THE HOLLOW BELOW";
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.colorSpace = ColorSpace.Linear;

            var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
            var inputHandling = settings.FindProperty("activeInputHandler");
            if (inputHandling == null) throw new InvalidOperationException("activeInputHandler tidak ditemukan.");
            inputHandling.intValue = 1; // Input System package only.
            settings.ApplyModifiedPropertiesWithoutUndo();

            if (!File.Exists(ScenePath)) CreateScene();
            if (EditorBuildSettings.scenes.Length == 0)
                EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("HOLLOW_SETUP_OK: URP, input bindings, dan scene awal tersedia.");
        }

        private static void ConfigurePipeline()
        {
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            if (pipeline == null)
            {
                const string rendererPath = Root + "/Settings/HollowRenderer.asset";
                var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
                if (renderer == null)
                {
                    renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                    AssetDatabase.CreateAsset(renderer, rendererPath);
                }
                pipeline = UniversalRenderPipelineAsset.Create(renderer);
                pipeline.name = "HollowURP";
                pipeline.supportsHDR = true;
                pipeline.msaaSampleCount = 2;
                pipeline.shadowDistance = 40;
                AssetDatabase.CreateAsset(pipeline, PipelinePath);
            }
            GraphicsSettings.defaultRenderPipeline = pipeline;
            QualitySettings.renderPipeline = pipeline;
        }

        private static void CreateInput()
        {
            if (File.Exists(InputPath)) return;
            var asset = ScriptableObject.CreateInstance<InputActionAsset>();
            asset.name = "HollowInputActions";
            var gameplay = asset.AddActionMap("Gameplay");
            var move = gameplay.AddAction("Move", InputActionType.Value, expectedControlLayout: "Vector2");
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
            gameplay.AddAction("BasicAttack", InputActionType.Button, "<Mouse>/leftButton");
            gameplay.AddAction("SpecialAttack", InputActionType.Button, "<Mouse>/rightButton");
            gameplay.AddAction("Dodge", InputActionType.Button, "<Keyboard>/space");
            gameplay.AddAction("Interact", InputActionType.Button, "<Keyboard>/e");
            gameplay.AddAction("UsePotion", InputActionType.Button, "<Keyboard>/q");
            var ui = asset.AddActionMap("UI");
            ui.AddAction("Inventory", InputActionType.Button, "<Keyboard>/tab");
            ui.AddAction("Pause", InputActionType.Button, "<Keyboard>/escape");
            File.WriteAllText(InputPath, asset.ToJson());
            UnityEngine.Object.DestroyImmediate(asset);
            AssetDatabase.ImportAsset(InputPath);
        }

        private static Material CreateMaterial(string name, Color color)
        {
            string path = Root + "/Materials/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) throw new InvalidOperationException("URP Lit shader belum tersedia.");
            material = new Material(shader) { name = name };
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", 0.15f);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static GameObject Block(string name, Vector3 position, Vector3 scale, Material material)
        {
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = name;
            block.transform.position = position;
            block.transform.localScale = scale;
            block.GetComponent<Renderer>().sharedMaterial = material;
            return block;
        }

        private static void CreateScene()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var stone = CreateMaterial("GreyboxStone", new Color(0.22f, 0.26f, 0.29f));
            var floor = CreateMaterial("GreyboxFloor", new Color(0.32f, 0.35f, 0.36f));
            var cloth = CreateMaterial("EthanPlaceholder", new Color(0.55f, 0.32f, 0.13f));
            const string tilePath = Root + "/Prefabs/Dungeon/GreyboxFloor.prefab";
            var tile = AssetDatabase.LoadAssetAtPath<GameObject>(tilePath);
            if (tile == null)
            {
                var source = Block("GreyboxFloor", Vector3.zero, new Vector3(4, 0.5f, 4), floor);
                tile = PrefabUtility.SaveAsPrefabAsset(source, tilePath);
                UnityEngine.Object.DestroyImmediate(source);
            }
            var room = new GameObject("GreyboxRoom");
            for (int x = -1; x <= 1; x++)
                for (int z = -1; z <= 1; z++)
                {
                    var instance = (GameObject)PrefabUtility.InstantiatePrefab(tile);
                    instance.transform.SetParent(room.transform);
                    instance.transform.position = new Vector3(x * 4, -0.25f, z * 4);
                }
            Block("NorthWall", new Vector3(0, 1.5f, 6), new Vector3(12, 3, 0.5f), stone).transform.SetParent(room.transform);
            Block("WestWall", new Vector3(-6, 1.5f, 0), new Vector3(0.5f, 3, 12), stone).transform.SetParent(room.transform);
            var ethan = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            ethan.name = "Ethan_Placeholder_Static";
            ethan.transform.position = Vector3.up;
            ethan.GetComponent<Renderer>().sharedMaterial = cloth;

            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
            camera.tag = "MainCamera";
            camera.transform.position = new Vector3(12, 15, -12);
            camera.transform.LookAt(Vector3.zero);
            camera.orthographic = true;
            camera.orthographicSize = 10;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.025f, 0.035f, 0.05f);
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = false;
            var light = new GameObject("Dungeon Key Light", typeof(Light)).GetComponent<Light>();
            light.type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(50, -30, 0);
            light.color = new Color(0.8f, 0.87f, 1);
            light.intensity = 1.5f;
            light.shadows = LightShadows.Soft;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.25f, 0.3f, 0.38f);

            var probe = new GameObject("SetupDiagnostics", typeof(SetupInputProbe)).GetComponent<SetupInputProbe>();
            var serialized = new SerializedObject(probe);
            serialized.FindProperty("inputActions").objectReferenceValue = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputPath);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        public static void ValidateSetup()
        {
            var pipeline = GraphicsSettings.defaultRenderPipeline as UniversalRenderPipelineAsset;
            if (pipeline == null)
                throw new InvalidOperationException("The default render pipeline must be URP.");
            var pipelineSettings = new SerializedObject(pipeline);
            var renderers = pipelineSettings.FindProperty("m_RendererDataList");
            var rendererIndex = pipelineSettings.FindProperty("m_DefaultRendererIndex");
            if (renderers == null || rendererIndex == null || rendererIndex.intValue < 0 ||
                rendererIndex.intValue >= renderers.arraySize ||
                renderers.GetArrayElementAtIndex(rendererIndex.intValue).objectReferenceValue == null)
                throw new InvalidOperationException("The default URP renderer reference is missing.");
            var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
            var inputHandling = settings.FindProperty("activeInputHandler");
            if (inputHandling == null || inputHandling.intValue != 1)
                throw new InvalidOperationException("Active Input Handling must be Input System Package (New).");
            if (PlayerSettings.colorSpace != ColorSpace.Linear)
                throw new InvalidOperationException("The project must use Linear color space.");
            var input = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputPath);
            if (input == null) throw new InvalidOperationException("Input asset tidak ditemukan.");
            string[] actions = { "Gameplay/Move", "Gameplay/BasicAttack", "Gameplay/SpecialAttack", "Gameplay/Dodge", "Gameplay/Interact", "Gameplay/UsePotion", "UI/Inventory", "UI/Pause" };
            foreach (string name in actions)
            {
                var action = input.FindAction(name, true);
                if (action.bindings.Count == 0) throw new InvalidOperationException(name + " tidak memiliki binding.");
            }
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene(ScenePath);
            foreach (var root in scene.GetRootGameObjects())
                foreach (var child in root.GetComponentsInChildren<Transform>(true))
                    if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject) > 0)
                        throw new InvalidOperationException($"Missing script on {child.name}.");
            var probe = UnityEngine.Object.FindAnyObjectByType<SetupInputProbe>();
            if (Camera.main == null || probe == null) throw new InvalidOperationException("Scene setup tidak lengkap.");
            var reference = new SerializedObject(probe).FindProperty("inputActions").objectReferenceValue;
            if (reference != input) throw new InvalidOperationException("Referensi input probe salah.");
            Debug.Log("HOLLOW_VALIDATION_OK: pipeline, scene, delapan input actions, dan referensi Inspector valid.");
        }
    }
}

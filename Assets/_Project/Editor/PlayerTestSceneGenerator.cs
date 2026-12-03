using System;
using System.IO;
using System.Linq;
using TheHollowBelow.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace TheHollowBelow.Editor
{
    public static class PlayerTestSceneGenerator
    {
        public const string ScenePath = "Assets/_Project/Scenes/PlayerMovementTest.unity";
        public const string InputPath = "Assets/_Project/Settings/HollowInputActions.inputactions";
        private const string PrefabPath = "Assets/_Project/Prefabs/Player/Ethan.prefab";

        [MenuItem("The Hollow Below/Phase 2/Create Movement Test")]
        public static void Generate()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            ConfigureInput();
            if (File.Exists(ScenePath))
            {
                Debug.Log("Movement test scene already exists; preserved without overwriting.");
                return;
            }
            Directory.CreateDirectory("Assets/_Project/Prefabs/Player");
            AssetDatabase.Refresh();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var stone = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/GreyboxStone.mat");
            var floor = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/GreyboxFloor.mat");
            var cloth = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/EthanPlaceholder.mat");
            if (stone == null || floor == null || cloth == null) throw new InvalidOperationException("Phase 1 materials are required.");
            var accent = Material("MovementAccent", new Color(0.22f, 0.65f, 0.8f));
            var skin = Material("EthanSkin", new Color(0.72f, 0.55f, 0.41f));
            var dark = Material("EthanBoots", new Color(0.08f, 0.1f, 0.14f));
            var room = new GameObject("MovementTestGeometry").transform;
            Block("RoomFloor", new Vector3(0, -0.25f, 0), new Vector3(20, 0.5f, 20), floor, room);
            Block("SouthWall", new Vector3(0, 1, -10), new Vector3(20.5f, 2, 0.5f), stone, room);
            Block("WestWall", new Vector3(-10, 1, 0), new Vector3(0.5f, 2, 20), stone, room);
            Block("EastWall", new Vector3(10, 1, 0), new Vector3(0.5f, 2, 20), stone, room);
            Block("NorthWallLeft", new Vector3(-5.75f, 1, 10), new Vector3(8.5f, 2, 0.5f), stone, room);
            Block("NorthWallRight", new Vector3(5.75f, 1, 10), new Vector3(8.5f, 2, 0.5f), stone, room);
            Block("CorridorFloor", new Vector3(0, -0.25f, 14), new Vector3(3, 0.5f, 8.5f), floor, room);
            Block("CorridorWest", new Vector3(-1.75f, 1, 14), new Vector3(0.5f, 2, 8.5f), stone, room);
            Block("CorridorEast", new Vector3(1.75f, 1, 14), new Vector3(0.5f, 2, 8.5f), stone, room);
            Block("CorridorEnd", new Vector3(0, 1, 18), new Vector3(4, 2, 0.5f), stone, room);
            foreach (var position in new[] { new Vector3(-5, 1.5f, -4), new Vector3(5, 1.5f, -4), new Vector3(-5, 1.5f, 4), new Vector3(5, 1.5f, 4) })
                Block("Pillar", position, new Vector3(1, 3, 1), stone, room);

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (prefab == null)
            {
                var source = new GameObject("Ethan");
                source.SetActive(false);
                var cc = source.AddComponent<CharacterController>();
                cc.height = 1.8f; cc.radius = 0.32f; cc.center = new Vector3(0, 0.9f, 0);
                cc.skinWidth = 0.03f; cc.stepOffset = 0.25f; cc.slopeLimit = 45; cc.minMoveDistance = 0;
                var pi = source.AddComponent<PlayerInput>();
                pi.actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputPath);
                pi.defaultActionMap = "Gameplay";
                pi.defaultControlScheme = "KeyboardMouse";
                pi.notificationBehavior = PlayerNotifications.InvokeCSharpEvents;
                pi.neverAutoSwitchControlSchemes = false;
                source.AddComponent<PlayerInputHandler>();
                source.AddComponent<PlayerController>();
                Visual("Torso", new Vector3(0, 1, 0), new Vector3(0.55f, 0.65f, 0.35f), cloth, source.transform);
                Visual("Head", new Vector3(0, 1.56f, 0), new Vector3(0.36f, 0.42f, 0.34f), skin, source.transform);
                Visual("ForwardMarker", new Vector3(0, 1.53f, 0.23f), new Vector3(0.25f, 0.1f, 0.16f), accent, source.transform);
                foreach (float side in new[] { -1f, 1f })
                {
                    Visual("Leg", new Vector3(side * 0.16f, 0.34f, 0), new Vector3(0.22f, 0.68f, 0.28f), dark, source.transform);
                    Visual("Arm", new Vector3(side * 0.38f, 1, 0), new Vector3(0.18f, 0.6f, 0.24f), cloth, source.transform);
                }
                source.SetActive(true);
                prefab = PrefabUtility.SaveAsPrefabAsset(source, PrefabPath);
                UnityEngine.Object.DestroyImmediate(source);
            }
            var player = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            player.transform.position = new Vector3(0, 0.05f, 0);
            var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true; camera.orthographicSize = 10;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.025f, 0.035f, 0.055f);
            camera.GetUniversalAdditionalCameraData();
            var follow = cameraObject.AddComponent<IsometricCameraFollow>();
            Reference(follow, "target", player.transform);
            Reference(player.GetComponent<PlayerController>(), "movementCamera", camera.transform);
            follow.SnapToTarget();
            var light = new GameObject("Dungeon Key Light", typeof(Light)).GetComponent<Light>();
            light.type = LightType.Directional; light.intensity = 1.6f;
            light.color = new Color(0.8f, 0.88f, 1); light.shadows = LightShadows.Soft;
            light.transform.rotation = Quaternion.Euler(50, -30, 0);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.3f, 0.34f, 0.42f);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("HOLLOW_PHASE2_GENERATED: movement test scene and player prefab saved.");
        }

        private static void ConfigureInput()
        {
            var source = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputPath);
            if (source == null) throw new InvalidOperationException("Existing HollowInputActions is required.");
            var asset = UnityEngine.Object.Instantiate(source);
            asset.name = source.name;
            string before = asset.ToJson();
            var gameplay = asset.FindActionMap("Gameplay", true);
            var ui = asset.FindActionMap("UI", true);
            // Preserve action IDs, paths, and existing bindings. Only add missing definitions.
            foreach (var map in asset.actionMaps)
                foreach (var action in map.actions)
                    for (int i = 0; i < action.bindings.Count; i++)
                        if (string.IsNullOrEmpty(action.bindings[i].groups))
                            action.ChangeBinding(i).WithGroup("KeyboardMouse");
            Bind(gameplay.FindAction("Move", true), "<Gamepad>/leftStick", "Gamepad");
            Bind(Action(gameplay, "Aim", InputActionType.Value, "Vector2"), "<Gamepad>/rightStick", "Gamepad");
            Bind(gameplay.FindAction("BasicAttack", true), "<Gamepad>/rightTrigger", "Gamepad");
            Bind(gameplay.FindAction("SpecialAttack", true), "<Gamepad>/rightShoulder", "Gamepad");
            Bind(gameplay.FindAction("Dodge", true), "<Gamepad>/buttonSouth", "Gamepad");
            Bind(gameplay.FindAction("Interact", true), "<Gamepad>/buttonWest", "Gamepad");
            Bind(gameplay.FindAction("UsePotion", true), "<Gamepad>/buttonNorth", "Gamepad");
            Bind(ui.FindAction("Inventory", true), "<DualShockGamepad>/touchpadButton", "Gamepad");
            Bind(ui.FindAction("Inventory", true), "<Gamepad>/select", "Gamepad");
            Bind(ui.FindAction("Pause", true), "<Gamepad>/start", "Gamepad");
            var navigate = Action(ui, "Navigate", InputActionType.Value, "Vector2");
            Bind(navigate, "<Gamepad>/leftStick", "Gamepad");
            Bind(navigate, "<Gamepad>/dpad", "Gamepad");
            if (!navigate.bindings.Any(b => b.path == "<Keyboard>/upArrow"))
            {
                int compositeIndex = navigate.bindings.Count;
                navigate.AddCompositeBinding("2DVector")
                    .With("Up", "<Keyboard>/upArrow", groups: "KeyboardMouse").With("Down", "<Keyboard>/downArrow", groups: "KeyboardMouse")
                    .With("Left", "<Keyboard>/leftArrow", groups: "KeyboardMouse").With("Right", "<Keyboard>/rightArrow", groups: "KeyboardMouse");
                navigate.ChangeBinding(compositeIndex).WithGroup("KeyboardMouse");
            }
            Bind(Action(ui, "Submit", InputActionType.Button, "Button"), "<Keyboard>/enter", "KeyboardMouse");
            Bind(ui.FindAction("Submit"), "<Gamepad>/buttonSouth", "Gamepad");
            Bind(Action(ui, "Cancel", InputActionType.Button, "Button"), "<Keyboard>/escape", "KeyboardMouse");
            Bind(ui.FindAction("Cancel"), "<Gamepad>/buttonEast", "Gamepad");
            Bind(Action(ui, "Point", InputActionType.PassThrough, "Vector2"), "<Mouse>/position", "KeyboardMouse");
            Bind(Action(ui, "Click", InputActionType.PassThrough, "Button"), "<Mouse>/leftButton", "KeyboardMouse");
            Bind(Action(ui, "Scroll", InputActionType.PassThrough, "Vector2"), "<Mouse>/scroll", "KeyboardMouse");
            if (!asset.controlSchemes.Any(s => s.name == "KeyboardMouse"))
                asset.AddControlScheme("KeyboardMouse").WithRequiredDevice("<Keyboard>").WithOptionalDevice("<Mouse>");
            if (!asset.controlSchemes.Any(s => s.name == "Gamepad"))
                asset.AddControlScheme("Gamepad").WithRequiredDevice("<Gamepad>");
            string after = asset.ToJson();
            if (before != after) { File.WriteAllText(InputPath, after); AssetDatabase.ImportAsset(InputPath); }
            UnityEngine.Object.DestroyImmediate(asset);
        }

        private static InputAction Action(InputActionMap map, string name, InputActionType type, string layout)
            => map.FindAction(name) ?? map.AddAction(name, type, expectedControlLayout: layout);

        private static void Bind(InputAction action, string path, string group)
        {
            if (!action.bindings.Any(b => b.path == path)) action.AddBinding(path, groups: group);
        }

        private static Material Material(string name, Color color)
        {
            string path = "Assets/_Project/Materials/" + name + ".mat";
            var result = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (result != null) return result;
            result = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            result.SetColor("_BaseColor", color); result.SetFloat("_Smoothness", 0.15f);
            AssetDatabase.CreateAsset(result, path);
            return result;
        }

        private static GameObject Block(string name, Vector3 position, Vector3 scale, Material material, Transform parent)
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = name; obj.transform.SetParent(parent, false);
            obj.transform.localPosition = position; obj.transform.localScale = scale;
            obj.GetComponent<Renderer>().sharedMaterial = material;
            return obj;
        }

        private static void Visual(string name, Vector3 position, Vector3 scale, Material material, Transform parent)
        {
            var obj = Block(name, position, scale, material, parent);
            UnityEngine.Object.DestroyImmediate(obj.GetComponent<Collider>());
        }

        private static void Reference(UnityEngine.Object component, string field, UnityEngine.Object value)
        {
            var serialized = new SerializedObject(component);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.RecordPrefabInstancePropertyModifications(component);
        }
    }
}

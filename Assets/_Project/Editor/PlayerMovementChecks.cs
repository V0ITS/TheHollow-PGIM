using System;
using System.Collections;
using System.IO;
using System.Linq;
using TheHollowBelow.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.LowLevel;

namespace TheHollowBelow.Editor
{
    /// <summary>Batch-only integration checks using the real player loop and virtual input devices.</summary>
    public static class PlayerMovementChecks
    {
        private const string Running = "Hollow.MovementChecks.Running";
        private static IEnumerator checks;
        private static double deadline;
        private static int lastFrame;
        private static Keyboard keyboard;
        private static Mouse mouse;
        private static Gamepad pad;
        private static PlayerController player;
        private static PlayerInputHandler input;
        private static PlayerInput playerInput;
        private static CharacterController body;
        private static Camera camera;
        private static float distance;
        private static bool failed;
        private static InputSettings.UpdateMode previousUpdateMode;
        private static InputSettings.EditorInputBehaviorInPlayMode previousEditorBehavior;
        private static InputSettings.BackgroundBehavior previousBackgroundBehavior;

        public static void Run()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Run these checks in batch mode only.");
            // Exercise generator repeatability without replacing saved scenes/prefabs.
            PlayerTestSceneGenerator.Generate();
            string[] paths = { PlayerTestSceneGenerator.ScenePath, PlayerTestSceneGenerator.InputPath,
                "Assets/_Project/Prefabs/Player/Ethan.prefab", "Assets/_Project/Scenes/Phase01_SetupDiagnostics.unity" };
            var before = paths.Select(File.ReadAllText).ToArray();
            PlayerTestSceneGenerator.Generate();
            for (int i = 0; i < paths.Length; i++) Require(before[i] == File.ReadAllText(paths[i]), "Generator changed existing asset: " + paths[i]);
            Debug.Log("PHASE2_PASS: generator repeatability and existing asset preservation");
            ProjectSetup.ValidateSetup(); // Phase 1 compatibility regression.
            var scene = EditorSceneManager.OpenScene(PlayerTestSceneGenerator.ScenePath);
            foreach (var root in scene.GetRootGameObjects())
                foreach (var child in root.GetComponentsInChildren<Transform>(true))
                    Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject) == 0, "Missing script: " + child.name);
            var controller = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
            var follow = UnityEngine.Object.FindAnyObjectByType<IsometricCameraFollow>();
            Require(controller != null && follow != null, "Player/camera components missing");
            Require(new SerializedObject(controller).FindProperty("movementCamera").objectReferenceValue == Camera.main.transform, "Camera reference missing");
            Require(new SerializedObject(follow).FindProperty("target").objectReferenceValue == controller.transform, "Follow target missing");
            SessionState.SetBool(Running, true);
            Attach();
            EditorApplication.EnterPlaymode();
        }

        [InitializeOnLoadMethod]
        private static void Attach()
        {
            if (!SessionState.GetBool(Running, false)) return;
            deadline = EditorApplication.timeSinceStartup + 120;
            EditorApplication.playModeStateChanged -= OnState;
            EditorApplication.playModeStateChanged += OnState;
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
            Application.logMessageReceived -= OnLog;
            Application.logMessageReceived += OnLog;
        }

        private static void OnLog(string message, string trace, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) failed = true;
        }

        private static void OnState(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.EnteredPlayMode) return;
            Time.captureDeltaTime = 1f / 60f;
            previousUpdateMode = InputSystem.settings.updateMode;
            previousEditorBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;
            previousBackgroundBehavior = InputSystem.settings.backgroundBehavior;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
            keyboard = InputSystem.AddDevice<Keyboard>();
            mouse = InputSystem.AddDevice<Mouse>();
            pad = InputSystem.AddDevice<Gamepad>();
            player = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
            input = player.GetComponent<PlayerInputHandler>();
            playerInput = player.GetComponent<PlayerInput>();
            body = player.GetComponent<CharacterController>();
            camera = Camera.main;
            playerInput.SwitchCurrentControlScheme("KeyboardMouse", keyboard, mouse);
            lastFrame = -1;
            checks = CheckGameplay();
            var loop = PlayerLoop.GetCurrentPlayerLoop();
            for (int i = 0; i < loop.subSystemList.Length; i++)
            {
                if (loop.subSystemList[i].type != typeof(UnityEngine.PlayerLoop.Update)) continue;
                var systems = loop.subSystemList[i].subSystemList.ToList();
                systems.Add(new PlayerLoopSystem { type = typeof(PlayerMovementChecks), updateDelegate = AdvanceFrame });
                loop.subSystemList[i].subSystemList = systems.ToArray();
            }
            PlayerLoop.SetPlayerLoop(loop);
        }

        private static void Tick()
        {
            if (failed) { Finish(false); return; }
            if (EditorApplication.timeSinceStartup > deadline)
            {
                Debug.LogError("PHASE2_FAILED: timeout");
                return;
            }
        }

        public static void AdvanceFrame()
        {
            if (checks == null || !EditorApplication.isPlaying || Time.frameCount == lastFrame) return;
            lastFrame = Time.frameCount;
            try { InputSystem.Update(); if (!checks.MoveNext()) Finish(true); }
            catch (Exception exception) { Debug.LogException(exception); }
        }

        private static void Finish(bool success)
        {
            if (!SessionState.GetBool(Running, false)) return;
            SessionState.SetBool(Running, false);
            Application.logMessageReceived -= OnLog;
            EditorApplication.update -= Tick;
            Time.captureDeltaTime = 0;
            InputSystem.settings.updateMode = previousUpdateMode;
            InputSystem.settings.editorInputBehaviorInPlayMode = previousEditorBehavior;
            InputSystem.settings.backgroundBehavior = previousBackgroundBehavior;
            if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
            if (mouse != null && mouse.added) InputSystem.RemoveDevice(mouse);
            if (pad != null && pad.added) InputSystem.RemoveDevice(pad);
            Debug.Log(success ? "HOLLOW_PHASE2_CHECKS_OK" : "HOLLOW_PHASE2_CHECKS_FAILED");
            EditorApplication.Exit(success ? 0 : 1);
        }

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException("PHASE2_FAILED: " + message);
        }

        private static void ResetPosition(Vector3 position)
        {
            player.enabled = false;
            body.enabled = false;
            player.transform.position = position;
            body.enabled = true;
            player.enabled = true;
            Physics.SyncTransforms();
            camera.GetComponent<IsometricCameraFollow>().SnapToTarget();
        }

        private static void Keys(params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
            InputSystem.Update();
        }
        private static void Sticks(Vector2 move, Vector2 aim = default)
        {
            InputSystem.QueueStateEvent(pad, new GamepadState { leftStick = move, rightStick = aim });
            InputSystem.Update();
        }

        private static IEnumerator Walk(Vector2 direction, int frames, bool usePad)
        {
            ResetPosition(new Vector3(0, 0.05f, 0));
            if (usePad) Sticks(direction);
            else if (direction == Vector2.up) Keys(Key.W);
            else Keys(Key.W, Key.D);
            int warmupFrames = Mathf.CeilToInt(0.25f / Time.captureDeltaTime);
            for (int i = 0; i < warmupFrames; i++) yield return null;
            Vector3 start = player.transform.position;
            for (int i = 0; i < frames; i++) yield return null;
            distance = Vector3.ProjectOnPlane(player.transform.position - start, Vector3.up).magnitude;
            Keys(); Sticks(Vector2.zero);
            for (int i = 0; i < 20; i++) yield return null;
        }

        private static IEnumerator CheckGameplay()
        {
            for (int i = 0; i < 30; i++) yield return null;
            Require(player.enabled && input.enabled && body.isGrounded, "Player not active/grounded");
            Require(Mathf.Abs(player.transform.position.y) < 0.08f, "Player feet not on floor");
            Debug.Log("PHASE2_PASS: initial grounding and saved references");

            var test = Walk(Vector2.up, 45, false); while (test.MoveNext()) yield return null;
            float straight = distance;
            test = Walk(Vector2.one, 45, false); while (test.MoveNext()) yield return null;
            Require(Mathf.Abs(distance - straight) < 0.08f && Mathf.Abs(straight - 3.375f) < 0.12f, $"Keyboard speed: straight={straight}, diagonal={distance}");
            Debug.Log($"PHASE2_PASS: WASD speed={straight:F3}, diagonal={distance:F3} over 0.75s");

            Time.captureDeltaTime = 1f / 30f;
            test = Walk(Vector2.up, 30, false); while (test.MoveNext()) yield return null;
            float at30 = distance;
            Time.captureDeltaTime = 1f / 120f;
            test = Walk(Vector2.up, 120, false); while (test.MoveNext()) yield return null;
            Require(Mathf.Abs(at30 - distance) < 0.12f && Mathf.Abs(distance - 4.5f) < 0.12f, $"Framerate movement 30={at30}, 120={distance}");
            Time.captureDeltaTime = 1f / 60f;
            Debug.Log("PHASE2_PASS: movement at 30 and 120 simulated fps");

            test = Walk(Vector2.up * 0.5f, 45, true); while (test.MoveNext()) yield return null;
            float analog = distance;
            Require(input.ControlScheme == "Gamepad", "Automatic keyboard to gamepad switch failed");
            test = Walk(Vector2.up, 45, true); while (test.MoveNext()) yield return null;
            Require(analog > 0.5f && analog < distance * 0.8f, $"Analog magnitude ignored: {analog} vs {distance}");
            Debug.Log($"PHASE2_PASS: analog partial={analog:F3}, full={distance:F3}, automatic gamepad switch");

            ResetPosition(new Vector3(0, 0.05f, 0));
            Sticks(Vector2.up, Vector2.right);
            for (int i = 0; i < 50; i++) yield return null;
            Require(Vector3.Dot(player.FacingDirection, player.CameraRelative(Vector2.right)) > 0.99f, "Right stick aim not camera-relative");
            Require(player.transform.position.z > 1 && player.transform.position.x > 1, "Move and aim not simultaneous");
            Sticks(Vector2.up);
            for (int i = 0; i < 40; i++) yield return null;
            Require(Vector3.Dot(player.FacingDirection, player.CameraRelative(Vector2.up)) > 0.99f, "Movement facing not restored after aim release");
            Sticks(Vector2.zero);
            for (int i = 0; i < 20; i++) yield return null;
            Vector3 idlePosition = player.transform.position;
            Quaternion idleFacing = player.transform.rotation;
            Sticks(new Vector2(0.05f, 0), new Vector2(0, 0.05f));
            for (int i = 0; i < 40; i++) yield return null;
            Require(Vector3.Distance(idlePosition, player.transform.position) < 0.02f && Quaternion.Angle(idleFacing, player.transform.rotation) < 0.1f, "Deadzone drift or idle facing changed");
            Require(Quaternion.Angle(camera.transform.rotation, Quaternion.Euler(40, 45, 0)) < 0.01f, "Camera rotated with player");
            Require(Vector3.Distance(camera.transform.position, player.transform.position + new Vector3(-10, 12, -10)) < 0.05f, "Camera follow failed to settle");
            Debug.Log($"PHASE2_PASS: aim priority, release, idle, camera follow, deadzone min={InputSystem.settings.defaultDeadzoneMin} max={InputSystem.settings.defaultDeadzoneMax}");

            Sticks(Vector2.zero); Keys(Key.W);
            for (int i = 0; i < 5; i++) yield return null;
            Require(input.ControlScheme == "KeyboardMouse" && input.Move.y > 0.9f, "Gamepad to keyboard switch failed");
            Keys(); InputSystem.QueueStateEvent(mouse, new MouseState().WithButton(MouseButton.Left));
            InputSystem.Update();
            for (int i = 0; i < 3; i++) yield return null;
            Require(playerInput.actions.FindAction("Gameplay/BasicAttack").IsPressed(), "Mouse attack binding not resolved");
            InputSystem.QueueStateEvent(mouse, new MouseState());
            InputSystem.Update();
            Debug.Log("PHASE2_PASS: keyboard/mouse switching and future attack binding");

            ResetPosition(new Vector3(7, 0.05f, 0));
            Keys(Key.W, Key.D); // camera-relative northeast -> world +X
            for (int i = 0; i < 90; i++) yield return null;
            Require(player.transform.position.x > 9 && player.transform.position.x < 9.55f, "East wall collision failed");
            Keys();
            ResetPosition(new Vector3(5, 0.05f, 1));
            Keys(Key.W, Key.A); // world +Z into pillar at (5,4)
            for (int i = 0; i < 90; i++) yield return null;
            Require(player.transform.position.z > 3 && player.transform.position.z < 3.3f, "Pillar collision failed");
            ResetPosition(new Vector3(0, 0.05f, 8));
            for (int i = 0; i < 90; i++) yield return null;
            Require(player.transform.position.z > 14 && Mathf.Abs(player.transform.position.x) < 0.1f && body.isGrounded, "Corridor obstructed or floor gap");
            for (int i = 0; i < 90; i++) yield return null;
            Require(player.transform.position.z < 17.55f && player.transform.position.z > 17, "Corridor end collision failed");
            Keys();
            ResetPosition(new Vector3(0, 3, 0));
            for (int i = 0; i < 90; i++) yield return null;
            Require(body.isGrounded && Mathf.Abs(player.transform.position.y) < 0.08f, "Gravity landing failed");
            Debug.Log("PHASE2_PASS: wall, pillar, corridor, end wall and gravity landing");

            input.enabled = false;
            Require(!playerInput.actions.FindActionMap("Gameplay").enabled && !playerInput.actions.FindActionMap("UI").enabled, "Handler disabled but maps still active");
            input.enabled = true;
            Keys(Key.S);
            for (int i = 0; i < 5; i++) yield return null;
            Require(input.Move.y < -0.9f, "Input failed after handler re-enable");
            Keys();
            player.gameObject.SetActive(false);
            for (int i = 0; i < 3; i++) yield return null;
            player.gameObject.SetActive(true);
            Keys(Key.D);
            for (int i = 0; i < 5; i++) yield return null;
            Require(input.Move.x > 0.9f, "Input failed after GameObject re-enable");
            Keys(); Sticks(Vector2.up);
            for (int i = 0; i < 5; i++) yield return null;
            InputSystem.RemoveDevice(pad);
            for (int i = 0; i < 5; i++) yield return null;
            Require(input.Move == Vector2.zero && input.Aim == Vector2.zero, "Stale stick after disconnect");
            pad = InputSystem.AddDevice<Gamepad>();
            Sticks(Vector2.left);
            for (int i = 0; i < 5; i++) yield return null;
            Require(input.Move.x < -0.9f && input.ControlScheme == "Gamepad", "Reconnect failed");
            Sticks(Vector2.zero);
            Debug.Log("PHASE2_PASS: action lifecycle, player re-enable, disconnect and reconnect");

            // A synthetic DualShock layout verifies binding resolution, not physical HID/USB/Bluetooth.
            var dualShock = InputSystem.AddDevice<DualShockGamepad>();
            playerInput.SwitchCurrentControlScheme("Gamepad", dualShock);
            using (StateEvent.From(dualShock, out var stateEvent))
            {
                dualShock.leftStick.WriteValueIntoEvent(Vector2.up, stateEvent);
                dualShock.rightStick.WriteValueIntoEvent(Vector2.left, stateEvent);
                dualShock.touchpadButton.WriteValueIntoEvent(1f, stateEvent);
                InputSystem.QueueEvent(stateEvent);
            }
            InputSystem.Update();
            for (int i = 0; i < 5; i++) yield return null;
            Require(input.Move.y > 0.9f && input.Aim.x < -0.9f, "DualShock logical stick bindings failed");
            Require(playerInput.actions.FindAction("UI/Inventory").IsPressed(), "DualShock touchpad binding failed");
            InputSystem.RemoveDevice(dualShock);
            Debug.Log("PHASE2_PASS: synthetic DualShock stick and touchpad binding resolution (not physical device test)");
        }
    }
}

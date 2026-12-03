using System;
using System.Collections;
using System.IO;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using TheHollowBelow.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.LowLevel;

namespace TheHollowBelow.Editor
{
    public static class CombatChecks
    {
        private const string Running = "Hollow.CombatChecks.Running";
        private static IEnumerator checks;
        private static PlayerCombat combat;
        private static PlayerController movement;
        private static Health health;
        private static TrainingDummy dummy;
        private static CombatHUD hud;
        private static PlayerInput playerInput;
        private static Keyboard keyboard;
        private static Mouse mouse;
        private static DualShockGamepad pad;
        private static bool failed;
        private static double deadline;
        private static int lastFrame;
        private static InputSettings.UpdateMode oldMode;
        private static InputSettings.BackgroundBehavior oldBackground;
        private static InputSettings.EditorInputBehaviorInPlayMode oldEditor;

        public static void Run()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Batch mode only.");
            string[] preserved = Directory.GetFiles("Assets/_Project/Scenes", "*.unity")
                .Concat(Directory.GetFiles(DungeonPrototypeGenerator.PrefabRoot))
                .Concat(Directory.GetFiles(DungeonPrototypeGenerator.MaterialRoot))
                .Concat(new[] { "Assets/_Project/Prefabs/Player/Ethan.prefab", "Assets/_Project/Settings/HollowInputActions.inputactions" }).ToArray();
            var before = preserved.Select(File.ReadAllBytes).ToArray();
            CombatTestSceneGenerator.Generate();
            for (int i = 0; i < preserved.Length; i++) Require(before[i].SequenceEqual(File.ReadAllBytes(preserved[i])), "Modified existing asset " + preserved[i]);
            byte[] sceneBytes = File.ReadAllBytes(CombatTestSceneGenerator.ScenePath);
            byte[] dummyBytes = File.ReadAllBytes(CombatTestSceneGenerator.DummyPath);
            CombatTestSceneGenerator.Generate();
            Require(sceneBytes.SequenceEqual(File.ReadAllBytes(CombatTestSceneGenerator.ScenePath)), "Scene overwritten on rerun");
            Require(dummyBytes.SequenceEqual(File.ReadAllBytes(CombatTestSceneGenerator.DummyPath)), "Dummy overwritten on rerun");
            var scene = EditorSceneManager.OpenScene(CombatTestSceneGenerator.ScenePath);
            foreach (var root in scene.GetRootGameObjects()) foreach (var child in root.GetComponentsInChildren<Transform>(true))
                Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject) == 0, "Missing script " + child.name);
            var p = UnityEngine.Object.FindAnyObjectByType<PlayerCombat>();
            var ui = UnityEngine.Object.FindAnyObjectByType<CombatHUD>();
            Require(p != null && ui != null && UnityEngine.Object.FindAnyObjectByType<TrainingDummy>() != null, "Scene components missing");
            Require(new SerializedObject(ui).FindProperty("player").objectReferenceValue == p, "HUD reference");
            Require(new SerializedObject(ui).FindProperty("dummy").objectReferenceValue != null, "Dummy reference");
            Require(new SerializedObject(p.GetComponent<PlayerRespawn>()).FindProperty("activeCheckpoint").objectReferenceValue != null, "Checkpoint reference");
            Require(new SerializedObject(p.GetComponent<CombatFeedback>()).FindProperty("swing").objectReferenceValue != null, "Swing reference");
            Debug.Log("COMBAT_PASS: safe generation, old asset preservation, scene references and missing-script scan");
            SessionState.SetBool(Running, true); Attach(); EditorApplication.EnterPlaymode();
        }
        [InitializeOnLoadMethod]
        private static void Attach()
        {
            if (!SessionState.GetBool(Running, false)) return;
            deadline = EditorApplication.timeSinceStartup + 180;
            EditorApplication.playModeStateChanged -= OnState; EditorApplication.playModeStateChanged += OnState;
            EditorApplication.update -= Watch; EditorApplication.update += Watch;
            Application.logMessageReceived -= OnLog; Application.logMessageReceived += OnLog;
        }
        private static void OnLog(string message, string trace, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) failed = true;
        }
        private static void Watch()
        {
            if (failed) Finish(false);
            else if (EditorApplication.timeSinceStartup > deadline) { Debug.LogError("COMBAT_FAILED: timeout"); Finish(false); }
        }
        private static void OnState(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.EnteredPlayMode) return;
            oldMode = InputSystem.settings.updateMode; oldBackground = InputSystem.settings.backgroundBehavior;
            oldEditor = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keyboard = InputSystem.AddDevice<Keyboard>(); mouse = InputSystem.AddDevice<Mouse>();
            pad = InputSystem.AddDevice<DualShockGamepad>();
            combat = UnityEngine.Object.FindAnyObjectByType<PlayerCombat>(); movement = combat.GetComponent<PlayerController>();
            health = combat.GetComponent<Health>(); dummy = UnityEngine.Object.FindAnyObjectByType<TrainingDummy>();
            hud = UnityEngine.Object.FindAnyObjectByType<CombatHUD>(); playerInput = combat.GetComponent<PlayerInput>();
            playerInput.SwitchCurrentControlScheme("KeyboardMouse", keyboard, mouse);
            Time.captureDeltaTime = 1f / 60f; lastFrame = -1; checks = CheckGameplay();
            var loop = PlayerLoop.GetCurrentPlayerLoop();
            for (int i = 0; i < loop.subSystemList.Length; i++) if (loop.subSystemList[i].type == typeof(UnityEngine.PlayerLoop.Update))
            {
                var list = loop.subSystemList[i].subSystemList.ToList();
                list.Add(new PlayerLoopSystem { type = typeof(CombatChecks), updateDelegate = Advance });
                loop.subSystemList[i].subSystemList = list.ToArray();
            }
            PlayerLoop.SetPlayerLoop(loop);
        }
        private static void Advance()
        {
            if (!SessionState.GetBool(Running, false) || checks == null || Time.frameCount == lastFrame) return;
            lastFrame = Time.frameCount;
            try { InputSystem.Update(); if (!checks.MoveNext()) Finish(true); }
            catch (Exception exception) { Debug.LogException(exception); Finish(false); }
        }
        private static void Finish(bool success)
        {
            if (!SessionState.GetBool(Running, false)) return;
            SessionState.SetBool(Running, false); Application.logMessageReceived -= OnLog; EditorApplication.update -= Watch;
            Time.timeScale = 1; Time.captureDeltaTime = 0;
            InputSystem.settings.updateMode = oldMode; InputSystem.settings.backgroundBehavior = oldBackground;
            InputSystem.settings.editorInputBehaviorInPlayMode = oldEditor;
            if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
            if (mouse != null && mouse.added) InputSystem.RemoveDevice(mouse);
            if (pad != null && pad.added) InputSystem.RemoveDevice(pad);
            Debug.Log(success ? "HOLLOW_COMBAT_CHECKS_OK" : "HOLLOW_COMBAT_CHECKS_FAILED"); EditorApplication.Exit(success ? 0 : 1);
        }
        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException("COMBAT_FAILED: " + message);
        }
        private static void Button(ButtonControl button, bool pressed)
        {
            using (StateEvent.From(button.device, out var evt))
            {
                button.WriteValueIntoEvent(pressed ? 1f : 0f, evt); InputSystem.QueueEvent(evt);
            }
            InputSystem.Update();
        }
        private static void Position(Vector3 position, float yaw = 0)
        {
            var body = combat.GetComponent<CharacterController>(); body.enabled = false;
            combat.transform.SetPositionAndRotation(position, Quaternion.Euler(0, yaw, 0)); body.enabled = true;
            combat.ResetCombat(); Physics.SyncTransforms();
        }
        private static IEnumerator CheckGameplay()
        {
            for (int i = 0; i < 20; i++) yield return null;
            Require(health.MaxHP == 100 && health.CurrentHP == 100 && health.Defense == 5, "Player stats");
            Require(dummy.Health.MaxHP == 150 && dummy.Health.Defense == 2, "Dummy stats");
            Require(DamageCalculator.Calculate(10, 2) == 8 && DamageCalculator.Calculate(10, 2, 1.8f) == 16 &&
                DamageCalculator.Calculate(1, 100) == 1 && DamageCalculator.Calculate(5, 0, 1.5f) == 8, "Damage formula/rounding");
            var probe = new GameObject("HealthProbe").AddComponent<Health>();
            int deaths = 0, damaged = 0, changes = 0;
            probe.OnDied += () => deaths++; probe.OnDamaged += value => damaged += value; probe.OnHealthChanged += (a, b) => changes++;
            probe.TakeDamage(-1); probe.Heal(int.MaxValue); Require(probe.CurrentHP == 100, "Healing bounds");
            probe.TakeDamage(999); probe.TakeDamage(999); probe.Heal(100);
            Require(probe.IsDead && deaths == 1 && damaged == 100, "Single death/no implicit revive");
            probe.SetMaxHP(200); Require(probe.IsDead, "Max HP change revived dead health");
            probe.ResetHealth(); Require(probe.CurrentHP == 200 && changes >= 3, "Explicit reset/events");
            probe.TakeDamage(10); probe.Heal(1000); Require(probe.CurrentHP == 200, "Heal clamp");
            UnityEngine.Object.Destroy(probe.gameObject);
            Debug.Log("COMBAT_PASS: stats, rounding, HP bounds, damage/health/death events and explicit revival");

            Position(new Vector3(0, 0.05f, -1.8f)); dummy.ResetDummy();
            Button(mouse.leftButton, true); for (int i = 0; i < 3; i++) yield return null;
            Require(dummy.Health.CurrentHP == 142 && health.CurrentHP == 100, "LMB basic hit/dedup/self filtering");
            Require(!combat.TryAttack(false) && !combat.TryDodge(), "Overlapping actions");
            for (int i = 0; i < 40; i++) yield return null;
            Require(dummy.Health.CurrentHP == 142, "Held attack repeated"); Button(mouse.leftButton, false);
            yield return null;
            Button(mouse.rightButton, true); for (int i = 0; i < 3; i++) yield return null;
            Require(dummy.Health.CurrentHP == 126, "RMB special damage"); Button(mouse.rightButton, false);
            for (int i = 0; i < 20; i++) yield return null;
            Require(!combat.TryAttack(true) && combat.TryAttack(false), "Independent cooldowns");
            Debug.Log("COMBAT_PASS: mouse basic=8, special=16, multi-collider dedup, self-filter, held-input and overlap locks");

            Position(new Vector3(0, 0.05f, -1.8f), 180); dummy.ResetDummy(); combat.TryAttack(false);
            Require(dummy.Health.CurrentHP == 150, "Attack hit behind player");
            Position(new Vector3(0, 0.05f, -1.8f));
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube); wall.transform.position = new Vector3(0, 1, -0.9f);
            wall.transform.localScale = new Vector3(2, 2, 0.2f); Physics.SyncTransforms(); combat.TryAttack(true);
            Require(dummy.Health.CurrentHP == 150, "Attack passed through wall");
            UnityEngine.Object.Destroy(wall); yield return null;
            Position(new Vector3(0, 0.05f, -1.8f));
            Vector3 originalDummy = dummy.transform.position;
            dummy.transform.position = combat.transform.position + new Vector3(2.25f, -0.05f, 1.3f); Physics.SyncTransforms();
            combat.TryAttack(false); Require(dummy.Health.CurrentHP == 150, "Basic arc too wide");
            combat.ResetCombat(); combat.TryAttack(true); Require(dummy.Health.CurrentHP == 134, "Wide Slash arc/range");
            dummy.transform.position = originalDummy; dummy.ResetDummy(); Physics.SyncTransforms();
            Debug.Log("COMBAT_PASS: facing, rear rejection, obstacle occlusion, wider Wide Slash sector");

            Position(new Vector3(4, 0.05f, -4)); Vector3 start = combat.transform.position;
            Button(keyboard.spaceKey, true); for (int i = 0; i < 3; i++) yield return null;
            Require(combat.State == CombatState.Dodging && health.TakeDamage(25) == 0, "Space dodge/invulnerability");
            Button(keyboard.spaceKey, false); Require(!combat.TryDodge(), "Dodge overlap");
            for (int i = 0; i < 18; i++) yield return null;
            float distance = Vector3.ProjectOnPlane(combat.transform.position - start, Vector3.up).magnitude;
            Require(Mathf.Abs(distance - 3) < 0.08f && combat.State == CombatState.Normal, "Dodge distance/state " + distance);
            Require(!combat.TryDodge() && health.TakeDamage(25) == 25, "Dodge cooldown/i-frame expiry"); health.ResetHealth();
            Position(new Vector3(0, 0.05f, 12), 0); combat.TryDodge();
            for (int i = 0; i < 20; i++) yield return null;
            Require(combat.transform.position.z < 13.6f && combat.transform.position.z > 12.5f, "Wall dodge collision");
            Debug.Log("COMBAT_PASS: Space dodge, 3-unit distance, i-frame expiry, cooldown, perimeter collision and recovery");

            playerInput.SwitchCurrentControlScheme("Gamepad", pad);
            Position(new Vector3(0, 0.05f, -1.8f)); dummy.ResetDummy();
            Button(pad.rightTrigger, true); for (int i = 0; i < 3; i++) yield return null;
            Require(dummy.Health.CurrentHP == 142, "DS4 R2"); Button(pad.rightTrigger, false);
            for (int i = 0; i < 35; i++) yield return null;
            Button(pad.rightShoulder, true); for (int i = 0; i < 3; i++) yield return null;
            Require(dummy.Health.CurrentHP == 126, "DS4 R1"); Button(pad.rightShoulder, false);
            Position(new Vector3(4, 0.05f, -4));
            InputSystem.QueueDeltaStateEvent(pad.leftStick, Vector2.right); InputSystem.Update();
            Vector3 expected = movement.CameraRelative(Vector2.right).normalized; start = combat.transform.position;
            Button(pad.buttonSouth, true); for (int i = 0; i < 3; i++) yield return null;
            Button(pad.buttonSouth, false); InputSystem.QueueDeltaStateEvent(pad.leftStick, Vector2.zero); InputSystem.Update();
            for (int i = 0; i < 16; i++) yield return null;
            Require(Vector3.Dot((combat.transform.position - start).normalized, expected) > 0.98f, "Dodge movement direction preference");
            Debug.Log("COMBAT_PASS: synthetic DualShock R2/R1/Cross and movement-direction dodge");

            Button(pad.startButton, true); for (int i = 0; i < 2; i++) yield return null;
            Button(pad.startButton, false); Require(hud.IsPaused && Time.timeScale == 0, "Options pause");
            start = combat.transform.position; float cooldown = combat.DodgeRemaining;
            InputSystem.QueueDeltaStateEvent(pad.leftStick, Vector2.up); InputSystem.Update();
            Button(pad.rightTrigger, true); for (int i = 0; i < 15; i++) yield return null;
            Require(Vector3.Distance(start, combat.transform.position) < 0.001f && !combat.TryDodge() && !combat.TryAttack(false), "Paused controls");
            Require(Mathf.Abs(cooldown - combat.DodgeRemaining) < 0.001f, "Paused cooldown advanced");
            Button(pad.rightTrigger, false); InputSystem.QueueDeltaStateEvent(pad.leftStick, Vector2.zero); InputSystem.Update();
            Button(pad.buttonWest, true); for (int i = 0; i < 2; i++) yield return null;
            Require(dummy.Health.CurrentHP == 150, "Paused Square reset"); Button(pad.buttonWest, false);
            Button(pad.buttonEast, true); for (int i = 0; i < 2; i++) yield return null; Button(pad.buttonEast, false);
            Require(!hud.IsPaused && Time.timeScale == 1, "Circle resume");
            Debug.Log("COMBAT_PASS: Options pause, frozen movement/actions/timers, Square reset, Circle resume");

            var originalPlayer = combat; int deathCount = 0; health.OnDied += () => deathCount++;
            for (int cycle = 0; cycle < 3; cycle++)
            {
                health.ClearInvulnerability(); health.TakeDamage(999); health.TakeDamage(999);
                Require(combat.State == CombatState.Dead && hud.GameOverVisible && hud.HPText.Contains("0 / 100"), "Death/HUD");
                start = combat.transform.position;
                InputSystem.QueueDeltaStateEvent(pad.leftStick, Vector2.up); InputSystem.Update();
                for (int i = 0; i < 5; i++) yield return null;
                Require(Vector3.ProjectOnPlane(combat.transform.position - start, Vector3.up).magnitude < 0.01f && !combat.TryAttack(false) && !combat.TryDodge(), "Dead input lock");
                InputSystem.QueueDeltaStateEvent(pad.leftStick, Vector2.zero); InputSystem.Update();
                Button(pad.buttonSouth, true); for (int i = 0; i < 2; i++) yield return null; Button(pad.buttonSouth, false);
                Require(health.CurrentHP == 100 && combat.State == CombatState.Normal && !hud.GameOverVisible, "Respawn state/control");
                Require(Vector3.Distance(combat.transform.position, combat.GetComponent<PlayerRespawn>().ActiveCheckpoint.SpawnPoint.position) < 0.1f, "Respawn checkpoint");
                Require(combat == originalPlayer && UnityEngine.Object.FindObjectsByType<PlayerCombat>().Length == 1, "Duplicate player");
                Require(combat.SpecialRemaining == 0 && combat.DodgeRemaining == 0, "Respawn cooldown reset");
            }
            Require(deathCount == 3 && hud.HPText.Contains("100 / 100"), "Duplicate death subscription/HUD health");
            combat.enabled = false; combat.enabled = true; Require(combat.TryAttack(false), "Combat lifecycle recovery");
            for (int i = 0; i < 18; i++) yield return null;
            Require(combat.State == CombatState.Normal && !combat.TryAttack(false), "Basic cooldown after attack recovery");
            for (int i = 0; i < 16; i++) yield return null;
            Require(combat.TryAttack(false), "Basic cooldown expiration");
            combat.ResetCombat(); Require(combat.TryAttack(true), "Special start");
            for (int i = 0; i < 30; i++) yield return null;
            Require(!combat.TryAttack(true), "Special early cooldown");
            for (int i = 0; i < 220; i++) yield return null;
            Require(combat.TryAttack(true), "Special cooldown expiration");
            // Death interrupts an active attack, rather than waiting for its timer.
            health.TakeDamage(999); Require(combat.State == CombatState.Dead, "Attack death interruption");
            hud.Respawn(); yield return null;
            for (int i = 0; i < 2; i++) yield return null;
            Position(new Vector3(4, 0.05f, -4)); combat.TryDodge();
            health.ClearInvulnerability(); health.TakeDamage(999);
            Require(!movement.IsDodging && combat.State == CombatState.Dead, "Dodge death interruption");
            hud.Respawn(); yield return null;

            // A second physical trigger becomes the active checkpoint through actual CharacterController contact.
            var checkpointObject = new GameObject("SecondCheckpoint", typeof(BoxCollider), typeof(Checkpoint));
            checkpointObject.transform.position = new Vector3(5, 0.05f, -4);
            var trigger = checkpointObject.GetComponent<BoxCollider>(); trigger.isTrigger = true;
            trigger.center = Vector3.up; trigger.size = new Vector3(2, 2, 2);
            Position(checkpointObject.transform.position); Physics.SyncTransforms();
            for (int i = 0; i < 12; i++) yield return null;
            Require(combat.GetComponent<PlayerRespawn>().ActiveCheckpoint == checkpointObject.GetComponent<Checkpoint>(), "Checkpoint trigger activation");
            Position(new Vector3(2, 0.05f, -4)); health.TakeDamage(999); hud.Respawn(); yield return null;
            Require(Vector3.Distance(combat.transform.position, checkpointObject.transform.position) < 0.1f, "New active checkpoint respawn");
            // Check movement in the combat scene after respawn, followed by idle-facing dodge at 30 fps.
            start = combat.transform.position;
            playerInput.SwitchCurrentControlScheme("KeyboardMouse", keyboard, mouse);
            Button(keyboard.wKey, true); for (int i = 0; i < 20; i++) yield return null;
            Button(keyboard.wKey, false); Require(Vector3.Distance(start, combat.transform.position) > 0.8f, "Movement after respawn");
            Position(new Vector3(4, 0.05f, -4)); Time.captureDeltaTime = 1f / 30f; start = combat.transform.position;
            combat.TryDodge(); for (int i = 0; i < 12; i++) yield return null;
            Require(Mathf.Abs(Vector3.ProjectOnPlane(combat.transform.position - start, Vector3.up).magnitude - 3) < 0.08f, "30 fps dodge distance");
            Time.captureDeltaTime = 1f / 60f;
            dummy.Health.TakeDamage(999); Require(dummy.Health.IsDead, "Dummy death"); dummy.ResetDummy();
            Require(dummy.Health.CurrentHP == 150, "Dead dummy reset");
            Require(Quaternion.Angle(Camera.main.transform.rotation, Quaternion.Euler(40, 45, 0)) < 0.01f, "Camera rotation");
            Debug.Log("COMBAT_PASS: three death/respawn cycles, same player, HUD model, full controls/cooldowns and lifecycle recovery");
            Debug.Log("COMBAT_PASS: cooldown expiration, attack/dodge death interruption, physical checkpoint trigger, post-respawn WASD, 30fps dodge and dead dummy reset");
        }
    }
}

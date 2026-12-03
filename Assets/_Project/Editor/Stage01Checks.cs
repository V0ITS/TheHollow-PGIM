using System;
using System.Collections;
using System.IO;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Player;
using TheHollowBelow.Stage;
using TheHollowBelow.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.LowLevel;

namespace TheHollowBelow.Editor
{
    public static class Stage01Checks
    {
        private const string Running = "Hollow.Stage01Checks.Running";
        private static IEnumerator checks;
        private static Stage01Progress stage;
        private static PlayerCombat player;
        private static Health hp;
        private static StageInteraction interaction;
        private static StageGate gate;
        private static Stage01HUD hud;
        private static EnemyBrain[] enemies;
        private static Keyboard keyboard;
        private static Mouse mouse;
        private static DualShockGamepad pad;
        private static int lastFrame;
        private static double deadline;
        private static bool failed;
        private static InputSettings.UpdateMode oldMode;
        private static InputSettings.BackgroundBehavior oldBackground;
        private static InputSettings.EditorInputBehaviorInPlayMode oldEditor;
        public static void Run()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Batch only.");
            Stage01Generator.Generate();
            var files = Directory.GetFiles("Assets/_Project/Scenes", "*", SearchOption.AllDirectories)
                .Concat(Directory.GetFiles("Assets/_Project/Prefabs", "*", SearchOption.AllDirectories))
                .Concat(Directory.GetFiles("Assets/_Project/Navigation", "*", SearchOption.AllDirectories))
                .Concat(new[] { EnemyCombatTestGenerator.InputPath }).ToArray();
            var before = files.Select(File.ReadAllBytes).ToArray(); Stage01Generator.Generate();
            for (int i = 0; i < files.Length; i++) Require(before[i].SequenceEqual(File.ReadAllBytes(files[i])), "Generator modified " + files[i]);
            var scene = EditorSceneManager.OpenScene(Stage01Generator.ScenePath);
            foreach (var root in scene.GetRootGameObjects()) foreach (var child in root.GetComponentsInChildren<Transform>(true))
                Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject) == 0, "Missing script: " + child.name);
            foreach (string area in new[] { "AwakeningChamber", "FirstCorridor", "ForsakenHall", "ForgottenStorage", "SealedPassage" }) Require(GameObject.Find(area) != null, "Missing area " + area);
            Require(UnityEngine.Object.FindObjectsByType<PlayerCombat>().Length == 1 && UnityEngine.Object.FindObjectsByType<EnemyBrain>().Length == 3, "Actor counts");
            Require(UnityEngine.Object.FindAnyObjectByType<CombatHUD>() == null && UnityEngine.Object.FindAnyObjectByType<EnemyEncounterHUD>() == null, "Diagnostic UI in stage");
            Require(UnityEngine.Object.FindAnyObjectByType<PlayerCombat>().transform.Find("RustySword") != null, "Rusty sword missing");
            Require(PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(UnityEngine.Object.FindAnyObjectByType<PlayerCombat>()) == "Assets/_Project/Prefabs/Player/Ethan.prefab", "Ethan prefab link missing");
            Debug.Log("STAGE01_PASS: five areas, actors, references, Rusty Sword, safe rerun byte preservation");
            SessionState.SetBool(Running, true); Attach(); EditorApplication.EnterPlaymode();
        }
        [InitializeOnLoadMethod]
        private static void Attach()
        {
            if (!SessionState.GetBool(Running, false)) return;
            deadline = EditorApplication.timeSinceStartup + 600;
            EditorApplication.playModeStateChanged -= OnState; EditorApplication.playModeStateChanged += OnState;
            EditorApplication.update -= Watch; EditorApplication.update += Watch;
            Application.logMessageReceived -= Log; Application.logMessageReceived += Log;
        }
        private static void Log(string message, string trace, LogType type)
        { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) failed = true; }
        private static void Watch()
        {
            if (failed) Finish(false);
            else if (EditorApplication.timeSinceStartup > deadline) { Debug.LogError("STAGE01_FAILED: timeout"); Finish(false); }
        }
        private static void OnState(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.EnteredPlayMode) return;
            oldMode = InputSystem.settings.updateMode; oldBackground = InputSystem.settings.backgroundBehavior; oldEditor = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keyboard = InputSystem.AddDevice<Keyboard>(); mouse = InputSystem.AddDevice<Mouse>(); pad = InputSystem.AddDevice<DualShockGamepad>();
            stage = UnityEngine.Object.FindAnyObjectByType<Stage01Progress>(); player = stage.Player; hp = player.GetComponent<Health>();
            interaction = player.GetComponent<StageInteraction>(); gate = UnityEngine.Object.FindAnyObjectByType<StageGate>(); hud = UnityEngine.Object.FindAnyObjectByType<Stage01HUD>();
            enemies = UnityEngine.Object.FindObjectsByType<EnemyBrain>().OrderBy(e => e.transform.position.z).ThenBy(e => e.transform.position.x).ToArray();
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse", keyboard, mouse);
            Time.captureDeltaTime = 1f / 60f; lastFrame = -1; checks = Gameplay();
            var loop = PlayerLoop.GetCurrentPlayerLoop();
            for (int i = 0; i < loop.subSystemList.Length; i++) if (loop.subSystemList[i].type == typeof(UnityEngine.PlayerLoop.Update))
            {
                var systems = loop.subSystemList[i].subSystemList.ToList(); systems.Add(new PlayerLoopSystem { type = typeof(Stage01Checks), updateDelegate = Advance });
                loop.subSystemList[i].subSystemList = systems.ToArray();
            }
            PlayerLoop.SetPlayerLoop(loop);
        }
        private static void Advance()
        {
            if (!SessionState.GetBool(Running, false) || Time.frameCount == lastFrame) return;
            lastFrame = Time.frameCount;
            try { InputSystem.Update(); if (!checks.MoveNext()) Finish(!failed); }
            catch (Exception exception) { Debug.LogException(exception); Finish(false); }
        }
        private static void Finish(bool success)
        {
            if (!SessionState.GetBool(Running, false)) return;
            SessionState.SetBool(Running, false); Application.logMessageReceived -= Log; EditorApplication.update -= Watch;
            Time.timeScale = 1; Time.captureDeltaTime = 0;
            InputSystem.settings.updateMode = oldMode; InputSystem.settings.backgroundBehavior = oldBackground; InputSystem.settings.editorInputBehaviorInPlayMode = oldEditor;
            if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
            if (mouse != null && mouse.added) InputSystem.RemoveDevice(mouse);
            if (pad != null && pad.added) InputSystem.RemoveDevice(pad);
            Debug.Log(success ? "HOLLOW_STAGE01_CHECKS_OK" : "HOLLOW_STAGE01_CHECKS_FAILED");
            if(SessionState.GetBool("Hollow.Animation12B5A",false))
            {
                SessionState.SetBool("Hollow.Animation12B5A",false);
                Debug.Log(success?"HOLLOW_ANIMATION_INTEGRATION_12B5A_OK":"HOLLOW_ANIMATION_INTEGRATION_12B5A_FAILED");
            }
            if (SessionState.GetBool("Hollow.RpgChecks.Run", false))
            {
                SessionState.SetBool("Hollow.RpgChecks.Run", false);
                Debug.Log(success ? "HOLLOW_RPG_CHECKS_OK" : "HOLLOW_RPG_CHECKS_FAILED");
            }
            if (SessionState.GetBool("Hollow.MemoryChecks.Run", false))
            {
                SessionState.SetBool("Hollow.MemoryChecks.Run", false);
                Debug.Log(success ? "HOLLOW_MEMORY_CHECKS_OK" : "HOLLOW_MEMORY_CHECKS_FAILED");
            }
            if (SessionState.GetBool("Hollow.Stage02Checks.Run", false))
            {
                SessionState.SetBool("Hollow.Stage02Checks.Run", false);
                Debug.Log(success ? "HOLLOW_STAGE02_CHECKS_OK" : "HOLLOW_STAGE02_CHECKS_FAILED");
            }
            if (SessionState.GetBool("Hollow.Stage03Checks.Run", false))
            {
                SessionState.SetBool("Hollow.Stage03Checks.Run", false);
                Debug.Log(success ? "HOLLOW_STAGE03_CHECKS_OK" : "HOLLOW_STAGE03_CHECKS_FAILED");
            }
            if (SessionState.GetBool("Hollow.Stage04Checks.Run", false))
            {
                SessionState.SetBool("Hollow.Stage04Checks.Run", false);
                Debug.Log(success ? "HOLLOW_STAGE04_CHECKS_OK" : "HOLLOW_STAGE04_CHECKS_FAILED");
            }
            if (SessionState.GetBool("Hollow.Stage05Checks.Run", false))
            {
                SessionState.SetBool("Hollow.Stage05Checks.Run", false);
                Debug.Log(success ? "HOLLOW_STAGE05_CHECKS_OK" : "HOLLOW_STAGE05_CHECKS_FAILED");
            }
            if (SessionState.GetBool("Hollow.CoreAcceptanceChecks.Run", false))
            {
                SessionState.SetBool("Hollow.CoreAcceptanceChecks.Run", false);
                Debug.Log(success ? "HOLLOW_CORE_ACCEPTANCE_CHECKS_OK" : "HOLLOW_CORE_ACCEPTANCE_CHECKS_FAILED");
            }
            if (SessionState.GetBool("Hollow.PuzzlePolishChecks.Run", false))
            {
                SessionState.SetBool("Hollow.PuzzlePolishChecks.Run", false);
                Debug.Log(success ? "HOLLOW_PUZZLE_POLISH_CHECKS_OK" : "HOLLOW_PUZZLE_POLISH_CHECKS_FAILED");
            }
            if (SessionState.GetBool("Hollow.AnimationChecks.Run", false))
            {
                SessionState.SetBool("Hollow.AnimationChecks.Run", false);
                Debug.Log(success ? "HOLLOW_ANIMATION_CHECKS_OK" : "HOLLOW_ANIMATION_CHECKS_FAILED");
            }
            if(SessionState.GetBool("Hollow.QuaterniusChecks.Run",false))
            {
                SessionState.SetBool("Hollow.QuaterniusChecks.Run",false);
                Debug.Log(success ? "HOLLOW_QUATERNIUS_CHECKS_OK" : "HOLLOW_QUATERNIUS_CHECKS_FAILED");
            }
            if(SessionState.GetBool("Hollow.WeaponStylesChecks.Run",false))
            {
                SessionState.SetBool("Hollow.WeaponStylesChecks.Run",false);
                Debug.Log(success ? "HOLLOW_WEAPON_STYLES_CHECKS_OK" : "HOLLOW_WEAPON_STYLES_CHECKS_FAILED");
            }
            if(SessionState.GetBool(WeaponVisualPolishChecks.Flag,false))
            {
                SessionState.SetBool(WeaponVisualPolishChecks.Flag,false);
                Debug.Log(success ? "HOLLOW_WEAPON_VISUAL_POLISH_CHECKS_OK" : "HOLLOW_WEAPON_VISUAL_POLISH_CHECKS_FAILED");
            }
            if(SessionState.GetBool(ComboCombatChecks.Flag,false))
            {SessionState.SetBool(ComboCombatChecks.Flag,false);Debug.Log(success?"HOLLOW_COMBO_COMBAT_CHECKS_OK":"HOLLOW_COMBO_COMBAT_CHECKS_FAILED");}
            if(SessionState.GetBool(HumanoidAnimationChecks.Flag,false))
            {SessionState.SetBool(HumanoidAnimationChecks.Flag,false);Debug.Log(success?"HOLLOW_HUMANOID_ANIMATION_CHECKS_OK":"HOLLOW_HUMANOID_ANIMATION_CHECKS_FAILED");}
            if (SessionState.GetBool(EnemyVisualChecks.Flag, false))
            { SessionState.SetBool(EnemyVisualChecks.Flag, false); Debug.Log(success ? "HOLLOW_ENEMY_VISUAL_12C2_CHECKS_OK" : "HOLLOW_ENEMY_VISUAL_12C2_CHECKS_FAILED"); }
            if (SessionState.GetBool(EnemyVarietyChecks.Flag, false))
            { SessionState.SetBool(EnemyVarietyChecks.Flag, false); Debug.Log(success ? "HOLLOW_ENEMY_VARIETY_12C3_CHECKS_OK" : "HOLLOW_ENEMY_VARIETY_12C3_CHECKS_FAILED"); }
            SessionState.SetBool(EnemyVarietyChecks.GateOnly,false);
            if(SessionState.GetBool(LivingDungeonChecks.Flag,false))
            {SessionState.SetBool(LivingDungeonChecks.Flag,false);Debug.Log(success?"HOLLOW_LIVING_DUNGEON_12C4_CHECKS_OK":"HOLLOW_LIVING_DUNGEON_12C4_CHECKS_FAILED");}
            SessionState.SetInt(LivingDungeonChecks.GateFlag,0);
            if(SessionState.GetBool(AtmosphereChecks.Flag,false))Debug.Log(success?"HOLLOW_ATMOSPHERE_12C5_CHECKS_OK":"HOLLOW_ATMOSPHERE_12C5_CHECKS_FAILED");
            SessionState.SetBool(AtmosphereChecks.Flag,false);SessionState.SetBool(AtmosphereChecks.Baseline,false);SessionState.SetInt(AtmosphereChecks.Gate,0);
            if(SessionState.GetBool(ConnectedWorldChecks.Flag,false))Debug.Log(success?"HOLLOW_CONNECTED_WORLD_12C6_CHECKS_OK":"HOLLOW_CONNECTED_WORLD_12C6_CHECKS_FAILED");
            if(SessionState.GetInt(ConnectedWorldChecks.Flag+".Gate",0)>0)Debug.Log(success?"HOLLOW_CONNECTED_PAIR_GATE_OK":"HOLLOW_CONNECTED_PAIR_GATE_FAILED");
            SessionState.SetBool(ConnectedWorldChecks.Flag,false);SessionState.SetBool(ConnectedWorldChecks.Baseline,false);SessionState.SetInt(ConnectedWorldChecks.Flag+".Gate",0);
            if(SessionState.GetBool(ParryAnimationChecks.Flag,false))Debug.Log(success?"HOLLOW_PARRY_ANIMATION_13A1_CHECKS_OK":"HOLLOW_PARRY_ANIMATION_13A1_CHECKS_FAILED");
            SessionState.SetBool(ParryAnimationChecks.Flag,false);SessionState.SetBool(ParryAnimationChecks.Only,false);
            EditorApplication.Exit(success ? 0 : 1);
        }
        private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException("STAGE01_FAILED: " + message); }
        private static void Button(ButtonControl control, bool down)
        {
            using (StateEvent.From(control.device, out var evt)) { control.WriteValueIntoEvent(down ? 1f : 0f, evt); InputSystem.QueueEvent(evt); } InputSystem.Update();
        }
        private static void Position(Vector3 position, float yaw = 0)
        {
            var body = player.GetComponent<CharacterController>(); body.enabled = false; player.transform.SetPositionAndRotation(position, Quaternion.Euler(0, yaw, 0));
            body.enabled = true; hp.ResetHealth(); player.ResetCombat(); Physics.SyncTransforms();
        }
        private static IEnumerator Walk(Vector3 target)
        {
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad", pad);
            for (int i = 0; i < 1200; i++)
            {
                Vector3 delta = Vector3.ProjectOnPlane(target - player.transform.position, Vector3.up);
                if (delta.magnitude < .18f) { InputSystem.QueueDeltaStateEvent(pad.leftStick, Vector2.zero); InputSystem.Update(); yield break; }
                Require(!hp.IsDead && player.transform.position.y > -.1f && player.transform.position.y < .4f, "Walk alive/on floor");
                Vector3 forward = Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up).normalized, right = Vector3.Cross(Vector3.up, forward);
                InputSystem.QueueDeltaStateEvent(pad.leftStick, new Vector2(Vector3.Dot(delta.normalized, right), Vector3.Dot(delta.normalized, forward))); InputSystem.Update();
                yield return null;
            }
            throw new InvalidOperationException("STAGE01_FAILED: blocked physical route to " + target + " at " + player.transform.position);
        }
        private static bool Path(Vector3 from, Vector3 to)
        {
            var path = new NavMeshPath(); return NavMesh.CalculatePath(from, to, NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete;
        }
        private static IEnumerator Gameplay()
        {
            if(SessionState.GetBool(ParryAnimationChecks.Only,false)){var parryCapture=ParryAnimationChecks.Gameplay();while(parryCapture.MoveNext())yield return parryCapture.Current;yield break;}
            if(SessionState.GetBool(ConnectedWorldChecks.Baseline,false)){var baseline=ConnectedWorldChecks.Gameplay();while(baseline.MoveNext())yield return baseline.Current;yield break;}
            if(SessionState.GetBool(AtmosphereChecks.Baseline,false)){var baseline=AtmosphereChecks.Gameplay();while(baseline.MoveNext())yield return baseline.Current;yield break;}
            if(SessionState.GetBool(EnemyVarietyChecks.GateOnly,false))
            {int n=SessionState.GetInt(EnemyVarietyChecks.Flag+".Gate",1);var population=EnemyVarietyChecks.Gameplay(n,n);while(population.MoveNext())yield return population.Current;yield break;}
            for (int i = 0; i < 60; i++) yield return null;
            Require(hp.CurrentHP == 100 && enemies.All(e => e.State == EnemyState.Idle), "Unfair starting attack");
            Require(stage.Objective == StageObjective.ExploreDungeon && !stage.HasKey && !stage.GateUnlocked && !gate.IsOpen, "Initial progression");
            Require(!stage.CollectKey() && !stage.CompleteStage(), "Progression skipped");
            Require(!Path(new Vector3(0, 0, 44), new Vector3(0, 0, 50)), "Closed gate NavMesh passable");
            Require(Path(Vector3.zero, new Vector3(28, 0, 42)), "No key route on NavMesh");
            Position(new Vector3(0, .05f, 44));
            var body = player.GetComponent<CharacterController>();
            for (int i = 0; i < 50; i++) { body.Move(Vector3.forward * .1f); yield return null; }
            Require(player.transform.position.z < 46, "Player crossed closed gate");
            Require(!stage.CompleteStage(), "Early exit accepted");
            // Actual Skeleton combat at its authored introductory encounter.
            Position(new Vector3(2, .05f, 18.5f)); var enemy = enemies[0];
            for (int i = 0; i < 180 && hp.CurrentHP == 100; i++) yield return null;
            Require(hp.CurrentHP == 93, "Skeleton detection/windup/damage 7");
            enemy.ResetEnemy(); Position(new Vector3(2, .05f, 18.5f));
            for (int i = 0; i < 150 && enemy.State != EnemyState.Windup; i++) yield return null;
            Require(enemy.State == EnemyState.Windup, "Skeleton parry windup");
            while (enemy.StateRemaining > .1f) yield return null;
            Button(keyboard.fKey, true); yield return null; Button(keyboard.fKey, false);
            for (int i = 0; i < 12; i++) yield return null;
            Require(hp.CurrentHP == 100 && enemy.State == EnemyState.Staggered, "Real F parry");
            for (int i = 0; i < 25; i++) yield return null;
            Require(player.TryAttack(false) && enemy.Health.CurrentHP == 32, "Sword damage 8 to Skeleton");
            for (int i = 0; i < 18; i++) yield return null;
            Require(player.TryDodge() && hp.IsInvulnerable, "Dodge available");
            for (int i = 0; i < 25; i++) yield return null;
            Require(player.State == CombatState.Normal, "Dodge lock stuck");
            Debug.Log("STAGE01_PASS: safe spawn, closed gate player/NavMesh blocking, real Skeleton damage, F parry, sword and dodge");
            // Actual agent traversal round the authored hall pillar (not only a calculated path).
            var hallEnemy = enemies[1]; enemy.Health.TakeDamage(999);
            hallEnemy.ResetEnemy(); Require(hallEnemy.GetComponent<NavMeshAgent>().Warp(new Vector3(-8, .05f, 32)), "Pillar setup navmesh");
            Position(new Vector3(-4, .05f, 32)); hp.GrantInvulnerability(10);
            hallEnemy.enabled = false;
            var traversalAgent = hallEnemy.GetComponent<NavMeshAgent>(); traversalAgent.isStopped = false;
            traversalAgent.stoppingDistance = 1; traversalAgent.SetDestination(player.transform.position);
            for (int i = 0; i < 420 && Vector3.Distance(hallEnemy.transform.position, player.transform.position) > 2; i++)
            {
                Vector3 p = hallEnemy.transform.position;
                foreach (var collider in Physics.OverlapCapsule(p + Vector3.up * .4f, p + Vector3.up * 1.3f, .34f, ~0, QueryTriggerInteraction.Ignore))
                    Require(collider.GetComponentInParent<Health>() != null, "Agent penetrates " + collider.name);
                yield return null;
            }
            Require(Vector3.Distance(hallEnemy.transform.position, player.transform.position) <= 2, "Actual pillar traversal failed");
            hallEnemy.enabled = true;
            Debug.Log("STAGE01_PASS: actual Skeleton traversal around hall pillar with capsule clearance");
            hp.ClearInvulnerability(); hp.TakeDamage(999); hud.Respawn(); yield return null;
            Require(!hallEnemy.Health.IsDead && hallEnemy.State == EnemyState.Idle && enemy.Health.IsDead, "Respawn living/dead enemy policy");
            Require(Vector3.Distance(hallEnemy.transform.position, new Vector3(-4, 0, 36)) < .2f, "Respawn enemy not returned home");
            for (int i = 0; i < 150; i++) yield return null;
            Require(hp.CurrentHP == hp.MaxHP && !hp.IsInvulnerable, "Respawn safety or invulnerability expiry");
            Require(player.GetComponent<ParrySystem>().TryParry(), "Parry unavailable after respawn");
            for (int i = 0; i < 35; i++) yield return null;
            Require(player.State == CombatState.Normal, "Respawn parry lock");
            Debug.Log("STAGE01_PASS: living enemy reset, dead enemy retained, respawn safety expiry and parry recovery");
            hud.Restart(); for (int i = 0; i < 10; i++) yield return null;
            // Clear actors for a separate deterministic, uninterrupted input-driven level traversal.
            foreach (var e in enemies) e.Health.TakeDamage(999);
            foreach (var target in new[] { new Vector3(0, 0, 8), new Vector3(0, 0, 12), new Vector3(2, 0, 24), new Vector3(4, 0, 28) })
            { var walk = Walk(target); while (walk.MoveNext()) yield return walk.Current; }
            Require(stage.Objective == StageObjective.FindGate, "Hall arrival objective");
            Require(player.GetComponent<PlayerRespawn>().ActiveCheckpoint.name == "HallCheckpoint", "Hall checkpoint not activated");
            foreach (var target in new[] { new Vector3(0, 0, 32), new Vector3(0, 0, 44) })
            { var walk = Walk(target); while (walk.MoveNext()) yield return walk.Current; }
            Button(pad.buttonWest, true); yield return null; Button(pad.buttonWest, false); yield return null;
            Require(stage.Objective == StageObjective.LocateKey && !stage.GateUnlocked, "Square locked gate feedback/objective");
            foreach (var target in new[] { new Vector3(0, 0, 36), new Vector3(16, 0, 36), new Vector3(28, 0, 36), new Vector3(28, 0, 40.2f) })
            { var walk = Walk(target); while (walk.MoveNext()) yield return walk.Current; }
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse", keyboard, mouse);
            // Interaction cannot pass a solid obstruction or run during pause/death.
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube); wall.transform.position = new Vector3(28, 1, 41); wall.transform.localScale = new Vector3(3, 2, .15f); Physics.SyncTransforms();
            Require(!interaction.TryInteract(), "Interaction through wall"); UnityEngine.Object.Destroy(wall); yield return null;
            hud.SetPaused(true); Require(!interaction.TryInteract() && !stage.CollectKey(), "Paused interaction"); hud.SetPaused(false); yield return null;
            hp.TakeDamage(999); Require(!interaction.TryInteract() && !stage.CollectKey(), "Dead interaction");
            hud.Respawn(); yield return null;
            Require(hp.CurrentHP == hp.MaxHP && hp.IsInvulnerable && player.State == CombatState.Normal, "Respawn safety/control");
            Require(stage.Objective == StageObjective.LocateKey, "Objective lost on death");
            // Repeat physical storage route from the activated checkpoint.
            foreach (var target in new[] { new Vector3(4, 0, 36), new Vector3(16, 0, 36), new Vector3(28, 0, 36), new Vector3(28, 0, 40.2f) })
            { var walk = Walk(target); while (walk.MoveNext()) yield return walk.Current; }
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse", keyboard, mouse);
            Button(keyboard.eKey, true); yield return null;
            for (int i = 0; i < 8; i++) yield return null;
            Button(keyboard.eKey, false); yield return null;
            Require(stage.HasKey && stage.PickupCount == 1 && stage.Objective == StageObjective.UnlockGate, "E key pickup/order/held dedup");
            Require(!stage.CollectKey(), "Duplicate pickup");
            hp.TakeDamage(999); hud.Respawn(); yield return null;
            Require(stage.HasKey && stage.Objective == StageObjective.UnlockGate, "Key lost after respawn");
            foreach (var target in new[] { new Vector3(0, 0, 32), new Vector3(0, 0, 44) })
            { var walk = Walk(target); while (walk.MoveNext()) yield return walk.Current; }
            Button(pad.buttonWest, true); yield return null; Button(pad.buttonWest, false); yield return null;
            Require(stage.GateUnlocked && !gate.IsOpen && stage.Objective == StageObjective.ReachExit, "Unlock/animation state");
            for (int i = 0; i < 120; i++) yield return null;
            Require(gate.IsOpen && Path(new Vector3(0, 0, 44), new Vector3(0, 0, 58)), "Opened gate NavMesh path");
            hp.ClearInvulnerability(); hp.TakeDamage(999); hud.Respawn(); yield return null;
            Require(stage.GateUnlocked && gate.IsOpen && stage.HasKey, "Gate/key persistence");
            Debug.Log("STAGE01_PASS: virtual stick physical chamber/hall/storage/return routes, checkpoint, E/Square, LOS, pause/death, key/gate persistence");
            foreach (var target in new[] { new Vector3(0, 0, 32), new Vector3(0, 0, 44), new Vector3(0, 0, 50), new Vector3(0, 0, 56.5f) })
            { var walk = Walk(target); while (walk.MoveNext()) yield return walk.Current; }
            for (int i = 0; i < 40 && !stage.IsComplete; i++) { body.Move(Vector3.forward * .1f); yield return null; }
            Require(stage.IsComplete && stage.CompletionCount == 1 && Time.timeScale == 0 && stage.CompletedObjectives == 5, "Exit completion freeze");
            Require(!stage.CompleteStage() && !player.TryAttack(false) && !interaction.TryInteract(), "Completion duplicates/actions");
            InputSystem.QueueDeltaStateEvent(pad.leftStick, Vector2.zero); InputSystem.Update();
            Button(pad.buttonSouth, true); yield return null; Button(pad.buttonSouth, false); yield return null;
            Require(!stage.HasKey && !stage.GateUnlocked && !gate.IsOpen && stage.Objective == StageObjective.ExploreDungeon && stage.CompletionCount == 0 && stage.PickupCount == 0, "Restart progression");
            Require(Time.timeScale == 1 && player.State == CombatState.Normal && player.GetComponent<PlayerRespawn>().ActiveCheckpoint.name == "AwakeningCheckpoint", "Restart input/checkpoint");
            Require(enemies.All(e => e.gameObject.activeSelf && !e.Health.IsDead), "Restart enemies");
            for (int i = 0; i < 60; i++) yield return null;
            Require(hp.CurrentHP == 100 && !Path(new Vector3(0, 0, 44), new Vector3(0, 0, 50)), "Restart safe spawn and gate navigation");
            Debug.Log("STAGE01_PASS: actual exit trigger, completion dedup/freeze, virtual Cross Restart Stage restores all state and enemies");
            var pickupChecks = KeyPickupDirections();
            while (pickupChecks.MoveNext()) yield return pickupChecks.Current;
            if (SessionState.GetBool("Hollow.RpgChecks.Run", false))
            {
                var rpgChecks = RpgChecks.Gameplay(keyboard, mouse, pad);
                while (rpgChecks.MoveNext()) yield return rpgChecks.Current;
            }
            if (SessionState.GetBool("Hollow.MemoryChecks.Run", false))
            {
                var memoryChecks = MemoryChecks.Gameplay(keyboard, mouse, pad);
                while (memoryChecks.MoveNext()) yield return memoryChecks.Current;
            }
            if (SessionState.GetBool("Hollow.Stage02Checks.Run", false))
            {
                var stage02Checks = Stage02Checks.Gameplay(keyboard, mouse, pad);
                while (stage02Checks.MoveNext()) yield return stage02Checks.Current;
            }
            if (SessionState.GetBool("Hollow.Stage03Checks.Run", false))
            {
                var stage03Checks = Stage03Checks.Gameplay(keyboard, mouse, pad);
                while (stage03Checks.MoveNext()) yield return stage03Checks.Current;
            }
            if (SessionState.GetBool("Hollow.Stage04Checks.Run", false))
            {
                var stage04Checks = Stage04Checks.Gameplay(keyboard, mouse, pad);
                while (stage04Checks.MoveNext()) yield return stage04Checks.Current;
            }
            if (SessionState.GetBool("Hollow.Stage05Checks.Run", false))
            {
                var stage05Checks = Stage05Checks.Gameplay(keyboard, mouse, pad);
                while (stage05Checks.MoveNext()) yield return stage05Checks.Current;
            }
            if (SessionState.GetBool("Hollow.CoreAcceptanceChecks.Run", false))
            {
                var coreChecks = CoreAcceptanceChecks.Gameplay(keyboard, mouse, pad);
                while (coreChecks.MoveNext()) yield return coreChecks.Current;
            }
            if (SessionState.GetBool("Hollow.PuzzlePolishChecks.Run", false))
            {
                var puzzleChecks = PuzzlePolishChecks.Gameplay(keyboard, mouse);
                while (puzzleChecks.MoveNext()) yield return puzzleChecks.Current;
            }
            if (SessionState.GetBool("Hollow.AnimationChecks.Run", false))
            {
                var animationChecks = AnimationChecks.Gameplay(keyboard, mouse);
                while (animationChecks.MoveNext()) yield return animationChecks.Current;
            }
            if(SessionState.GetBool("Hollow.WeaponStylesChecks.Run",false))
            {
                var weaponChecks=WeaponStylesChecks.Gameplay(keyboard,mouse,pad);
                while(weaponChecks.MoveNext())yield return weaponChecks.Current;
            }
            if(SessionState.GetBool(WeaponVisualPolishChecks.Flag,false))
            {
                var polishChecks=WeaponVisualPolishChecks.Gameplay();
                while(polishChecks.MoveNext())yield return polishChecks.Current;
            }
            if(SessionState.GetBool(ComboCombatChecks.Flag,false))
            {
                var comboChecks=ComboCombatChecks.Gameplay(keyboard,mouse,pad);
                while(comboChecks.MoveNext())yield return comboChecks.Current;
            }
            if(SessionState.GetBool(HumanoidAnimationChecks.Flag,false))
            {
                var humanoidChecks=HumanoidAnimationChecks.Gameplay(keyboard,mouse,pad);
                while(humanoidChecks.MoveNext())yield return humanoidChecks.Current;
            }
            if (SessionState.GetBool(EnemyVisualChecks.Flag, false))
            { var visuals = EnemyVisualChecks.Gameplay(); while (visuals.MoveNext()) yield return visuals.Current; }
            if (SessionState.GetBool(EnemyVarietyChecks.Flag, false))
            { var population = EnemyVarietyChecks.Gameplay(); while (population.MoveNext()) yield return population.Current; }
            int environmentGate=SessionState.GetInt(LivingDungeonChecks.GateFlag,0);
            if(environmentGate>0)
            {var population=EnemyVarietyChecks.Gameplay(environmentGate,environmentGate);while(population.MoveNext())yield return population.Current;}
            if(environmentGate>0||SessionState.GetBool(LivingDungeonChecks.Flag,false))
            {var environment=LivingDungeonChecks.Gameplay(environmentGate>0?environmentGate:1,environmentGate>0?environmentGate:5);while(environment.MoveNext())yield return environment.Current;}
            if(AtmosphereChecks.Active){var atmosphere=AtmosphereChecks.Gameplay();while(atmosphere.MoveNext())yield return atmosphere.Current;}
            if(ConnectedWorldChecks.Active||SessionState.GetBool(ParryAnimationChecks.Flag,false)){var connected=ConnectedWorldChecks.Gameplay();while(connected.MoveNext())yield return connected.Current;}
            if(SessionState.GetBool(ParryAnimationChecks.Flag,false)){var parryCheck=ParryAnimationChecks.Gameplay();while(parryCheck.MoveNext())yield return parryCheck.Current;}
        }
        private static IEnumerator KeyPickupDirections()
        {
            var key = UnityEngine.Object.FindAnyObjectByType<StageKey>();
            Require(Mathf.Approximately(key.GetInteractionRadius(2.3f), 2.5f), "Default key radius must be 2.5");
            string[] directions = { "north", "northeast", "east", "southeast", "south", "southwest", "west", "northwest" };
            for (int device = 0; device < 2; device++) for (int direction = 0; direction < directions.Length; direction++)
            {
                hud.Restart(); yield return null;
                Require(key.gameObject.activeSelf && !stage.HasKey && stage.PickupCount == 0, "Key restart reset");
                foreach (var enemy in enemies) enemy.Health.TakeDamage(999);
                if (device == 0) player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse", keyboard, mouse);
                else player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad", pad);
                ButtonControl button = device == 0 ? keyboard.eKey : pad.buttonWest;
                float yaw = direction * 45;
                Vector3 offset = Quaternion.Euler(0, yaw, 0) * Vector3.forward;
                Vector3 point = key.transform.position + offset * 2.45f + Vector3.up * .05f;
                Position(point, yaw); yield return null;
                // Validate front/back/side-facing at each compass position without changing distance.
                for (int facing = 0; facing < 4; facing++)
                {
                    player.transform.rotation = Quaternion.Euler(0, yaw + facing * 90, 0);
                    interaction.RefreshTarget();
                    Require(interaction.Current == key && interaction.Current.InputPrompt == "[E] Pick Up Forsaken Gate Key  |  [Square]", "Key prompt/facing " + directions[direction]);
                }
                player.transform.rotation = Quaternion.Euler(0, yaw, 0); // Face away for actual pickup.
                Button(button, true); yield return null; Button(button, false); yield return null;
                Require(!stage.HasKey && stage.Objective == StageObjective.ExploreDungeon, "Early input bypasses inspect gate requirement");
                // Hall objective and locked-gate inspection through the actual trigger/input path.
                Position(new Vector3(0, .05f, 28)); yield return null; yield return null;
                Require(stage.Objective == StageObjective.FindGate, "Directional setup hall trigger");
                Position(new Vector3(0, .05f, 43.1f)); yield return null;
                interaction.RefreshTarget(); Require(interaction.Current == null, "Key radius leaked to gate at 2.4 units");
                Position(new Vector3(0, .05f, 44)); yield return null;
                interaction.RefreshTarget(); Require(interaction.Current is StageGateInteraction && interaction.Current.InputPrompt == "E / Square — Inspect Locked Gate", "Gate prompt changed");
                Button(button, true); yield return null; Button(button, false); yield return null;
                Require(stage.Objective == StageObjective.LocateKey, "Gate inspection input");
                Position(key.transform.position + offset * 2.55f + Vector3.up * .05f, yaw); yield return null;
                interaction.RefreshTarget(); Require(interaction.Current == null, "Outside key radius prompt");
                Button(button, true); yield return null; Button(button, false); yield return null;
                Require(!stage.HasKey, "Outside radius pickup");
                Position(point, yaw); yield return null;
                // Configurability is verified at runtime, without saving changes to the authored scene.
                var settings = new SerializedObject(key); settings.FindProperty("interactionRadius").floatValue = 2;
                settings.ApplyModifiedPropertiesWithoutUndo(); interaction.RefreshTarget();
                Require(interaction.Current == null, "Configured radius ignored");
                settings.FindProperty("interactionRadius").floatValue = 2.5f; settings.ApplyModifiedPropertiesWithoutUndo();
                var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wall.transform.SetPositionAndRotation(key.transform.position + offset * 1.2f + Vector3.up, Quaternion.Euler(0, yaw, 0));
                wall.transform.localScale = new Vector3(2, 2, .15f); Physics.SyncTransforms();
                interaction.RefreshTarget(); Require(interaction.Current == null, "Wall prompt " + directions[direction]);
                Button(button, true); yield return null; Button(button, false); yield return null;
                Require(!stage.HasKey, "Wall pickup " + directions[direction]);
                UnityEngine.Object.Destroy(wall); yield return null;
                hud.SetPaused(true);
                Button(button, true); yield return null; Button(button, false); yield return null;
                Require(!stage.HasKey && interaction.Current == null, "Paused key input");
                hud.SetPaused(false); yield return null;
                hp.ClearInvulnerability(); hp.TakeDamage(999);
                Button(button, true); yield return null; Button(button, false); yield return null;
                Require(!stage.HasKey && interaction.Current == null, "Dead key input");
                hud.Respawn(); yield return null; Position(point, yaw); yield return null;
                Require(Vector3.Dot(player.transform.forward, (key.transform.position - player.transform.position).normalized) < -.99f, "Pickup must face away");
                interaction.RefreshTarget(); Require(interaction.Current == key, "Valid key target before input");
                Button(button, true); yield return null;
                Require(stage.HasKey && stage.PickupCount == 1 && !key.gameObject.activeSelf && stage.Objective == StageObjective.UnlockGate, "Single press pickup " + directions[direction]);
                for (int held = 0; held < 5; held++) yield return null;
                Button(button, false); yield return null;
                Button(button, true); yield return null; Button(button, false); yield return null;
                Require(stage.PickupCount == 1 && interaction.Current == null && !stage.CollectKey(), "Duplicate pickup/prompt");
                hp.ClearInvulnerability(); hp.TakeDamage(999); hud.Respawn(); yield return null;
                Require(stage.HasKey && stage.Objective == StageObjective.UnlockGate && !key.gameObject.activeSelf, "Directional pickup respawn persistence");
                Debug.Log($"STAGE01_KEY_PASS: {directions[direction]}, {(device == 0 ? "E" : "virtual DS4 Square")}, facing away, radius/prompt/LOS/pause/death/order/dedup/persistence");
            }
            hud.Restart(); yield return null;
            Require(key.gameObject.activeSelf && !stage.HasKey && stage.PickupCount == 0 && stage.Objective == StageObjective.ExploreDungeon, "Final key restart");
        }
    }
}

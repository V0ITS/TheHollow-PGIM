using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Player;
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
    public static class EnemyParryChecks
    {
        private const string Running = "Hollow.EnemyChecks.Running";
        private static IEnumerator checks;
        private static PlayerCombat player;
        private static ParrySystem parry;
        private static Health hp;
        private static EnemyEncounterHUD selector;
        private static CombatHUD hud;
        private static EnemyBrain enemy;
        private static Keyboard keyboard;
        private static Mouse mouse;
        private static DualShockGamepad pad;
        private static int lastFrame;
        private static double deadline;
        private static bool failed;
        private static InputSettings.UpdateMode oldMode;
        private static InputSettings.BackgroundBehavior oldBackground;
        private static InputSettings.EditorInputBehaviorInPlayMode oldEditor;
        public static void RunSkeletonGate()
        {
            SessionState.SetBool("Hollow.EnemyChecks.GateOnly", true); Run();
        }
        public static void Run()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Batch only.");
            var files = Directory.GetFiles("Assets/_Project/Scenes", "*.unity")
                .Concat(Directory.GetFiles(EnemyCombatTestGenerator.Root))
                .Concat(new[] { EnemyCombatTestGenerator.InputPath, "Assets/_Project/Prefabs/Player/Ethan.prefab" }).ToArray();
            var before = files.Select(File.ReadAllBytes).ToArray();
            EnemyCombatTestGenerator.Generate();
            for (int i = 0; i < files.Length; i++) Require(before[i].SequenceEqual(File.ReadAllBytes(files[i])), "Rerun modified " + files[i]);
            var scene = EditorSceneManager.OpenScene(EnemyCombatTestGenerator.ScenePath);
            foreach (var root in scene.GetRootGameObjects()) foreach (var child in root.GetComponentsInChildren<Transform>(true))
                Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject) == 0, "Missing script " + child.name);
            var input = AssetDatabase.LoadAssetAtPath<InputActionAsset>(EnemyCombatTestGenerator.InputPath);
            var action = input.FindAction("Gameplay/Parry", true);
            Require(action.bindings.Any(b => b.path == "<Keyboard>/f") && action.bindings.Any(b => b.path == "<Gamepad>/leftShoulder"), "Parry bindings");
            Require(UnityEngine.Object.FindObjectsByType<EnemyBrain>().Length == 1, "Only one enemy should start active");
            Debug.Log("ENEMY_PASS: safe rerun, scene references/scripts, one active enemy and additive parry bindings");
            SessionState.SetBool(Running, true); Attach(); EditorApplication.EnterPlaymode();
        }
        [InitializeOnLoadMethod]
        private static void Attach()
        {
            if (!SessionState.GetBool(Running, false)) return;
            deadline = EditorApplication.timeSinceStartup + 240;
            EditorApplication.playModeStateChanged -= OnState; EditorApplication.playModeStateChanged += OnState;
            EditorApplication.update -= Watch; EditorApplication.update += Watch;
            Application.logMessageReceived -= Log; Application.logMessageReceived += Log;
        }
        private static void Log(string message, string trace, LogType type)
        { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) failed = true; }
        private static void Watch()
        {
            if (failed) Finish(false);
            else if (EditorApplication.timeSinceStartup > deadline) { Debug.LogError("ENEMY_FAILED: timeout"); Finish(false); }
        }
        private static void OnState(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.EnteredPlayMode) return;
            oldMode = InputSystem.settings.updateMode; oldBackground = InputSystem.settings.backgroundBehavior; oldEditor = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keyboard = InputSystem.AddDevice<Keyboard>(); mouse = InputSystem.AddDevice<Mouse>(); pad = InputSystem.AddDevice<DualShockGamepad>();
            player = UnityEngine.Object.FindAnyObjectByType<PlayerCombat>(); hp = player.GetComponent<Health>(); parry = player.GetComponent<ParrySystem>();
            hud = UnityEngine.Object.FindAnyObjectByType<CombatHUD>(); selector = UnityEngine.Object.FindAnyObjectByType<EnemyEncounterHUD>(); enemy = selector.SelectedEnemy;
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse", keyboard, mouse);
            Time.captureDeltaTime = 1f / 60f; lastFrame = -1; checks = CheckGameplay();
            var loop = PlayerLoop.GetCurrentPlayerLoop();
            for (int i = 0; i < loop.subSystemList.Length; i++) if (loop.subSystemList[i].type == typeof(UnityEngine.PlayerLoop.Update))
            {
                var systems = loop.subSystemList[i].subSystemList.ToList(); systems.Add(new PlayerLoopSystem { type = typeof(EnemyParryChecks), updateDelegate = Advance });
                loop.subSystemList[i].subSystemList = systems.ToArray();
            }
            PlayerLoop.SetPlayerLoop(loop);
        }
        private static void Advance()
        {
            if (!SessionState.GetBool(Running, false) || Time.frameCount == lastFrame) return;
            lastFrame = Time.frameCount;
            try { InputSystem.Update(); if (!checks.MoveNext()) Finish(true); }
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
            bool gate = SessionState.GetBool("Hollow.EnemyChecks.GateOnly", false);
            SessionState.SetBool("Hollow.EnemyChecks.GateOnly", false);
            Debug.Log(success ? (gate ? "HOLLOW_SKELETON_PARRY_GATE_OK" : "HOLLOW_ENEMY_PARRY_CHECKS_OK") : "HOLLOW_ENEMY_PARRY_CHECKS_FAILED");
            if (SessionState.GetBool(EnemyVisualChecks.Flag, false))
            { SessionState.SetBool(EnemyVisualChecks.Flag, false); Debug.Log(success ? "HOLLOW_ENEMY_VISUAL_GATE_OK count=" + SessionState.GetInt(EnemyVisualChecks.Flag + ".Count", 0) : "HOLLOW_ENEMY_VISUAL_GATE_FAILED"); }
            EditorApplication.Exit(success ? 0 : 1);
        }
        private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException("ENEMY_FAILED: " + message); }
        private static void Button(ButtonControl control, bool down)
        {
            using (StateEvent.From(control.device, out var evt)) { control.WriteValueIntoEvent(down ? 1f : 0f, evt); InputSystem.QueueEvent(evt); }
            InputSystem.Update();
        }
        private static void Position(Vector3 position, float yaw = 0)
        {
            var body = player.GetComponent<CharacterController>(); body.enabled = false; player.transform.SetPositionAndRotation(position, Quaternion.Euler(0, yaw, 0));
            body.enabled = true; hp.ResetHealth(); player.ResetCombat(); Physics.SyncTransforms();
        }
        private static void EnemyPosition(Vector3 position)
        {
            Require(enemy.GetComponent<NavMeshAgent>().Warp(position), "Agent warp onto navigation"); Physics.SyncTransforms();
        }
        private static IEnumerator CheckGameplay()
        {
            for (int i = 0; i < 20; i++) yield return null;
            Require(enemy.State == EnemyState.Idle, "Initial idle/detection range");
            Require(enemy.GetComponent<NavMeshAgent>().isOnNavMesh, "Baked navigation loaded");
            var states = new HashSet<EnemyState>(); enemy.OnStateChanged += state => states.Add(state);
            Position(new Vector3(0, 0.05f, 0));
            for (int i = 0; i < 240 && hp.CurrentHP == 100; i++) yield return null;
            Require(hp.CurrentHP == 93, "Skeleton attack should deal 12 - 5 = 7");
            for (int i = 0; i < 12; i++) yield return null;
            Require(states.Contains(EnemyState.Alert) && states.Contains(EnemyState.Chase) && states.Contains(EnemyState.Windup) && states.Contains(EnemyState.Attack) && states.Contains(EnemyState.Recovery), "AI transitions");
            Require(hp.CurrentHP == 93, "Attack applied multiple damage hits");
            Debug.Log("ENEMY_PASS: Skeleton idle/alert/chase/windup/attack/recovery and single 7-damage hit");

            // Let a real telegraphed skeleton strike into a timed F parry.
            enemy.ResetEnemy(); Position(new Vector3(0, 0.05f, 4.5f));
            for (int i = 0; i < 120 && enemy.State != EnemyState.Windup; i++) yield return null;
            Require(enemy.State == EnemyState.Windup, "Skeleton windup for timed parry");
            for (int i = 0; i < 60 && enemy.StateRemaining > 0.1f; i++) yield return null;
            int successes = 0; parry.OnSucceeded += () => successes++;
            Button(keyboard.fKey, true); for (int i = 0; i < 2; i++) yield return null; Button(keyboard.fKey, false);
            Require(parry.IsActive, "F parry active window");
            for (int i = 0; i < 12; i++) yield return null;
            Require(hp.CurrentHP == 100 && enemy.State == EnemyState.Staggered && successes == 1, "Real attack parry cancellation and stagger");
            Vector3 staggerPosition = enemy.transform.position;
            for (int i = 0; i < 35; i++) yield return null;
            Require(enemy.State == EnemyState.Staggered && Vector3.Distance(staggerPosition, enemy.transform.position) < 0.02f, "Stagger movement/attack stopped");
            for (int i = 0; i < 35; i++) yield return null;
            Require(enemy.State != EnemyState.Staggered && player.State == CombatState.Normal, "Stagger/parry recovery");
            Debug.Log("ENEMY_PASS: F timed real Skeleton parry, zero damage, one-second stagger and recovery");

            enemy.enabled = false; Position(new Vector3(0, 0.05f, 0)); EnemyPosition(new Vector3(0, 0.05f, 1.4f));
            int beforeSuccess = successes; Require(parry.TryParry(), "Parry ready");
            var hit = new IncomingHit(enemy.Health, 12, true);
            Require(IncomingHitResolver.Resolve(hit, hp, enemy.transform.position + Vector3.up * 0.9f) == HitResult.Parried, "Central resolver parry");
            Require(IncomingHitResolver.Resolve(hit, hp, enemy.transform.position) == HitResult.Duplicate && successes == beforeSuccess + 1, "Duplicate parry effects");
            Require(!parry.TryParry() && !player.TryAttack(false) && !player.TryDodge(), "Parry action overlap/cooldown");
            for (int i = 0; i < 20; i++) yield return null;
            Require(player.State == CombatState.Normal && parry.CooldownRemaining==0 && parry.TryParry(), "Successful deflect ready after recovery");
            for (int i = 0; i < 30; i++) yield return null;
            Require(player.State==CombatState.Normal && !parry.TryParry() && parry.CooldownRemaining>0, "Failed attempt retains one-second cooldown");
            for (int i = 0; i < 45; i++) yield return null;
            Require(parry.TryParry(), "Cooldown expiry");
            for (int i = 0; i < 15; i++) yield return null;
            Require(!parry.IsActive, "Active window expiry");
            Require(IncomingHitResolver.Resolve(new IncomingHit(enemy.Health, 12, true), hp, enemy.transform.position + Vector3.up * 0.9f) == HitResult.Damaged && hp.CurrentHP == 93, "Failed parry allows damage");
            Position(new Vector3(0, 0.05f, 0), 180); Require(parry.TryParry(), "Rear parry start");
            Require(IncomingHitResolver.Resolve(new IncomingHit(enemy.Health, 12, true), hp, enemy.transform.position + Vector3.up * 0.9f) == HitResult.Damaged, "Rear attack rejected");
            Position(new Vector3(0, 0.05f, 0)); parry.TryParry();
            Require(IncomingHitResolver.Resolve(new IncomingHit(enemy.Health, 8, false), hp, enemy.transform.position + Vector3.up * 0.9f) == HitResult.Damaged && hp.CurrentHP == 97, "Unparryable attack");
            Position(new Vector3(0, 0.05f, 0)); player.TryDodge();
            Require(!parry.TryParry() && IncomingHitResolver.Resolve(new IncomingHit(enemy.Health, 8, false), hp, enemy.transform.position + Vector3.up * 0.9f) == HitResult.Invulnerable, "Dodge i-frames preserved");
            Debug.Log("ENEMY_PASS: central resolver dedup, cooldown, failed/late/rear/unparryable hits, dodge priority and no overlapping actions");

            Position(new Vector3(0, 0.05f, 0));
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad", pad);
            Button(pad.leftShoulder, true); for (int i = 0; i < 2; i++) yield return null; Button(pad.leftShoulder, false);
            Require(parry.IsActive, "Virtual DS4 L1");
            hud.SetPaused(true); float remaining = parry.CooldownRemaining;
            for (int i = 0; i < 20; i++) yield return null;
            Require(!parry.TryParry() && !parry.IsActive && Mathf.Abs(remaining - parry.CooldownRemaining) < 0.001f, "Pause parry/timers");
            hud.SetPaused(false); hp.TakeDamage(999);
            Require(!parry.TryParry() && !parry.IsActive && player.State == CombatState.Dead, "Death cancels parry");
            hud.Respawn(); for (int i = 0; i < 2; i++) yield return null;
            Require(parry.CooldownRemaining == 0 && parry.TryParry(), "Respawn resets parry");
            parry.enabled = false; Require(player.State == CombatState.Normal, "Disable parry releases lock"); parry.enabled = true;
            Debug.Log("ENEMY_PASS: virtual L1, pause, death, respawn availability and component lifecycle");

            // Solid wall blocks both perception and parry resolution.
            enemy.enabled = true; enemy.ResetEnemy(); EnemyPosition(new Vector3(-5, 0.05f, 2)); Position(new Vector3(-1, 0.05f, 2), 270);
            for (int i = 0; i < 35; i++) yield return null;
            Require(enemy.State == EnemyState.Idle, "Wall perception occlusion");
            parry.TryParry();
            Require(IncomingHitResolver.Resolve(new IncomingHit(enemy.Health, 12, true), hp, enemy.transform.position + Vector3.up * 0.9f) == HitResult.Invalid && hp.CurrentHP == 100, "Wall hit/parry occlusion");
            // Start pursuit with LOS, then move behind a wall and allow target loss delay to elapse.
            enemy.ResetEnemy(); Position(new Vector3(0, 0.05f, 0));
            for (int i = 0; i < 35; i++) yield return null;
            Require(enemy.State == EnemyState.Chase, "Chase before target loss");
            Position(new Vector3(-8, 0.05f, -8));
            for (int i = 0; i < 150; i++) yield return null;
            Require(enemy.State == EnemyState.Idle, "Target loss returns idle");
            int retainedHP=enemy.Health.CurrentHP;
            for(int i=0;i<240;i++) yield return null;
            Require(Vector3.Distance(enemy.transform.position,new Vector3(0,.05f,6))<.4f && enemy.Health.CurrentHP==retainedHP,"Lost target returns to authored guard post without healing");
            Debug.Log("ENEMY_PASS: wall LOS/hit rejection and delayed target loss");

            // Agent follows a baked path around wall and pillar without crossing their occupied volumes.
            enemy.ResetEnemy(); enemy.enabled = false; EnemyPosition(new Vector3(-5, 0.05f, 2));
            var agent = enemy.GetComponent<NavMeshAgent>(); var path = new NavMeshPath();
            Require(agent.CalculatePath(new Vector3(0, 0.05f, 2), path) && path.status == NavMeshPathStatus.PathComplete && path.corners.Length >= 3, "Route around wall");
            agent.stoppingDistance = 0.1f; agent.isStopped = false; agent.SetPath(path);
            for (int i = 0; i < 360 && Vector3.Distance(enemy.transform.position, new Vector3(0, 0, 2)) > 0.3f; i++)
            {
                Vector3 p = enemy.transform.position; Require(!(Mathf.Abs(p.x + 3) < 0.6f && p.z > -0.5f && p.z < 4.5f), "Agent crossed wall"); yield return null;
            }
            Require(Vector3.Distance(enemy.transform.position, new Vector3(0, 0, 2)) < 0.35f, "Agent reached around-wall destination");
            EnemyPosition(new Vector3(8, 0.05f, 8)); agent.isStopped = false; agent.SetDestination(new Vector3(12, 0.05f, 8));
            for (int i = 0; i < 220; i++)
            {
                Vector3 p = enemy.transform.position;
                foreach (var collider in Physics.OverlapCapsule(p + Vector3.up * 0.4f, p + Vector3.up * 1.3f, 0.34f, ~0, QueryTriggerInteraction.Ignore))
                    Require(collider.GetComponentInParent<Health>() != null, "Agent capsule penetrated pillar at " + p + " collider=" + collider.name);
                yield return null;
            }
            Require(Vector3.Distance(enemy.transform.position, new Vector3(12, 0, 8)) < 0.4f, "Agent reached pillar destination");
            Debug.Log("ENEMY_PASS: baked NavMesh actual agent traversal around solid wall and pillar");

            enemy.enabled = true; enemy.ResetEnemy(); Position(new Vector3(0, 0.05f, 4.5f));
            for (int i = 0; i < 100 && enemy.State != EnemyState.Windup; i++) yield return null;
            Require(enemy.State == EnemyState.Windup, "Death interruption setup");
            enemy.Health.TakeDamage(999);
            for (int i = 0; i < 200; i++) yield return null;
            Require(enemy.State == EnemyState.Dead && !enemy.gameObject.activeSelf && hp.CurrentHP == 100, "Skeleton death cancels windup and cleans up");
            selector.Select(0); enemy = selector.SelectedEnemy;
            Require(enemy.Health.CurrentHP == 40 && enemy.State == EnemyState.Idle, "Skeleton reset after death");
            Debug.Log("ENEMY_PASS: Skeleton death during windup, no ghost hit, cleanup and reset");
            if (SessionState.GetBool("Hollow.EnemyChecks.GateOnly", false)) yield break;

            selector.Select(1); enemy = selector.SelectedEnemy; Position(new Vector3(7, 0.05f, 2.4f));
            for (int i = 0; i < 180 && hp.CurrentHP == 100; i++) yield return null;
            Require(hp.CurrentHP == 96, "Crawler lunge damage 9 - 5");
            for (int i = 0; i < 20; i++) yield return null;
            Require(hp.CurrentHP == 96 && Vector3.Distance(enemy.transform.position, player.transform.position) > 0.7f, "Crawler dedup and separation");
            enemy.ResetEnemy(); EnemyPosition(new Vector3(7, 0.05f, 4)); Position(new Vector3(7, 0.05f, 2.8f));
            for (int i = 0; i < 100 && enemy.State != EnemyState.Windup; i++) yield return null;
            Require(enemy.State == EnemyState.Windup, "Crawler parry windup");
            while (enemy.StateRemaining > 0.1f) yield return null;
            Require(parry.TryParry(), "Crawler timed parry");
            for (int i = 0; i < 12; i++) yield return null;
            Require(enemy.State == EnemyState.Staggered && hp.CurrentHP == 100, "Crawler parry cancels lunge");
            enemy.ResetEnemy(); EnemyPosition(new Vector3(0, 0.05f, 12)); Position(new Vector3(0, 0.05f, 13.4f), 180);
            for (int i = 0; i < 120; i++) { Require(enemy.transform.position.z < 13.5f, "Crawler crossed perimeter"); yield return null; }
            enemy.GetComponent<StaggerSystem>().Apply(); enemy.Health.TakeDamage(999);
            for (int i = 0; i < 200; i++) yield return null;
            Require(enemy.State == EnemyState.Dead && !enemy.gameObject.activeSelf, "Death during stagger and cleanup");
            selector.Select(1); Require(enemy.gameObject.activeSelf && !enemy.Health.IsDead && enemy.State == EnemyState.Idle, "Dead enemy reset");
            Debug.Log("ENEMY_PASS: Crawler lunge, single damage, separation, perimeter, stagger death/cleanup/reset");

            selector.Select(2); enemy = selector.SelectedEnemy; EnemyPosition(new Vector3(4, 0.05f, 4)); Position(new Vector3(4, 0.05f, 0));
            for (int i = 0; i < 240 && hp.CurrentHP == 100; i++) yield return null;
            Require(hp.CurrentHP == 97, "Wisp real projectile damage 8 - 5");
            enemy.ResetEnemy(); EnemyPosition(new Vector3(4, 0.05f, 4)); Position(new Vector3(4, 0.05f, 2));
            float startDistance = Vector3.Distance(enemy.transform.position, player.transform.position);
            for (int i = 0; i < 65; i++) yield return null;
            Require(Vector3.Distance(enemy.transform.position, player.transform.position) > startDistance + 0.5f, "Wisp repositions away");
            enemy.enabled = false; Position(new Vector3(0, 0.05f, 0));
            var projectilePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyCombatTestGenerator.Root + "/WispProjectile.prefab").GetComponent<MagicProjectile>();
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube); block.transform.position = new Vector3(0, 0.9f, 1.5f); block.transform.localScale = new Vector3(3, 2, 0.1f); Physics.SyncTransforms();
            var shot = UnityEngine.Object.Instantiate(projectilePrefab, new Vector3(0, 0.9f, 3), Quaternion.identity);
            shot.Launch(new IncomingHit(enemy.Health, 8, false), Vector3.back);
            for (int i = 0; i < 65; i++) yield return null;
            Require(shot == null && hp.CurrentHP == 100, "Projectile wall collision"); UnityEngine.Object.Destroy(block); yield return null;
            shot = UnityEngine.Object.Instantiate(projectilePrefab, new Vector3(0, 0.9f, 0.7f), Quaternion.identity);
            Position(new Vector3(0, 0.05f, 0)); parry.TryParry(); shot.Launch(new IncomingHit(enemy.Health, 8, false), Vector3.back);
            for (int i = 0; i < 8; i++) yield return null;
            Require(shot == null && hp.CurrentHP == 97, "Actual projectile cannot be parried and damages once");
            shot = UnityEngine.Object.Instantiate(projectilePrefab, enemy.transform.position + Vector3.up * 0.9f, Quaternion.identity);
            shot.Launch(new IncomingHit(enemy.Health, 8, false), Vector3.up);
            for (int i = 0; i < 10; i++) yield return null;
            Require(shot != null && enemy.Health.CurrentHP == 25, "Projectile ignores owner");
            for (int i = 0; i < 310; i++) yield return null;
            Require(shot == null, "Projectile lifetime cleanup");
            // Swept collision remains reliable when the projectile crosses a thin wall in a single frame.
            Position(new Vector3(0, 0.05f, 0));
            block = GameObject.CreatePrimitive(PrimitiveType.Cube); block.transform.position = new Vector3(0, 0.9f, 1.5f);
            block.transform.localScale = new Vector3(3, 2, 0.05f); Physics.SyncTransforms();
            shot = UnityEngine.Object.Instantiate(projectilePrefab, new Vector3(0, 0.9f, 3), Quaternion.identity);
            var settings = new SerializedObject(shot); settings.FindProperty("speed").floatValue = 300; settings.ApplyModifiedPropertiesWithoutUndo();
            shot.Launch(new IncomingHit(enemy.Health, 8, false), Vector3.back);
            for (int i = 0; i < 2; i++) yield return null;
            Require(shot == null && hp.CurrentHP == 100, "High-speed projectile tunnel prevention"); UnityEngine.Object.Destroy(block); yield return null;
            shot = UnityEngine.Object.Instantiate(projectilePrefab, enemy.transform.position + Vector3.up, Quaternion.identity);
            shot.Launch(new IncomingHit(enemy.Health, 8, false), Vector3.up);
            enemy.enabled = true; enemy.Health.TakeDamage(999); yield return null; yield return null;
            Require(shot == null && enemy.State == EnemyState.Dead, "Owner death cleans projectile");
            Require(IncomingHitResolver.Resolve(new IncomingHit(enemy.Health, 8, false), hp, enemy.transform.position) == HitResult.Invalid, "Dead attacker rejected");
            // Actual Phase 4 sword queries damage each enemy's shared Health without changing formulas.
            for (int kind = 0; kind < 3; kind++)
            {
                selector.Select(kind); enemy = selector.SelectedEnemy; enemy.enabled = false;
                EnemyPosition(new Vector3(0, 0.05f, 1.5f)); Position(new Vector3(0, 0.05f, 0));
                yield return null;
                int startingHP = enemy.Health.CurrentHP;
                Require(player.TryAttack(false), "Player basic vs enemy");
                Require(enemy.Health.CurrentHP == startingHP - DamageCalculator.Calculate(10, enemy.Health.Defense), "Enemy shared Health basic damage");
                player.ResetCombat(); Require(player.TryAttack(true), "Player special vs enemy");
                Require(enemy.Health.CurrentHP == Mathf.Max(0, startingHP - DamageCalculator.Calculate(10, enemy.Health.Defense) - DamageCalculator.Calculate(10, enemy.Health.Defense, 1.8f)), "Enemy shared Health special damage");
                enemy.enabled = true;
            }
            Debug.Log("ENEMY_PASS: Wisp charge/fire/reposition; projectile single hit, non-parryable, wall sweep, owner filter and lifetime");
            Debug.Log("ENEMY_PASS: Crawler timed parry, high-speed wall sweep, owner death cleanup, player basic/special versus all three shared Health enemies");
            if (SessionState.GetBool(EnemyVisualChecks.Flag, false))
            { var visuals = EnemyVisualChecks.Gameplay(); while (visuals.MoveNext()) yield return visuals.Current; }
        }
    }
}

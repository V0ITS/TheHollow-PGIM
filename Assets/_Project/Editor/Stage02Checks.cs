using System;
using System.Collections;
using System.IO;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using TheHollowBelow.Stage;
using TheHollowBelow.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

namespace TheHollowBelow.Editor
{
    public static class Stage02Checks
    {
        public static void Run()
        {
            var files = Directory.GetFiles("Assets/_Project", "*", SearchOption.AllDirectories);
            var bytes = files.Select(File.ReadAllBytes).ToArray(); Stage02Generator.Generate();
            for (int i = 0; i < files.Length; i++) Require(bytes[i].SequenceEqual(File.ReadAllBytes(files[i])), "Generator modified " + files[i]);
            SessionState.SetBool("Hollow.Stage02Checks.Run", true); MemoryChecks.Run();
        }
        private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException("STAGE02_FAILED: " + message); }
        private static void Button(ButtonControl control, bool down)
        { using (StateEvent.From(control.device, out var evt)) { control.WriteValueIntoEvent(down ? 1f : 0f, evt); InputSystem.QueueEvent(evt); } InputSystem.Update(); }
        private static void Position(PlayerCombat player, Vector3 p, float yaw = 0)
        {
            var body = player.GetComponent<CharacterController>(); body.enabled = false; player.transform.SetPositionAndRotation(p, Quaternion.Euler(0, yaw, 0));
            body.enabled = true; player.ResetCombat(); Physics.SyncTransforms();
        }
        private static bool Path(Vector3 a, Vector3 b)
        { var path = new NavMeshPath(); return NavMesh.CalculatePath(a, b, NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete; }
        private static IEnumerator Walk(PlayerCombat player, DualShockGamepad pad, Vector3 target)
        {
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad", pad);
            for (int i = 0; i < 1500; i++)
            {
                Vector3 delta = Vector3.ProjectOnPlane(target - player.transform.position, Vector3.up);
                if (delta.magnitude < .2f) { InputSystem.QueueDeltaStateEvent(pad.leftStick, Vector2.zero); InputSystem.Update(); yield break; }
                Require(player.transform.position.y > -.1f && !player.GetComponent<Health>().IsDead, "Physical route alive/on floor");
                Vector3 forward = Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up).normalized, right = Vector3.Cross(Vector3.up, forward);
                InputSystem.QueueDeltaStateEvent(pad.leftStick, new Vector2(Vector3.Dot(delta.normalized, right), Vector3.Dot(delta.normalized, forward))); InputSystem.Update(); yield return null;
            }
            throw new InvalidOperationException("STAGE02_FAILED: blocked route " + target + " at " + player.transform.position);
        }
        public static IEnumerator Gameplay(Keyboard keyboard, Mouse mouse, DualShockGamepad pad)
        {
            var first = UnityEngine.Object.FindAnyObjectByType<Stage01Progress>(); var player = first.Player;
            var hud = UnityEngine.Object.FindAnyObjectByType<Stage01HUD>(); hud.Restart(); yield return null;
            var rpg = player.GetComponent<PlayerRpg>(); var memory = player.GetComponent<PlayerMemory>(); var hp = player.GetComponent<Health>();
            Require(!StageTravel.TryContinue(first), "Early travel rejected");
            var guardian = AssetDatabase.LoadAssetAtPath<MemoryEchoDefinition>(MemoryStageSetup.EchoPath);
            Require(memory.TryCollect(guardian), "Prepare guardian state");
            var carriedWeapon = AssetDatabase.LoadAssetAtPath<ItemDefinition>(RpgStageSetup.ItemsPath + "/GuardianBlade.asset");
            Require(rpg.Inventory.TryAdd(carriedWeapon, 1) && rpg.TryEquip(2), "Prepare non-default equipped slot transfer");
            foreach (var enemy in UnityEngine.Object.FindObjectsByType<EnemyBrain>()) enemy.Health.TakeDamage(999);
            hp.ClearInvulnerability(); hp.TakeDamage(45); Require(rpg.TryUsePotion(), "Prepare consumed potion");
            int carriedHP = hp.CurrentHP, carriedLevel = rpg.Level, carriedExp = rpg.Experience;
            first.EnterHall(); first.InspectGate(); Require(first.CollectKey() && first.UnlockGate(), "Stage1 exit setup");
            for (int i = 0; i < 110; i++) yield return null;
            Require(first.CompleteStage(), "Stage1 completion for travel");
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse", keyboard, mouse);
            Button(keyboard.eKey, true); yield return null; Button(keyboard.eKey, false);
            for (int i = 0; i < 600 && UnityEngine.Object.FindAnyObjectByType<Stage02Progress>() == null; i++) yield return null;
            for (int i = 0; i < 5; i++) yield return null;
            var stage = UnityEngine.Object.FindAnyObjectByType<Stage02Progress>(); Require(stage != null && SceneManager.GetActiveScene().path == Stage02Generator.ScenePath, "Actual scene transition");
            player = stage.Player; rpg = player.GetComponent<PlayerRpg>(); memory = player.GetComponent<PlayerMemory>(); hp = player.GetComponent<Health>();
            hud = UnityEngine.Object.FindAnyObjectByType<Stage01HUD>(); var energy = player.GetComponent<EchoEnergy>(); var interaction = player.GetComponent<StageInteraction>();
            var gate = UnityEngine.Object.FindAnyObjectByType<StageGate>(); var respawn = player.GetComponent<PlayerRespawn>();
            var enemies = UnityEngine.Object.FindObjectsByType<EnemyBrain>().OrderBy(e => e.transform.position.z).ToArray();
            Require(UnityEngine.Object.FindObjectsByType<PlayerCombat>().Length == 1 && !StageTravel.IsLoading && Time.timeScale == 1, "Single Ethan/load cleanup");
            Require(rpg.Level == carriedLevel && rpg.Experience == carriedExp && hp.CurrentHP == carriedHP && rpg.PotionQuantity == 2 && rpg.EquippedWeapon == carriedWeapon && rpg.Inventory.EquippedSlot == 2 && player.GetComponent<PlayerStats>().Attack == 10 + carriedLevel - 1 + 4, "RPG/HP/non-default equipment slot transferred without double buff");
            Require(memory.IsCollected(guardian.Id) && energy.CounterUnlocked && energy.Current == 0, "Memory unlock transfer/energy reset");
            foreach (var name in new[] { "FloodedEntrance", "SubmergedCorridor", "BrokenReservoir", "ThreeLeverChamber", "DrainagePassage" }) Require(GameObject.Find(name) != null, "Area " + name);
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects()) foreach (var child in root.GetComponentsInChildren<Transform>(true))
                Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject) == 0, "Missing script " + child.name);
            Require(enemies.Length == 3 && enemies.All(e => e.Kind == EnemyKind.MireCrawler && e.GetComponent<NavMeshAgent>().isOnNavMesh && e.State == EnemyState.Idle), "Crawlers/nav/safe entry");
            Require(Path(Vector3.zero, new Vector3(12, 0, 62)) && !Path(new Vector3(12, 0, 64), new Vector3(12, 0, 70)), "Connected nav and locked gate");
            Position(player, new Vector3(12, .05f, 64));
            for (int i = 0; i < 50; i++) { player.GetComponent<CharacterController>().Move(Vector3.forward * .1f); yield return null; }
            Require(player.transform.position.z < 66 && !stage.CompleteStage(), "Physical gate/early completion");
            // Authored corridor Crawler runs its real AI lunge and timed parry.
            Position(player, new Vector3(2, .05f, 18)); hp.ClearInvulnerability(); int before = hp.CurrentHP;
            for (int i = 0; i < 300 && hp.CurrentHP == before; i++) yield return null;
            Require(hp.CurrentHP < before, "Crawler actual lunge damage");
            hp.ResetHealth(); Position(player, new Vector3(2, .05f, 18)); enemies[0].ResetEnemy();
            for (int i = 0; i < 300 && !(enemies[0].State == EnemyState.Windup && enemies[0].StateRemaining <= .10f); i++) yield return null;
            player.transform.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(enemies[0].transform.position - player.transform.position, Vector3.up));
            Require(player.GetComponent<ParrySystem>().TryParry(), "Crawler timed parry start");
            for (int i = 0; i < 30 && energy.Current == 0; i++) yield return null;
            Require(energy.Current == 25 && enemies[0].GetComponent<StaggerSystem>().IsStaggered, "Crawler parry grants energy/stagger");
            player.ResetCombat(); Require(player.GetComponent<ParrySystem>().TryParry(), "Second parry");
            var token = new IncomingHit(enemies[0].Health, 10, true);
            Require(IncomingHitResolver.Resolve(token, hp, enemies[0].transform.position + Vector3.up * .9f) == HitResult.Parried && energy.Current == 50, "Shared incoming energy");
            Require(IncomingHitResolver.Resolve(token, hp, enemies[0].transform.position) == HitResult.Duplicate && energy.Current == 50, "No double award");
            player.ResetCombat(); int enemyHP = enemies[0].Health.CurrentHP;
            Require(energy.TryCounter() && energy.Current == 0 && enemies[0].Health.CurrentHP < enemyHP, "Counter against Crawler");
            // Clear enemies once; reward ledger and safe physical traversal remain exercised.
            foreach (var enemy in enemies) enemy.Health.TakeDamage(999);
            int earnedExp = rpg.Experience, earnedLevel = rpg.Level;
            Require(!rpg.TryReward(enemies[0].Health, 25) && rpg.Experience == earnedExp, "EXP dedup");
            Position(player, new Vector3(0, .05f, 0));
            foreach (var target in new[] { new Vector3(0,0,8), new Vector3(2,0,16), new Vector3(2,0,28), new Vector3(4,0,32), new Vector3(4,0,46), new Vector3(12,0,50), new Vector3(12,0,54) })
            { var walk = Walk(player, pad, target); while (walk.MoveNext()) yield return walk.Current; }
            Require(respawn.ActiveCheckpoint.name == "ReservoirCheckpoint", "Physical checkpoint activation");
            var pickup = UnityEngine.Object.FindAnyObjectByType<MemoryEchoPickup>(); Position(player, pickup.transform.position + Vector3.back * 1.5f); yield return null;
            Button(pad.buttonWest, true); yield return null; Button(pad.buttonWest, false); yield return null;
            Require(memory.IsCollected(pickup.Definition.Id) && pickup.Definition.Lore.Contains("empty basin") && !pickup.Definition.Lore.Contains("II, I, III") && memory.Count == 2 && !memory.TryCollect(pickup.Definition), "Causal clue/journal records/dedup without answer list");
            Button(pad.touchpadButton, true); yield return null; Button(pad.touchpadButton, false); yield return null;
            for (int i = 0; i < 8; i++) { Button(pad.dpad.down, true); yield return null; Button(pad.dpad.down, false); yield return null; }
            Button(pad.buttonSouth, true); yield return null; Button(pad.buttonSouth, false); yield return null;
            Button(pad.dpad.down, true); yield return null; Button(pad.dpad.down, false); yield return null;
            Require(hud.JournalOpen && hud.JournalText.Contains("empty basin") && hud.JournalText.Contains("Puzzle Echo"), "Stage2 causal clue visible in journal renderer data");
            Button(pad.buttonEast, true); yield return null; Button(pad.buttonEast, false); yield return null;
            var levers = UnityEngine.Object.FindObjectsByType<Stage02Lever>().OrderBy(l => l.Id).ToArray();
            for (int i = 0; i < 8; i++)
            {
                Position(player, levers[0].transform.position + Quaternion.Euler(0, i * 45, 0) * Vector3.forward * 1.4f, i * 45); yield return null;
                interaction.RefreshTarget(); Require(interaction.Current == levers[0], "Lever 360 prompt " + i);
                Button(pad.buttonWest, true); yield return null; Button(pad.buttonWest, false); yield return null;
                Require(stage.PuzzleProgress == 0 && !stage.PuzzleSolved && stage.Feedback.Contains("Wrong order"), "Wrong order recoverable " + i);
            }
            Position(player, levers[1].transform.position + Vector3.back * 2.7f); yield return null; Require(!interaction.TryInteract(), "Lever range");
            Position(player, levers[1].transform.position + Vector3.back * 2); yield return null;
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube); wall.transform.position = levers[1].transform.position + new Vector3(0, 1, -1); wall.transform.localScale = new Vector3(3, 2, .2f); Physics.SyncTransforms();
            Require(!interaction.TryInteract(), "Lever solid wall"); UnityEngine.Object.Destroy(wall); yield return null;
            hud.SetPaused(true); Require(!interaction.TryInteract(), "Paused lever"); hud.SetPaused(false); yield return null;
            Require(interaction.TryInteract() && stage.PuzzleProgress == 1, "First correct II");
            hp.ClearInvulnerability(); hp.TakeDamage(999); Require(!interaction.TryInteract(), "Dead lever"); hud.Respawn(); yield return null;
            Require(stage.PuzzleProgress == 1 && memory.Count == 2 && rpg.Level == earnedLevel && rpg.Experience == earnedExp && energy.Current == 0 && enemies.All(e => e.Health.IsDead), "Death persistence/no resource farm");
            Require(Vector3.Distance(player.transform.position, respawn.ActiveCheckpoint.transform.position) < .3f, "Respawn checkpoint location");
            foreach (int id in new[] { 1, 3 })
            { Position(player, levers[id - 1].transform.position + Vector3.back * 1.8f); yield return null; Require(interaction.TryInteract(), "Correct lever " + id); }
            Require(stage.PuzzleSolved && stage.PuzzleProgress == 3 && !gate.IsOpen && !stage.ActivateLever(2), "Solved once/gate animates");
            for (int i = 0; i < 110; i++) yield return null;
            Require(gate.IsOpen && Path(new Vector3(12,0,64), new Vector3(12,0,76)), "Open gate NavMesh");
            var sword = UnityEngine.Object.FindAnyObjectByType<Stage02Sword>(); Position(player, sword.transform.position + Vector3.back * 1.5f); yield return null;
            var beforeFull = rpg.CaptureSession();
            int potionRoom = Enumerable.Range(0, rpg.Inventory.Capacity).Sum(i => rpg.Inventory[i].Item == null ? rpg.Potion.MaxStack : rpg.Inventory[i].Item == rpg.Potion ? rpg.Potion.MaxStack - rpg.Inventory[i].Quantity : 0);
            Require(rpg.Inventory.TryAdd(rpg.Potion, potionRoom) && !stage.TryCollectSword() && !stage.SwordCollected && sword.IsAvailable, "Full inventory reward remains retryable");
            rpg.RestoreSession(beforeFull);
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse", keyboard, mouse);
            Button(keyboard.eKey, true); yield return null; Button(keyboard.eKey, false); yield return null;
            Require(stage.SwordCollected && rpg.Inventory.Count("weapon.iron-sword") == 1 && !stage.TryCollectSword() && rpg.Inventory.Count("weapon.rusty-sword") == 1, "Sword once/Rusty retained");
            int slot = Enumerable.Range(0, rpg.Inventory.Capacity).First(i => rpg.Inventory[i].Item != null && rpg.Inventory[i].Item.Id == "weapon.iron-sword");
            Require(rpg.TryEquip(0), "Restore Rusty before comparison"); int baseAttack = player.GetComponent<PlayerStats>().Attack;
            Require(rpg.TryEquip(slot) && rpg.TryEquip(slot) && player.GetComponent<PlayerStats>().Attack == baseAttack + 2, "Iron +2 no stacking");
            var dummy = new GameObject("Stage02DamageTarget", typeof(Health), typeof(BoxCollider)); dummy.transform.position = player.transform.position + Vector3.forward * 1.3f;
            dummy.GetComponent<BoxCollider>().center = Vector3.up * .9f; dummy.GetComponent<Health>().Defense = 2; Physics.SyncTransforms();
            Require(player.TryAttack(false) && dummy.GetComponent<Health>().CurrentHP == 100 - (baseAttack + 2 - 2), "Iron actual damage integration"); UnityEngine.Object.Destroy(dummy);
            Position(player, new Vector3(12, .05f, 64));
            foreach (var target in new[] { new Vector3(12,0,70), new Vector3(12,0,76.5f) })
            { var walk = Walk(player, pad, target); while (walk.MoveNext()) yield return walk.Current; }
            for (int i = 0; i < 30 && !stage.IsComplete; i++) { player.GetComponent<CharacterController>().Move(Vector3.forward * .1f); yield return null; }
            Require(stage.IsComplete && stage.CompletionCount == 1 && Time.timeScale == 0 && !stage.CompleteStage(), "Stage2 exit completion once");
            Button(pad.buttonSouth, true); yield return null; Button(pad.buttonSouth, false); yield return null;
            Require(!stage.IsComplete && !stage.PuzzleSolved && !stage.SwordCollected && !gate.IsOpen && stage.PuzzleProgress == 0, "Restart local state");
            Require(rpg.Level == carriedLevel && rpg.Experience == carriedExp && hp.CurrentHP == carriedHP && rpg.PotionQuantity == 2 && rpg.Inventory.Count("weapon.iron-sword") == 0 && rpg.EquippedWeapon == carriedWeapon && rpg.Inventory.EquippedSlot == 2, "Restart arrival RPG snapshot");
            Require(memory.Count == 1 && memory.IsCollected(guardian.Id) && pickup.IsAvailable && energy.Current == 0 && enemies.All(e => !e.Health.IsDead) && respawn.ActiveCheckpoint.name == "FloodedEntranceCheckpoint", "Restart preserves Stage1, restores Stage2");
            // A direct scene launch/reload has no stale handoff; it receives the documented default loadout.
            var load = SceneManager.LoadSceneAsync(Stage02Generator.ScenePath, LoadSceneMode.Single);
            while (!load.isDone) yield return null;
            for (int i = 0; i < 5; i++) yield return null;
            stage = UnityEngine.Object.FindAnyObjectByType<Stage02Progress>(); player = stage.Player;
            rpg = player.GetComponent<PlayerRpg>(); memory = player.GetComponent<PlayerMemory>();
            Require(rpg.Level == 1 && rpg.Experience == 0 && rpg.PotionQuantity == 3 && rpg.EquippedWeapon.Id == "weapon.rusty-sword" && memory.Count == 0 && player.GetComponent<Health>().CurrentHP == 100, "Direct launch default/no stale snapshot");
            Debug.Log("STAGE02_PASS: actual scene handoff, connected traversal/NavMesh, Crawlers/parry/Counter, levers/range/LOS/sequence, clue, Iron damage, lifecycle/completion/entry rollback");
        }
    }
}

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
    public static class Stage04Checks
    {
        public static void Run()
        {
            var files = Directory.GetFiles("Assets/_Project","*",SearchOption.AllDirectories).Concat(new[] { "ProjectSettings/EditorBuildSettings.asset" }).ToArray();
            var bytes = files.Select(File.ReadAllBytes).ToArray(); Stage04Generator.Generate();
            for (int i=0;i<files.Length;i++) Require(bytes[i].SequenceEqual(File.ReadAllBytes(files[i])),"Generator modified "+files[i]);
            Require(files.Length == Directory.GetFiles("Assets/_Project","*",SearchOption.AllDirectories).Length+1,"Generator created duplicate assets");
            SessionState.SetBool("Hollow.Stage04Checks.Run",true); Stage03Checks.Run();
        }
        private static void Require(bool value,string message) { if (!value) throw new InvalidOperationException("STAGE04_FAILED: "+message); }
        internal static void Button(ButtonControl control,bool down)
        { using (StateEvent.From(control.device,out var evt)) { control.WriteValueIntoEvent(down?1f:0f,evt); InputSystem.QueueEvent(evt); } InputSystem.Update(); }
        internal static void Position(PlayerCombat player,Vector3 p,float yaw = 0)
        { var body = player.GetComponent<CharacterController>(); body.enabled = false; player.transform.SetPositionAndRotation(p,Quaternion.Euler(0,yaw,0)); body.enabled = true; player.ResetCombat(); Physics.SyncTransforms(); }
        internal static bool Path(Vector3 a,Vector3 b)
        { var path = new NavMeshPath(); return NavMesh.CalculatePath(a,b,NavMesh.AllAreas,path) && path.status == NavMeshPathStatus.PathComplete; }
        internal static IEnumerator Walk(PlayerCombat player,DualShockGamepad pad,Vector3 target)
        {
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad",pad);
            for (int i=0;i<700;i++)
            {
                Vector3 delta = Vector3.ProjectOnPlane(target-player.transform.position,Vector3.up);
                if (delta.magnitude < .2f) { InputSystem.QueueDeltaStateEvent(pad.leftStick,Vector2.zero); InputSystem.Update(); yield break; }
                Require(player.transform.position.y > -.1f && !player.GetComponent<Health>().IsDead,"Physical route alive/on floor");
                Vector3 forward = Vector3.ProjectOnPlane(Camera.main.transform.forward,Vector3.up).normalized,right = Vector3.Cross(Vector3.up,forward);
                InputSystem.QueueDeltaStateEvent(pad.leftStick,new Vector2(Vector3.Dot(delta.normalized,right),Vector3.Dot(delta.normalized,forward))); InputSystem.Update(); yield return null;
            }
            throw new InvalidOperationException("STAGE04_FAILED: blocked walk to "+target+" at "+player.transform.position);
        }
        internal static IEnumerator Windup(LastWarden boss,int index)
        {
            for (int i=0;i<1500;i++) { if (boss.State == EnemyState.Windup && boss.StrikeIndex == index) yield break; yield return null; }
            throw new InvalidOperationException("STAGE04_FAILED: missing attack "+index+" state "+boss.State);
        }
        public static IEnumerator Gameplay(Keyboard keyboard,Mouse mouse,DualShockGamepad pad)
        {
            var archive = UnityEngine.Object.FindAnyObjectByType<Stage03Progress>(); var player = archive.Player;
            var hp = player.GetComponent<Health>(); var rpg = player.GetComponent<PlayerRpg>(); var memory = player.GetComponent<PlayerMemory>();
            Require(!StageTravel.TryContinue(archive),"Reject early travel");
            foreach (var enemy in UnityEngine.Object.FindObjectsByType<EnemyBrain>()) enemy.Health.TakeDamage(999);
            memory.TryCollect(AssetDatabase.LoadAssetAtPath<MemoryEchoDefinition>(MemoryStageSetup.EchoPath));
            memory.TryCollect(AssetDatabase.LoadAssetAtPath<MemoryEchoDefinition>(Stage02Generator.CluePath));
            foreach (ArchiveSymbol symbol in Enum.GetValues(typeof(ArchiveSymbol))) memory.TryCollect(archive.Puzzle.Fragment(symbol));
            foreach (var symbol in new[] { ArchiveSymbol.Shield,ArchiveSymbol.Eye,ArchiveSymbol.Flame }) { Require(archive.ActivateSymbol(symbol),"Solve archive"); yield return null; }
            var iron = AssetDatabase.LoadAssetAtPath<ItemDefinition>("Assets/_Project/ScriptableObjects/Items/IronSword.asset"); Require(rpg.Inventory.TryAdd(iron,1) && rpg.TryEquip(2),"Carried Iron");
            hp.ClearInvulnerability(); hp.TakeDamage(50); Require(rpg.TryUsePotion(),"Carry used potion/partial HP");
            var source = new GameObject("TransferParrySource",typeof(Health)); source.transform.position = player.transform.position+Vector3.forward;
            Require(player.GetComponent<ParrySystem>().TryParry(),"Seed transition energy");
            Require(IncomingHitResolver.Resolve(new IncomingHit(source.GetComponent<Health>(),10,true),hp,source.transform.position+Vector3.up*.9f) == HitResult.Parried,"Seed successful parry"); UnityEngine.Object.Destroy(source); player.ResetCombat();
            int entryHP = hp.CurrentHP,entryLevel = rpg.Level,entryExp = rpg.Experience; var memories = memory.CaptureSession();
            for (int i=0;i<110;i++) yield return null;
            Require(archive.CompleteStage(),"Archive completion"); player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse",keyboard,mouse);
            Button(keyboard.eKey,true); yield return null; Button(keyboard.eKey,false);
            Require(!StageTravel.TryContinue(archive),"Duplicate travel");
            for (int i=0;i<600 && UnityEngine.Object.FindAnyObjectByType<Stage04Progress>() == null;i++) yield return null;
            for (int i=0;i<6;i++) yield return null;
            var stage = UnityEngine.Object.FindAnyObjectByType<Stage04Progress>(); Require(stage != null && SceneManager.GetActiveScene().path == Stage04Generator.ScenePath,"Actual Stage3 to Stage4 load");
            player = stage.Player; hp = player.GetComponent<Health>(); rpg = player.GetComponent<PlayerRpg>(); memory = player.GetComponent<PlayerMemory>();
            var energy = player.GetComponent<EchoEnergy>(); var boss = stage.Boss; var hud = UnityEngine.Object.FindAnyObjectByType<Stage01HUD>();
            var respawn = player.GetComponent<PlayerRespawn>(); var gate = UnityEngine.Object.FindAnyObjectByType<StageGate>(); var sword = UnityEngine.Object.FindAnyObjectByType<Stage04Sword>();
            Require(UnityEngine.Object.FindObjectsByType<PlayerCombat>().Length == 1 && UnityEngine.Object.FindObjectsByType<LastWarden>().Length == 1 && UnityEngine.Object.FindObjectsByType<Stage01HUD>().Length == 1,"One player/boss/HUD");
            Require(hp.CurrentHP == entryHP && rpg.Level == entryLevel && rpg.Experience == entryExp && rpg.PotionQuantity == 2 && rpg.EquippedWeapon == iron && rpg.Inventory.EquippedSlot == 2,"Exact RPG/HP transfer");
            Require(memories.All(m=>memory.IsCollected(m.Id) && memory.HasFlag(m.NarrativeFlag)) && memory.Count == memories.Length && energy.Current == 0 && energy.CounterUnlocked,"Memory flags/unlock and nonzero energy reset");
            Require(!StageTravel.IsLoading && Time.timeScale == 1 && respawn.ActiveCheckpoint.name == "SanctumEntranceCheckpoint" && !boss.Engaged && boss.Phase == 1 && boss.Health.CurrentHP == 240 && boss.Health.Defense == 2,"Safe initial boss/checkpoint");
            Require(!sword.IsAvailable && !stage.TryCollectSword() && !stage.CompleteStage(),"No early reward/completion");
            Require(boss.Health.TakeDamage(20) == 0,"Inactive boss cannot be chipped from approach");
            foreach (var name in Stage04Generator.Layout().Values.Distinct()) Require(GameObject.Find(name) != null,"Area "+name);
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects()) foreach (var child in root.GetComponentsInChildren<Transform>(true)) Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject)==0,"Missing script "+child.name);
            foreach (var renderer in UnityEngine.Object.FindObjectsByType<MeshRenderer>()) Require(renderer.sharedMaterial != null,"Missing material "+renderer.name);
            foreach (var p in new[] { new Vector3(0,0,12),new Vector3(0,0,20),new Vector3(0,0,30),new Vector3(7,0,38),new Vector3(-7,0,38) }) Require(Path(Vector3.zero,p),"Connected route "+p);
            Require(!Path(new Vector3(0,0,40),new Vector3(0,0,46)),"Gate blocks navigation");
            foreach (var p in new[] { new Vector3(0,0,8),new Vector3(0,0,16),new Vector3(0,0,20) }) { var walk = Walk(player,pad,p); while(walk.MoveNext()) yield return walk.Current; }
            Require(respawn.ActiveCheckpoint.name == "WardenApproachCheckpoint" && !boss.Engaged,"Physical approach/safe checkpoint");
            Position(player,new Vector3(0,.05f,40));
            for (int i=0;i<45;i++) { player.GetComponent<CharacterController>().Move(Vector3.forward*.1f); yield return null; }
            Require(player.transform.position.z < 42,"Closed passage physically blocks player");
            Position(player,new Vector3(0,.05f,20)); yield return null;
            // Authored AI: damage, timing, one resolution despite an extra player collider.
            Position(player,new Vector3(0,.05f,32)); hp.ResetHealth();
            var wait = Windup(boss,0); while(wait.MoveNext()) yield return wait.Current;
            Require(boss.Engaged && boss.StateRemaining >= .75f && boss.CurrentStrike.parryable,"Slash telegraph duration");
            float remaining = boss.StateRemaining; hud.SetPaused(true);
            for (int i=0;i<20;i++) yield return null;
            Require(Mathf.Abs(boss.StateRemaining-remaining) < .02f && !player.TryAttack(false) && !stage.TryCollectSword(),"Pause freezes boss and gameplay actions"); hud.SetPaused(false); yield return null;
            int before = hp.CurrentHP;
            var extra = new GameObject("ExtraPlayerCollider",typeof(BoxCollider)); extra.transform.SetParent(player.transform,false); extra.transform.localPosition = Vector3.up;
            for (int i=0;i<20;i++) yield return null; Require(hp.CurrentHP == before,"No early telegraph damage");
            for (int i=0;i<50;i++) yield return null;
            Require(hp.CurrentHP == before-11 && boss.State == EnemyState.Recovery,"Slash real damage once/recovery"); UnityEngine.Object.Destroy(extra);
            // Two real parries (Sweep then Slash), virtual L1 and keyboard F; no token injection.
            hp.ResetHealth(); energy.ResetEnergy();
            for (int attempt=0;attempt<2;attempt++)
            {
                int index = attempt == 0 ? 1 : 0;
                wait = Windup(boss,index); while(wait.MoveNext()) { hp.GrantInvulnerability(.1f); yield return wait.Current; }
                while(boss.State == EnemyState.Windup && boss.StateRemaining > .1f) yield return null;
                hp.ClearInvulnerability(); player.ResetCombat(); player.transform.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(boss.transform.position-player.transform.position,Vector3.up));
                if (attempt==0) { player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad",pad); Button(pad.leftShoulder,true); }
                else { player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse",keyboard,mouse); Button(keyboard.fKey,true); }
                for (int i=0;i<10;i++) yield return null;
                Button(attempt==0 ? pad.leftShoulder : keyboard.fKey,false);
                Require(energy.Current == (attempt+1)*25 && boss.State == EnemyState.Staggered && boss.GetComponent<StaggerSystem>().IsStaggered,"Real timed parry/stagger/energy "+attempt);
            }
            player.ResetCombat(); before = boss.Health.CurrentHP; int attack = player.GetComponent<PlayerStats>().Attack;
            Button(keyboard.rKey,true); yield return null; Button(keyboard.rKey,false); yield return null;
            Require(energy.Current == 0 && boss.Health.CurrentHP == before-DamageCalculator.Calculate(attack,2,2),"Actual R Counter damage/cost");
            // Heavy: explicit non-parryability and actual damage through attempted parry.
            hp.ResetHealth(); wait = Windup(boss,2); while(wait.MoveNext()) { hp.GrantInvulnerability(.1f); yield return wait.Current; }
            Require(!boss.CurrentStrike.parryable && boss.Cue.Contains("UNPARRYABLE"),"Heavy cue/config");
            while(boss.State == EnemyState.Windup && boss.StateRemaining > .1f) yield return null;
            player.ResetCombat(); hp.ClearInvulnerability(); before = hp.CurrentHP; Require(player.GetComponent<ParrySystem>().TryParry(),"Heavy parry attempt");
            for (int i=0;i<12;i++) yield return null;
            Require(hp.CurrentHP == before-20 && energy.Current == 0,"Judgment cannot parry");
            // Full retry, then dodge the real slash at its hit frame.
            hp.ClearInvulnerability(); hp.TakeDamage(999); for (int i=0;i<2;i++) yield return null; hud.Respawn(); yield return null;
            Require(!boss.Engaged && boss.Health.CurrentHP == 240 && boss.Phase == 1 && energy.Current == 0 && Vector3.Distance(player.transform.position,respawn.ActiveCheckpoint.transform.position)<.3f,"Death full retry/safe checkpoint");
            Position(player,new Vector3(0,.05f,32)); hp.ResetHealth(); wait = Windup(boss,0); while(wait.MoveNext()) yield return wait.Current;
            while(boss.StateRemaining > .03f) yield return null;
            Require(player.TryDodge(),"Actual dodge"); before = hp.CurrentHP;
            for (int i=0;i<12;i++) yield return null; Require(hp.CurrentHP == before,"Warden dodge i-frames");
            // A wall erected after telegraph blocks the actual hit and the shared outgoing attack.
            Position(player,new Vector3(0,.05f,20)); yield return null; Position(player,new Vector3(0,.05f,32)); hp.ResetHealth();
            wait = Windup(boss,0); while(wait.MoveNext()) yield return wait.Current;
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube); wall.name = "TestSolidWall"; wall.transform.position = new Vector3(0,1,33); wall.transform.localScale = new Vector3(5,2,.15f); Physics.SyncTransforms(); before = hp.CurrentHP;
            for (int i=0;i<65;i++) yield return null; Require(hp.CurrentHP == before,"Boss cannot hit through wall");
            before = boss.Health.CurrentHP; player.ResetCombat(); Require(player.TryAttack(false) && boss.Health.CurrentHP == before,"Player cannot hit boss through wall"); UnityEngine.Object.Destroy(wall); yield return null;
            // Shared outgoing damage deduplicates extra boss colliders; basic and Wide preserve formula.
            Position(player,boss.transform.position+Vector3.back*1.7f); var extraBoss = new GameObject("ExtraBossCollider",typeof(BoxCollider)); extraBoss.transform.SetParent(boss.transform,false); extraBoss.transform.localPosition = Vector3.up; Physics.SyncTransforms();
            before = boss.Health.CurrentHP; Require(player.TryAttack(false) && boss.Health.CurrentHP == before-DamageCalculator.Calculate(attack,2),"Basic damage/dedup boss colliders");
            player.ResetCombat(); before = boss.Health.CurrentHP; Require(player.TryAttack(true) && boss.Health.CurrentHP == before-DamageCalculator.Calculate(attack,2,1.8f),"Wide actual damage"); UnityEngine.Object.Destroy(extraBoss);
            boss.Health.TakeDamage(boss.Health.CurrentHP-120); yield return null;
            Require(boss.Phase == 2 && boss.TransitionCount == 1 && boss.IsTransitioning && stage.Feedback.Contains("LAST STAND"),"Threshold transition once/feedback");
            before = hp.CurrentHP; for (int i=0;i<70;i++) yield return null; Require(hp.CurrentHP == before && boss.IsTransitioning,"Transition pause cancels attacks");
            boss.Health.TakeDamage(1); for (int i=0;i<35;i++) yield return null; Require(boss.TransitionCount == 1,"No repeated threshold transition");
            Require(boss.CurrentStrike.lastStandRecovery >= 1 && boss.CurrentStrike.windup >= .8f,"Phase2 retains readable timing floor");
            // Death during windup invalidates attack, resets phase and leaves reward unavailable.
            wait = Windup(boss,0); while(wait.MoveNext()) yield return wait.Current;
            hp.ClearInvulnerability(); hp.TakeDamage(999); for (int i=0;i<90;i++) yield return null;
            Require(!boss.Engaged && boss.Phase == 1 && boss.Health.CurrentHP == 240 && !stage.BossDefeated,"No softlock/ghost attacks on player death"); hud.Respawn(); yield return null;
            // Beatable by basic attacks alone: test driver exploits real recovery windows; no Counter or boss damage injection.
            Position(player,new Vector3(0,.05f,32)); hp.ResetHealth();
            for (int frame=0;frame<10000 && !boss.Health.IsDead;frame++)
            {
                if (boss.State == EnemyState.Windup && boss.StateRemaining < .04f && player.State == CombatState.Normal) player.TryDodge();
                if ((boss.State == EnemyState.Recovery || boss.State == EnemyState.Staggered || boss.IsTransitioning) && player.State == CombatState.Normal)
                {
                    // Move the test driver into punish range; movement/collision routes are independently tested above.
                    var body = player.GetComponent<CharacterController>(); body.enabled = false;
                    player.transform.SetPositionAndRotation(boss.transform.position+Vector3.back*1.7f,Quaternion.identity); body.enabled = true; Physics.SyncTransforms();
                    player.TryAttack(false);
                }
                Require(!hp.IsDead,"Basic-only retry driver survives"); yield return null;
            }
            Require(boss.Health.IsDead && stage.BossDefeated && boss.State == EnemyState.Dead && !boss.GetComponent<NavMeshAgent>().enabled && boss.GetComponentsInChildren<Collider>().All(c=>!c.enabled),"Boss defeat/cleanup/basic-only");
            int wonLevel = rpg.Level,wonExp = rpg.Experience;
            Require(!rpg.TryReward(boss.Health,25) && stage.Feedback == Stage04Progress.Revelation && !stage.CompleteStage(),"EXP dedup/reveal/reward required");
            before = hp.CurrentHP; for (int i=0;i<120;i++) yield return null;
            Require(hp.CurrentHP == before && gate.IsOpen && Path(new Vector3(0,0,40),new Vector3(0,0,54)),"No post-death attacks/gate nav open");
            Position(player,new Vector3(0,.05f,38));
            foreach (var p in new[] { new Vector3(0,0,40),new Vector3(0,0,44.5f) }) { var walk = Walk(player,pad,p); while(walk.MoveNext()) yield return walk.Current; }
            var inventorySnapshot = rpg.CaptureSession(); while(rpg.Inventory.TryAdd(iron,1)) { }
            Require(!stage.TryCollectSword() && !stage.SwordCollected && sword.IsAvailable,"Full inventory retry eligibility"); rpg.RestoreSession(inventorySnapshot);
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad",pad); Button(pad.buttonWest,true); yield return null; Button(pad.buttonWest,false); yield return null;
            Require(stage.SwordCollected && rpg.Inventory.Count("weapon.guardian-blade") == 1 && !stage.TryCollectSword() && !sword.IsAvailable,"Square pickup/dedup");
            int slot = Enumerable.Range(0,rpg.Inventory.Capacity).First(i=>rpg.Inventory[i].Item != null && rpg.Inventory[i].Item.Id == "weapon.guardian-blade");
            Require(rpg.TryEquip(slot) && rpg.TryEquip(slot) && player.GetComponent<PlayerStats>().Attack == 14+rpg.Level-1,"Guardian equipment no stacking");
            Position(player,new Vector3(0,.05f,48)); var dummy = new GameObject("GuardianDamageTarget",typeof(Health),typeof(BoxCollider)); dummy.transform.position = player.transform.position+Vector3.forward*1.3f; dummy.GetComponent<BoxCollider>().center = Vector3.up*.9f; dummy.GetComponent<Health>().Defense = 2; Physics.SyncTransforms();
            attack = player.GetComponent<PlayerStats>().Attack; Require(player.TryAttack(false) && dummy.GetComponent<Health>().CurrentHP == 100-DamageCalculator.Calculate(attack,2),"Guardian actual bonus damage"); UnityEngine.Object.Destroy(dummy);
            player.ResetCombat(); var onward = new PlayerStageSnapshot(player); rpg.ResetSession(); onward.Restore(player); Require(rpg.EquippedWeapon.Id == "weapon.guardian-blade" && rpg.Inventory.Count("weapon.guardian-blade")==1,"Stage5-compatible snapshot retains reward");
            hp.ClearInvulnerability(); hp.TakeDamage(999); hud.Respawn(); yield return null;
            Require(stage.BossDefeated && boss.Health.IsDead && gate.IsOpen && stage.SwordCollected && rpg.Level == wonLevel && rpg.Experience == wonExp,"Victory persists on death");
            Position(player,new Vector3(0,.05f,48)); var exitWalk = Walk(player,pad,new Vector3(0,0,52.5f)); while(exitWalk.MoveNext()) yield return exitWalk.Current;
            for (int i=0;i<30 && !stage.IsComplete;i++) { player.GetComponent<CharacterController>().Move(Vector3.forward*.1f); yield return null; }
            Require(stage.IsComplete && stage.CompletionCount == 1 && !stage.CompleteStage() && StageTravel.NextTitle(stage) == "Heart of the Hollow" && Time.timeScale == 0,"Completion once/Stage5 available");
            Button(pad.buttonSouth,true); yield return null; Button(pad.buttonSouth,false); yield return null;
            Require(!stage.IsComplete && !stage.BossDefeated && !stage.SwordCollected && !gate.IsOpen && boss.Health.CurrentHP == 240 && boss.Phase == 1 && !boss.Engaged,"Cross restart local rollback");
            Require(rpg.Level == entryLevel && rpg.Experience == entryExp && hp.CurrentHP == entryHP && rpg.PotionQuantity == 2 && rpg.EquippedWeapon == iron && rpg.Inventory.Count("weapon.guardian-blade")==0 && memory.Count == memories.Length,"Arrival rollback/no reward farming");
            Require(respawn.ActiveCheckpoint.name == "SanctumEntranceCheckpoint" && energy.Current == 0,"Restart checkpoint/energy");
            var load = SceneManager.LoadSceneAsync(Stage04Generator.ScenePath,LoadSceneMode.Single); while(!load.isDone) yield return null; for(int i=0;i<5;i++) yield return null;
            stage = UnityEngine.Object.FindAnyObjectByType<Stage04Progress>(); rpg = stage.Player.GetComponent<PlayerRpg>();
            Require(rpg.Level == 1 && rpg.PotionQuantity == 3 && rpg.EquippedWeapon.Id == "weapon.rusty-sword" && stage.Player.GetComponent<PlayerMemory>().Count == 0 && !stage.Boss.Engaged,"Direct reload no stale snapshot");
            // Exercise boss-first destruction, then scene teardown while the harness still captures errors.
            UnityEngine.Object.FindAnyObjectByType<Stage01HUD>().enabled = false;
            UnityEngine.Object.Destroy(stage.Boss.gameObject); yield return null; stage.enabled = false;
            load = SceneManager.LoadSceneAsync(Stage01Generator.ScenePath,LoadSceneMode.Single); while(!load.isDone) yield return null;
            for (int i=0;i<5;i++) yield return null;
            Debug.Log("STAGE04_PASS: actual travel, connected sanctuary, Warden attacks/parry/dodge/walls/phases/retry/death, reward/equipment, completion and rollback");
        }
    }
}

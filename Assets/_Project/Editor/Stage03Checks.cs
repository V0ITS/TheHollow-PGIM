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
    public static class Stage03Checks
    {
        public static void Run()
        {
            var files = Directory.GetFiles("Assets/_Project", "*", SearchOption.AllDirectories).Concat(new[] { "ProjectSettings/EditorBuildSettings.asset" }).ToArray();
            var bytes = files.Select(File.ReadAllBytes).ToArray(); Stage03Generator.Generate();
            for (int i = 0; i < files.Length; i++) Require(bytes[i].SequenceEqual(File.ReadAllBytes(files[i])), "Generator modified " + files[i]);
            Require(files.Length == Directory.GetFiles("Assets/_Project", "*", SearchOption.AllDirectories).Length + 1, "Rerun created assets");
            var puzzle = AssetDatabase.LoadAssetAtPath<ArchiveReconstructionDefinition>(Stage03Generator.PuzzlePath); puzzle.Validate();
            // Configuration test uses detached copies; authored assets remain byte-preserved.
            var copy = UnityEngine.Object.Instantiate(puzzle); var echo = UnityEngine.Object.Instantiate(puzzle.Fragment(ArchiveSymbol.Shield));
            var data = new SerializedObject(copy); data.FindProperty("shieldFragment").objectReferenceValue = echo;
            data.FindProperty("sequence").GetArrayElementAtIndex(0).enumValueIndex = 2;
            data.FindProperty("sequence").GetArrayElementAtIndex(2).enumValueIndex = 0; data.ApplyModifiedPropertiesWithoutUndo();
            data = new SerializedObject(echo); data.FindProperty("reconstruction").objectReferenceValue = copy; data.ApplyModifiedPropertiesWithoutUndo();
            bool rejected=false;
            try { copy.Validate(); } catch (InvalidOperationException) { rejected=true; }
            Require(rejected && !echo.Lore.Contains("Flame → Eye → Shield"), "Reject configuration that contradicts authored chronology clues");
            UnityEngine.Object.DestroyImmediate(echo); UnityEngine.Object.DestroyImmediate(copy);
            SessionState.SetBool("Hollow.Stage03Checks.Run",true); Stage02Checks.Run();
        }
        private static void Require(bool value,string message) { if (!value) throw new InvalidOperationException("STAGE03_FAILED: " + message); }
        private static void Button(ButtonControl control,bool down)
        { using (StateEvent.From(control.device,out var evt)) { control.WriteValueIntoEvent(down ? 1f : 0f,evt); InputSystem.QueueEvent(evt); } InputSystem.Update(); }
        private static void Position(PlayerCombat player,Vector3 p,float yaw = 0)
        { var body = player.GetComponent<CharacterController>(); body.enabled = false; player.transform.SetPositionAndRotation(p,Quaternion.Euler(0,yaw,0)); body.enabled = true; player.ResetCombat(); Physics.SyncTransforms(); }
        private static bool Path(Vector3 a,Vector3 b)
        { var path = new NavMeshPath(); return NavMesh.CalculatePath(a,b,NavMesh.AllAreas,path) && path.status == NavMeshPathStatus.PathComplete; }
        private static IEnumerator Walk(PlayerCombat player,DualShockGamepad pad,Vector3 target)
        {
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad",pad);
            for (int i = 0; i < 1600; i++)
            {
                Vector3 delta = Vector3.ProjectOnPlane(target-player.transform.position,Vector3.up);
                if (delta.magnitude < .2f) { InputSystem.QueueDeltaStateEvent(pad.leftStick,Vector2.zero); InputSystem.Update(); yield break; }
                Require(player.transform.position.y > -.1f && !player.GetComponent<Health>().IsDead,"Route alive/on floor");
                Vector3 forward = Vector3.ProjectOnPlane(Camera.main.transform.forward,Vector3.up).normalized,right = Vector3.Cross(Vector3.up,forward);
                InputSystem.QueueDeltaStateEvent(pad.leftStick,new Vector2(Vector3.Dot(delta.normalized,right),Vector3.Dot(delta.normalized,forward))); InputSystem.Update(); yield return null;
            }
            throw new InvalidOperationException("STAGE03_FAILED: blocked route to " + target + " at " + player.transform.position);
        }
        public static IEnumerator Gameplay(Keyboard keyboard,Mouse mouse,DualShockGamepad pad)
        {
            var second = UnityEngine.Object.FindAnyObjectByType<Stage02Progress>(); var player = second.Player;
            var rpg = player.GetComponent<PlayerRpg>(); var memory = player.GetComponent<PlayerMemory>(); var hp = player.GetComponent<Health>();
            var guardian = AssetDatabase.LoadAssetAtPath<MemoryEchoDefinition>(MemoryStageSetup.EchoPath);
            var bells = AssetDatabase.LoadAssetAtPath<MemoryEchoDefinition>(Stage02Generator.CluePath);
            Require(!StageTravel.TryContinue(second),"Early Stage2 travel rejected");
            Require(memory.TryCollect(guardian) && memory.TryCollect(bells),"Prior memories setup");
            foreach (var enemy in UnityEngine.Object.FindObjectsByType<EnemyBrain>()) enemy.Health.TakeDamage(999);
            foreach (int id in new[] { 2,1,3 }) { Require(second.ActivateLever(id),"Stage2 solve"); yield return null; }
            for (int i = 0; i < 110; i++) yield return null;
            Require(second.TryCollectSword(),"Actual Stage2 sword reward");
            int slot = Enumerable.Range(0,rpg.Inventory.Capacity).First(i => rpg.Inventory[i].Item != null && rpg.Inventory[i].Item.Id == "weapon.iron-sword");
            Require(rpg.TryEquip(slot),"Equip Iron"); hp.ClearInvulnerability(); hp.TakeDamage(45); Require(rpg.TryUsePotion(),"Consume carried potion");
            int entryHP = hp.CurrentHP,entryLevel = rpg.Level,entryExp = rpg.Experience;
            // Shared successful parry seeds energy, proving actual transition resets nonzero state.
            var attacker = new GameObject("TransferEnergySetup",typeof(Health)); attacker.transform.position = player.transform.position + Vector3.forward;
            player.ResetCombat(); Require(player.GetComponent<ParrySystem>().TryParry(),"Energy setup parry");
            Require(IncomingHitResolver.Resolve(new IncomingHit(attacker.GetComponent<Health>(),8,true),hp,attacker.transform.position+Vector3.up*.9f) == HitResult.Parried && player.GetComponent<EchoEnergy>().Current == 25,"Nonzero entry energy");
            UnityEngine.Object.Destroy(attacker); player.ResetCombat();
            Require(second.CompleteStage(),"Stage2 completion");
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad",pad);
            Button(pad.buttonWest,true); yield return null; Button(pad.buttonWest,false);
            Require(!StageTravel.TryContinue(second),"Duplicate travel rejected");
            for (int i = 0; i < 600 && UnityEngine.Object.FindAnyObjectByType<Stage03Progress>() == null; i++) yield return null;
            for (int i = 0; i < 5; i++) yield return null;
            var stage = UnityEngine.Object.FindAnyObjectByType<Stage03Progress>(); Require(stage != null && SceneManager.GetActiveScene().path == Stage03Generator.ScenePath,"Actual Stage2 to Stage3 scene load");
            player = stage.Player; rpg = player.GetComponent<PlayerRpg>(); memory = player.GetComponent<PlayerMemory>(); hp = player.GetComponent<Health>();
            var energy = player.GetComponent<EchoEnergy>(); var hud = UnityEngine.Object.FindAnyObjectByType<Stage01HUD>(); var interaction = player.GetComponent<StageInteraction>();
            var respawn = player.GetComponent<PlayerRespawn>(); var gate = UnityEngine.Object.FindAnyObjectByType<StageGate>();
            var enemies = UnityEngine.Object.FindObjectsByType<EnemyBrain>().OrderBy(e=>e.transform.position.z).ToArray();
            var pickups = UnityEngine.Object.FindObjectsByType<MemoryEchoPickup>().OrderBy(e=>e.transform.position.z).ToArray();
            var symbols = UnityEngine.Object.FindObjectsByType<Stage03Symbol>().OrderBy(s=>s.Symbol).ToArray();
            Require(UnityEngine.Object.FindObjectsByType<PlayerCombat>().Length == 1 && !StageTravel.IsLoading && Time.timeScale == 1,"One Ethan/loading cleanup");
            Require(hp.CurrentHP == entryHP && rpg.Level == entryLevel && rpg.Experience == entryExp && rpg.PotionQuantity == 2 && rpg.Inventory.EquippedSlot == slot && rpg.EquippedWeapon.Id == "weapon.iron-sword" && player.GetComponent<PlayerStats>().Attack == 12+entryLevel-1,"RPG exact transfer/no double bonus");
            Require(memory.Count == 2 && memory.HasFlag(bells.NarrativeFlag) && memory.HasFlag(guardian.NarrativeFlag) && energy.CounterUnlocked && energy.Current == 0,"Memory flags/unlock/energy transfer");
            Require(stage.FragmentCount == 0 && stage.PuzzleProgress == 0 && respawn.ActiveCheckpoint.name == "ArchiveEntranceCheckpoint" && Vector3.Distance(player.transform.position,Vector3.zero) < .2f,"Fresh local state/entry");
            foreach (var name in Stage03Generator.Layout().Values.Distinct()) Require(GameObject.Find(name) != null,"Area " + name);
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects()) foreach (var child in root.GetComponentsInChildren<Transform>(true))
                Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject) == 0,"Missing script " + child.name);
            foreach (var renderer in UnityEngine.Object.FindObjectsByType<MeshRenderer>()) Require(renderer.sharedMaterial != null,"Missing material " + renderer.name);
            Require(enemies.Length == 3 && enemies.All(e=>e.Kind == EnemyKind.ArcaneWisp && e.Health.MaxHP == 25 && e.Health.Defense == 0 && e.WindupDuration == .9f && e.State == EnemyState.Idle && e.GetComponent<NavMeshAgent>().isOnNavMesh),"Unchanged Wisps/nav/safe arrival");
            foreach (var p in new[] { new Vector3(0,0,20),new Vector3(0,0,40),new Vector3(0,0,60),new Vector3(0,0,78) }) Require(Path(Vector3.zero,p),"Connected areas " + p);
            Require(!Path(new Vector3(0,0,80),new Vector3(0,0,86)) && !stage.CompleteStage(),"Gate nav blocked/early completion");
            Position(player,new Vector3(0,.05f,80));
            for (int i = 0; i < 50; i++) { player.GetComponent<CharacterController>().Move(Vector3.forward*.1f); yield return null; }
            Require(player.transform.position.z < 82,"Physical gate blocked");
            Require(!stage.ActivateSymbol(ArchiveSymbol.Shield) && stage.PuzzleProgress == 0 && stage.Feedback.Contains("Recover all"),"Fragments required before symbols");
            // Real authored Wisp AI and real prefab projectile.
            Position(player,new Vector3(4,.05f,16)); hp.ClearInvulnerability(); int before = hp.CurrentHP;
            for (int i = 0; i < 300 && hp.CurrentHP == before; i++) yield return null;
            Require(hp.CurrentHP == before-3,"Authored Wisp projectile damage 8 minus 5");
            foreach (var enemy in enemies) enemy.enabled = false;
            Position(player,new Vector3(0,.05f,20)); hp.ResetHealth();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyCombatTestGenerator.Root+"/WispProjectile.prefab").GetComponent<MagicProjectile>();
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube); wall.transform.position = new Vector3(0,1,21.5f); wall.transform.localScale = new Vector3(3,2,.1f); Physics.SyncTransforms();
            Require(!IncomingHitResolver.HasLineOfSight(new Vector3(0,.95f,23),player.transform.position+Vector3.up*.9f,enemies[0].Health,hp),"Wall LOS perception");
            var shot = UnityEngine.Object.Instantiate(prefab,new Vector3(0,.95f,23),Quaternion.identity); shot.Launch(new IncomingHit(enemies[0].Health,8,false),Vector3.back);
            for (int i = 0; i < 65; i++) yield return null;
            Require(shot == null && hp.CurrentHP == hp.MaxHP,"Projectile wall obstruction"); UnityEngine.Object.Destroy(wall); yield return null;
            player.ResetCombat(); Require(player.GetComponent<ParrySystem>().TryParry(),"Wisp parry attempt");
            shot = UnityEngine.Object.Instantiate(prefab,new Vector3(0,.95f,20.7f),Quaternion.identity); var token = new IncomingHit(enemies[0].Health,8,false); shot.Launch(token,Vector3.back);
            for (int i = 0; i < 8; i++) yield return null;
            Require(shot == null && hp.CurrentHP == hp.MaxHP-3 && energy.Current == 0 && IncomingHitResolver.Resolve(token,hp,player.transform.position) == HitResult.Duplicate,"Unparryable/single damage/no energy");
            Position(player,new Vector3(0,.05f,20)); hp.ResetHealth(); Require(player.TryDodge(),"Actual dodge");
            shot = UnityEngine.Object.Instantiate(prefab,player.transform.position+Vector3.up*.9f,Quaternion.identity); shot.Launch(new IncomingHit(enemies[0].Health,8,false),Vector3.back);
            for (int i = 0; i < 8; i++) yield return null;
            Require(shot == null && hp.CurrentHP == hp.MaxHP,"Projectile dodge i-frames");
            shot = UnityEngine.Object.Instantiate(prefab,new Vector3(0,3,20),Quaternion.identity); shot.Launch(new IncomingHit(enemies[0].Health,8,false),Vector3.up);
            enemies[0].ResetEnemy(); yield return null; Require(shot == null,"Reset clears owned projectile");
            shot = UnityEngine.Object.Instantiate(prefab,new Vector3(0,3,20),Quaternion.identity); shot.Launch(new IncomingHit(enemies[0].Health,8,false),Vector3.up);
            enemies[0].enabled = true; enemies[0].Health.TakeDamage(999); yield return null; Require(shot == null,"Death clears owned projectile");
            foreach (var enemy in enemies.Skip(1)) { enemy.enabled = true; enemy.Health.TakeDamage(999); }
            int earnedLevel = rpg.Level,earnedExp = rpg.Experience;
            Require(!rpg.TryReward(enemies[0].Health,25),"Wisp EXP dedup");
            // Exercise carried Iron through the real shared damage pipeline in this scene.
            Position(player,new Vector3(0,.05f,20)); hp.ResetHealth(); yield return null;
            var dummy = new GameObject("ArchiveCombatTarget",typeof(Health),typeof(BoxCollider)); dummy.transform.position = player.transform.position+Vector3.forward*1.3f;
            dummy.GetComponent<BoxCollider>().center = Vector3.up*.9f; dummy.GetComponent<Health>().Defense = 2; Physics.SyncTransforms();
            int attack = player.GetComponent<PlayerStats>().Attack;
            Require(player.TryAttack(false) && dummy.GetComponent<Health>().CurrentHP == 100-DamageCalculator.Calculate(attack,2),"Carried Iron basic actual damage");
            player.ResetCombat(); Require(player.TryAttack(true) && dummy.GetComponent<Health>().CurrentHP == 100-DamageCalculator.Calculate(attack,2)-DamageCalculator.Calculate(attack,2,1.8f),"Carried Iron Wide Slash");
            // Test-only parryable source: authored Wisps remain non-parryable and never grant energy.
            for (int i = 0; i < 2; i++)
            {
                player.ResetCombat(); Require(player.GetComponent<ParrySystem>().TryParry(),"Counter setup parry");
                Require(IncomingHitResolver.Resolve(new IncomingHit(dummy.GetComponent<Health>(),8,true),hp,dummy.transform.position+Vector3.up*.9f) == HitResult.Parried,"Counter setup energy");
            }
            player.ResetCombat(); int dummyHP = dummy.GetComponent<Health>().CurrentHP;
            Require(energy.Current == 50 && energy.TryCounter() && energy.Current == 0 && dummy.GetComponent<Health>().CurrentHP == Mathf.Max(0,dummyHP-DamageCalculator.Calculate(attack,2,2)),"Carried unlock Counter shared damage");
            dummy.GetComponent<Health>().ResetHealth(); player.ResetCombat(); Require(player.GetComponent<ParrySystem>().TryParry(),"Death energy setup");
            Require(IncomingHitResolver.Resolve(new IncomingHit(dummy.GetComponent<Health>(),8,true),hp,dummy.transform.position+Vector3.up*.9f) == HitResult.Parried && energy.Current == 25,"Nonzero energy before death");
            UnityEngine.Object.Destroy(dummy);
            Position(player,new Vector3(0,.05f,0));
            foreach (var target in new[] { new Vector3(0,0,8),new Vector3(0,0,20),new Vector3(0,0,30),new Vector3(0,0,40),new Vector3(0,0,50),new Vector3(0,0,60),new Vector3(0,0,70) })
            { var walk = Walk(player,pad,target); while (walk.MoveNext()) yield return walk.Current; }
            Require(respawn.ActiveCheckpoint.name == "ForgottenNamesCheckpoint","Second checkpoint physically reached");
            Require(pickups.Length == 3 && pickups.Select(p=>p.Definition.Id).Distinct().Count() == 3,"Three unique fragments");
            // Check eight directions without facing requirements, boundaries, LOS, pause/death for each authored pickup.
            for (int index = 0; index < 3; index++)
            {
                var pickup = pickups[index];
                for (int direction = 0; direction < 8; direction++)
                {
                    Position(player,pickup.transform.position+Quaternion.Euler(0,direction*45,0)*Vector3.forward*1.4f,direction*45); yield return null;
                    interaction.RefreshTarget(); Require(interaction.Current == pickup,"Fragment 360 prompt " + index + "/" + direction);
                }
                Position(player,pickup.transform.position+Vector3.back*2.55f); yield return null; Require(!interaction.TryInteract(),"Fragment range rejected");
                Position(player,pickup.transform.position+Vector3.back*2.45f); yield return null; interaction.RefreshTarget(); Require(interaction.Current == pickup,"Fragment range accepted");
                var pickupData = new SerializedObject(pickup); pickupData.FindProperty("interactionRadius").floatValue = 2; pickupData.ApplyModifiedPropertiesWithoutUndo();
                interaction.RefreshTarget(); Require(interaction.Current != pickup,"Fragment configurable range");
                pickupData.FindProperty("interactionRadius").floatValue = 2.5f; pickupData.ApplyModifiedPropertiesWithoutUndo();
                wall = GameObject.CreatePrimitive(PrimitiveType.Cube); wall.transform.position = pickup.transform.position+new Vector3(0,1,-1); wall.transform.localScale = new Vector3(3,2,.15f); Physics.SyncTransforms();
                pickup.Interact(); Require(!interaction.TryInteract() && !memory.IsCollected(pickup.Definition.Id),"Fragment LOS/direct-call guard"); UnityEngine.Object.Destroy(wall); yield return null;
                hud.SetPaused(true); Require(!interaction.TryInteract(),"Fragment paused"); hud.SetPaused(false); yield return null;
                hp.ClearInvulnerability(); hp.TakeDamage(999); Require(!interaction.TryInteract() && energy.Current == 0,"Fragment dead/energy reset"); hud.Respawn(); yield return null;
                Position(player,pickup.transform.position+Quaternion.Euler(0,index*90,0)*Vector3.back*1.5f,index*90); yield return null;
                if (index == 1) { player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse",keyboard,mouse); Button(keyboard.eKey,true); yield return null; Button(keyboard.eKey,false); }
                else { player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad",pad); Button(pad.buttonWest,true); yield return null; Button(pad.buttonWest,false); }
                yield return null;
                Require(stage.FragmentCount == index+1 && memory.IsCollected(pickup.Definition.Id) && memory.HasFlag(pickup.Definition.NarrativeFlag) && !pickup.IsAvailable && !memory.TryCollect(pickup.Definition),"Fragment collect/dedup/journal flag");
                Require(!pickup.Definition.Lore.Contains(stage.Puzzle.SequenceText) && pickup.Definition.Lore.Contains(stage.Puzzle.ClueFor(pickup.Definition)) && string.IsNullOrEmpty(pickup.Definition.AbilityUnlockId),"Partial chronology clue/no full solution or unintended ability");
                if (index < 2) { Require(!stage.ActivateSymbol(ArchiveSymbol.Shield) && stage.PuzzleProgress == 0,"One/two fragments cannot start seal"); yield return null; }
            }
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad",pad);
            Button(pad.touchpadButton,true); yield return null; Button(pad.touchpadButton,false); yield return null;
            for (int i = 0; i < 8; i++) { Button(pad.dpad.down,true); yield return null; Button(pad.dpad.down,false); yield return null; }
            Button(pad.buttonSouth,true); yield return null; Button(pad.buttonSouth,false); yield return null;
            for (int i = 0; i < 2; i++) { Button(pad.dpad.down,true); yield return null; Button(pad.dpad.down,false); yield return null; }
            for (int i = 0; i < 3; i++)
            {
                Require(hud.JournalOpen && hud.JournalText.Contains(pickups[i].Definition.DisplayName) && hud.JournalText.Contains(stage.Puzzle.ClueFor(pickups[i].Definition)) && !hud.JournalText.Contains(stage.Puzzle.SequenceText),"Actual partial journal fragment view " + i);
                Button(pad.dpad.down,true); yield return null; Button(pad.dpad.down,false); yield return null;
            }
            Button(pad.buttonEast,true); yield return null; Button(pad.buttonEast,false); yield return null;
            for (int direction = 0; direction < 8; direction++)
            {
                Position(player,symbols[1].transform.position+Quaternion.Euler(0,direction*45,0)*Vector3.forward*1.4f,direction*45); yield return null;
                interaction.RefreshTarget(); Require(interaction.Current == symbols[1],"Symbol 360");
                Button(pad.buttonWest,true); yield return null; Button(pad.buttonWest,false); yield return null;
                Require(stage.PuzzleProgress == 0 && stage.Feedback.Contains("Wrong order"),"Wrong symbol retry");
            }
            Position(player,symbols[0].transform.position+Vector3.back*2.55f); yield return null; Require(!interaction.TryInteract(),"Symbol range");
            Position(player,symbols[0].transform.position+Vector3.back*2); yield return null;
            wall = GameObject.CreatePrimitive(PrimitiveType.Cube); wall.transform.position = symbols[0].transform.position+new Vector3(0,1,-1); wall.transform.localScale = new Vector3(3,2,.1f); Physics.SyncTransforms();
            symbols[0].Interact(); Require(!interaction.TryInteract() && stage.PuzzleProgress == 0,"Symbol wall"); UnityEngine.Object.Destroy(wall); yield return null;
            hud.SetPaused(true); Require(!interaction.TryInteract(),"Symbol pause"); hud.SetPaused(false); yield return null;
            Require(interaction.TryInteract() && stage.PuzzleProgress == 1 && stage.IsSymbolActive(ArchiveSymbol.Shield),"Shield accepted/visual state");
            hp.ClearInvulnerability(); hp.TakeDamage(999); Require(!interaction.TryInteract(),"Symbol death"); hud.Respawn(); yield return null;
            Require(stage.PuzzleProgress == 1 && stage.FragmentCount == 3 && memory.Count == 5 && energy.Current == 0 && rpg.Level == earnedLevel && rpg.Experience == earnedExp && enemies.All(e=>e.Health.IsDead),"Death keeps puzzle/fragments/EXP/dead enemies");
            Require(Vector3.Distance(player.transform.position,respawn.ActiveCheckpoint.transform.position)<.3f,"Respawn location");
            // A wrong symbol after partial input must reset all activation feedback.
            yield return null; Require(stage.ActivateSymbol(ArchiveSymbol.Flame) && stage.PuzzleProgress == 0 && !stage.IsSymbolActive(ArchiveSymbol.Shield),"Partial sequence reset"); yield return null;
            foreach (var symbol in symbols)
            { Position(player,symbol.transform.position+Vector3.back*1.5f); yield return null; Require(interaction.TryInteract(),"Correct symbol " + symbol.Symbol); }
            Require(stage.PuzzleSolved && stage.PuzzleProgress == 3 && !gate.IsOpen && stage.Feedback == Stage03Progress.Revelation && !stage.ActivateSymbol(ArchiveSymbol.Shield),"Solved once/narrative/gate animating");
            for (int i = 0; i < 110; i++) yield return null;
            Require(gate.IsOpen && Path(new Vector3(0,0,80),new Vector3(0,0,92)),"Opened gate/nav");
            hp.ClearInvulnerability(); hp.TakeDamage(999); hud.Respawn(); yield return null;
            Require(stage.PuzzleSolved && gate.IsOpen && stage.FragmentCount == 3,"Solved puzzle death policy");
            Position(player,new Vector3(0,.05f,78));
            foreach (var target in new[] { new Vector3(0,0,86),new Vector3(0,0,92.5f) }) { var walk = Walk(player,pad,target); while(walk.MoveNext()) yield return walk.Current; }
            for (int i = 0; i < 30 && !stage.IsComplete; i++) { player.GetComponent<CharacterController>().Move(Vector3.forward*.1f); yield return null; }
            Require(stage.IsComplete && stage.CompletionCount == 1 && !stage.CompleteStage() && StageTravel.NextTitle(stage) == "Broken Sanctum" && Time.timeScale == 0,"Completion once/Stage4 continuation available");
            Button(pad.buttonSouth,true); yield return null; Button(pad.buttonSouth,false); yield return null;
            Require(!stage.IsComplete && !stage.PuzzleSolved && stage.PuzzleProgress == 0 && stage.FragmentCount == 0 && !gate.IsOpen && pickups.All(p=>p.IsAvailable),"Restart local rollback");
            Require(hp.CurrentHP == entryHP && rpg.Level == entryLevel && rpg.Experience == entryExp && rpg.PotionQuantity == 2 && rpg.Inventory.Count("weapon.iron-sword") == 1 && rpg.EquippedWeapon.Id == "weapon.iron-sword" && rpg.Inventory.EquippedSlot == slot,"Restart exact RPG entry");
            Require(memory.Count == 2 && memory.HasFlag(bells.NarrativeFlag) && memory.HasFlag(guardian.NarrativeFlag) && energy.CounterUnlocked && energy.Current == 0 && respawn.ActiveCheckpoint.name == "ArchiveEntranceCheckpoint" && enemies.All(e=>!e.Health.IsDead),"Restart preserves previous stages");
            // Reward once after rollback is legitimate; repeated restart cannot accumulate it.
            enemies[0].Health.TakeDamage(999); Require(!rpg.TryReward(enemies[0].Health,25),"Restart run reward dedup"); hud.Restart(); yield return null;
            Require(rpg.Level == entryLevel && rpg.Experience == entryExp && rpg.Inventory.Count("weapon.iron-sword") == 1,"No restart XP/item farming");
            var load = SceneManager.LoadSceneAsync(Stage03Generator.ScenePath,LoadSceneMode.Single); while(!load.isDone) yield return null;
            for (int i = 0; i < 5; i++) yield return null;
            stage = UnityEngine.Object.FindAnyObjectByType<Stage03Progress>(); rpg = stage.Player.GetComponent<PlayerRpg>();
            Require(rpg.Level == 1 && rpg.Experience == 0 && rpg.PotionQuantity == 3 && rpg.EquippedWeapon.Id == "weapon.rusty-sword" && stage.Player.GetComponent<PlayerMemory>().Count == 0 && stage.Player.GetComponent<Health>().CurrentHP == 100,"Direct launch no stale handoff");
            Debug.Log("STAGE03_PASS: actual Stage2 travel, five-area physical/nav traversal, Wisp/projectiles, three memories/journal, reconstruction, narrative, death/restart and no reward farming");
        }
    }
}

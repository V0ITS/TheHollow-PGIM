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
using UnityEngine.InputSystem.DualShock;
using UnityEngine.SceneManagement;
using static TheHollowBelow.Editor.Stage04Checks;

namespace TheHollowBelow.Editor
{
    public static class Stage05Checks
    {
        public static void Run()
        {
            var files = Directory.GetFiles("Assets/_Project","*",SearchOption.AllDirectories).Concat(new[] { "ProjectSettings/EditorBuildSettings.asset" }).ToArray();
            var bytes = files.Select(File.ReadAllBytes).ToArray(); Stage05Generator.Generate();
            for(int i=0;i<files.Length;i++) Require(bytes[i].SequenceEqual(File.ReadAllBytes(files[i])),"Generator modified "+files[i]);
            Require(files.Length == Directory.GetFiles("Assets/_Project","*",SearchOption.AllDirectories).Length+1,"Duplicate generated assets");
            foreach(var path in new[] { Stage01Generator.ScenePath,StageTravel.Stage02Path,StageTravel.Stage03Path,StageTravel.Stage04Path,StageTravel.Stage05Path }) Require(EditorBuildSettings.scenes.Count(s=>s.enabled && s.path==path)==1,"Build scene "+path);
            SessionState.SetBool("Hollow.Stage05Checks.Run",true); Stage04Checks.Run();
        }
        private static void Require(bool value,string message) { if(!value) throw new InvalidOperationException("STAGE05_FAILED: "+message); }
        private static IEnumerator Load(string path)
        { var load = SceneManager.LoadSceneAsync(path,LoadSceneMode.Single); while(!load.isDone) yield return null; for(int i=0;i<6;i++) yield return null; }
        public static IEnumerator Gameplay(Keyboard keyboard,Mouse mouse,DualShockGamepad pad)
        {
            // Stage1–4 routes are exercised by the integrated suites. Prepare a separate Stage4 arrival transfer fixture.
            var wait = Load(StageTravel.Stage04Path); while(wait.MoveNext()) yield return wait.Current;
            var sanctum = UnityEngine.Object.FindAnyObjectByType<Stage04Progress>(); var player = sanctum.Player; var hp = player.GetComponent<Health>(); var rpg = player.GetComponent<PlayerRpg>(); var memory = player.GetComponent<PlayerMemory>();
            Require(!StageTravel.TryContinue(sanctum),"Early travel rejected");
            Position(player,new Vector3(0,.05f,32)); yield return null; sanctum.Boss.Health.TakeDamage(999); for(int i=0;i<110;i++) yield return null;
            Require(sanctum.TryCollectSword(),"Stage4 reward available"); int slot = Enumerable.Range(0,rpg.Inventory.Capacity).First(i=>rpg.Inventory[i].Item != null && rpg.Inventory[i].Item.Id=="weapon.guardian-blade"); Require(rpg.TryEquip(slot),"Guardian equipped");
            memory.TryCollect(AssetDatabase.LoadAssetAtPath<MemoryEchoDefinition>(MemoryStageSetup.EchoPath)); memory.TryCollect(AssetDatabase.LoadAssetAtPath<MemoryEchoDefinition>(Stage02Generator.CluePath));
            hp.ClearInvulnerability(); hp.TakeDamage(50); Require(rpg.TryUsePotion(),"Potion used before transfer");
            var source = new GameObject("TransferParrySource",typeof(Health)); source.transform.position = player.transform.position+Vector3.forward; Require(player.GetComponent<ParrySystem>().TryParry(),"Transfer parry"); Require(IncomingHitResolver.Resolve(new IncomingHit(source.GetComponent<Health>(),10,true),hp,source.transform.position+Vector3.up*.9f)==HitResult.Parried,"Transfer energy seeded"); UnityEngine.Object.Destroy(source); player.ResetCombat();
            int entryHP = hp.CurrentHP,entryLevel = rpg.Level,entryExp = rpg.Experience,entryPotions = rpg.PotionQuantity; var entryMemories = memory.CaptureSession();
            Require(sanctum.CompleteStage(),"Stage4 complete"); player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad",pad); Button(pad.buttonWest,true); yield return null; Button(pad.buttonWest,false); Require(!StageTravel.TryContinue(sanctum),"Duplicate travel rejected");
            for(int i=0;i<600 && UnityEngine.Object.FindAnyObjectByType<Stage05Progress>()==null;i++) yield return null; for(int i=0;i<6;i++) yield return null;
            var stage = UnityEngine.Object.FindAnyObjectByType<Stage05Progress>(); Require(stage != null && SceneManager.GetActiveScene().path==Stage05Generator.ScenePath,"Actual Square Stage4 to Stage5");
            player = stage.Player; hp = player.GetComponent<Health>(); rpg = player.GetComponent<PlayerRpg>(); memory = player.GetComponent<PlayerMemory>();
            var boss = stage.Boss; var energy = player.GetComponent<EchoEnergy>(); var hud = UnityEngine.Object.FindAnyObjectByType<Stage01HUD>(); var respawn = player.GetComponent<PlayerRespawn>(); var gate = UnityEngine.Object.FindAnyObjectByType<StageGate>(); var choices = UnityEngine.Object.FindObjectsByType<Stage05Choice>();
            Require(UnityEngine.Object.FindObjectsByType<PlayerCombat>().Length==1 && UnityEngine.Object.FindObjectsByType<LastWarden>().Length==1 && UnityEngine.Object.FindObjectsByType<Stage01HUD>().Length==1 && choices.Length==2,"Single actors/HUD/two choices");
            Require(hp.CurrentHP==entryHP && rpg.Level==entryLevel && rpg.Experience==entryExp && rpg.PotionQuantity==entryPotions && rpg.Inventory.EquippedSlot==slot && rpg.Inventory.Count("weapon.guardian-blade")==1 && rpg.EquippedWeapon.Id=="weapon.guardian-blade","Exact RPG/Guardian/HP transfer");
            Require(memory.Count==entryMemories.Length && entryMemories.All(m=>memory.IsCollected(m.Id) && memory.HasFlag(m.NarrativeFlag)) && energy.Current==0 && energy.CounterUnlocked,"Journal/flags/unlock/energy transfer");
            Require(!StageTravel.IsLoading && Time.timeScale==1 && respawn.ActiveCheckpoint.name=="DescentCheckpoint" && !boss.Engaged && boss.Health.CurrentHP==280 && boss.Health.Defense==2 && boss.Phase==1 && boss.BossName=="The Unremembered" && boss.PhaseName=="The Awakening","Initial stage/boss/checkpoint");
            Require(boss.Health.TakeDamage(99)==0 && !stage.PreviewChoice(HollowEnding.Seal) && !stage.ConfirmChoice() && choices.All(c=>!c.IsAvailable),"No early chip/ending");
            foreach(var name in Stage05Generator.Layout().Values.Distinct()) Require(GameObject.Find(name)!=null,"Area "+name);
            foreach(var root in SceneManager.GetActiveScene().GetRootGameObjects()) foreach(var child in root.GetComponentsInChildren<Transform>(true)) Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject)==0,"Missing script "+child.name);
            foreach(var renderer in UnityEngine.Object.FindObjectsByType<Renderer>()) Require(renderer.sharedMaterial!=null,"Missing material "+renderer.name);
            foreach(var p in new[] { new Vector3(0,0,12),new Vector3(0,0,20),new Vector3(0,0,30),new Vector3(7,0,38),new Vector3(-7,0,38) }) Require(Path(Vector3.zero,p),"Connected route "+p);
            Require(!Path(new Vector3(0,0,40),new Vector3(0,0,50)),"Gate blocks NavMesh");
            foreach(var p in new[] { new Vector3(0,0,8),new Vector3(0,0,16),new Vector3(0,0,20) }) { wait = Walk(player,pad,p); while(wait.MoveNext()) yield return wait.Current; }
            Require(respawn.ActiveCheckpoint.name=="HollowApproachCheckpoint" && !boss.Engaged,"Safe physical approach/checkpoint");
            Position(player,new Vector3(-3,.05f,15)); yield return null; Button(pad.buttonWest,true); yield return null; Button(pad.buttonWest,false); yield return null;
            Require(memory.IsCollected("memory.heart.witness") && memory.HasFlag("memory.heart.witness"),"Optional witness via Square/journal");
            Position(player,new Vector3(4,.05f,40)); for(int i=0;i<45;i++) { player.GetComponent<CharacterController>().Move(Vector3.forward*.1f); yield return null; } Require(player.transform.position.z<42,"Wide gate physically blocks side route");
            Position(player,new Vector3(0,.05f,20)); yield return null;
            Position(player,new Vector3(0,.05f,32)); hp.ResetHealth(); wait = Windup(boss,0); while(wait.MoveNext()) yield return wait.Current;
            var telegraph = boss.GetComponentInChildren<LineRenderer>(); Require(boss.CurrentStrike.name=="Memory Strike" && boss.StateRemaining>=.8f,"Strike authored windup");
            yield return null; Require(telegraph.enabled && telegraph.positionCount==27,"Visible telegraph geometry"); float remaining = boss.StateRemaining; hud.SetPaused(true); for(int i=0;i<20;i++) yield return null;
            Require(Mathf.Abs(remaining-boss.StateRemaining)<.02f && !player.TryAttack(false),"Pause freezes windup"); hud.SetPaused(false); yield return null;
            int before = hp.CurrentHP; var extra = new GameObject("ExtraPlayerCollider",typeof(BoxCollider)); extra.transform.SetParent(player.transform,false); extra.transform.localPosition=Vector3.up;
            for(int i=0;i<20;i++) yield return null; Require(hp.CurrentHP==before,"No early damage"); for(int i=0;i<50;i++) yield return null;
            Require(hp.CurrentHP==before-13 && boss.State==EnemyState.Recovery,"Strike damage once/recovery"); UnityEngine.Object.Destroy(extra);
            hp.ResetHealth(); wait=Windup(boss,1); while(wait.MoveNext()) yield return wait.Current;
            Require(boss.CurrentStrike.name=="Hollow Sweep" && boss.CurrentStrike.arc==190 && boss.StateRemaining>=1.1f,"Wide Sweep windup");
            hp.ClearInvulnerability(); before=hp.CurrentHP; for(int i=0;i<85;i++) yield return null; Require(hp.CurrentHP==before-16 && boss.State==EnemyState.Recovery,"Sweep damage once/recovery");
            hp.ResetHealth(); energy.ResetEnergy();
            for(int attempt=0;attempt<2;attempt++)
            {
                wait = Windup(boss,attempt==0?1:0); while(wait.MoveNext()) { hp.GrantInvulnerability(.1f); yield return wait.Current; }
                Require(boss.CurrentStrike.parryable,"Parryable Strike/Sweep"); while(boss.State==EnemyState.Windup && boss.StateRemaining>.1f) yield return null;
                hp.ClearInvulnerability(); player.ResetCombat(); player.transform.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(boss.transform.position-player.transform.position,Vector3.up));
                if(attempt==0) { player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad",pad); Button(pad.leftShoulder,true); } else { player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse",keyboard,mouse); Button(keyboard.fKey,true); }
                for(int i=0;i<10;i++) yield return null; Button(attempt==0?pad.leftShoulder:keyboard.fKey,false);
                Require(energy.Current==(attempt+1)*25 && boss.State==EnemyState.Staggered,"Actual parry/stagger/energy");
            }
            player.ResetCombat(); before=boss.Health.CurrentHP; int attack=player.GetComponent<PlayerStats>().Attack; Button(keyboard.rKey,true); yield return null; Button(keyboard.rKey,false); yield return null;
            Require(energy.Current==0 && boss.Health.CurrentHP==before-DamageCalculator.Calculate(attack,2,2),"Counter actual damage/cost");
            hp.ResetHealth(); wait=Windup(boss,2); while(wait.MoveNext()) { hp.GrantInvulnerability(.1f); yield return wait.Current; }
            Require(boss.CurrentStrike.name=="Forgotten Pulse" && boss.CurrentStrike.arc==360 && boss.CurrentStrike.range==3.6f && !boss.CurrentStrike.parryable && boss.StateRemaining>=1.45f,"Radial limited Pulse windup");
            // Behind the locked facing still lies inside a radial Pulse.
            Position(player,boss.transform.position+boss.transform.forward*-2); while(boss.StateRemaining>.1f) yield return null;
            hp.ClearInvulnerability(); before=hp.CurrentHP; Require(player.GetComponent<ParrySystem>().TryParry(),"Pulse parry attempt"); for(int i=0;i<12;i++) yield return null;
            Require(hp.CurrentHP==before-20 && energy.Current==0,"Radial rear hit and unparryability");
            hp.ClearInvulnerability(); hp.TakeDamage(999); for(int i=0;i<2;i++) yield return null; hud.Respawn(); yield return null;
            Require(!boss.Engaged && boss.Health.CurrentHP==280 && boss.Phase==1 && boss.TransitionCount==0 && Vector3.Distance(player.transform.position,respawn.ActiveCheckpoint.transform.position)<.3f,"Death full reset");
            // Actual Pulse dodge, then positioning outside ring. No token injection.
            Position(player,new Vector3(0,.05f,32)); hp.ResetHealth(); wait=Windup(boss,2); while(wait.MoveNext()) { hp.GrantInvulnerability(.1f); yield return wait.Current; }
            while(boss.StateRemaining>.03f) yield return null; hp.ClearInvulnerability(); Require(player.TryDodge(),"Pulse dodge"); before=hp.CurrentHP; for(int i=0;i<12;i++) yield return null; Require(hp.CurrentHP==before,"Pulse dodge iframe");
            Position(player,boss.transform.position+Vector3.back*2); wait=Windup(boss,2); while(wait.MoveNext()) { hp.GrantInvulnerability(.1f); yield return wait.Current; }
            Position(player,boss.transform.position+Vector3.back*4.2f); hp.ClearInvulnerability(); before=hp.CurrentHP; for(int i=0;i<105;i++) yield return null; Require(hp.CurrentHP==before,"Outside Pulse radius safe");
            Position(player,new Vector3(0,.05f,20)); yield return null; Position(player,new Vector3(0,.05f,32)); hp.ResetHealth(); wait=Windup(boss,0); while(wait.MoveNext()) yield return wait.Current;
            var wall=GameObject.CreatePrimitive(PrimitiveType.Cube); wall.transform.position=new Vector3(0,1,33); wall.transform.localScale=new Vector3(5,2,.15f); Physics.SyncTransforms(); before=hp.CurrentHP; for(int i=0;i<70;i++) yield return null; Require(hp.CurrentHP==before,"Boss wall LOS");
            before=boss.Health.CurrentHP; player.ResetCombat(); Require(player.TryAttack(false) && boss.Health.CurrentHP==before,"Player wall LOS"); UnityEngine.Object.Destroy(wall); yield return null;
            Position(player,boss.transform.position+Vector3.back*1.7f); var extraBoss=new GameObject("ExtraBossCollider",typeof(BoxCollider)); extraBoss.transform.SetParent(boss.transform,false); extraBoss.transform.localPosition=Vector3.up; Physics.SyncTransforms();
            before=boss.Health.CurrentHP; Require(player.TryAttack(false) && boss.Health.CurrentHP==before-DamageCalculator.Calculate(attack,2),"Basic dedup formula"); player.ResetCombat(); before=boss.Health.CurrentHP; Require(player.TryAttack(true) && boss.Health.CurrentHP==before-DamageCalculator.Calculate(attack,2,1.8f),"Wide formula"); UnityEngine.Object.Destroy(extraBoss);
            boss.Health.TakeDamage(boss.Health.CurrentHP-140); yield return null; Require(boss.Phase==2 && boss.TransitionCount==1 && boss.IsTransitioning && boss.PhaseName=="The Unraveling" && stage.Feedback.Contains("UNRAVELING"),"Threshold50 phase2 once");
            before=hp.CurrentHP; for(int i=0;i<70;i++) yield return null; Require(hp.CurrentHP==before && boss.IsTransitioning,"Transition cancels attacks"); boss.Health.TakeDamage(1); for(int i=0;i<35;i++) yield return null; Require(boss.TransitionCount==1,"No repeated transition");
            foreach(int index in new[] { 0,1,2 })
            {
                wait=Windup(boss,index); while(wait.MoveNext()) { hp.GrantInvulnerability(.1f); yield return wait.Current; }
                var strike=boss.CurrentStrike; Require(strike.windup>=.85f && strike.lastStandRecovery>=1.1f && strike.lastStandRecovery<strike.recovery,"Phase2 readable timing "+index);
                while(boss.State!=EnemyState.Recovery) { hp.GrantInvulnerability(.1f); yield return null; }
                Require(Mathf.Abs(boss.StateRemaining-strike.lastStandRecovery)<.04f,"Authored phase2 recovery "+index);
            }
            Position(player,new Vector3(0,.05f,20)); yield return null; Require(!boss.Engaged && boss.Health.CurrentHP==280 && boss.Phase==1 && boss.TransitionCount==0,"Phase2 retreat full reset");
            Position(player,new Vector3(0,.05f,32)); yield return null; boss.Health.TakeDamage(140); yield return null;
            wait=Windup(boss,0); while(wait.MoveNext()) yield return wait.Current; hp.ClearInvulnerability(); hp.TakeDamage(999); for(int i=0;i<90;i++) yield return null;
            Require(!boss.Engaged && boss.Phase==1 && boss.Health.CurrentHP==280 && !stage.BossDefeated,"Death during phase2 windup resets tokens/phase"); hud.Respawn(); yield return null;
            // Actual basic-only damage driver; controlled repositioning is not a manual fairness test.
            Position(player,new Vector3(0,.05f,32)); hp.ResetHealth();
            for(int frame=0;frame<12000 && !boss.Health.IsDead;frame++)
            {
                if(boss.State==EnemyState.Windup && boss.StateRemaining<.04f && player.State==CombatState.Normal) player.TryDodge();
                if((boss.State==EnemyState.Recovery || boss.IsTransitioning) && player.State==CombatState.Normal)
                { var body=player.GetComponent<CharacterController>(); body.enabled=false; player.transform.SetPositionAndRotation(boss.transform.position+Vector3.back*1.7f,Quaternion.identity); body.enabled=true; Physics.SyncTransforms(); player.TryAttack(false); }
                Require(!hp.IsDead,"Basic-only driver survives"); yield return null;
            }
            Require(boss.Health.IsDead && stage.BossDefeated && boss.State==EnemyState.Dead && !boss.GetComponent<NavMeshAgent>().enabled && boss.GetComponentsInChildren<Collider>().All(c=>!c.enabled) && !telegraph.enabled,"Basic-only defeat and cleanup");
            int wonLevel=rpg.Level,wonExp=rpg.Experience; Require(!rpg.TryReward(boss.Health,25),"No duplicated EXP"); before=hp.CurrentHP; for(int i=0;i<120;i++) yield return null;
            Require(hp.CurrentHP==before && gate.IsOpen && Path(new Vector3(0,0,40),new Vector3(0,0,54)) && stage.Feedback==stage.Revelation,"No ghost attack/open final choice/revelation");
            hp.ClearInvulnerability(); hp.TakeDamage(999); hud.Respawn(); yield return null; Require(stage.BossDefeated && boss.Health.IsDead && gate.IsOpen && rpg.Level==wonLevel && rpg.Experience==wonExp,"Victory survives respawn");
            Position(player,new Vector3(0,.05f,38)); foreach(var p in new[] { new Vector3(0,0,44),new Vector3(-3,0,48.2f) }) { wait=Walk(player,pad,p); while(wait.MoveNext()) yield return wait.Current; }
            var seal=choices.First(c=>c.Choice==HollowEnding.Seal); var release=choices.First(c=>c.Choice==HollowEnding.Release);
            Require(!stage.IsComplete && !stage.ChoicePending && choices.All(c=>c.IsAvailable),"Entering area never selects ending");
            Button(pad.buttonSouth,true); Button(pad.buttonWest,true); yield return null; Button(pad.buttonWest,false); for(int i=0;i<5;i++) yield return null;
            Require(stage.PendingEnding==HollowEnding.Seal && !stage.IsComplete && !stage.ConfirmChoice(),"Held Cross cannot confirm"); Button(pad.buttonSouth,false); yield return null;
            Button(pad.buttonEast,true); yield return null; Button(pad.buttonEast,false); yield return null; Require(!stage.ChoicePending && !stage.IsComplete && Time.timeScale==1,"Circle cancel");
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse",keyboard,mouse); Button(keyboard.eKey,true); yield return null; Button(keyboard.eKey,false); yield return null;
            Require(stage.ChoicePending && Time.timeScale==0 && !player.TryAttack(false) && !player.GetComponent<StageInteraction>().TryInteract(),"Keyboard preview freezes/actions blocked");
            Button(keyboard.escapeKey,true); yield return null; Button(keyboard.escapeKey,false); yield return null; Require(!stage.ChoicePending && Time.timeScale==1,"Escape cancels preview");
            Button(keyboard.eKey,true); yield return null; Button(keyboard.eKey,false); yield return null;
            Button(keyboard.enterKey,true); yield return null; for(int i=0;i<5;i++) yield return null; Button(keyboard.enterKey,false); yield return null;
            Require(stage.SealCompleted && !stage.ReleaseCompleted && stage.CompletionFlag=="ending.the-seal" && stage.CompletionCount==1 && Time.timeScale==0 && !stage.ConfirmChoice() && !stage.PreviewChoice(HollowEnding.Release) && choices.All(c=>!c.IsAvailable) && GameObject.Find("ContainedHeart")!=null && GameObject.Find("ReleasedHeart")==null,"Seal mutually exclusive/stable/held Enter no restart");
            Button(keyboard.enterKey,true); yield return null; Button(keyboard.enterKey,false); yield return null;
            Require(!stage.IsComplete && !stage.BossDefeated && stage.CompletionCount==0 && boss.Health.CurrentHP==280 && boss.Phase==1 && !gate.IsOpen && respawn.ActiveCheckpoint.name=="DescentCheckpoint","Restart local state");
            Require(hp.CurrentHP==entryHP && rpg.Level==entryLevel && rpg.Experience==entryExp && rpg.PotionQuantity==entryPotions && rpg.Inventory.Count("weapon.guardian-blade")==1 && rpg.EquippedWeapon.Id=="weapon.guardian-blade" && memory.Count==entryMemories.Length && !memory.IsCollected("memory.heart.witness") && energy.Current==0,"Arrival rollback removes local EXP/memory only");
            // Both outcomes remain available with zero optional memories/unlocks.
            for(int outcome=0;outcome<2;outcome++)
            {
                memory.RestoreSession(new MemoryEchoDefinition[0]); Require(!energy.CounterUnlocked,"No optional ability required");
                Position(player,new Vector3(0,.05f,32)); yield return null; boss.Health.TakeDamage(999); for(int i=0;i<120;i++) yield return null;
                var choice=outcome==0?release:seal; Position(player,choice.transform.position+Vector3.back*1.8f+Vector3.up*.05f); yield return null;
                player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad",pad); Button(pad.buttonWest,true); yield return null; Button(pad.buttonWest,false); yield return null;
                Require(stage.ChoicePending && !stage.IsComplete && memory.Count==0,"No-memory preview"); Button(pad.buttonSouth,true); yield return null; for(int i=0;i<5;i++) yield return null; Button(pad.buttonSouth,false); yield return null;
                Require(stage.Ending==(outcome==0?HollowEnding.Release:HollowEnding.Seal) && stage.CompletionCount==1 && stage.SealCompleted!=stage.ReleaseCompleted,"Both endings without memories");
                if(outcome==0) Require(GameObject.Find("ReleasedHeart")!=null && GameObject.Find("ContainedHeart")==null && stage.CompletionFlag=="ending.the-release","Release distinct presentation/flag");
                hud.Restart(); yield return null; Require(rpg.Level==entryLevel && rpg.Experience==entryExp && memory.Count==entryMemories.Length,"Repeated restart prevents EXP farm");
            }
            wait=Load(Stage05Generator.ScenePath); while(wait.MoveNext()) yield return wait.Current; stage=UnityEngine.Object.FindAnyObjectByType<Stage05Progress>();
            Require(stage.Player.GetComponent<PlayerRpg>().Level==1 && stage.Player.GetComponent<PlayerMemory>().Count==0 && stage.Player.GetComponent<PlayerRpg>().EquippedWeapon.Id=="weapon.rusty-sword" && !stage.IsComplete && !stage.Boss.Engaged,"Direct load no stale snapshot");
            UnityEngine.Object.FindAnyObjectByType<Stage01HUD>().enabled=false; UnityEngine.Object.Destroy(stage.Boss.gameObject); yield return null; stage.enabled=false;
            wait=Load(Stage01Generator.ScenePath); while(wait.MoveNext()) yield return wait.Current;
            Debug.Log("STAGE05_PASS: scene/routes/transfer, three attacks, radial Pulse, parry/dodge/Counter/walls/dedup/phases/retry/basic-only, two deliberate endings, no-memory paths, rollback and teardown");
        }
    }
}

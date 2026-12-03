using System;
using System.Collections;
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
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using static TheHollowBelow.Editor.Stage04Checks;

namespace TheHollowBelow.Editor
{
    // Continuous progression integration, complementing existing physical traversal/combat suites.
    // Enemy damage and positioning are fixtures, not a simulated human combat playthrough.
    public static class CoreAcceptanceChecks
    {
        public static void Run()
        {
            SessionState.SetBool("Hollow.CoreAcceptanceChecks.Run",true);
            Stage05Checks.Run();
        }
        private static void Require(bool value,string message)
        { if(!value) throw new InvalidOperationException("CORE_ACCEPTANCE_FAILED: "+message); }
        private static IStageStatus Stage => UnityEngine.Object.FindObjectsByType<MonoBehaviour>().OfType<IStageStatus>().Single();
        private sealed class StateDigest
        {
            private readonly int hp,level,exp,equipped;
            private readonly string[] slots,memories,flags;
            public StateDigest(PlayerCombat player)
            {
                var rpg=player.GetComponent<PlayerRpg>(); var memory=player.GetComponent<PlayerMemory>();
                hp=player.GetComponent<Health>().CurrentHP; level=rpg.Level; exp=rpg.Experience; equipped=rpg.Inventory.EquippedSlot;
                slots=Enumerable.Range(0,rpg.Inventory.Capacity).Select(i=>(rpg.Inventory[i].Item?.Id ?? "empty")+":"+rpg.Inventory[i].Quantity).ToArray();
                memories=memory.CaptureSession().Select(m=>m.Id).ToArray(); flags=memory.CaptureSession().Select(m=>m.NarrativeFlag).Where(f=>!string.IsNullOrEmpty(f)).ToArray();
            }
            public void Assert(PlayerCombat player,string context,bool checkHP=true)
            {
                var rpg=player.GetComponent<PlayerRpg>(); var memory=player.GetComponent<PlayerMemory>();
                Require((!checkHP || player.GetComponent<Health>().CurrentHP==hp) && rpg.Level==level && rpg.Experience==exp && rpg.Inventory.EquippedSlot==equipped,context+" HP/level/EXP/equip");
                Require(slots.SequenceEqual(Enumerable.Range(0,rpg.Inventory.Capacity).Select(i=>(rpg.Inventory[i].Item?.Id ?? "empty")+":"+rpg.Inventory[i].Quantity)),context+" all inventory slots");
                Require(memories.SequenceEqual(memory.CaptureSession().Select(m=>m.Id)) && flags.All(memory.HasFlag),context+" ordered journal/flags");
            }
        }
        private static IEnumerator Frames(int count) { for(int i=0;i<count;i++) yield return null; }
        private static void SimultaneousButtons(ButtonControl first,ButtonControl second,bool down)
        {
            Require(first.device==second.device,"Simultaneous input uses one device state");
            using(StateEvent.From(first.device,out var evt))
            {
                first.WriteValueIntoEvent(down?1f:0f,evt); second.WriteValueIntoEvent(down?1f:0f,evt);
                InputSystem.QueueEvent(evt);
            }
            InputSystem.Update();
        }
        private static IEnumerator Interact(StageInteractable target,ButtonControl button)
        {
            var player=Stage.Player;
            Position(player,target.transform.position+Vector3.back*1.2f+Vector3.up*.05f);
            yield return null;
            player.GetComponent<StageInteraction>().RefreshTarget();
            Require(player.GetComponent<StageInteraction>().Current==target,"Reachable prompt "+target.name);
            Button(button,true); yield return null; Button(button,false); yield return null;
        }
        private static IEnumerator Exit(Component zone)
        {
            Position(Stage.Player,zone.transform.position+Vector3.down*zone.transform.position.y+Vector3.up*.05f);
            for(int i=0;i<10 && !Stage.IsComplete;i++) yield return null;
            Require(Stage.IsComplete && Time.timeScale==0,"Actual exit trigger "+zone.name);
        }
        private static IEnumerator Travel(string path,ButtonControl button)
        {
            var old=Stage; var digest=new StateDigest(old.Player);
            Button(button,true); yield return null; Button(button,false);
            Require(!StageTravel.TryContinue(old),"Duplicate continue blocked");
            if(ConnectedWorldChecks.Active)Require(UnityEngine.Object.FindObjectsByType<StageTransitionPresentation>().Length==1,"One transition presentation");
            for(int i=0;i<600 && SceneManager.GetActiveScene().path!=path;i++) yield return null;
            for(int i=0;i<6;i++) yield return null;
            Require(SceneManager.GetActiveScene().path==path && !StageTravel.IsLoading,"Actual campaign travel "+path);
            digest.Assert(Stage.Player,"Arrival "+path);
            if (SessionState.GetBool("Hollow.AnimationChecks.Run",false)) AnimationChecks.Hierarchy(Stage.Player);
            Require(Stage.Player.GetComponent<EchoEnergy>().Current==0 && Time.timeScale==1 && !Stage.IsComplete,"Fresh stage/energy");
            Require(UnityEngine.Object.FindObjectsByType<PlayerCombat>().Length==1 && UnityEngine.Object.FindObjectsByType<Stage01HUD>().Length==1,"One Ethan/HUD throughout campaign");
            if(ConnectedWorldChecks.Active)
            {
                float fadeDeadline=Time.realtimeSinceStartup+3;
                while(Time.realtimeSinceStartup<fadeDeadline&&UnityEngine.Object.FindAnyObjectByType<StageTransitionPresentation>()!=null)yield return null;
                Require(UnityEngine.Object.FindAnyObjectByType<StageTransitionPresentation>()==null,"Fade-in completes and presentation disposes");
                Debug.Log("HOLLOW_CONNECTED_FADE_OK destination="+path+" timeScale="+Time.timeScale);
            }
            Debug.Log("CORE_CAMPAIGN_TRANSFER: "+path+" exact inventory/RPG/HP/journal/flags; energy0");
        }
        private static void Equip(string id)
        {
            var rpg=Stage.Player.GetComponent<PlayerRpg>();
            int slot=Enumerable.Range(0,rpg.Inventory.Capacity).First(i=>rpg.Inventory[i].Item?.Id==id);
            Require(rpg.TryEquip(slot) && rpg.TryEquip(slot),"Equip "+id);
            Require(Stage.Player.GetComponent<PlayerStats>().Attack==10+rpg.Level-1+rpg.EquippedWeapon.AttackBonus,"No stacked weapon bonus");
        }
        private static void ClearOrdinaryEnemies()
        {
            var rpg=Stage.Player.GetComponent<PlayerRpg>();
            foreach(var enemy in UnityEngine.Object.FindObjectsByType<EnemyBrain>())
            { enemy.Health.TakeDamage(999); Require(enemy.Health.IsDead && !rpg.TryReward(enemy.Health,25),"Enemy EXP once"); }
        }
        private static IEnumerator DefeatBoss(LastWarden boss)
        {
            Position(Stage.Player,new Vector3(0,.05f,32)); yield return null;
            Require(boss.Engaged,"Boss activation in continuous campaign");
            boss.Health.TakeDamage(999);
            for(int i=0;i<120;i++) yield return null;
            Require(boss.Health.IsDead && !Stage.Player.GetComponent<PlayerRpg>().TryReward(boss.Health,25),"Boss defeat/EXP once");
        }
        public static IEnumerator Gameplay(Keyboard keyboard,Mouse mouse,DualShockGamepad pad)
        {
            EnemyVarietyChecks.LivePopulation=true;
            // Audit actual instantiated components too, including scene-added overrides on Ethan.
            for(int run=0;run<(SessionState.GetBool("Hollow.WeaponStylesChecks.Run",false)?4:2);run++)
            {
                var load=SceneManager.LoadSceneAsync(Stage01Generator.ScenePath,LoadSceneMode.Single); while(!load.isDone) yield return null;
                for(int i=0;i<6;i++) yield return null;
                bool gamepad=run%2==1; ButtonControl interact=gamepad?pad.buttonWest:keyboard.eKey;
                string demo=run<2?null:run==2?"weapon.demo-greatsword":"weapon.demo-battle-axe";
                Stage.Player.GetComponent<PlayerInput>().SwitchCurrentControlScheme(gamepad?"Gamepad":"KeyboardMouse",gamepad?new InputDevice[] { pad }:new InputDevice[] { keyboard,mouse });
                var first=(Stage01Progress)Stage; var player=first.Player; var rpg=player.GetComponent<PlayerRpg>(); var hp=player.GetComponent<Health>();
                Require(player.GetComponentsInChildren<Animator>(true).All(a=>!a.applyRootMotion),"Ethan root motion disabled");
                if (SessionState.GetBool("Hollow.AnimationChecks.Run",false)) AnimationChecks.Hierarchy(player);
                Require(rpg.Level==1 && rpg.PotionQuantity==3 && player.GetComponent<PlayerMemory>().Count==0,"Fresh campaign baseline");
                if(demo!=null){WeaponStylesSetup.Grant();Equip(demo);}
                ClearOrdinaryEnemies();
                var population=EnemyVarietyChecks.CampaignPopulation();while(population.MoveNext())yield return population.Current;
                hp.ClearInvulnerability(); hp.TakeDamage(40); Require(rpg.TryUsePotion(),"Campaign potion consumption");
                var routine=Interact(UnityEngine.Object.FindAnyObjectByType<MemoryEchoPickup>(),interact); while(routine.MoveNext()) yield return routine.Current;
                Require(player.GetComponent<EchoEnergy>().CounterUnlocked,"Guardian memory collected");
                var hall=UnityEngine.Object.FindObjectsByType<StageZone>().First(z=>!new SerializedObject(z).FindProperty("exit").boolValue);
                Position(player,hall.transform.position+Vector3.down*hall.transform.position.y+Vector3.up*.05f); for(int i=0;i<4;i++) yield return null;
                Require(first.Objective==StageObjective.FindGate,"Hall objective");
                routine=Interact(UnityEngine.Object.FindAnyObjectByType<StageGateInteraction>(),interact); while(routine.MoveNext()) yield return routine.Current;
                routine=Interact(UnityEngine.Object.FindAnyObjectByType<StageKey>(),interact); while(routine.MoveNext()) yield return routine.Current;
                Require(first.HasKey && first.PickupCount==1 && !first.CollectKey(),"Mandatory key dedup");
                routine=Interact(UnityEngine.Object.FindAnyObjectByType<StageGateInteraction>(),interact); while(routine.MoveNext()) yield return routine.Current;
                routine=Frames(120); while(routine.MoveNext()) yield return routine.Current;
                routine=Exit(UnityEngine.Object.FindObjectsByType<StageZone>().First(z=>new SerializedObject(z).FindProperty("exit").boolValue)); while(routine.MoveNext()) yield return routine.Current;
                routine=Travel(StageTravel.Stage02Path,interact); while(routine.MoveNext()) yield return routine.Current;
                var second=(Stage02Progress)Stage; player=second.Player; player.GetComponent<PlayerInput>().SwitchCurrentControlScheme(gamepad?"Gamepad":"KeyboardMouse",gamepad?new InputDevice[] { pad }:new InputDevice[] { keyboard,mouse });
                var arrival=new StateDigest(player); ClearOrdinaryEnemies();
                // Restart here must retain legitimate Stage1 gains, then reward only the new local attempt.
                second.RestartStage(); yield return null; arrival.Assert(player,"Stage2 restart retains Stage1"); ClearOrdinaryEnemies();
                population=EnemyVarietyChecks.CampaignPopulation();while(population.MoveNext())yield return population.Current;
                routine=Interact(UnityEngine.Object.FindAnyObjectByType<MemoryEchoPickup>(),interact); while(routine.MoveNext()) yield return routine.Current;
                var levers=UnityEngine.Object.FindObjectsByType<Stage02Lever>();
                foreach(int id in new[] { 2,1,3 })
                { routine=Interact(levers.First(l=>l.Id==id),interact); while(routine.MoveNext()) yield return routine.Current; }
                Require(second.PuzzleSolved,"Drowned sequence through interactions");
                routine=Frames(120); while(routine.MoveNext()) yield return routine.Current;
                routine=Interact(UnityEngine.Object.FindAnyObjectByType<Stage02Sword>(),interact); while(routine.MoveNext()) yield return routine.Current; Equip("weapon.iron-sword");
                if(demo!=null)Equip(demo);
                routine=Exit(UnityEngine.Object.FindObjectsByType<Stage02Zone>().First(z=>new SerializedObject(z).FindProperty("exit").boolValue)); while(routine.MoveNext()) yield return routine.Current;
                routine=Travel(StageTravel.Stage03Path,interact); while(routine.MoveNext()) yield return routine.Current;
                var third=(Stage03Progress)Stage; player=third.Player; player.GetComponent<PlayerInput>().SwitchCurrentControlScheme(gamepad?"Gamepad":"KeyboardMouse",gamepad?new InputDevice[] { pad }:new InputDevice[] { keyboard,mouse }); ClearOrdinaryEnemies();
                population=EnemyVarietyChecks.CampaignPopulation();while(population.MoveNext())yield return population.Current;
                foreach(var pickup in UnityEngine.Object.FindObjectsByType<MemoryEchoPickup>()) { routine=Interact(pickup,interact); while(routine.MoveNext()) yield return routine.Current; }
                var symbols=UnityEngine.Object.FindObjectsByType<Stage03Symbol>();
                for(int i=0;i<third.Puzzle.Length;i++)
                { var symbol=third.Puzzle.Step(i); routine=Interact(symbols.First(s=>s.Symbol==symbol),interact); while(routine.MoveNext()) yield return routine.Current; }
                Require(third.FragmentCount==3 && third.PuzzleSolved,"Archive mandatory memories/puzzle");
                routine=Frames(120); while(routine.MoveNext()) yield return routine.Current;
                var retained=new StateDigest(player); hp=player.GetComponent<Health>(); hp.ClearInvulnerability(); hp.TakeDamage(999); UnityEngine.Object.FindAnyObjectByType<Stage01HUD>().Respawn(); yield return null;
                retained.Assert(player,"Archive death retains RPG/journal",false); Require(third.PuzzleSolved,"Solved archive survives death");
                routine=Exit(UnityEngine.Object.FindObjectsByType<Stage03Zone>().First(z=>new SerializedObject(z).FindProperty("exit").boolValue)); while(routine.MoveNext()) yield return routine.Current;
                routine=Travel(StageTravel.Stage04Path,interact); while(routine.MoveNext()) yield return routine.Current;
                var fourth=(Stage04Progress)Stage; player=fourth.Player; player.GetComponent<PlayerInput>().SwitchCurrentControlScheme(gamepad?"Gamepad":"KeyboardMouse",gamepad?new InputDevice[] { pad }:new InputDevice[] { keyboard,mouse });
                Require(player.GetComponent<PlayerRpg>().Level==4 && player.GetComponent<PlayerRpg>().Experience==0,"Nine enemies cumulative225 EXP");
                population=EnemyVarietyChecks.CampaignPopulation();while(population.MoveNext())yield return population.Current;
                routine=DefeatBoss(fourth.Boss); while(routine.MoveNext()) yield return routine.Current;
                Require(!fourth.CompleteStage(),"Guardian reward mandatory");
                routine=Interact(UnityEngine.Object.FindAnyObjectByType<Stage04Sword>(),interact); while(routine.MoveNext()) yield return routine.Current; Equip("weapon.guardian-blade");
                if(demo!=null)Equip(demo);
                Require(!fourth.TryCollectSword(),"Guardian reward once");
                routine=Exit(UnityEngine.Object.FindAnyObjectByType<Stage04Zone>()); while(routine.MoveNext()) yield return routine.Current;
                routine=Travel(StageTravel.Stage05Path,interact); while(routine.MoveNext()) yield return routine.Current;
                var fifth=(Stage05Progress)Stage; player=fifth.Player; player.GetComponent<PlayerInput>().SwitchCurrentControlScheme(gamepad?"Gamepad":"KeyboardMouse",gamepad?new InputDevice[] { pad }:new InputDevice[] { keyboard,mouse });
                arrival=new StateDigest(player);
                Require(player.GetComponent<PlayerRpg>().Experience==25 && player.GetComponent<PlayerRpg>().PotionQuantity==2 && player.GetComponent<PlayerMemory>().Count==5,"Cumulative campaign state at Heart");
                population=EnemyVarietyChecks.CampaignPopulation();while(population.MoveNext())yield return population.Current;
                routine=DefeatBoss(fifth.Boss); while(routine.MoveNext()) yield return routine.Current;
                var ending=run%2==0?HollowEnding.Seal:HollowEnding.Release;
                routine=Interact(UnityEngine.Object.FindObjectsByType<Stage05Choice>().First(c=>c.Choice==ending),interact); while(routine.MoveNext()) yield return routine.Current;
                Require(fifth.PendingEnding==ending && !fifth.IsComplete,"Deliberate final preview");
                // Cancel and Interact in the same frame must not reopen the modal after HUD resumes time.
                ButtonControl cancel=gamepad?pad.buttonEast:keyboard.escapeKey;
                SimultaneousButtons(cancel,interact,true);
                var input=player.GetComponent<PlayerInputHandler>();
                Require(input.Pressed("UI/Cancel") && input.Pressed("Gameplay/Interact"),"Both simultaneous input edges delivered");
                yield return null;
                Debug.Log("CORE_CANCEL_STATE: pending="+fifth.PendingEnding+", timeScale="+Time.timeScale+", paused="+UnityEngine.Object.FindAnyObjectByType<Stage01HUD>().IsPaused+", frame="+Time.frameCount+", suppressed="+player.ActionsSuppressedThisFrame);
                SimultaneousButtons(cancel,interact,false); yield return null;
                Require(!fifth.ChoicePending && Time.timeScale==1,"Cancel plus Interact must close final preview");
                routine=Interact(UnityEngine.Object.FindObjectsByType<Stage05Choice>().First(c=>c.Choice==ending),interact); while(routine.MoveNext()) yield return routine.Current;
                ButtonControl confirm=gamepad?pad.buttonSouth:keyboard.enterKey; Button(confirm,true); yield return null; Button(confirm,false); yield return null;
                Require(fifth.Ending==ending && fifth.CompletionCount==1 && !fifth.ConfirmChoice() && !StageTravel.TryContinue(fifth) && player.GetComponent<PlayerRpg>().Experience==50,"Continuous ending and total275 EXP");
                fifth.RestartStage(); yield return null; arrival.Assert(player,"Final restart exact Stage1–4 arrival");
                if(demo!=null)Require(player.GetComponent<PlayerRpg>().EquippedWeapon.Id==demo && player.Style!=WeaponStyle.Sword,"Demo campaign arrival/restart style");
                Debug.Log("CORE_CAMPAIGN_PASS: Stage1->2->3->4->5->"+ending+", "+(gamepad?"virtual DS4":"keyboard")+", 275 EXP, all mandatory interactions, exact four handoffs, local restart/death retention");
            }
            EnemyVarietyChecks.LivePopulation=false;
            var finalLoad=SceneManager.LoadSceneAsync(Stage01Generator.ScenePath,LoadSceneMode.Single); while(!finalLoad.isDone) yield return null; for(int i=0;i<6;i++) yield return null;
        }
    }
}

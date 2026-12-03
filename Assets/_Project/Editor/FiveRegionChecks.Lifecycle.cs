using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using TheHollowBelow.AI;
using TheHollowBelow.Combat;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using TheHollowBelow.Stage;
using TheHollowBelow.World;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TheHollowBelow.Editor
{
    public static partial class FiveRegionChecks
    {
        static string InventoryState(PlayerRpg rpg)=>rpg.Level+"/"+rpg.Experience+"/"+rpg.Inventory.EquippedSlot+"/"+string.Join(";",Enumerable.Range(0,rpg.Inventory.Capacity).Select(i=>(rpg.Inventory[i].Item?.Id??"empty")+":"+rpg.Inventory[i].Quantity));
        static IEnumerator VictoryFixture()
        {
            Place(Local(0,32));yield return Wait(5);var stage=(Stage05Progress)world.Fifth.Region.Status;stage.Boss.Health.ClearInvulnerability();stage.Boss.Health.TakeDamage(10000);yield return Wait(110);Require(stage.BossDefeated,"state fixture defeat");
        }
        static IEnumerator Choose(HollowEnding ending,bool cancel)
        {
            var stage=(Stage05Progress)world.Fifth.Region.Status;var choice=world.Fifth.GetComponentsInChildren<Stage05Choice>().Single(c=>c.Choice==ending);Place(choice.transform.position+Vector3.back);yield return Wait(3);
            world.player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse",keyboard,mouse);Button(keyboard.eKey,true);yield return null;Button(keyboard.eKey,false);yield return null;
            Require(stage.ChoicePending&&stage.PendingEnding==ending&&Time.timeScale==0&&!world.hud.BossVisible,"E preview/focus/pause");
            world.hud.SetPaused(false);Require(Time.timeScale==0,"pause cannot escape preview");
            if(cancel){Button(keyboard.escapeKey,true);yield return null;Button(keyboard.escapeKey,false);yield return null;Require(!stage.ChoicePending&&!stage.IsComplete&&Time.timeScale==1,"cancel clears preview only");yield break;}
            stage.ObserveConfirmationRelease(false);Button(keyboard.enterKey,true);yield return null;Button(keyboard.enterKey,false);yield return null;
            Require(stage.Ending==ending&&stage.CompletionCount==1&&!stage.ChoicePending&&Time.timeScale==0,"deliberate correct ending");
            Require(!stage.ConfirmChoice()&&!stage.PreviewChoice(ending)&&world.Fifth.GetComponentsInChildren<Stage05Choice>().All(c=>!c.IsAvailable),"ending cannot repeat");world.hud.SetPaused(false);Require(Time.timeScale==0,"completed modal retains pause");
            Require(Field<GameObject>(stage,"releasedCore").activeSelf==(ending==HollowEnding.Release)&&Field<GameObject>(stage,"sealedCore").activeSelf==(ending==HollowEnding.Seal),"correct core presentation");
        }
        static IEnumerator LifecycleTests()
        {
            Devices();var p=world.player;var hp=p.GetComponent<Health>();var rpg=p.GetComponent<PlayerRpg>();var session=world.Session;
            // Independent persistence fixture: clear the prior combat fixture's stable reward ledger.
            rpg.ResetSession();ResetBossFixture();yield return Wait(3);
            var stage=(Stage05Progress)world.Fifth.Region.Status;var approach=world.Fifth.Region.Resolve("HollowApproachCheckpoint");
            if(session.ResolveCheckpoint()==approach)Require(session.Commit(world.Fifth.Region.Resolve("DescentCheckpoint")),"fresh timeline fixture");Require(session.Commit(approach),"approach commit");
            string before=InventoryState(rpg);int exp=TotalExperience(rpg);yield return VictoryFixture();Require(TotalExperience(rpg)==exp+25,"state fixture EXP once");Require(!session.Commit(approach),"same checkpoint no autosave");
            yield return Choose(HollowEnding.Seal,true);yield return Choose(HollowEnding.Seal,false);Pass("Seal-preview-cancel-confirm-repeat-UI");
            world.hud.Restart();yield return null;Require(Time.timeScale==1&&!stage.IsComplete&&!stage.BossDefeated&&!stage.Boss.Health.IsDead&&stage.Boss.Health.CurrentHP==280&&InventoryState(rpg)==before&&session.Current==world.Fifth.Region,"uncommitted ending restart atomic rollback");Pass("uncommitted-ending-restart-rollback");
            yield return VictoryFixture();yield return Choose(HollowEnding.Release,false);Pass("Release-confirm-repeat-UI");
            var endingState=world.Fifth.Region.Capture();Require(endingState.Get("heart.ending")==2&&endingState.Get("heart.completions")==1,"completed ending snapshot");
            // A distinct existing checkpoint commits the entire timeline; no special ending autosave.
            Require(session.Commit(world.Fifth.Region.Resolve("DescentCheckpoint")),"different checkpoint commits ending");string victory=InventoryState(rpg);
            world.hud.Restart();yield return null;Require(stage.ReleaseCompleted&&stage.BossDefeated&&stage.Boss.Health.IsDead&&stage.CompletionCount==1&&InventoryState(rpg)==victory&&Time.timeScale==0,"committed ending survives restart/modal pause");
            hp.ClearInvulnerability();hp.TakeDamage(10000);Require(p.GetComponent<PlayerRespawn>().Respawn(),"completed-state death respawn");yield return null;Require(stage.ReleaseCompleted&&stage.CompletionCount==1&&InventoryState(rpg)==victory,"completed-state respawn coherent");Pass("committed-ending-checkpoint-death-restart");
            Time.timeScale=1;Place(new Vector3(12,-7.95f,350));world.Fourth.Region.Enter();Require(session.Commit(world.Fourth.Region.Resolve("WardenApproachCheckpoint")),"release Heart checkpoint pin");yield return Wait(120);
            hp.ClearInvulnerability();hp.TakeDamage(7);p.GetComponent<EchoEnergy>().RestoreWorldState(75,2);world.hud.SetPaused(true);yield return null;
            int health=hp.CurrentHP;string inventory=InventoryState(rpg),checkpoint=session.CheckpointRegion+"/"+session.CheckpointId;var position=p.transform.position;var rotation=p.transform.rotation;var memories=p.GetComponent<PlayerMemory>().CaptureSession();
            var pending=typeof(StageTravel).GetField("pending",BindingFlags.Static|BindingFlags.NonPublic);var sentinel=new PlayerStageSnapshot(p);pending.SetValue(null,sentinel);var old=world.Fifth;int loads=world.LoadCount;
            yield return world.ReloadHeart();yield return Wait(6);stage=(Stage05Progress)world.Fifth.Region.Status;
            Require(old==null&&world.LoadCount==loads+1&&world.Ready&&stage.ReleaseCompleted&&stage.Boss.Health.IsDead&&stage.CompletionCount==1,"actual Heart unload/reload ending restore");
            Require(hp.CurrentHP==health&&InventoryState(rpg)==inventory&&p.transform.position==position&&p.transform.rotation==rotation&&world.hud.IsPaused&&Time.timeScale==0&&p.GetComponent<EchoEnergy>().Current==75&&p.GetComponent<PlayerMemory>().CaptureSession().SequenceEqual(memories)&&checkpoint==session.CheckpointRegion+"/"+session.CheckpointId&&pending.GetValue(null)==sentinel,"paused reload exact sentinels");pending.SetValue(null,null);
            Require(world.Fifth.GetComponentInChildren<EncounterNavigation>().Registered,"reload navigation");world.Fifth.Region.Enter();stage.enabled=false;stage.enabled=true;yield return null;
            Require(stage.ReleaseCompleted&&Time.timeScale==0&&InventoryState(rpg)==inventory&&hp.CurrentHP==health,"reentry subscription no state mutation");
            int total=TotalExperience(rpg);stage.Boss.RestoreWorldDefeat(false);stage.Boss.Health.ClearInvulnerability();stage.Boss.Health.TakeDamage(10000);Require(TotalExperience(rpg)==total,"stable boss reward identity after reload");Pass("Heart-reload-preload-sentinels-ending-no-duplicate-EXP");
            world.Fourth.Region.Enter();world.hud.SetPaused(false);ResetBossFixture();yield return Wait(3);approach=world.Fifth.Region.Resolve("HollowApproachCheckpoint");Require(session.ResolveCheckpoint()==approach||session.Commit(approach),"death fixture commit");
            Place(Local(0,32));yield return Windup(stage.Boss,0);hp.ClearInvulnerability();hp.TakeDamage(10000);Require(p.GetComponent<PlayerRespawn>().Respawn(),"boss windup death respawn");yield return Wait(5);
            Require(session.Current==world.Fifth.Region&&Vector3.Distance(p.transform.position,approach.SpawnPoint.position)<.2f&&!stage.BossDefeated&&!stage.IsComplete&&stage.Boss.Health.CurrentHP==280&&Time.timeScale==1,"approach respawn no ending/encounter corruption");
            Require(Physics.Raycast(p.transform.position+Vector3.up,Vector3.down,2,~0,QueryTriggerInteraction.Ignore),"respawn ground");Ownership();Pass("Heart-death-respawn-authority-checkpoint");
        }
    }
}

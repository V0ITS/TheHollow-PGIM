using System.Collections;
using System.Linq;
using System;
using System.Reflection;
using TheHollowBelow.AI;
using TheHollowBelow.Combat;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using TheHollowBelow.Stage;
using TheHollowBelow.Enemies;
using TheHollowBelow.World;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    public static partial class FourRegionChecks
    {
        static string InventoryState(PlayerRpg rpg)=>rpg.Level+"/"+rpg.Experience+"/"+rpg.Inventory.EquippedSlot+"/"+string.Join(";",Enumerable.Range(0,rpg.Inventory.Capacity).Select(i=>(rpg.Inventory[i].Item?.Id??"empty")+":"+rpg.Inventory[i].Quantity));
        static IEnumerator FixtureVictory(bool keyboardInput)
        {
            // State fixture only; actual basic-only defeat is separately proved by BossTests.
            var stage=(Stage04Progress)world.Fourth.Region.Status;stage.Boss.Health.ClearInvulnerability();stage.Boss.Health.TakeDamage(10000);yield return Wait(110);yield return PickupFixture(keyboardInput,false);
        }
        static IEnumerator TimelineTests()
        {
            Devices();Debug.Log("HOLLOW_14D_S_FIXTURES_BEGIN: injected defeat is timeline-only, not combat proof");
            var p=world.player;var rpg=p.GetComponent<PlayerRpg>();var hp=p.GetComponent<Health>();var energy=p.GetComponent<EchoEnergy>();var session=world.Session;
            rpg.ResetSession();ResetBossFixture();yield return Wait(3);var stage=(Stage04Progress)world.Fourth.Region.Status;var approach=world.Fourth.Region.Resolve("WardenApproachCheckpoint");
            // Always create a fresh snapshot, even after the uninterrupted route already committed approach.
            if(session.ResolveCheckpoint()==approach)Require(session.Commit(world.Fourth.Region.Resolve("SanctumEntranceCheckpoint")),"independent timeline fixture commit");
            Require(session.ResolveCheckpoint()==approach||session.Commit(approach),"approach commit");string before=InventoryState(rpg);int exp=TotalExperience(rpg);
            var states=new[]{world.First.Region,world.Second.Region,world.Third.Region,world.Fourth.Region};
            var snapshots=states.Select(r=>StateKey(r.Capture())).ToArray();
            yield return FixtureVictory(true);Require(TotalExperience(rpg)==exp+25,"first state victory EXP");Require(!session.Commit(approach),"same checkpoint never autosaves victory");
            int callbacks=0;
            Action coherent=()=>{callbacks++;Require(!stage.BossDefeated&&!stage.SwordCollected&&!stage.Boss.Health.IsDead&&InventoryState(rpg)==before&&!stage.TryCollectSword(),"observers see coherent rolled-back timeline");
                Require(!session.Restoring,"observer sees completed restore, preserving 14A contract");
                Require(!session.Restart()&&!session.Commit(world.Fourth.Region.Resolve("SanctumEntranceCheckpoint"))&&session.Unload(world.Third.Region)==null,"observer mutations rejected");
                bool rejected=false;try{world.Third.Region.Enter();}catch(InvalidOperationException){rejected=true;}Require(rejected,"observer region reentry rejected");
                Require(states.Select(r=>StateKey(r.Capture())).SequenceEqual(snapshots),"four-region snapshot coherent before every observer");};
            Action<int,int> healthObserver=(a,b)=>coherent();hp.OnHealthChanged+=healthObserver;p.GetComponent<PlayerMemory>().OnChanged+=coherent;foreach(var region in states)region.Restored+=coherent;
            // Subscribe only for restore publication, not the triggering death health event.
            hp.OnHealthChanged-=healthObserver;
            hp.ClearInvulnerability();hp.TakeDamage(10000);hp.OnHealthChanged+=healthObserver;Require(p.GetComponent<PlayerRespawn>().Respawn(),"uncommitted death respawn");hp.OnHealthChanged-=healthObserver;yield return null;
            p.GetComponent<PlayerMemory>().OnChanged-=coherent;foreach(var region in states)region.Restored-=coherent;Require(callbacks>=6,"health/memory/all regions published after coherent restore");
            Require(!stage.BossDefeated&&!stage.SwordCollected&&!stage.Boss.Health.IsDead&&stage.Boss.Health.CurrentHP==240&&stage.Boss.Phase==1&&!world.Fourth.GetComponentInChildren<StageGate>().IsOpen&&InventoryState(rpg)==before,"atomic precommit rollback boss/loot/gate/RPG");
            yield return FixtureVictory(true);
            Place(world.Third.transform.position+new Vector3(0,.05f,94));world.Third.Region.Enter();
            Require(session.Restart()&&InventoryState(rpg)==before&&!stage.BossDefeated&&!stage.SwordCollected,"uncommitted earlier-region restart rolls back together");
            yield return UnloadGuards();
            // Alive/untaken actual unload and reload; pin is released by a different existing checkpoint.
            Place(world.Third.transform.position+new Vector3(0,.05f,70));world.Third.Region.Enter();Require(session.Commit(world.Third.Region.Resolve("ForgottenNamesCheckpoint")),"release Sanctum pin");yield return Wait(120);
            yield return ReloadSentinels(false);stage=(Stage04Progress)world.Fourth.Region.Status;
            Place(Local(0,20));world.Fourth.Region.Enter();yield return Wait(3);Require(session.ResolveCheckpoint()==world.Fourth.Region.Resolve("WardenApproachCheckpoint")||session.Commit(world.Fourth.Region.Resolve("WardenApproachCheckpoint")),"new approach commit");
            exp=TotalExperience(rpg);yield return FixtureVictory(false);Require(TotalExperience(rpg)==exp+25,"rolled-back reward can be earned once again");
            Place(Local(0,0));yield return Wait(3);var entrance=world.Fourth.Region.Resolve("SanctumEntranceCheckpoint");Require(session.ResolveCheckpoint()==entrance||session.Commit(entrance),"different checkpoint victory commit");string victory=InventoryState(rpg);
            Place(world.Third.transform.position+new Vector3(0,.05f,94));world.Third.Region.Enter();Require(session.Restart(),"earlier-region restart uses committed victory");yield return null;
            Require(stage.BossDefeated&&stage.SwordCollected&&stage.Boss.Health.IsDead&&InventoryState(rpg)==victory,"committed defeat/loot/equipment persists");
            hp.ClearInvulnerability();hp.TakeDamage(10000);Require(p.GetComponent<PlayerRespawn>().Respawn()&&stage.BossDefeated&&stage.SwordCollected&&InventoryState(rpg)==victory,"committed death preserves reward");
            Require(session.Unload(world.Fourth.Region)==null,"current region unload rejected");
            Place(world.Third.transform.position+new Vector3(0,.05f,94));world.Third.Region.Enter();world.Fourth.Region.Deactivate();Require(session.Unload(world.Fourth.Region)==null,"checkpoint-pinned unload rejected");world.Fourth.Region.Activate();
            Require(session.Commit(world.Third.Region.Resolve("ForgottenNamesCheckpoint")),"release victory pin");yield return Wait(120);yield return ReloadSentinels(true);
            stage=(Stage04Progress)world.Fourth.Region.Status;Require(InventoryState(rpg)==victory,"reload stable RPG");
            Place(Local(0,20));world.Fourth.Region.Enter();yield return null;Require(stage.Boss.Health.IsDead&&!stage.TryCollectSword(),"dead reentry no duplicate pickup");
            int total=TotalExperience(rpg);stage.Boss.RestoreWorldDefeat(false);stage.Boss.Health.ClearInvulnerability();stage.Boss.Health.TakeDamage(10000);Require(TotalExperience(rpg)==total,"new-instance stable EXP identity");
            // Existing ground check rejects an invalid checkpoint without relocating the player.
            var cp=session.ResolveCheckpoint();var spawn=cp.SpawnPoint;var spawnPosition=spawn.position;var playerPosition=p.transform.position;
            spawn.position+=Vector3.up*100;Physics.SyncTransforms();Require(!session.Restart()&&p.transform.position==playerPosition,"ungrounded checkpoint no fallback relocation");spawn.position=spawnPosition;Physics.SyncTransforms();
            var id=typeof(WorldSession).GetProperty("CheckpointId");var checkpointId=session.CheckpointId;id.SetValue(session,"missing.fixture");Require(!session.Restart()&&p.transform.position==playerPosition,"missing checkpoint no fallback");id.SetValue(session,checkpointId);
            // Resident identity/navigation/relative patrol remain outside the arena after translation.
            var pop=world.Fourth.GetComponentInChildren<DungeonPopulation>();Require(pop.residents.Length==2&&pop.residents.Select(r=>r.stableId).Distinct().Count()==2&&pop.arenaBoundary==328&&pop.residents.All(r=>r.position.z<328),"resident homes/IDs/boundary");
            Place(Local(0,12));yield return Wait(150);Require(pop.SpawnedCount>0,"real CorruptedKnight population spawn");
            foreach(var resident in pop.residents.Where(r=>r.actor!=null))Require(resident.actor.GetComponent<UnityEngine.AI.NavMeshAgent>().isOnNavMesh&&resident.actor.GetComponent<ResidentPatrol>().home==resident.position&&resident.actor.GetComponent<ResidentPatrol>().offset==resident.patrolOffset,"resident patrol translation exactly once");
            Place(Local(0,24));yield return Wait(30);Require(pop.AliveActiveCount==0,"residents stay outside boss arena");
            world.Fourth.Region.Deactivate();yield return Wait(90);Require(!stage.Boss.Engaged&&world.Fourth.Region.SafeToUnload,"deactivation quiescence");world.Fourth.Region.Activate();
            int subscriptions=world.Fourth.Region.SubscriberCount;pop.enabled=false;pop.enabled=true;pop.enabled=false;pop.enabled=true;Require(world.Fourth.Region.SubscriberCount==subscriptions,"balanced resident subscription");
            world.hud.enabled=false;UnityEngine.Object.Destroy(stage.Boss.gameObject);yield return null;stage.enabled=false;yield return null;world.hud.enabled=true;
            Ownership();Debug.Log("HOLLOW_14D_TWO_TIMELINES_RELOAD_OK");
        }
        static string StateKey(RegionState state)=>state.Visited+"/"+string.Join(";",state.Values.OrderBy(p=>p.Key).Select(p=>p.Key+"="+p.Value));
        static IEnumerator UnloadGuards()
        {
            var region=world.Fourth.Region;var session=world.Session;var boss=((Stage04Progress)region.Status).Boss;
            Place(world.Third.transform.position+new Vector3(0,.05f,70));world.Third.Region.Enter();
            Require(session.Commit(world.Third.Region.Resolve("ForgottenNamesCheckpoint")),"guard fixture release pin");
            Place(Local(0,32));region.Enter();yield return Windup(boss,0);
            // Evaluate synchronously before the next Update quiesces the departed encounter.
            world.Third.Region.Enter();region.Deactivate();
            Require(boss.Engaged&&!region.SafeToUnload&&session.Unload(region)==null,"engaged noncurrent unpinned unload rejected");
            Place(world.Third.transform.position+new Vector3(0,.05f,70));
            yield return Wait(5);Require(!boss.Engaged&&region.SafeToUnload,"departed encounter quiesced");
            var projectile=new GameObject("14D unload guard projectile").AddComponent<MagicProjectile>();
            projectile.transform.position=Local(0,30)+Vector3.up*10;projectile.Launch(new IncomingHit(boss.Health,1,true),Vector3.forward);
            Require(MagicProjectile.HasOwnerInScene(region.gameObject.scene)&&!region.SafeToUnload&&session.Unload(region)==null,"owned projectile blocks otherwise safe unload");
            MagicProjectile.ClearOwner(boss.Health);Require(region.SafeToUnload,"projectile cleanup releases guard");
            region.Activate();Place(Local(0,20));region.Enter();Require(session.Commit(region.Resolve("WardenApproachCheckpoint")),"guard fixture restore pin");yield return null;
            Debug.Log("HOLLOW_14D_UNLOAD_GUARDS_OK");
        }
        static IEnumerator ReloadSentinels(bool defeated)
        {
            var p=world.player;var hp=p.GetComponent<Health>();var rpg=p.GetComponent<PlayerRpg>();var energy=p.GetComponent<EchoEnergy>();var old=world.Fourth;var oldBoss=((Stage04Progress)old.Region.Status).Boss;int loads=world.LoadCount;
            hp.ClearInvulnerability();hp.TakeDamage(7);energy.RestoreWorldState(75,2);world.hud.SetPaused(true);yield return null;
            int health=hp.CurrentHP;string inventory=InventoryState(rpg),checkpoint=world.Session.CheckpointRegion+"/"+world.Session.CheckpointId;var position=p.transform.position;var memories=p.GetComponent<PlayerMemory>().CaptureSession();float cooldown=energy.CooldownRemaining;
            var pending=typeof(StageTravel).GetField("pending",BindingFlags.Static|BindingFlags.NonPublic);var sentinel=new PlayerStageSnapshot(p);pending.SetValue(null,sentinel);var rotation=p.transform.rotation;
            bool input=p.GetComponent<UnityEngine.InputSystem.PlayerInput>().enabled,controller=p.GetComponent<PlayerController>().enabled;
            yield return world.ReloadSanctum();yield return Wait(6);var stage=(Stage04Progress)world.Fourth.Region.Status;
            Require(old==null&&oldBoss==null&&world.LoadCount==loads+1&&world.Ready,"actual Sanctum scene unload/reload");
            Require(hp.CurrentHP==health&&InventoryState(rpg)==inventory&&p.transform.position==position&&world.hud.IsPaused&&Time.timeScale==0&&energy.Current==75&&Mathf.Abs(energy.CooldownRemaining-cooldown)<.001f&&p.GetComponent<PlayerMemory>().CaptureSession().SequenceEqual(memories)&&checkpoint==world.Session.CheckpointRegion+"/"+world.Session.CheckpointId,"paused reload exact sentinels");
            Require(stage.BossDefeated==defeated&&stage.SwordCollected==defeated&&stage.Boss.Health.IsDead==defeated&&world.Fourth.GetComponentInChildren<EncounterNavigation>().Registered,"restored timeline before Start/nav registered");
            Require(pending.GetValue(null)==sentinel&&p.transform.rotation==rotation&&p.GetComponent<UnityEngine.InputSystem.PlayerInput>().enabled==input&&p.GetComponent<PlayerController>().enabled==controller&&!hp.IsInvulnerable,"travel/input/rotation/invulnerability reload sentinels");pending.SetValue(null,null);
            var current=world.Session.Current;int entries=world.Fourth.Region.FirstEntries,reentries=world.Fourth.Region.Reentries;bool visited=world.Fourth.Region.Visited;
            world.Fourth.Region.Enter();current.Enter();world.Fourth.Region.Enter();
            stage.enabled=false;stage.enabled=true;stage.enabled=false;stage.enabled=true;
            Require(Field<MonoBehaviour>(world.hud,"stage")==stage&&world.hud.PresentedBoss==stage.Boss&&!world.hud.BossVisible,"paused reentry HUD authoritative");
            Require(world.Fourth.Region.FirstEntries==entries+(visited?0:1)&&world.Fourth.Region.Reentries==reentries+(visited?2:1),"first entry/reentry counters");
            Require(hp.CurrentHP==health&&InventoryState(rpg)==inventory&&p.transform.position==position&&p.transform.rotation==rotation&&world.hud.IsPaused&&Time.timeScale==0&&energy.Current==75&&Mathf.Abs(energy.CooldownRemaining-cooldown)<.001f&&p.GetComponent<PlayerMemory>().CaptureSession().SequenceEqual(memories)&&checkpoint==world.Session.CheckpointRegion+"/"+world.Session.CheckpointId,"paused reentry/disable preserve sentinels");
            Ownership();current.Enter();
            world.hud.SetPaused(false);yield return null;Debug.Log("HOLLOW_14D_ACTUAL_RELOAD_OK defeated="+defeated+" loads="+world.LoadCount);
        }
    }
}

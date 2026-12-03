using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using TheHollowBelow.Stage;
using TheHollowBelow.UI;
using TheHollowBelow.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    // Isolated lifecycle fixtures, never physical-traversal evidence. Original scene is never saved.
    public static class FourRegionLifecycleChecks
    {
        const string Flag="Hollow.Lifecycle14D";
        static IEnumerator routine;static int frame;static double deadline;static bool failed;
        public static void Run()
        {
            var scene=EditorSceneManager.OpenScene(StageTravel.Stage04Path);
            var roots=scene.GetRootGameObjects();
            var root=new GameObject("LifecycleSanctumFixture");root.SetActive(false);root.AddComponent<WorldRegion>();
            foreach(var go in roots)
            {
                if(go.GetComponentInChildren<PlayerCombat>(true)!=null||go.GetComponentInChildren<Camera>(true)!=null||
                   go.GetComponentInChildren<Stage01HUD>(true)!=null)continue;
                go.transform.SetParent(root.transform,true);
            }
            root.AddComponent<SanctumProductionRegion>();
            var offset=new Vector3(12,-8,310);root.transform.position=offset;
            // Fixture placement only; this never certifies corridor travel. Generator owns these translations in production.
            foreach(var pop in root.GetComponentsInChildren<DungeonPopulation>(true))
            {int i=0;foreach(var r in pop.residents){r.stableId="resident."+i++;r.position+=offset;}pop.arenaBoundary+=offset.z;}
            var navigation=root.GetComponentInChildren<TheHollowBelow.AI.EncounterNavigation>(true);
            navigation.ConfigureWorld((UnityEngine.AI.NavMeshData)new SerializedObject(navigation).FindProperty("data").objectReferenceValue);
            Object.FindAnyObjectByType<PlayerCombat>().transform.position+=offset;
            SessionState.SetBool(Flag,true);Attach();EditorApplication.EnterPlaymode();
        }
        [InitializeOnLoadMethod] static void Attach()
        {
            if(!SessionState.GetBool(Flag,false))return;
            deadline=EditorApplication.timeSinceStartup+240;
            EditorApplication.playModeStateChanged-=State;EditorApplication.playModeStateChanged+=State;
            EditorApplication.update-=Watch;EditorApplication.update+=Watch;
            Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;
        }
        static void Log(string m,string trace,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)failed=true;}
        static void Watch(){if(failed||EditorApplication.timeSinceStartup>deadline)Finish(false);}
        static void State(PlayModeStateChange change)
        {
            if(change!=PlayModeStateChange.EnteredPlayMode)return;
            failed=false;frame=-1;routine=Tests();Time.captureDeltaTime=1f/60;
            var loop=PlayerLoop.GetCurrentPlayerLoop();
            for(int i=0;i<loop.subSystemList.Length;i++)if(loop.subSystemList[i].type==typeof(UnityEngine.PlayerLoop.Update))
            {var list=loop.subSystemList[i].subSystemList.ToList();list.Add(new PlayerLoopSystem{type=typeof(FourRegionLifecycleChecks),updateDelegate=Advance});loop.subSystemList[i].subSystemList=list.ToArray();}
            PlayerLoop.SetPlayerLoop(loop);
        }
        static void Advance()
        {
            if(!SessionState.GetBool(Flag,false)||frame==Time.frameCount)return;frame=Time.frameCount;
            try{if(!routine.MoveNext())Finish(!failed);}catch(Exception e){Debug.LogException(e);Finish(false);}
        }
        static void Finish(bool ok){if(!SessionState.GetBool(Flag,false))return;SessionState.SetBool(Flag,false);Time.timeScale=1;Debug.Log(ok?"HOLLOW_14D_LIFECYCLE_OK":"HOLLOW_14D_LIFECYCLE_FAILED");EditorApplication.Exit(ok?0:1);}
        static void Require(bool ok,string why){if(!ok)throw new Exception("LIFECYCLE14D: "+why);}
        static string Inventory(PlayerRpg rpg)=>rpg.Level+"/"+rpg.Experience+"/"+rpg.Inventory.EquippedSlot+"/"+string.Join(";",Enumerable.Range(0,rpg.Inventory.Capacity).Select(i=>(rpg.Inventory[i].Item?.Id??"empty")+":"+rpg.Inventory[i].Quantity));
        static IEnumerator Tests()
        {
            for(int i=0;i<8;i++)yield return null;
            var stage=Object.FindObjectsByType<Stage04Progress>(FindObjectsInactive.Include).Single();
            var bind=typeof(Stage04Progress).GetMethod("BindProductionWorld");
            Require(bind!=null,"missing Stage04 inactive world binding (expected RED before implementation)");
            Require(typeof(LastWarden).GetMethod("BindWorld")!=null,"missing Warden world permission binding (plan03 RED)");
            var region=stage.GetComponentInParent<WorldRegion>(true);var root=region.gameObject;
            var player=Object.FindAnyObjectByType<PlayerCombat>();var hud=Object.FindAnyObjectByType<Stage01HUD>();
            var session=new GameObject("LifecycleSession").AddComponent<WorldSession>();session.Bind(player,hud);
            var adapter=root.GetComponent<SanctumProductionRegion>();adapter.Bind(session);
            var boss=stage.Boss;
            Require(boss.ArenaMin==new Vector2(3,333)&&boss.ArenaMax==new Vector2(21,352),"absolute translated arena exactly once");
            bool duplicate=false;try{adapter.Bind(session);}catch(InvalidOperationException){duplicate=true;}Require(duplicate,"duplicate adapter rejected");
            bool bossDuplicate=false;try{boss.BindWorld(region,player.GetComponent<Health>(),boss.ArenaMin,boss.ArenaMax);}catch(InvalidOperationException){bossDuplicate=true;}Require(bossDuplicate,"duplicate boss binding rejected");
            var hp=player.GetComponent<Health>();var energy=player.GetComponent<EchoEnergy>();var rpg=player.GetComponent<PlayerRpg>();
            hp.ClearInvulnerability();hp.TakeDamage(7);energy.RestoreWorldState(75,2);hud.SetPaused(true);yield return null;
            var pending=typeof(StageTravel).GetField("pending",BindingFlags.Static|BindingFlags.NonPublic);var sentinel=new PlayerStageSnapshot(player);pending.SetValue(null,sentinel);
            int health=hp.CurrentHP;string items=Inventory(rpg);var memories=player.GetComponent<PlayerMemory>().CaptureSession();
            var position=player.transform.position;var rotation=player.transform.rotation;bool invulnerable=hp.IsInvulnerable;
            float cooldown=energy.CooldownRemaining;var checkpoint=player.GetComponent<PlayerRespawn>().ActiveCheckpoint;
            adapter.ActivateAndRegister(session);
            // Restore before Start must not revive or replay the reward.
            boss.RestoreWorldDefeat(true);
            for(int i=0;i<5;i++)yield return null;
            Require(Time.timeScale==0&&hud.IsPaused&&hp.CurrentHP==health&&Inventory(rpg)==items&&energy.Current==75&&Mathf.Abs(energy.CooldownRemaining-cooldown)<.001f,"preload player/pause/energy/RPG unchanged");
            Require(player.GetComponent<PlayerMemory>().CaptureSession().SequenceEqual(memories)&&player.transform.position==position&&player.transform.rotation==rotation&&hp.IsInvulnerable==invulnerable&&!player.ActionsSuppressedThisFrame,"preload memory/pose/invulnerability/input unchanged");
            Require(player.GetComponent<PlayerRespawn>().ActiveCheckpoint==checkpoint&&pending.GetValue(null)==sentinel&&!region.Visited&&!stage.CanProgress,"preload checkpoint/travel/current permission unchanged");
            Require(boss.Health.IsDead&&!boss.Engaged,"restored-dead Start does not revive");boss.RestoreWorldDefeat(false);
            bool activeRejected=false;try{bind.Invoke(stage,new object[]{region,player});}catch(TargetInvocationException e){activeRejected=e.InnerException is InvalidOperationException;}
            Require(activeRejected,"active binding rejected");pending.SetValue(null,null);
            Debug.Log("HOLLOW_14D_PRELOAD_SENTINELS_OK: isolated S fixture, not traversal");
            hud.SetPaused(false);yield return null;Require(!stage.CanProgress,"noncurrent cannot progress");region.Enter();yield return null;
            Require(stage.CanProgress,"entered world can progress without legacy entry snapshot");
            var cpEntry=region.Resolve("SanctumEntranceCheckpoint");Require(session.ResolveCheckpoint()==cpEntry||session.Commit(cpEntry),"initial grounded checkpoint (trigger may already commit)");
            var initial=region.Capture();var gate=root.GetComponentInChildren<StageGate>();
            var actors=(System.Collections.IDictionary)typeof(WorldRegion).GetField("actors",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(region);
            var bosses=(System.Collections.IDictionary)typeof(WorldRegion).GetField("bosses",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(region);
            Require(actors.Count==0&&bosses.Count==1&&bosses.Contains("boss.last-warden"),"boss-only stable registry");
            var permission=BossPermission(region,player,boss);while(permission.MoveNext())yield return permission.Current;
            boss.Health.ClearInvulnerability();boss.Health.TakeDamage(10000);
            for(int i=0;i<110;i++)yield return null;
            Require(stage.BossDefeated&&gate.IsOpen,"defeat flags/gate after authored opening animation");
            player.ResetCombat();Require(stage.TryCollectSword()&&!stage.TryCollectSword(),"existing reward exactly once");
            Require(stage.CompleteStage()&&Time.timeScale==1&&!stage.CompleteStage(),"world completion once without freeze");
            var victory=region.Capture();int exp=rpg.Experience;
            region.Restore(initial);Require(!stage.BossDefeated&&!stage.SwordCollected&&!stage.IsComplete&&!gate.IsOpen&&!boss.Health.IsDead,"initial stage/boss flags restored together");
            region.Restore(victory);Require(stage.BossDefeated&&stage.SwordCollected&&stage.IsComplete&&gate.IsOpen&&boss.Health.IsDead&&rpg.Experience==exp,"defeated restore without death reward replay");
            string rewarded=Inventory(rpg);boss.RestoreWorldDefeat(false);boss.Health.ClearInvulnerability();boss.Health.TakeDamage(10000);
            Require(Inventory(rpg)==rewarded,"stable Warden EXP identity prevents repeat reward");
            stage.RestartStage();Require(!stage.BossDefeated&&!stage.SwordCollected&&!gate.IsOpen&&!boss.Health.IsDead&&Inventory(rpg)==items,"restart delegates shared committed player/region timeline");
            Time.timeScale=0;Require(!stage.CanProgress&&!stage.TryCollectSword(),"pause guard");Time.timeScale=1;
            region.Deactivate();Require(!stage.CanProgress,"inactive guard");region.Activate();
            hp.ClearInvulnerability();hp.TakeDamage(10000);Require(!stage.CanProgress,"death guard");Require(player.GetComponent<PlayerRespawn>().Respawn(),"shared death respawn");
            Require(!hp.IsDead&&Inventory(rpg)==items&&session.ResolveCheckpoint()==cpEntry,"checkpoint snapshot consistent");
            stage.enabled=false;stage.enabled=true;stage.enabled=false;stage.enabled=true;
            boss.Health.ClearInvulnerability();boss.Health.TakeDamage(10000);Require(stage.BossDefeated,"balanced boss resubscribe");
            Object.Destroy(boss.gameObject);yield return null;stage.enabled=false;
            Require(Object.FindObjectsByType<PlayerCombat>().Length==1&&Object.FindObjectsByType<Stage01HUD>().Length==1&&Object.FindObjectsByType<WorldSession>().Length==1,"single fixture owners");
            Debug.Log("HOLLOW_14D_STAGE_TIMELINE_OK: isolated lifecycle only; full production/reload/legacy checks pending");
        }
        static void FixturePosition(PlayerCombat player,Vector3 position)
        {var body=player.GetComponent<CharacterController>();body.enabled=false;player.transform.position=position;body.enabled=true;Physics.SyncTransforms();}
        static IEnumerator BossPermission(WorldRegion region,PlayerCombat player,LastWarden boss)
        {
            var original=player.transform.position;var hp=player.GetComponent<Health>();
            FixturePosition(player,boss.transform.position+Vector3.back*1.8f);
            region.Deactivate();for(int i=0;i<8;i++)yield return null;
            Require(!boss.Engaged,"inactive region cannot engage inside translated arena");region.Activate();
            var current=typeof(WorldSession).GetProperty("Current");current.SetValue(region.Session,null);
            for(int i=0;i<8;i++)yield return null;
            Require(!boss.Engaged,"noncurrent cannot engage inside arena");current.SetValue(region.Session,region);
            var restoring=typeof(WorldSession).GetProperty("Restoring");restoring.SetValue(region.Session,true);
            for(int i=0;i<8;i++)yield return null;
            Require(!boss.Engaged,"restoring cannot engage inside arena");restoring.SetValue(region.Session,false);
            for(int i=0;i<180&&boss.State!=EnemyState.Windup;i++)yield return null;
            Require(boss.Engaged&&boss.State==EnemyState.Windup,"translated arena reaches authored windup");
            int hpBefore=hp.CurrentHP;Time.timeScale=0;for(int i=0;i<8;i++)yield return null;
            Require(hp.CurrentHP==hpBefore&&boss.State==EnemyState.Windup,"paused windup cannot hit");Time.timeScale=1;
            region.Deactivate();for(int i=0;i<100;i++)yield return null;
            Require(!boss.Engaged&&boss.State==EnemyState.Idle&&hp.CurrentHP==hpBefore,"departing windup has no ghost hit");
            Require(boss.GetComponentInChildren<LineRenderer>(true).enabled==false,"departed telegraph cleared");
            boss.Health.ClearInvulnerability();boss.Health.TakeDamage(1);int remaining=boss.Health.CurrentHP;
            for(int i=0;i<8;i++)yield return null;
            Require(boss.Health.CurrentHP==remaining,"inactive idle boss is not healed every frame");
            FixturePosition(player,original);boss.ResetEncounter();region.Activate();
            Debug.Log("HOLLOW_14D_WARDEN_PERMISSION_OK: translated isolated fixture, no traversal claim");
        }
    }
}

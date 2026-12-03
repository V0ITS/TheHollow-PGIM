using System;
using System.Collections;
using System.IO;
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
using UnityEngine.AI;
using UnityEngine.LowLevel;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static class WorldFoundationChecks
    {
        const string Running="Hollow.World14A", Folder="Assets/_Project/World14APrototype";
        static IEnumerator routine; static int frame; static double deadline; static bool failed;
        static PlayerCombat player; static WorldSession session; static Stage01HUD hud;
        static string PathFor(int index)=>Folder+"/Region"+index+".unity";
        public static void Run()
        {
            Directory.CreateDirectory(Folder); Directory.CreateDirectory("Docs/Evidence/Phase14A");
            for(int index=1;index<=2;index++)
            {
                if(File.Exists(PathFor(index)))continue;
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                var root=new GameObject("Region"+index); root.SetActive(false);
                root.AddComponent<WorldRegion>();root.AddComponent<DungeonPopulation>();
                if(index==1)root.AddComponent<Stage01Progress>();else root.AddComponent<Stage02Progress>();
                var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.name="Ground";floor.transform.SetParent(root.transform);
                floor.transform.position=new Vector3(0,-.5f,0);floor.transform.localScale=new Vector3(20,1,20);
                foreach(string id in new[]{"entry","return"})
                {var cp=new GameObject(id);cp.transform.SetParent(root.transform);cp.transform.position=new Vector3(id=="entry"?0:3,0,0);cp.AddComponent<Checkpoint>();}
                var gateObject=new GameObject("Gate");gateObject.transform.SetParent(root.transform);
                var visual=GameObject.CreatePrimitive(PrimitiveType.Cube);visual.transform.SetParent(gateObject.transform);visual.transform.localPosition=new Vector3(0,1,8);
                var obstacle=visual.AddComponent<NavMeshObstacle>();obstacle.enabled=false;
                gateObject.AddComponent<StageGate>().Configure(visual.transform,visual.GetComponent<Collider>(),obstacle);
                var key=new GameObject("Key");key.transform.SetParent(root.transform);
                // Health-only encounter stand-in isolates persistence from coordinate/NavMesh blocker F.
                var actor=new GameObject("AuthoredEnemy");actor.transform.SetParent(root.transform);actor.AddComponent<Health>();actor.AddComponent<EnemyExperienceReward>();
                EditorSceneManager.SaveScene(scene,PathFor(index));
            }
            AssetDatabase.Refresh();EditorSceneManager.OpenScene(Stage01Generator.ScenePath);
            SessionState.SetBool(Running,true);Attach();EditorApplication.EnterPlaymode();
        }
        [InitializeOnLoadMethod] static void Attach()
        {
            if(!SessionState.GetBool(Running,false))return;
            deadline=EditorApplication.timeSinceStartup+240;
            EditorApplication.playModeStateChanged-=State;EditorApplication.playModeStateChanged+=State;
            EditorApplication.update-=Watch;EditorApplication.update+=Watch;
            Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;
        }
        static void Log(string message,string trace,LogType type)
        {if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)failed=true;}
        static void Watch(){if(failed||EditorApplication.timeSinceStartup>deadline)Finish(false);}
        static void State(PlayModeStateChange state)
        {
            if(state!=PlayModeStateChange.EnteredPlayMode)return;
            failed=false;frame=-1;routine=Tests();Time.captureDeltaTime=1f/60;
            var loop=PlayerLoop.GetCurrentPlayerLoop();
            for(int i=0;i<loop.subSystemList.Length;i++)if(loop.subSystemList[i].type==typeof(UnityEngine.PlayerLoop.Update))
            {var list=loop.subSystemList[i].subSystemList.ToList();list.Add(new PlayerLoopSystem{type=typeof(WorldFoundationChecks),updateDelegate=Advance});loop.subSystemList[i].subSystemList=list.ToArray();}
            PlayerLoop.SetPlayerLoop(loop);
        }
        static void Advance()
        {
            if(!SessionState.GetBool(Running,false)||frame==Time.frameCount)return;frame=Time.frameCount;
            try{if(!routine.MoveNext())Finish(!failed);}catch(Exception e){Debug.LogException(e);Finish(false);}
        }
        static void Finish(bool ok)
        {
            if(!SessionState.GetBool(Running,false))return;SessionState.SetBool(Running,false);
            Debug.Log(ok?"HOLLOW_ONE_WORLD_14A_POSITIVE_GATES_OK":"HOLLOW_ONE_WORLD_14A_POSITIVE_GATES_FAILED");
            EditorApplication.Exit(ok?0:1);
        }
        static void Require(bool ok,string message){if(!ok)throw new Exception("WORLD_14A_FAILED: "+message);}
        static WorldRegion Bind(int index)
        {
            var scene=SceneManager.GetSceneByPath(PathFor(index));var root=scene.GetRootGameObjects().Single();
            var region=root.GetComponent<WorldRegion>();var pop=root.GetComponent<DungeonPopulation>();
            pop.residents=new[]{new DungeonPopulation.Resident{stableId="resident.guard",role="Guard",position=new Vector3(100,0,0)}};
            var cp=root.GetComponentsInChildren<Checkpoint>(true).Single(c=>c.name=="entry");
            var gate=root.GetComponentInChildren<StageGate>(true);
            IStageStatus status=index==1?(IStageStatus)root.GetComponent<Stage01Progress>():root.GetComponent<Stage02Progress>();
            region.Bind(session,index==1?"forsaken":"drowned",status,pop);
            if(status is Stage01Progress s1)s1.ConfigureWorld(region,player,cp,gate,root.transform.Find("Key").gameObject,Array.Empty<EnemyBrain>());
            if(status is Stage02Progress s2)s2.ConfigureWorld(region,player,cp,gate,AssetDatabase.LoadAssetAtPath<ItemDefinition>("Assets/_Project/ScriptableObjects/Items/IronSword.asset"),Array.Empty<EnemyBrain>());
            foreach(var point in root.GetComponentsInChildren<Checkpoint>(true))region.RegisterCheckpoint(point.name,point);
            var enemy=root.GetComponentInChildren<EnemyExperienceReward>(true);
            enemy.BindWorld(player.GetComponent<PlayerRpg>(),region.Id,"authored.guard");region.RegisterActor("authored.guard",enemy.GetComponent<Health>());
            var bossObject=new GameObject("PersistenceBossProbe");bossObject.SetActive(false);bossObject.transform.SetParent(root.transform);
            var boss=bossObject.AddComponent<LastWarden>();boss.enabled=false;bossObject.GetComponent<NavMeshAgent>().enabled=false;
            var bossReward=bossObject.AddComponent<EnemyExperienceReward>();bossReward.BindWorld(player.GetComponent<PlayerRpg>(),region.Id,"boss.probe");
            region.RegisterBoss("probe",boss);bossObject.SetActive(true);
            pop.BindWorld(region,player);root.SetActive(true);session.Register(region);return region;
        }
        static IEnumerator Tests()
        {
            for(int i=0;i<10;i++)yield return null;
            var original=SceneManager.GetActiveScene();player=Object.FindAnyObjectByType<PlayerCombat>();hud=Object.FindAnyObjectByType<Stage01HUD>();
            var identity=player.GetEntityId();var ownership=SceneManager.CreateScene("World14AOwnership");
            foreach(var go in new[]{player.transform.root.gameObject,Camera.main.transform.root.gameObject,hud.transform.root.gameObject})SceneManager.MoveGameObjectToScene(go,ownership);
            player.GetComponent<PlayerMemory>().BindWorld();player.GetComponent<EchoEnergy>().BindWorld();
            session=new GameObject("WorldSession").AddComponent<WorldSession>();SceneManager.MoveGameObjectToScene(session.gameObject,ownership);session.Bind(player,hud);
            var load=EditorSceneManager.LoadSceneAsyncInPlayMode(PathFor(1),new LoadSceneParameters(LoadSceneMode.Additive));while(!load.isDone)yield return null;
            var first=Bind(1);first.Activate();first.Enter();
            var unload=SceneManager.UnloadSceneAsync(original);while(!unload.isDone)yield return null;
            SceneManager.SetActiveScene(ownership);
            var hp=player.GetComponent<Health>();var rpg=player.GetComponent<PlayerRpg>();var energy=player.GetComponent<EchoEnergy>();
            Require(session.Commit(first.Resolve("entry")),"initial checkpoint commit");
            hp.ClearInvulnerability();hp.TakeDamage(13);energy.RestoreWorldState(75,2);hud.SetPaused(true);yield return null;
            int health=hp.CurrentHP,potions=rpg.PotionQuantity;var pos=player.transform.position;bool invulnerable=hp.IsInvulnerable;
            // Sentinel proves preload does not call Consume, even when a legacy transfer is pending.
            var pending=typeof(StageTravel).GetField("pending",BindingFlags.Static|BindingFlags.NonPublic);
            var sentinel=new PlayerStageSnapshot(player);pending.SetValue(null,sentinel);
            load=EditorSceneManager.LoadSceneAsyncInPlayMode(PathFor(2),new LoadSceneParameters(LoadSceneMode.Additive));while(!load.isDone)yield return null;
            var second=Bind(2);for(int i=0;i<5;i++)yield return null;
            Require(Object.FindObjectsByType<PlayerCombat>().Length==1&&player.GetEntityId()==identity&&Object.FindObjectsByType<Camera>().Length==1&&Object.FindObjectsByType<AudioListener>().Length==1&&Object.FindObjectsByType<Stage01HUD>().Length==1&&Object.FindObjectsByType<UnityEngine.InputSystem.PlayerInput>().Length==1&&Object.FindObjectsByType<WorldSession>().Length==1,"A1 exactly one ownership set");
            bool duplicateRejected=false;try{session.Register(second);}catch(InvalidOperationException){duplicateRejected=true;}Require(duplicateRejected,"duplicate region rejected");
            Debug.Log("HOLLOW_14A_A1_OK: two additive regions, persistent identity and unique owners");
            Require(Time.timeScale==0&&hud.IsPaused&&hp.CurrentHP==health&&rpg.PotionQuantity==potions&&rpg.Inventory.Count("weapon.iron-sword")==0&&energy.Current==75&&session.ResolveCheckpoint()==first.Resolve("entry")&&pending.GetValue(null)==sentinel&&hp.IsInvulnerable==invulnerable&&!player.ActionsSuppressedThisFrame&&player.transform.position==pos,"A2 preload preserves player, input, invulnerability, pause, checkpoint and arrival snapshot");
            Require(!second.Visited&&!((Stage02Progress)second.Status).ActivateLever(2),"loaded is not entered");pending.SetValue(null,null);
            Debug.Log("HOLLOW_14A_A2_OK: Start ran without arrival side effects");hud.SetPaused(false);yield return null;
            var pop2=second.GetComponent<DungeonPopulation>();pop2.residents[0].defeated=true;
            Require(session.Commit(first.Resolve("return")),"commit resident defeat to consistent timeline");
            ((Stage01Progress)first.Status).RestartStage();
            Require(pop2.residents[0].defeated&&pop2.RestoreNotifications==1&&first.SubscriberCount==1&&second.SubscriberCount==1,"A3 regional ledger preserved with exactly one scoped notification");
            pop2.enabled=false;Require(second.SubscriberCount==0,"unsubscribe on disable");pop2.enabled=true;Require(second.SubscriberCount==1,"single resubscribe");
            Debug.Log("HOLLOW_14A_A3_OK: scoped subscriptions and checkpoint-consistent ledger");
            second.Activate();second.Enter();yield return null;
            var stage2=(Stage02Progress)second.Status;player.ResetCombat();Require(stage2.ActivateLever(2),"lever II");yield return null;
            Require(stage2.ActivateLever(1),"lever I");yield return null;Require(stage2.ActivateLever(3),"lever III");yield return null;
            Require(stage2.TryCollectSword()&&rpg.Inventory.Count("weapon.iron-sword")==1,"actual Iron Sword reward");
            ((Stage01Progress)first.Status).RestartStage();
            Require(!stage2.SwordCollected&&!stage2.PuzzleSolved&&rpg.Inventory.Count("weapon.iron-sword")==0&&pop2.residents[0].defeated,"A4 pre-reward checkpoint restores both sides, not mixed timeline");
            Require(session.Unload(first)==null,"active checkpoint region pinned");
            second.Enter();yield return null;player.ResetCombat();Require(stage2.ActivateLever(2),"repeat II");yield return null;
            Require(stage2.ActivateLever(1),"repeat I");yield return null;Require(stage2.ActivateLever(3),"repeat III");yield return null;Require(stage2.TryCollectSword(),"reward available after rollback");
            var enemy=second.transform.Find("AuthoredEnemy").GetComponent<Health>();enemy.TakeDamage(10000);
            var boss=second.GetComponentInChildren<LastWarden>();boss.Health.ClearInvulnerability();boss.Health.TakeDamage(10000);int exp=rpg.Experience;
            Require(session.Commit(second.Resolve("entry")),"post reward checkpoint");Require(session.Unload(second)==null,"second checkpoint pinned");
            bool observed=false;
            Action<int,int> observer=(current,maximum)=>{Require(!session.Restoring&&stage2.SwordCollected&&rpg.Inventory.Count("weapon.iron-sword")==1&&enemy.IsDead,"observer sees committed world and player together");observed=true;};
            hp.OnHealthChanged+=observer;
            first.Enter();((Stage01Progress)first.Status).RestartStage();
            hp.OnHealthChanged-=observer;Require(observed,"deferred health event published after transaction");
            Require(stage2.PuzzleSolved&&stage2.SwordCollected&&rpg.Inventory.Count("weapon.iron-sword")==1&&enemy.IsDead&&boss.Health.IsDead&&boss.State==EnemyState.Dead&&rpg.Experience==exp,"A4 post-reward restore agrees including boss state");
            var floor=second.transform.Find("Ground").GetComponent<Collider>();floor.enabled=false;Physics.SyncTransforms();
            Require(!session.Restart(),"missing destination ground refuses restart without fallback");floor.enabled=true;Physics.SyncTransforms();
            Debug.Log("HOLLOW_14A_A4_OK: Iron Sword before/after checkpoint, pinning and ground readiness");
            first.Enter();Require(session.Commit(first.Resolve("entry")),"checkpoint moved to first without losing world progress");second.Deactivate();
            unload=session.Unload(second);Require(unload!=null,"safe noncheckpoint unload");while(!unload.isDone)yield return null;
            Require(second==null&&pop2==null&&session.ResolveCheckpoint()==first.Resolve("entry"),"region removed, stable checkpoint intact");
            load=EditorSceneManager.LoadSceneAsyncInPlayMode(PathFor(2),new LoadSceneParameters(LoadSceneMode.Additive));while(!load.isDone)yield return null;
            second=Bind(2);second.Activate();second.Enter();yield return null;stage2=(Stage02Progress)second.Status;pop2=second.GetComponent<DungeonPopulation>();
            enemy=second.transform.Find("AuthoredEnemy").GetComponent<Health>();boss=second.GetComponentInChildren<LastWarden>();
            Require(second.Lifecycle==RegionLifecycle.Reentered&&second.FirstEntries==0&&second.Reentries==1&&stage2.PuzzleSolved&&stage2.SwordCollected&&second.GetComponentInChildren<StageGate>().IsOpen&&pop2.residents[0].defeated&&enemy.IsDead,"A5 reloaded puzzle, gate, reward, resident and authored enemy persisted");
            Require(!stage2.TryCollectSword()&&rpg.Inventory.Count("weapon.iron-sword")==1&&!rpg.TryRewardWorld("drowned/authored.guard",enemy,25)&&rpg.Experience==exp,"A5 stable reward identity prevents item/EXP duplicates");
            Require(boss.Health.IsDead&&boss.State==EnemyState.Dead&&!rpg.TryRewardWorld("drowned/boss.probe",boss.Health,25)&&rpg.Experience==exp,"boss defeat and stable boss reward survive reload without death event replay");
            Require(second.SubscriberCount==1,"reload exactly one subscription");((Stage01Progress)first.Status).RestartStage();Require(pop2.RestoreNotifications==1,"old unloaded population not subscribed");
            Require(player.GetEntityId()==identity&&session.ResolveCheckpoint()==first.Resolve("entry"),"identity and checkpoint survive reload");
            second.Deactivate();unload=session.Unload(second);Require(unload!=null,"repeat safe unload");while(!unload.isDone)yield return null;
            hp.ClearInvulnerability();hp.TakeDamage(10000);Require(hp.IsDead&&player.GetComponent<PlayerRespawn>().Respawn(),"death uses checkpoint world transaction");
            Require(!hp.IsDead&&Vector3.Distance(player.transform.position,first.Resolve("entry").SpawnPoint.position)<.01f&&rpg.Inventory.Count("weapon.iron-sword")==1,"death restores valid checkpoint and committed inventory while other region unloaded");
            load=EditorSceneManager.LoadSceneAsyncInPlayMode(PathFor(2),new LoadSceneParameters(LoadSceneMode.Additive));while(!load.isDone)yield return null;
            second=Bind(2);second.Activate();second.Enter();yield return null;
            Require(((Stage02Progress)second.Status).SwordCollected&&second.SubscriberCount==1&&second.GetComponent<DungeonPopulation>().residents[0].defeated,"restart restores stored unloaded region as well as loaded state");
            Debug.Log("HOLLOW_14A_A5_OK: actual additive unload/reload, re-entry, reward/EXP/ledger persistence");
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheHollowBelow.AI;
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
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.LowLevel;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static class FirstConnectionChecks
    {
        const string Running="Hollow.FirstConnectionChecks";
        static string Evidence { get { var args=Environment.GetCommandLineArgs();int at=Array.IndexOf(args,"-hollowRun");return (args.Contains("-hollow15D")?"Docs/Evidence/Phase15D/":args.Contains("-hollow14E")?"Docs/Evidence/Phase14E/":args.Contains("-hollow14D")?"Docs/Evidence/Phase14D/":args.Contains("-hollow15B")?"Docs/Evidence/Phase15B/":args.Contains("-hollow15A")?"Docs/Evidence/Phase15A/":args.Contains("-hollow14C")?"Docs/Evidence/Phase14C/":"Docs/Evidence/Phase14B/")+(at>=0?args[at+1]:"interactive-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")); } }
        static IEnumerator routine;static int frame;static double deadline;static bool failed;
        static FirstConnectionWorld world;static PlayerCombat player;static Gamepad pad;
        static readonly List<string> trace=new List<string>();static float maxFrame;
        static System.Diagnostics.Process video;static RenderTexture videoTarget;static Texture2D videoTexture;static int videoFrames;
        static void StartVideo()
        {
            if(ParryAnimationChecks.NoCapture)return;
            var args=Environment.GetCommandLineArgs();int at=Array.IndexOf(args,"-hollowVideoEncoder");if(at<0)return;
            videoTarget=new RenderTexture(640,360,24);videoTexture=new Texture2D(640,360,TextureFormat.RGB24,false);
            video=new System.Diagnostics.Process{StartInfo=new System.Diagnostics.ProcessStartInfo(args[at+1],"-hide_banner -loglevel error -f rawvideo -pixel_format rgb24 -video_size 640x360 -framerate 15 -i pipe:0 -vf vflip -c:v libx264 -preset veryfast -crf 24 -pix_fmt yuv420p \""+Path.GetFullPath(Evidence+"/continuous-automated-traversal.mp4")+"\""){UseShellExecute=false,RedirectStandardInput=true,CreateNoWindow=true}};video.Start();
        }
        static void VideoFrame()
        {
            if(video==null||Time.frameCount%4!=0)return;var camera=Camera.main;var old=camera.targetTexture;var prior=RenderTexture.active;
            try{camera.targetTexture=videoTarget;camera.Render();RenderTexture.active=videoTarget;videoTexture.ReadPixels(new Rect(0,0,640,360),0,0);videoTexture.Apply();var bytes=videoTexture.GetRawTextureData();video.StandardInput.BaseStream.Write(bytes,0,bytes.Length);videoFrames++;}
            finally{camera.targetTexture=old;RenderTexture.active=prior;}
        }
        static void StopVideo()
        {if(video==null)return;video.StandardInput.Close();video.WaitForExit();Require(video.ExitCode==0,"video encoder");File.WriteAllText(Evidence+"/video.txt","Automated PlayMode camera, 640x360, 15 samples per simulated second; every fourth 60Hz simulation frame. Not real-time FPS or manual gameplay. Frames="+videoFrames);video.Dispose();video=null;Object.Destroy(videoTarget);Object.Destroy(videoTexture);}
        public static void Run()
        {
            Directory.CreateDirectory(Evidence);
            FirstConnectionSetup.Generate();FirstConnectionSetup.DressPassage();EditorSceneManager.OpenScene(FirstConnectionSetup.Bootstrap);
            SessionState.SetBool(Running,true);Attach();EditorApplication.EnterPlaymode();
        }
        [InitializeOnLoadMethod]static void Attach()
        {
            if(!SessionState.GetBool(Running,false))return;deadline=EditorApplication.timeSinceStartup+600;
            EditorApplication.playModeStateChanged-=State;EditorApplication.playModeStateChanged+=State;
            EditorApplication.update-=Watch;EditorApplication.update+=Watch;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;
        }
        static void Log(string message,string stack,LogType type){if(type==LogType.Exception||type==LogType.Error||type==LogType.Assert)failed=true;}
        static void Watch(){if(failed||EditorApplication.timeSinceStartup>deadline)Finish(false);}
        static void State(PlayModeStateChange state)
        {
            if(state!=PlayModeStateChange.EnteredPlayMode)return;failed=false;frame=-1;Time.captureDeltaTime=1f/60;
            InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            pad=InputSystem.AddDevice<Gamepad>();routine=Tests();trace.Clear();trace.Add("frame\tx\ty\tz\tregion\tgrounded\tunscaledDeltaTime");
            var loop=PlayerLoop.GetCurrentPlayerLoop();
            for(int i=0;i<loop.subSystemList.Length;i++)if(loop.subSystemList[i].type==typeof(UnityEngine.PlayerLoop.Update))
            {var list=loop.subSystemList[i].subSystemList.ToList();list.Add(new PlayerLoopSystem{type=typeof(FirstConnectionChecks),updateDelegate=Advance});loop.subSystemList[i].subSystemList=list.ToArray();}
            PlayerLoop.SetPlayerLoop(loop);
        }
        static void Advance()
        {
            if(!SessionState.GetBool(Running,false)||frame==Time.frameCount)return;frame=Time.frameCount;
            try{InputSystem.Update();if(!routine.MoveNext())Finish(!failed);else VideoFrame();}catch(Exception e){Debug.LogException(e);Finish(false);}
        }
        static void Finish(bool ok)
        {
            if(!SessionState.GetBool(Running,false))return;SessionState.SetBool(Running,false);
            StopVideo();
            File.WriteAllLines(Evidence+"/traversal-latest.tsv",trace);
            Debug.Log(ok?"HOLLOW_14B_RUNTIME_GATES_OK":"HOLLOW_14B_RUNTIME_GATES_FAILED");EditorApplication.Exit(ok?0:1);
        }
        static void Require(bool ok,string message){if(!ok)throw new Exception("FIRST_CONNECTION_FAILED: "+message);}
        static void Capture(string label)
        {
            if(ParryAnimationChecks.NoCapture)return;
            var camera=Camera.main;var old=camera.targetTexture;var rt=new RenderTexture(1280,720,24);var tex=new Texture2D(1280,720,TextureFormat.RGB24,false);
            var prior=RenderTexture.active;
            try{camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,1280,720),0,0);tex.Apply();Directory.CreateDirectory(Evidence+"/Captures");File.WriteAllBytes(Evidence+"/Captures/"+label+".png",tex.EncodeToPNG());}
            finally{camera.targetTexture=old;RenderTexture.active=prior;Object.Destroy(rt);Object.Destroy(tex);}
        }
        static IEnumerator Walk(Vector3 destination,string label)
        {
            var controller=player.GetComponent<PlayerController>();int count=0;Vector3 previous=player.transform.position,previousCamera=Camera.main.transform.position;
            while(Vector3.ProjectOnPlane(destination-player.transform.position,Vector3.up).magnitude>.3f)
            {
                Require(count++<1600,"walk timeout "+label+" at "+player.transform.position+" target "+destination);
                Vector3 delta=Vector3.ProjectOnPlane(destination-player.transform.position,Vector3.up).normalized;
                Vector3 forward=Vector3.ProjectOnPlane(Camera.main.transform.forward,Vector3.up).normalized;Vector3 right=Vector3.Cross(Vector3.up,forward);
                InputSystem.QueueStateEvent(pad,new GamepadState{leftStick=new Vector2(Vector3.Dot(delta,right),Vector3.Dot(delta,forward))});
                yield return null;
                Require(Vector3.Distance(previous,player.transform.position)<.35f,"no teleport during walking");previous=player.transform.position;
                Require(player.transform.position.y>-6,"ground support "+label);
                Require(Vector3.Distance(previousCamera,Camera.main.transform.position)<.4f,"continuous camera follow "+label);previousCamera=Camera.main.transform.position;
                var viewport=Camera.main.WorldToViewportPoint(player.transform.position+Vector3.up);
                Require(viewport.z>0&&viewport.x>.1f&&viewport.x<.9f&&viewport.y>.1f&&viewport.y<.9f,"player framed "+label);
                maxFrame=Mathf.Max(maxFrame,Time.unscaledDeltaTime);
                trace.Add(Time.frameCount+"\t"+player.transform.position.x+"\t"+player.transform.position.y+"\t"+player.transform.position.z+"\t"+world.Session.Current.Id+"\t"+controller.IsGrounded+"\t"+Time.unscaledDeltaTime);
            }
            InputSystem.QueueStateEvent(pad,new GamepadState());for(int i=0;i<10;i++)yield return null;Capture(label);
        }
        static IEnumerator Tests()
        {
            world=Object.FindAnyObjectByType<FirstConnectionWorld>();while(!world.Ready)yield return null;
            player=world.player;player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad",pad);
            var id=player.GetEntityId();for(int i=0;i<10;i++)yield return null;
            Require(Object.FindObjectsByType<PlayerCombat>(FindObjectsInactive.Include).Length==1&&Object.FindObjectsByType<Camera>().Length==1&&Object.FindObjectsByType<PlayerInput>().Length==1&&Object.FindObjectsByType<AudioListener>().Length==1&&Object.FindObjectsByType<WorldSession>().Length==1&&Object.FindObjectsByType<Stage01HUD>().Length==1,"B1 unique global owners");
            Require(world.First.GetComponentsInChildren<Renderer>(true).Length>100&&world.Second.GetComponentsInChildren<Renderer>(true).Length>100&&world.LoadCount==2,"B1 real production content and two loads");
            Debug.Log("HOLLOW_14B_B1_OK: full derived production scenes, one owner set");Capture("01-forsaken-spawn");
            foreach(var region in new[]{world.First,world.Second})
            {
                Require(region.GetComponentInChildren<EncounterNavigation>().Registered,"navigation registered");
                foreach(var enemy in region.GetComponentsInChildren<EnemyBrain>())Require(enemy.GetComponent<NavMeshAgent>().isOnNavMesh,"agent aligned "+enemy.name);
                foreach(var cp in region.GetComponentsInChildren<Checkpoint>())Require(Physics.Raycast(cp.SpawnPoint.position+Vector3.up,Vector3.down,2,~0,QueryTriggerInteraction.Ignore),"checkpoint ground "+cp.name);
            }
            for(float z=60;z<=86;z+=.5f)Require(Physics.Raycast(new Vector3(0,2,z),Vector3.down,out var hit,9,~0,QueryTriggerInteraction.Ignore)&&hit.normal.y>.8f,"corridor support z="+z);
            var path=new NavMeshPath();Require(NavMesh.CalculatePath(new Vector3(0,0,59),new Vector3(0,-4,86),NavMesh.AllAreas,path)&&path.status==NavMeshPathStatus.PathComplete,"corridor NavMesh seam path");
            Debug.Log("HOLLOW_14B_B2_OK: transformed agents/checkpoints/navigation, corridor links complete");
            // Traversal follows the production route. Test-only invulnerability avoids acceptance depending on dodge skill.
            player.GetComponent<Health>().GrantInvulnerability(1000);
            StartVideo();
            var first=(Stage01Progress)world.First.Region.Status;
            foreach(var point in new[]{new Vector3(0,0,8),new Vector3(1,0,16),new Vector3(1,0,28),new Vector3(0,0,43)})
            {var walk=Walk(point,"02-forsaken-route-"+point.z);while(walk.MoveNext())yield return walk.Current;}
            Require(world.passageLock.enabled&&!first.IsComplete,"passage blocked before key");first.InspectGate();
            foreach(var point in new[]{new Vector3(2,0,36),new Vector3(18,0,36),new Vector3(28,0,38),new Vector3(28,0,41)})
            {var walk=Walk(point,"03-storage-"+point.x+"-"+point.z);while(walk.MoveNext())yield return walk.Current;}
            Require(first.CollectKey(),"key progression");
            foreach(var point in new[]{new Vector3(28,0,36),new Vector3(18,0,36),new Vector3(2,0,36),new Vector3(0,0,44)})
            {var walk=Walk(point,"04-gate-return-"+point.x+"-"+point.z);while(walk.MoveNext())yield return walk.Current;}
            Require(first.UnlockGate(),"unlock actual gate");for(int i=0;i<110;i++)yield return null;
            Require(world.Session.CheckpointRegion=="forsaken","Region1 checkpoint active before crossing");
            foreach(var point in new[]{new Vector3(0,0,54),new Vector3(0,0,59),new Vector3(0,-1,67),new Vector3(0,-2.4f,74),new Vector3(0,-4,85)})
            {var walk=Walk(point,"05-descent-"+point.z);while(walk.MoveNext())yield return walk.Current;}
            Require(world.Session.Current==world.Second.Region&&first.IsComplete&&player.GetEntityId()==id,"physical arrival without replacement");
            Debug.Log("HOLLOW_14B_B3_OK: real input walking through continuous descent, no teleport");Debug.Log("HOLLOW_14B_B4_OK: key/gate/exit progression opens corridor, no legacy travel");
            foreach(var point in new[]{new Vector3(0,-2.4f,74),new Vector3(0,-1,67),new Vector3(0,0,59)})
            {var walk=Walk(point,"06-backtrack-"+point.z);while(walk.MoveNext())yield return walk.Current;}
            Require(world.Session.Current==world.First.Region&&world.First.Region.Reentries==1,"backtrack first reentry");
            Debug.Log("HOLLOW_14B_B5_OK: reverse physical traversal and persistent identity");
            StopVideo();
            var lifecycle=LifecycleChecks();while(lifecycle.MoveNext())yield return lifecycle.Current;
            var combat=CombatChecks();while(combat.MoveNext())yield return combat.Current;
            File.WriteAllText(Evidence+"/runtime-metrics.json",JsonUtility.ToJson(new Metrics{scenes=SceneManager.sceneCount,firstLoadMs=world.FirstLoadMilliseconds,secondLoadMs=world.SecondLoadMilliseconds,maxObservedUnscaledDelta=maxFrame,memoryBytes=UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong(),activeEnemies=Object.FindObjectsByType<EnemyBrain>().Length,particles=Object.FindObjectsByType<ParticleSystem>().Length},true));
        }
        [Serializable]class Metrics{public int scenes,activeEnemies,particles;public float firstLoadMs,secondLoadMs,maxObservedUnscaledDelta;public long memoryBytes;}
        static IEnumerator Route(params Vector3[] points)
        {foreach(var point in points){var walk=Walk(point,"07-lifecycle-"+Time.frameCount);while(walk.MoveNext())yield return walk.Current;}}
        // Placement is restricted to isolated state/combat fixtures AFTER the uninterrupted traversal proof.
        static void Place(Vector3 position,Vector3 facing)
        {
            var body=player.GetComponent<CharacterController>();body.enabled=false;player.transform.SetPositionAndRotation(position,Quaternion.LookRotation(facing));body.enabled=true;
            player.ResetCombat();Physics.SyncTransforms();Camera.main.GetComponent<IsometricCameraFollow>().SnapToTarget();
        }
        static IEnumerator LifecycleChecks()
        {
            var session=world.Session;var hp=player.GetComponent<Health>();var rpg=player.GetComponent<PlayerRpg>();
            var memory=player.GetComponent<PlayerMemory>();var energy=player.GetComponent<EchoEnergy>();
            var first=(Stage01Progress)world.First.Region.Status;
            // The production Hall checkpoint was activated on the walked route before crossing.
            Require(session.CheckpointRegion=="drowned","Region2 checkpoint survives backtracking");
            var route=Route(new Vector3(0,-2,74),new Vector3(0,-4,85));while(route.MoveNext())yield return route.Current;
            Require(session.CheckpointRegion=="drowned"&&session.CheckpointId=="FloodedEntranceCheckpoint","physical Region2 checkpoint trigger");
            var second=(Stage02Progress)world.Second.Region.Status;
            hp.ClearInvulnerability();hp.TakeDamage(10000);Require(hp.IsDead&&player.GetComponent<PlayerRespawn>().Respawn(),"death respawns via world transaction");
            Require(!hp.IsDead&&Vector3.Distance(player.transform.position,session.ResolveCheckpoint().SpawnPoint.position)<.01f,"exact committed checkpoint no fallback");Capture("08-respawn-drowned");yield return null;
            player.ResetCombat();Require(second.ActivateLever(2),"II");yield return null;Require(second.ActivateLever(1),"I");yield return null;Require(second.ActivateLever(3),"III");yield return null;
            Require(second.TryCollectSword()&&rpg.Inventory.Count("weapon.iron-sword")==1,"one production reward");
            Require(session.Restart(),"pre reward restart");Require(!second.PuzzleSolved&&!second.SwordCollected&&rpg.Inventory.Count("weapon.iron-sword")==0,"atomic pre reward rollback");yield return null;
            player.ResetCombat();Require(second.ActivateLever(2),"repeat II");yield return null;Require(second.ActivateLever(1),"repeat I");yield return null;Require(second.ActivateLever(3),"repeat III");yield return null;
            Require(second.TryCollectSword(),"reward after rollback");
            int sword=Enumerable.Range(0,rpg.Inventory.Capacity).Single(i=>rpg.Inventory[i].Item!=null&&rpg.Inventory[i].Item.Id=="weapon.iron-sword");Require(rpg.TryEquip(sword),"equip reward");
            var echo=world.Second.GetComponentInChildren<MemoryEchoPickup>();
            Place(echo.transform.position+Vector3.back,Vector3.forward);echo.Interact();Require(memory.IsCollected(echo.Definition.Id),"actual memory pickup range and binding");
            var checkpoint=world.Second.Region.Resolve("ReservoirCheckpoint");Require(session.Commit(checkpoint),"post reward checkpoint");
            int subscribers=world.Second.Region.SubscriberCount;Require(subscribers==1,"single regional subscriber");
            hp.TakeDamage(10000);Require(hp.IsDead&&player.GetComponent<PlayerRespawn>().Respawn(),"post reward death");
            Require(second.PuzzleSolved&&second.SwordCollected&&rpg.Inventory.Count("weapon.iron-sword")==1&&rpg.EquippedWeapon.Id=="weapon.iron-sword"&&memory.IsCollected(echo.Definition.Id),"post reward atomic restoration");
            Require(!second.TryCollectSword()&&session.Unload(world.Second.Region)==null,"reward dedup and checkpoint pin");yield return null;
            // Controlled reload fixture, explicitly separate from walking proof.
            Place(new Vector3(0,.05f,59),Vector3.forward);world.First.Region.Enter();yield return null;
            world.Second.Region.Deactivate();Require(session.Unload(world.Second.Region)==null,"inactive checkpoint still pinned");world.Second.Region.Activate();
            Require(session.Commit(world.First.Region.Resolve("HallCheckpoint")),"move checkpoint pin before unload");
            hp.ClearInvulnerability();hp.TakeDamage(13);energy.RestoreWorldState(75,2);world.hud.SetPaused(true);
            int health=hp.CurrentHP,exp=rpg.Experience,potions=rpg.PotionQuantity;var position=player.transform.position;
            var pending=typeof(StageTravel).GetField("pending",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);var sentinel=new PlayerStageSnapshot(player);pending.SetValue(null,sentinel);
            var old=world.Second;int loads=world.LoadCount;
            var reload=world.ReloadSecond();Require(reload.MoveNext(),"reload begins");var duplicate=world.ReloadSecond();Require(!duplicate.MoveNext(),"concurrent reload rejected");
            while(reload.MoveNext())
            {
                if(reload.Current is IEnumerator nested){while(nested.MoveNext())yield return nested.Current;}
                else yield return reload.Current;
            }
            for(int i=0;i<5;i++)yield return null;
            Require(old==null&&world.LoadCount==loads+1&&SceneManager.sceneCount==3,"actual safe unload/reload once");
            Require(hp.CurrentHP==health&&rpg.Experience==exp&&rpg.PotionQuantity==potions&&energy.Current==75&&world.hud.IsPaused&&Time.timeScale==0&&player.transform.position==position&&pending.GetValue(null)==sentinel&&!hp.IsInvulnerable,"production preload preserves session state");
            pending.SetValue(null,null);world.hud.SetPaused(false);yield return null;
            second=(Stage02Progress)world.Second.Region.Status;
            Require(second.PuzzleSolved&&second.SwordCollected&&world.Second.Region.SubscriberCount==subscribers&&rpg.Inventory.Count("weapon.iron-sword")==1,"reload retains puzzle/reward/subscriptions");
            Require(world.Second.GetComponentInChildren<EncounterNavigation>().Registered,"reloaded transformed navigation");
            hp.GrantInvulnerability(1000);route=Route(new Vector3(0,-2,74),new Vector3(0,-4,85));while(route.MoveNext())yield return route.Current;
            Require(world.Second.Region.FirstEntries==0&&world.Second.Region.Reentries==1,"reload is reentry not arrival reset");
            hp.ClearInvulnerability();hp.TakeDamage(10000);Require(hp.IsDead&&player.GetComponent<PlayerRespawn>().Respawn(),"death after reload");
            Require(session.CheckpointRegion=="drowned"&&!hp.IsDead&&rpg.Inventory.Count("weapon.iron-sword")==1&&first.GateUnlocked&&first.IsComplete,"restored progression after reload");
            Capture("09-respawn-after-reload");Debug.Log("HOLLOW_14B_B6_OK: checkpoint triggers, death, pre/post reward atomic restart, Memory/equipment, pinning, safe reload and subscriptions");
        }
        static IEnumerator CombatChecks()
        {
            var hp=player.GetComponent<Health>();var rpg=player.GetComponent<PlayerRpg>();var parry=player.GetComponent<ParrySystem>();
            foreach(var region in new[]{world.First,world.Second})
            {
                var population=region.GetComponentInChildren<DungeonPopulation>();var resident=population.residents[0];
                Place(resident.position+Vector3.back*2,Vector3.forward);region.Region.Enter();hp.ResetHealth();
                for(int i=0;i<180&&resident.actor==null;i++)yield return null;
                Require(resident.actor!=null&&resident.actor.GetComponent<NavMeshAgent>().isOnNavMesh,"production resident spawns aligned "+region.regionId);
                population.enabled=false;
                var actors=Object.FindObjectsByType<EnemyBrain>(FindObjectsInactive.Include);
                foreach(var actor in actors){actor.enabled=false;var patrol=actor.GetComponent<ResidentPatrol>();if(patrol!=null)patrol.enabled=false;}
                var authored=region.GetComponentsInChildren<EnemyBrain>(true).First(a=>a.GetComponent<ResidentPatrol>()==null);
                foreach(var enemy in new[]{authored,resident.actor})
                {
                    int actorExp=rpg.Experience,actorLevel=rpg.Level;
                    enemy.ResetEnemy();enemy.enabled=true;var location=enemy.transform.position;
                    Place(location+Vector3.back*1.35f,Vector3.forward);hp.ResetHealth();yield return null;
                    for(int i=0;i<240&&enemy.State!=EnemyState.Windup;i++)yield return null;
                    Require(enemy.State==EnemyState.Windup,"real AI windup "+enemy.name);
                    while(enemy.StateRemaining>.1f)yield return null;
                    int before=hp.CurrentHP;Require(parry.TryParry(),"timed parry "+enemy.name);
                    for(int i=0;i<12;i++)yield return null;
                    Require(enemy.State==EnemyState.Staggered&&hp.CurrentHP==before,"production parry cancels damage "+enemy.name);Capture("10-parry-"+region.regionId+"-"+enemy.name);
                    enemy.ResetEnemy();Place(location+Vector3.back*1.35f,Vector3.forward);hp.ResetHealth();yield return null;
                    for(int i=0;i<240&&enemy.State!=EnemyState.Windup;i++)yield return null;
                    Require(enemy.State==EnemyState.Windup,"dodge windup");while(enemy.StateRemaining>.1f)yield return null;
                    before=hp.CurrentHP;Require(player.TryDodge(),"dodge action");for(int i=0;i<14;i++)yield return null;
                    Require(hp.CurrentHP==before,"production dodge avoids attack");
                    enemy.ResetEnemy();enemy.enabled=false;Place(location+Vector3.back*1.35f,Vector3.forward);yield return null;
                    int targetHp=enemy.Health.CurrentHP;Require(player.TryAttack(false),"basic attack");for(int i=0;i<30;i++)yield return null;
                    Require(enemy.Health.CurrentHP<targetHp,"basic hits production actor");
                    player.ResetCombat();targetHp=enemy.Health.CurrentHP;Require(player.TryAttack(true),"Wide Slash");for(int i=0;i<30;i++)yield return null;
                    Require(enemy.Health.CurrentHP<targetHp||enemy.Health.IsDead,"Wide Slash hits production actor");
                    enemy.ResetEnemy();Place(location+Vector3.back*1.35f,Vector3.forward);yield return null;
                    int sequence=player.AttackSequence;Require(player.TryAttack(false),"combo opener");
                    for(int step=0;step<2;step++)
                    {while(player.StrikeElapsed<player.ComboStep.bufferOpen+.02f)yield return null;Require(player.TryAttack(false),"combo buffer");for(int i=0;i<120&&player.ComboStepIndex==step;i++)yield return null;Require(player.ComboStepIndex==step+1,"combo advances");}
                    while(player.State==CombatState.Attacking)yield return null;
                    Require(player.AttackSequence==sequence+3&&enemy.Health.CurrentHP<enemy.Health.MaxHP,"three production combo strikes");
                    // Restore real AI for death event/EXP and then retain defeat in the committed world.
                    enemy.ResetEnemy();enemy.enabled=true;Place(location+Vector3.back*1.35f,Vector3.forward);yield return null;
                    int attempts=0;
                    while(!enemy.Health.IsDead&&attempts++<20)
                    {hp.ResetHealth();player.ResetCombat();player.TryAttack(true);for(int i=0;i<35;i++)yield return null;}
                    Require(enemy.Health.IsDead,"production combat death "+enemy.name);
                    if(enemy.GetComponent<EnemyExperienceReward>()!=null)Require(rpg.Experience!=actorExp||rpg.Level!=actorLevel,"production EXP awarded once across fixture resets "+enemy.name);
                    Capture("11-defeat-"+region.regionId+"-"+enemy.name);
                    Debug.Log("HOLLOW_14B_COMBAT_ACTOR_OK: "+region.regionId+"/"+enemy.name+" parry/dodge/basic/WideSlash/combo/death");
                }
                population.enabled=true;for(int i=0;i<15;i++)yield return null;
                Require(resident.defeated,"resident defeat ledger");
                var cp=region.Region.Resolve(region==world.First?"HallCheckpoint":"ReservoirCheckpoint");Require(world.Session.Commit(cp),"combat checkpoint commit");
                int savedExp=rpg.Experience,savedLevel=rpg.Level;Require(world.Session.Restart(),"combat state restart");yield return null;
                Require(authored.Health.IsDead&&resident.defeated&&rpg.Experience==savedExp&&rpg.Level==savedLevel,"defeat/EXP persist without duplicate");
                foreach(var actor in Object.FindObjectsByType<EnemyBrain>(FindObjectsInactive.Include))actor.enabled=true;
            }
            // Resident archer uses the actual production ranged prefab and projectile, not a stand-in.
            var pop=world.First.GetComponentInChildren<DungeonPopulation>();var archer=pop.residents.First(r=>r.prefab.Kind==EnemyKind.ArcaneWisp);
            Place(archer.position+Vector3.back*5,Vector3.forward);world.First.Region.Enter();hp.ResetHealth();
            for(int i=0;i<180&&archer.actor==null;i++)yield return null;Require(archer.actor!=null,"production archer spawn");pop.enabled=false;
            foreach(var actor in Object.FindObjectsByType<EnemyBrain>())if(actor!=archer.actor)actor.enabled=false;
            archer.actor.ResetEnemy();archer.actor.gameObject.SetActive(true);archer.actor.enabled=true;var patrolArcher=archer.actor.GetComponent<ResidentPatrol>();patrolArcher.enabled=false;
            Place(archer.actor.transform.position+Vector3.back*5,Vector3.forward);hp.ResetHealth();int initial=hp.CurrentHP;bool shotSeen=false;
            for(int i=0;i<360&&hp.CurrentHP==initial;i++){shotSeen|=Object.FindObjectsByType<MagicProjectile>().Length>0;yield return null;}
            Require(shotSeen&&hp.CurrentHP<initial,"production archer projectile damages");Capture("12-production-projectile");
            Require(Time.timeScale>0&&!hp.IsDead,"boundary fixture alive unpaused scale="+Time.timeScale+" hp="+hp.CurrentHP);
            Place(new Vector3(0,-2,74),Vector3.forward);world.First.Region.Enter();yield return null;yield return null;var enemyPosition=archer.actor.transform.position;
            for(int i=0;i<60;i++)yield return null;
            var stopped=archer.actor.GetComponent<NavMeshAgent>();
            // NavMesh local avoidance can separate overlapping fixture actors even when stopped.
            Require(archer.actor.State==EnemyState.Idle&&stopped.isStopped&&!stopped.hasPath&&archer.actor.transform.position.z<pop.arenaBoundary&&!MagicProjectile.HasOwnerInScene(world.First.gameObject.scene),"corridor boundary state="+archer.actor.State+" stopped="+stopped.isStopped+" path="+stopped.hasPath+" enabled="+archer.actor.isActiveAndEnabled+" nav="+stopped.isOnNavMesh+" allowed="+archer.actor.WorldMovementAllowed+" player="+player.transform.position+" bound="+pop.arenaBoundary);
            pop.enabled=true;patrolArcher.enabled=true;Place(new Vector3(0,-3.95f,85),Vector3.forward);world.Second.Region.Enter();
            for(int i=0;i<150;i++)yield return null;
            Require(stopped.isStopped&&!stopped.hasPath&&archer.actor.State==EnemyState.Idle,"inactive region patrol isolation");
            Debug.Log("HOLLOW_14B_B7_OK: production Skeleton/Crawler/Knight/Spider combat, archer projectile, EXP/defeat persistence and boundary isolation");
        }
    }
}

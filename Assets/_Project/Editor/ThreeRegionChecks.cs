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
    public static class ThreeRegionChecks
    {
        const string Running="Hollow.ThreeRegionChecks";
        static string Evidence {get{var args=Environment.GetCommandLineArgs();int at=Array.IndexOf(args,"-hollowRun");return (args.Contains("-hollow15D")?"Docs/Evidence/Phase15D/":args.Contains("-hollow14E")?"Docs/Evidence/Phase14E/":args.Contains("-hollow14D")?"Docs/Evidence/Phase14D/":args.Contains("-hollow15B")?"Docs/Evidence/Phase15B/":args.Contains("-hollow15A")?"Docs/Evidence/Phase15A/":"Docs/Evidence/Phase14C/")+(at>=0?args[at+1]:"interactive");}}
        static readonly Stack<IEnumerator> routines=new Stack<IEnumerator>();
        static readonly List<string> trace=new List<string>();
        static ThreeRegionWorld world;static PlayerCombat player;static Gamepad pad;static bool failed,recording;
        static int frame;static double deadline;static float maxFrame;
        static System.Diagnostics.Process video;static RenderTexture videoTarget;static Texture2D videoTexture;static int videoFrames;
        public static void Run()
        {Directory.CreateDirectory(Evidence);EditorSceneManager.OpenScene(ThreeRegionSetup.Bootstrap);SessionState.SetBool(Running,true);Attach();EditorApplication.EnterPlaymode();}
        [InitializeOnLoadMethod]static void Attach()
        {
            if(!SessionState.GetBool(Running,false))return;deadline=EditorApplication.timeSinceStartup+900;
            EditorApplication.playModeStateChanged-=State;EditorApplication.playModeStateChanged+=State;
            EditorApplication.update-=Watch;EditorApplication.update+=Watch;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;
        }
        static void Log(string message,string stack,LogType type){if(type==LogType.Exception||type==LogType.Error||type==LogType.Assert)failed=true;}
        static void Watch(){if(failed||EditorApplication.timeSinceStartup>deadline)Finish(false);}
        static void State(PlayModeStateChange state)
        {
            if(state!=PlayModeStateChange.EnteredPlayMode)return;failed=false;frame=-1;Time.captureDeltaTime=1f/60;
            if(Environment.GetCommandLineArgs().Contains("-hollow15A"))DarkUITraversalObserver.Reset();
            InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            pad=InputSystem.AddDevice<Gamepad>();routines.Clear();routines.Push(Tests());trace.Clear();trace.Add("frame\tx\ty\tz\tregion\tgrounded\tunscaledDelta");
            var loop=PlayerLoop.GetCurrentPlayerLoop();
            for(int i=0;i<loop.subSystemList.Length;i++)if(loop.subSystemList[i].type==typeof(UnityEngine.PlayerLoop.Update))
            {var list=loop.subSystemList[i].subSystemList.ToList();list.Add(new PlayerLoopSystem{type=typeof(ThreeRegionChecks),updateDelegate=Advance});loop.subSystemList[i].subSystemList=list.ToArray();}
            PlayerLoop.SetPlayerLoop(loop);
        }
        static void Advance()
        {
            if(!SessionState.GetBool(Running,false)||frame==Time.frameCount)return;frame=Time.frameCount;
            try
            {
                InputSystem.Update();
                while(routines.Count>0)
                {
                    var current=routines.Peek();if(!current.MoveNext()){routines.Pop();continue;}
                    if(current.Current is IEnumerator nested){routines.Push(nested);continue;}break;
                }
                if(Environment.GetCommandLineArgs().Contains("-hollow15A"))DarkUITraversalObserver.Sample();
                if(routines.Count==0){if(Environment.GetCommandLineArgs().Contains("-hollow15A"))DarkUITraversalObserver.Complete(Evidence);Finish(!failed);}else if(recording)VideoFrame();
            }
            catch(Exception e){Debug.LogException(e);Finish(false);}
        }
        static void Finish(bool ok)
        {
            if(!SessionState.GetBool(Running,false))return;SessionState.SetBool(Running,false);StopVideo();
            File.WriteAllLines(Evidence+"/continuous-traversal.tsv",trace);
            Debug.Log(ok?"HOLLOW_14C_RUNTIME_GATES_OK":"HOLLOW_14C_RUNTIME_GATES_FAILED");EditorApplication.Exit(ok?0:1);
        }
        static void Require(bool ok,string message){if(!ok)throw new Exception("THREE_REGION_FAILED: "+message);}
        static IEnumerator Wait(int count){for(int i=0;i<count;i++)yield return null;}
        static void Capture(string label)
        {
            if(ParryAnimationChecks.NoCapture)return;
            var camera=Camera.main;var old=camera.targetTexture;var prior=RenderTexture.active;
            var rt=new RenderTexture(1280,720,24);var tex=new Texture2D(1280,720,TextureFormat.RGB24,false);
            try{camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,1280,720),0,0);tex.Apply();File.WriteAllBytes(Evidence+"/"+label+".png",tex.EncodeToPNG());}
            finally{camera.targetTexture=old;RenderTexture.active=prior;Object.Destroy(rt);Object.Destroy(tex);}
        }
        static void StartVideo()
        {
            recording=true;if(ParryAnimationChecks.NoCapture)return;var args=Environment.GetCommandLineArgs();int at=Array.IndexOf(args,"-hollowVideoEncoder");if(at<0)return;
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
        {
            recording=false;if(video==null)return;video.StandardInput.Close();video.WaitForExit();int exit=video.ExitCode;video.Dispose();video=null;
            File.WriteAllText(Evidence+"/video.txt","Automated actual gameplay-camera PlayMode. 640x360,15fps sampled every fourth simulated 60Hz frame. Not realtime performance or manual acceptance. Frames="+videoFrames+" encoderExit="+exit);
            Object.Destroy(videoTarget);Object.Destroy(videoTexture);
        }
        static IEnumerator Walk(Vector3 destination)
        {
            var body=player.GetComponent<PlayerController>();int count=0;var previous=player.transform.position;var previousCamera=Camera.main.transform.position;
            while(Vector3.ProjectOnPlane(destination-player.transform.position,Vector3.up).magnitude>.25f)
            {
                Require(count++<1800,"walk timeout at "+player.transform.position+" toward "+destination);
                var delta=Vector3.ProjectOnPlane(destination-player.transform.position,Vector3.up).normalized;
                var forward=Vector3.ProjectOnPlane(Camera.main.transform.forward,Vector3.up).normalized;var right=Vector3.Cross(Vector3.up,forward);
                InputSystem.QueueStateEvent(pad,new GamepadState{leftStick=new Vector2(Vector3.Dot(delta,right),Vector3.Dot(delta,forward))});yield return null;
                Require(Vector3.Distance(previous,player.transform.position)<.35f,"continuous movement, no teleport");previous=player.transform.position;
                Require(player.transform.position.y>-6.5f,"ground support");
                Require(Vector3.Distance(previousCamera,Camera.main.transform.position)<.4f,"continuous camera");previousCamera=Camera.main.transform.position;
                var viewport=Camera.main.WorldToViewportPoint(player.transform.position+Vector3.up);
                Require(viewport.z>0&&viewport.x>.1f&&viewport.x<.9f&&viewport.y>.1f&&viewport.y<.9f,"player readability");
                maxFrame=Mathf.Max(maxFrame,Time.unscaledDeltaTime);
                if(recording)trace.Add(Time.frameCount+"\t"+player.transform.position.x+"\t"+player.transform.position.y+"\t"+player.transform.position.z+"\t"+world.Session.Current.Id+"\t"+body.IsGrounded+"\t"+Time.unscaledDeltaTime);
            }
            InputSystem.QueueStateEvent(pad,new GamepadState());yield return Wait(8);
        }
        static IEnumerator Route(params Vector3[] points){foreach(var p in points)yield return Walk(p);}
        static IEnumerator Navigate(Vector3 destination)
        {
            Require(NavMesh.SamplePosition(player.transform.position,out var start,1,NavMesh.AllAreas)&&NavMesh.SamplePosition(destination,out _,1,NavMesh.AllAreas),"nav endpoints "+destination);
            var path=new NavMeshPath();Require(NavMesh.CalculatePath(start.position,destination,NavMesh.AllAreas,path)&&path.status==NavMeshPathStatus.PathComplete,"walkable interior path "+destination);
            foreach(var corner in path.corners.Skip(1))yield return Walk(corner);
        }
        static void Ownership()
        {
            Require(Object.FindObjectsByType<PlayerCombat>(FindObjectsInactive.Include).Length==1&&Object.FindObjectsByType<Camera>().Length==1&&Object.FindObjectsByType<PlayerInput>().Length==1&&Object.FindObjectsByType<AudioListener>().Length==1&&Object.FindObjectsByType<Stage01HUD>().Length==1&&Object.FindObjectsByType<WorldSession>().Length==1,"unique shared ownership");
            Require(SceneManager.sceneCount==4,"bootstrap plus three additive production scenes");
        }
        static IEnumerator Tests()
        {
            world=Object.FindAnyObjectByType<ThreeRegionWorld>();while(!world.Ready)yield return null;
            player=world.player;player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad",pad);yield return Wait(10);
            Ownership();var identity=player.GetEntityId();
            var first=(Stage01Progress)world.First.Region.Status;var second=(Stage02Progress)world.Second.Region.Status;var third=(Stage03Progress)world.Third.Region.Status;
            Require(world.Third.GetComponentsInChildren<Renderer>(true).Length>100&&world.Third.GetComponentsInChildren<EnemyBrain>().Length==3&&world.Third.GetComponentInChildren<DungeonPopulation>().residents.Length==6,"actual full Archive production content");
            Require(!world.Third.Region.Visited&&world.Third.Region.FirstEntries==0&&world.Session.CheckpointRegion=="forsaken"&&!third.CanProgress,"preload is not arrival");
            Debug.Log("HOLLOW_14C_C2_C3_OK: inactive typed binding, no first entry on preload, three production regions and one ownership set");
            foreach(var region in new[]{world.First.gameObject,world.Second.gameObject,world.Third.gameObject})
            {
                Require(region.GetComponentInChildren<EncounterNavigation>().Registered,"registered navigation");
                foreach(var enemy in region.GetComponentsInChildren<EnemyBrain>())Require(enemy.GetComponent<NavMeshAgent>().isOnNavMesh,"agent alignment "+enemy.name);
                foreach(var cp in region.GetComponentsInChildren<Checkpoint>())Require(Physics.Raycast(cp.SpawnPoint.position+Vector3.up,Vector3.down,2,~0,QueryTriggerInteraction.Ignore),"checkpoint ground "+cp.name);
            }
            for(float z=164;z<=191;z+=.5f)Require(Physics.Raycast(new Vector3(12,0,z),Vector3.down,out var hit,8,~0,QueryTriggerInteraction.Ignore)&&hit.normal.y>.8f,"passage floor support "+z);
            var path=new NavMeshPath();
            foreach(bool reverse in new[]{false,true})Require(NavMesh.CalculatePath(new Vector3(12,reverse?-6:-4,reverse?191:164),new Vector3(12,reverse?-4:-6,reverse?164:191),NavMesh.AllAreas,path)&&path.status==NavMeshPathStatus.PathComplete,"bidirectional corridor NavMesh");
            Debug.Log("HOLLOW_14C_C4_OK: production agents, checkpoints, floor support and bidirectional NavMesh");
            player.GetComponent<Health>().GrantInvulnerability(2000);StartVideo();Capture("01-forsaken-start");
            yield return Route(new Vector3(0,0,8),new Vector3(1,0,16),new Vector3(1,0,28),new Vector3(0,0,43));
            first.InspectGate();yield return Route(new Vector3(2,0,36),new Vector3(18,0,36),new Vector3(28,0,38),new Vector3(28,0,41));Require(first.CollectKey(),"key");
            yield return Route(new Vector3(28,0,36),new Vector3(18,0,36),new Vector3(2,0,36),new Vector3(0,0,44));Require(first.UnlockGate(),"gate");yield return Wait(110);
            yield return Route(new Vector3(0,0,54),new Vector3(0,0,59),new Vector3(0,-1,67),new Vector3(0,-2.4f,74),new Vector3(0,-4,85));
            Require(world.Session.Current==world.Second.Region&&first.IsComplete,"first physical crossing");
            yield return Navigate(new Vector3(12,-4,134));Capture("02-drowned-checkpoint");
            Require(world.Session.CheckpointRegion=="drowned"&&world.archiveLock.enabled&&!second.IsComplete,"Stage2 gates Archive");
            Require(Physics.Linecast(new Vector3(12,-3,164),new Vector3(12,-3,166),out var sealHit,~0,QueryTriggerInteraction.Ignore)&&sealHit.collider==world.archiveLock,"physical progression seal blocks path");
            yield return Navigate(new Vector3(12,-4,142));
            Require(second.ActivateLever(2),"lever II");yield return null;Require(second.ActivateLever(1),"lever I");yield return null;Require(second.ActivateLever(3),"lever III");yield return Wait(110);
            Require(second.TryCollectSword(),"Iron Sword reward");Require(!second.TryCollectSword(),"no duplicate sword");
            yield return Route(new Vector3(12,-4,154),new Vector3(12,-4,163),new Vector3(12,-4.4f,171),new Vector3(12,-5.2f,179),new Vector3(12,-6,191));
            Require(second.IsComplete&&!world.archiveLock.enabled&&world.Session.Current==world.Third.Region&&world.Third.Region.FirstEntries==1&&player.GetEntityId()==identity,"physical Archive arrival gated by Stage2");Capture("03-archive-arrival");
            Debug.Log("HOLLOW_14C_C5_OK: real continuous Forgotten Passage crossing; Stage2 II-I-III opens physical access");
            foreach(var echo in world.Third.GetComponentsInChildren<MemoryEchoPickup>().OrderBy(e=>e.transform.position.z))
            {
                yield return Navigate(echo.transform.position+Vector3.back*1.2f);echo.Interact();Require(player.GetComponent<PlayerMemory>().IsCollected(echo.Definition.Id),"production fragment range/LOS pickup "+echo.name);
            }
            yield return Navigate(new Vector3(12,-6,263));Require(third.FragmentCount==3,"three Archive memories");
            Require(third.ActivateSymbol(ArchiveSymbol.Flame),"wrong symbol accepted as attempt");yield return null;
            Require(third.PuzzleProgress==0&&third.FailedAttempts==1&&!third.PuzzleSolved,"incorrect sequence resets without losing fragments");
            Require(third.ActivateSymbol(ArchiveSymbol.Shield),"Shield");yield return null;Require(third.ActivateSymbol(ArchiveSymbol.Eye),"Eye");yield return null;Require(third.ActivateSymbol(ArchiveSymbol.Flame),"Flame");yield return Wait(110);
            Require(third.PuzzleSolved,"symbol sequence");yield return Navigate(new Vector3(12,-6,284));Require(third.IsComplete&&Time.timeScale==1,"Archive completion no Single travel or freeze");Capture("04-archive-complete");
            yield return Navigate(new Vector3(12,-6,191));yield return Route(new Vector3(12,-5.2f,179),new Vector3(12,-4.4f,171),new Vector3(12,-4,163));
            Require(world.Session.Current==world.Second.Region,"Archive reverse boundary");
            yield return Navigate(new Vector3(0,-4,85));yield return Route(new Vector3(0,-2.4f,74),new Vector3(0,-1,67),new Vector3(0,0,59));
            Require(world.Session.Current==world.First.Region&&player.GetEntityId()==identity&&third.PuzzleSolved&&second.SwordCollected,"complete three-region backtracking preserves progress");Capture("05-return-forsaken");StopVideo();
            Debug.Log("HOLLOW_14C_C6_OK: Forsaken-Drowned-Archive-Drowned-Forsaken continuous input walking, no placement");
            yield return Lifecycle();
            yield return Combat();
            yield return SharedCombat();
            Ownership();
            File.WriteAllText(Evidence+"/runtime-metrics.json",JsonUtility.ToJson(new Metrics{scenes=SceneManager.sceneCount,activeEnemies=Object.FindObjectsByType<EnemyBrain>().Length,particles=Object.FindObjectsByType<ParticleSystem>().Length,lights=Object.FindObjectsByType<Light>().Length,allocatedBytes=UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong(),reservedBytes=UnityEngine.Profiling.Profiler.GetTotalReservedMemoryLong(),loadMs=world.LoadMilliseconds,allocatedAfterLoad=world.AllocatedAfterLoad,maxObservedUnscaledDelta=maxFrame},true));
        }
        [Serializable]class Metrics{public int scenes,activeEnemies,particles,lights;public long allocatedBytes,reservedBytes;public float[] loadMs;public long[] allocatedAfterLoad;public float maxObservedUnscaledDelta;}
        // Only state/combat fixtures below use positioning. Never part of continuous traversal evidence.
        static void Place(Vector3 position)
        {var body=player.GetComponent<CharacterController>();body.enabled=false;player.transform.SetPositionAndRotation(position,Quaternion.identity);body.enabled=true;player.ResetCombat();Physics.SyncTransforms();Camera.main.GetComponent<IsometricCameraFollow>().SnapToTarget();}
        static IEnumerator Lifecycle()
        {
            var session=world.Session;var hp=player.GetComponent<Health>();var rpg=player.GetComponent<PlayerRpg>();var memory=player.GetComponent<PlayerMemory>();var energy=player.GetComponent<EchoEnergy>();
            var third=(Stage03Progress)world.Third.Region.Status;var second=(Stage02Progress)world.Second.Region.Status;
            // Re-enter by physically traversing both corridors again.
            yield return Route(new Vector3(0,-2,74),new Vector3(0,-4,85));yield return Navigate(new Vector3(12,-4,163));yield return Route(new Vector3(12,-5,177),new Vector3(12,-6,191));
            Require(world.Third.Region.FirstEntries==1&&world.Third.Region.Reentries==1&&third.PuzzleSolved&&third.FragmentCount==3,"reentry no first-entry reset");
            yield return Navigate(new Vector3(12,-6,260));
            Require(session.CheckpointRegion=="archive"&&session.CheckpointId=="ForgottenNamesCheckpoint","stable Archive checkpoint");
            hp.ClearInvulnerability();hp.TakeDamage(10000);Require(hp.IsDead&&player.GetComponent<PlayerRespawn>().Respawn(),"Archive death/respawn");
            Require(!hp.IsDead&&Vector3.Distance(player.transform.position,session.ResolveCheckpoint().SpawnPoint.position)<.01f&&third.PuzzleSolved&&third.FragmentCount==3&&second.SwordCollected,"checkpoint player and regional state");Capture("06-archive-respawn-fixture");
            Require(session.Unload(world.Third.Region)==null,"current region cannot unload");
            Place(new Vector3(12,-3.95f,163));world.Second.Region.Enter();world.Third.Region.Deactivate();
            Require(session.Unload(world.Third.Region)==null,"checkpoint-pinned Archive cannot unload");world.Third.Region.Activate();
            Require(session.Commit(world.Second.Region.Resolve("ReservoirCheckpoint")),"release Archive pin via Drowned commit");
            yield return Wait(90);
            hp.ClearInvulnerability();hp.TakeDamage(13);energy.RestoreWorldState(75,2);world.hud.SetPaused(true);
            int health=hp.CurrentHP,exp=rpg.Experience,potions=rpg.PotionQuantity,level=rpg.Level,fragments=third.FragmentCount;string equipment=rpg.EquippedWeapon.Id;var position=player.transform.position;
            string inventory=string.Join("|",Enumerable.Range(0,rpg.Inventory.Capacity).Select(i=>(rpg.Inventory[i].Item!=null?rpg.Inventory[i].Item.Id:"empty")+":"+rpg.Inventory[i].Quantity));
            string memories=string.Join("|",memory.CaptureSession().Select(m=>m.Id));
            bool inputEnabled=player.GetComponent<PlayerInput>().enabled,controllerEnabled=player.GetComponent<PlayerController>().enabled;
            string checkpoint=session.CheckpointRegion+"/"+session.CheckpointId;float cooldown=energy.CooldownRemaining;
            var pending=typeof(StageTravel).GetField("pending",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);var sentinel=new PlayerStageSnapshot(player);pending.SetValue(null,sentinel);
            var old=world.Third;int loads=world.LoadCount;yield return world.ReloadArchive();yield return Wait(6);
            Require(old==null&&world.LoadCount==loads+1,"real Archive unload/reload");
            Require(hp.CurrentHP==health&&rpg.Experience==exp&&rpg.Level==level&&rpg.PotionQuantity==potions&&rpg.EquippedWeapon.Id==equipment&&energy.Current==75&&world.hud.IsPaused&&Time.timeScale==0&&player.transform.position==position&&pending.GetValue(null)==sentinel&&!hp.IsInvulnerable,"Archive preload preserves all player sentinels");
            Require(inventory==string.Join("|",Enumerable.Range(0,rpg.Inventory.Capacity).Select(i=>(rpg.Inventory[i].Item!=null?rpg.Inventory[i].Item.Id:"empty")+":"+rpg.Inventory[i].Quantity))&&memories==string.Join("|",memory.CaptureSession().Select(m=>m.Id))&&checkpoint==session.CheckpointRegion+"/"+session.CheckpointId&&inputEnabled==player.GetComponent<PlayerInput>().enabled&&controllerEnabled==player.GetComponent<PlayerController>().enabled&&Mathf.Abs(cooldown-energy.CooldownRemaining)<.01f,"full inventory/memory/checkpoint/input/cooldown unchanged while paused preload");
            pending.SetValue(null,null);world.hud.SetPaused(false);yield return null;third=(Stage03Progress)world.Third.Region.Status;
            Require(third.PuzzleSolved&&third.FragmentCount==fragments&&world.Third.Region.SubscriberCount==2&&world.Third.GetComponentInChildren<EncounterNavigation>().Registered,"puzzle memories subscriptions nav survive reload");
            hp.GrantInvulnerability(1000);yield return Route(new Vector3(12,-5,177),new Vector3(12,-6,191));
            Require(world.Third.Region.FirstEntries==0&&world.Third.Region.Reentries==1,"reload reentry, not first initialization");
            Require(!third.ActivateSymbol(ArchiveSymbol.Shield)&&rpg.Inventory.Count("weapon.iron-sword")==1,"no duplicated puzzle or earlier reward");
            // Isolated reset fixture: establish an unsolved Archive checkpoint, then test the real session transaction.
            var unsolved=world.Third.Region.Capture();unsolved.Set("archive.symbols",0);unsolved.Set("archive.puzzle",0);unsolved.Set("archive.completions",0);unsolved.Set("archive.gate",0);
            world.Third.Region.Restore(unsolved);Place(new Vector3(12,-5.95f,260));
            Require(session.Commit(world.Third.Region.Resolve("ForgottenNamesCheckpoint")),"unsolved puzzle checkpoint fixture");yield return null;
            Require(third.ActivateSymbol(ArchiveSymbol.Shield),"reset fixture Shield");yield return null;Require(third.ActivateSymbol(ArchiveSymbol.Eye),"reset fixture Eye");yield return null;Require(third.ActivateSymbol(ArchiveSymbol.Flame),"reset fixture Flame");yield return Wait(110);
            Require(third.PuzzleSolved&&session.Restart(),"restart solved puzzle to earlier checkpoint");yield return null;
            Require(!third.PuzzleSolved&&third.PuzzleProgress==0&&third.FragmentCount==3&&!world.Third.GetComponentInChildren<StageGate>().IsOpen,"puzzle/gate reset, fragments retained by atomic checkpoint");
            Require(third.ActivateSymbol(ArchiveSymbol.Shield),"resolve Shield");yield return null;Require(third.ActivateSymbol(ArchiveSymbol.Eye),"resolve Eye");yield return null;Require(third.ActivateSymbol(ArchiveSymbol.Flame),"resolve Flame");yield return Wait(110);
            Debug.Log("HOLLOW_14C_C7_STATE_OK: puzzle wrong/correct order, fragments, checkpoint death, backtracking/reentry, pinning and actual unload/reload without arrival mutation");
        }
        static IEnumerator Combat()
        {
            var region=world.Third;var pop=region.GetComponentInChildren<DungeonPopulation>();var hp=player.GetComponent<Health>();var rpg=player.GetComponent<PlayerRpg>();
            var targets=new List<EnemyBrain>{region.GetComponentsInChildren<EnemyBrain>().OrderBy(a=>a.transform.position.z).ThenBy(a=>a.transform.position.x).First()};
            foreach(string role in new[]{"CursedSpirit","ArcaneGuardian"})
            {
                var resident=pop.residents.First(r=>r.role==role);Place(resident.position+Vector3.back*3);region.Region.Enter();hp.ResetHealth();
                for(int i=0;i<180&&resident.actor==null;i++)yield return null;Require(resident.actor!=null,"resident production spawn "+role);targets.Add(resident.actor);
            }
            pop.enabled=false;
            foreach(var actor in Object.FindObjectsByType<EnemyBrain>(FindObjectsInactive.Include))
            {actor.enabled=false;var patrol=actor.GetComponent<ResidentPatrol>();if(patrol!=null)patrol.enabled=false;}
            foreach(var enemy in targets)
            {
                enemy.gameObject.SetActive(true);enemy.ResetEnemy();enemy.enabled=true;Require(enemy.GetComponent<NavMeshAgent>().isOnNavMesh,"production combat navigation "+enemy.name);
                if(enemy.Kind!=EnemyKind.ArcaneWisp)
                {
                    Place(enemy.transform.position+Vector3.back*1.35f);hp.ResetHealth();yield return null;
                    for(int i=0;i<240&&enemy.State!=EnemyState.Windup;i++)yield return null;Require(enemy.State==EnemyState.Windup,"Guardian windup");
                    while(enemy.StateRemaining>.1f)yield return null;
                    int parryHp=hp.CurrentHP;Require(player.GetComponent<ParrySystem>().TryParry(),"Archive timed parry");yield return Wait(12);
                    Require(enemy.State==EnemyState.Staggered&&hp.CurrentHP==parryHp,"Guardian parry cancels attack");
                    enemy.ResetEnemy();Place(enemy.transform.position+Vector3.back*1.35f);hp.ResetHealth();yield return null;
                    for(int i=0;i<240&&enemy.State!=EnemyState.Windup;i++)yield return null;Require(enemy.State==EnemyState.Windup,"Guardian dodge windup");while(enemy.StateRemaining>.1f)yield return null;
                    parryHp=hp.CurrentHP;Require(player.TryDodge(),"Archive dodge");yield return Wait(14);Require(hp.CurrentHP==parryHp,"Guardian dodge avoids damage");enemy.ResetEnemy();
                }
                Place(enemy.transform.position+Vector3.back*(enemy.Kind==EnemyKind.ArcaneWisp?5:1.35f));hp.ResetHealth();hp.ClearInvulnerability();int initial=hp.CurrentHP;bool shot=false;
                for(int i=0;i<360&&hp.CurrentHP==initial;i++){shot|=Object.FindObjectsByType<MagicProjectile>().Length>0;yield return null;}
                Require(hp.CurrentHP<initial,"production attack damages "+enemy.name);
                if(enemy.Kind==EnemyKind.ArcaneWisp)Require(shot,"real production projectile "+enemy.name);
                enemy.ResetEnemy();enemy.enabled=false;Place(enemy.transform.position+Vector3.back*1.35f);hp.ResetHealth();yield return null;
                int before=enemy.Health.CurrentHP;Require(player.TryAttack(false),"basic");yield return Wait(30);Require(enemy.Health.CurrentHP<before,"basic hit "+enemy.name);
                player.ResetCombat();before=enemy.Health.CurrentHP;Require(player.TryAttack(true),"Wide Slash");yield return Wait(35);Require(enemy.Health.CurrentHP<before||enemy.Health.IsDead,"Wide hit "+enemy.name);
                int tries=0;while(!enemy.Health.IsDead&&tries++<25){player.ResetCombat();player.TryAttack(true);yield return Wait(35);}
                Require(enemy.Health.IsDead,"actual combat death "+enemy.name);Capture("07-combat-fixture-"+enemy.name.Replace(" ","_"));
                int exp=rpg.Experience,level=rpg.Level;enemy.ResetEnemy();enemy.Health.ClearInvulnerability();enemy.Health.TakeDamage(10000);
                Require(rpg.Experience==exp&&rpg.Level==level,"stable EXP dedup "+enemy.name);
                Debug.Log("HOLLOW_14C_COMBAT_ACTOR_OK: "+enemy.name+" actual attack/basic/Wide/death and EXP dedup");
            }
            pop.enabled=true;yield return Wait(20);Require(pop.residents.Where(r=>targets.Contains(r.actor)).All(r=>r.defeated),"resident defeat state");
            Require(world.Session.Commit(region.Region.Resolve("ArchiveEntranceCheckpoint")),"combat checkpoint");int saved=rpg.Experience;
            Require(world.Session.Restart(),"combat restart");yield return null;Require(rpg.Experience==saved&&region.GetComponentsInChildren<EnemyBrain>(true).First(a=>a.GetComponent<ResidentPatrol>()==null).Health.IsDead,"defeat EXP restoration");
            // Noncurrent regional boundary clears production attack/path/projectile dependencies before unload.
            Place(new Vector3(12,-3.95f,163));world.Second.Region.Enter();Require(world.Session.Commit(world.Second.Region.Resolve("ReservoirCheckpoint")),"move checkpoint for defeated reload");
            foreach(var actor in region.GetComponentsInChildren<EnemyBrain>(true))actor.enabled=true;
            yield return Wait(120);
            Require(!MagicProjectile.HasOwnerInScene(region.gameObject.scene)&&region.Region.SafeToUnload,"no live projectile/engaged actor unload dependency");
            int count=world.LoadCount;yield return world.ReloadArchive();yield return Wait(10);
            Require(world.LoadCount==count+1&&world.Third.GetComponentInChildren<DungeonPopulation>().residents.Count(r=>r.defeated)>=2,"defeated residents retained across second actual reload");
            var dead=world.Third.GetComponentsInChildren<EnemyBrain>(true).Where(a=>a.GetComponent<ResidentPatrol>()==null).OrderBy(a=>a.transform.position.z).First();Require(dead.Health.IsDead&&rpg.Experience==saved,"authored defeat/EXP retained after reload");
            Debug.Log("HOLLOW_14C_C7_COMBAT_OK: production Wisp/CursedSpirit/ArcaneGuardian attacks/projectiles, hit/death, stable EXP/defeat");
        }
        static IEnumerator SharedCombat()
        {
            var hp=player.GetComponent<Health>();var rpg=player.GetComponent<PlayerRpg>();
            foreach(var region in new[]{world.First.GetComponent<WorldRegion>(),world.Second.GetComponent<WorldRegion>(),world.Third.Region})
            {
                var population=region.GetComponentInChildren<DungeonPopulation>();
                Place(region.transform.position+new Vector3(0,.05f,15));region.Enter();hp.ResetHealth();yield return Wait(10);
                foreach(var actor in Object.FindObjectsByType<EnemyBrain>(FindObjectsInactive.Include))
                {actor.enabled=false;var patrol=actor.GetComponent<ResidentPatrol>();if(patrol!=null)patrol.enabled=false;}
                population.enabled=false;
                var enemy=region.GetComponentsInChildren<EnemyBrain>(true).Where(a=>a.GetComponent<ResidentPatrol>()==null).OrderBy(a=>a.transform.position.z).First();
                enemy.ResetEnemy();enemy.enabled=true;Place(enemy.transform.position+Vector3.back*1.35f);hp.ResetHealth();yield return null;
                if(enemy.Kind!=EnemyKind.ArcaneWisp)
                {
                    for(int i=0;i<240&&enemy.State!=EnemyState.Windup;i++)yield return null;Require(enemy.State==EnemyState.Windup,"shared combat windup "+region.Id);
                    while(enemy.StateRemaining>.1f)yield return null;int health=hp.CurrentHP;
                    Require(player.GetComponent<ParrySystem>().TryParry(),"shared timed parry "+region.Id);yield return Wait(12);
                    Require(enemy.State==EnemyState.Staggered&&hp.CurrentHP==health,"shared timed parry response "+region.Id);
                }
                enemy.ResetEnemy();enemy.enabled=false;Place(enemy.transform.position+Vector3.back*1.35f);hp.ResetHealth();yield return null;
                int sequence=player.AttackSequence;Require(player.TryAttack(false),"combo opener "+region.Id);
                for(int step=0;step<2;step++)
                {
                    while(player.StrikeElapsed<player.ComboStep.bufferOpen+.02f)yield return null;Require(player.TryAttack(false),"combo buffer "+region.Id);
                    for(int i=0;i<120&&player.ComboStepIndex==step;i++)yield return null;Require(player.ComboStepIndex==step+1,"combo step "+region.Id);
                }
                while(player.State==CombatState.Attacking)yield return null;
                Require(player.AttackSequence==sequence+3&&enemy.Health.CurrentHP<enemy.Health.MaxHP,"real combo hits in "+region.Id);
                player.ResetCombat();Require(player.TryDodge(),"shared dodge "+region.Id);yield return Wait(50);
                foreach(string weapon in new[]{"weapon.iron-sword","weapon.rusty-sword"})
                {
                    player.ResetCombat();int slot=Enumerable.Range(0,rpg.Inventory.Capacity).Single(i=>rpg.Inventory[i].Item!=null&&rpg.Inventory[i].Item.Id==weapon);
                    Require(rpg.TryEquip(slot)&&rpg.EquippedWeapon.Id==weapon,"weapon switching "+region.Id);
                }
                enemy.ResetEnemy();enemy.enabled=true;Place(enemy.transform.position+Vector3.back*1.35f);hp.ResetHealth();yield return null;
                for(int i=0;i<25&&!enemy.Health.IsDead;i++){hp.ResetHealth();player.ResetCombat();player.TryAttack(true);yield return Wait(35);}
                Require(enemy.Health.IsDead,"combat death in actual three-region world "+region.Id);
                population.enabled=true;Debug.Log("HOLLOW_14C_SHARED_COMBAT_OK: "+region.Id+" combo/dodge/weapon-switch/death and melee timed parry where supported");
            }
            // Test patrol after translation and explicit boundary quiescence with a living resident.
            var archive=world.Third;var pop=archive.GetComponentInChildren<DungeonPopulation>();
            var resident=pop.residents.Last(r=>r.role=="CursedSpirit");Place(resident.position+Vector3.back*8);archive.Region.Enter();hp.ResetHealth();
            for(int i=0;i<240&&resident.actor==null;i++)yield return null;Require(resident.actor!=null,"translated patrol spawn");
            var patrolResident=resident.actor.GetComponent<ResidentPatrol>();var agent=resident.actor.GetComponent<NavMeshAgent>();
            Require(patrolResident.home==resident.position&&patrolResident.maximumZ==pop.arenaBoundary-1&&agent.isOnNavMesh,"patrol homes/bounds translated");
            resident.actor.enabled=false;resident.actor.ResetEnemy();patrolResident.enabled=true;var start=resident.actor.transform.position;float patrolTravel=0;
            for(int i=0;i<180;i++){yield return null;patrolTravel=Mathf.Max(patrolTravel,Vector3.Distance(start,resident.actor.transform.position));}
            Require(patrolTravel>.1f,"actual translated resident patrol excursion="+patrolTravel);resident.actor.enabled=true;
            Place(new Vector3(12,-5,177));world.Second.Region.Enter();yield return Wait(120);
            Require(resident.actor.State==EnemyState.Idle&&agent.isStopped&&!agent.hasPath&&!MagicProjectile.HasOwnerInScene(archive.gameObject.scene),"noncurrent Archive boundary stops patrol/attack/projectiles");
            Debug.Log("HOLLOW_14C_BOUNDARY_PATROL_OK: translated resident patrol moves, noncurrent region quiesces without orphan projectile");
        }
    }
}

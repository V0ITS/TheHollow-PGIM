using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using TheHollowBelow.Stage;
using TheHollowBelow.UI;
using TheHollowBelow.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static partial class FiveRegionChecks
    {
        const string Flag="Hollow.FiveRegions14E",Mode="Hollow.FiveRegions14E.Mode";
        static int frame;static double deadline;static bool failed,tracing;
        static FiveRegionWorld world;static Gamepad pad;
        static readonly Stack<IEnumerator> routines=new Stack<IEnumerator>();
        static readonly List<string> trace=new List<string>(),assertions=new List<string>();
        static readonly List<float> frameTimes=new List<float>();static double lastFrame;
        static string Evidence {get{var a=Environment.GetCommandLineArgs();int i=Array.IndexOf(a,"-hollowRun");return (a.Contains("-hollow15F")?"Docs/Evidence/Phase15F/":a.Contains("-hollow15E")?"Docs/Evidence/Phase15E/":a.Contains("-hollow15D2")?"Docs/Evidence/Phase15D2/":a.Contains("-hollow15D1")?"Docs/Evidence/Phase15D1/":a.Contains("-hollow15D")?"Docs/Evidence/Phase15D/":a.Contains("-hollow14F")?"Docs/Evidence/Phase14F/":"Docs/Evidence/Phase14E/")+(i>=0?a[i+1]:"interactive");}}
        public static void Run()=>Begin("full");
        public static void RunLifecycle()=>Begin("lifecycle");
        public static void RunPolish()=>Begin("polish");
        public static void RunAudio()=>Begin("audio");
        public static void RunCombatAudio()=>Begin("combat-audio");
        public static void RunNarrative()=>Begin("narrative");
        public static void RunPresentation()=>Begin("presentation");
        static void Begin(string mode){EditorSceneManager.OpenScene(FiveRegionSetup.Bootstrap);SessionState.SetString(Mode,mode);SessionState.SetBool(Flag,true);Attach();EditorApplication.EnterPlaymode();}
        [InitializeOnLoadMethod] static void Attach()
        {
            if(!SessionState.GetBool(Flag,false))return;deadline=EditorApplication.timeSinceStartup+1800;
            EditorApplication.playModeStateChanged-=State;EditorApplication.playModeStateChanged+=State;
            EditorApplication.update-=Watch;EditorApplication.update+=Watch;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;
        }
        static void Log(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)failed=true;}
        static void Watch(){if(failed||EditorApplication.timeSinceStartup>deadline)Finish(false);}
        static void State(PlayModeStateChange state)
        {
            if(state!=PlayModeStateChange.EnteredPlayMode)return;failed=false;frame=-1;routines.Clear();routines.Push(Dispatch());Time.captureDeltaTime=1f/60;
            InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;pad=InputSystem.AddDevice<Gamepad>();
            var loop=PlayerLoop.GetCurrentPlayerLoop();for(int i=0;i<loop.subSystemList.Length;i++)if(loop.subSystemList[i].type==typeof(UnityEngine.PlayerLoop.Update))
            {var list=loop.subSystemList[i].subSystemList.ToList();list.Add(new PlayerLoopSystem{type=typeof(FiveRegionChecks),updateDelegate=Advance});loop.subSystemList[i].subSystemList=list.ToArray();}PlayerLoop.SetPlayerLoop(loop);
        }
        static IEnumerator Dispatch()
        {
            for(int i=0;i<3600;i++){world=Object.FindAnyObjectByType<FiveRegionWorld>();if(world!=null&&world.Ready)break;yield return null;}
            Require(world!=null&&world.Ready,"initialization timeout");world.player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad",pad);yield return Wait(10);
            yield return Initialization();
            if(SessionState.GetString(Mode," ")=="visual19"){yield return Visual19Tests();Metrics();yield break;}
            if(SessionState.GetString(Mode,"")=="presentation"){yield return PresentationTests();Metrics();yield break;}
            if(SessionState.GetString(Mode,"")=="narrative"){yield return NarrativeTests();Metrics();yield break;}
            if(SessionState.GetString(Mode,"")=="combat-audio"){yield return CombatAudioTests();Metrics();yield break;}
            if(SessionState.GetString(Mode,"")=="audio"){yield return AudioTests();Metrics();yield break;}
            if(SessionState.GetString(Mode,"")=="polish"){yield return PolishTests();Metrics();yield break;}
            if(SessionState.GetString(Mode,"")=="journey"){yield return Journey();Metrics();yield break;}
            if(SessionState.GetString(Mode,"")=="full"){yield return WorldTests();yield return BossTests();}
            yield return LifecycleTests();Metrics();
        }
        static void Advance()
        {
            if(!SessionState.GetBool(Flag,false)||frame==Time.frameCount)return;frame=Time.frameCount;
            double now=Time.realtimeSinceStartupAsDouble;if(lastFrame>0)frameTimes.Add((float)((now-lastFrame)*1000));lastFrame=now;
            if(SessionState.GetString(Mode,"")=="combat-audio"&&world!=null&&world.Ready)SampleCombatAudio();
            try{InputSystem.Update();if(SessionState.GetString(Mode,"")=="journey")JourneySample();while(routines.Count>0){var current=routines.Peek();if(!current.MoveNext()){routines.Pop();continue;}if(current.Current is IEnumerator nested){routines.Push(nested);continue;}break;}if(routines.Count==0)Finish(!failed);}catch(Exception e){Debug.LogException(e);Finish(false);}
        }
        static void Finish(bool ok)
        {
            if(!SessionState.GetBool(Flag,false))return;SessionState.SetBool(Flag,false);Time.timeScale=1;Directory.CreateDirectory(Evidence);
            File.WriteAllLines(Evidence+"/continuous-traversal.tsv",trace);File.WriteAllLines(Evidence+"/assertions.txt",assertions);
            if(SessionState.GetString(Mode,"")=="visual19"){Debug.Log(ok?"HOLLOW_19_VISUAL_CHECKS_OK":"HOLLOW_19_VISUAL_CHECKS_FAILED");EditorApplication.Exit(ok?0:1);return;}
            if(SessionState.GetString(Mode,"")=="presentation"){Debug.Log(ok?"HOLLOW_15F_FOCUSED_OK":"HOLLOW_15F_FOCUSED_FAILED");EditorApplication.Exit(ok?0:1);return;}
            if(SessionState.GetString(Mode,"")=="narrative"){Debug.Log(ok?"HOLLOW_15E_FOCUSED_OK":"HOLLOW_15E_FOCUSED_FAILED");EditorApplication.Exit(ok?0:1);return;}
            if(SessionState.GetString(Mode,"")=="combat-audio"){Debug.Log(ok?"HOLLOW_15D2_FOCUSED_OK":"HOLLOW_15D2_FOCUSED_FAILED");EditorApplication.Exit(ok?0:1);return;}
            if(SessionState.GetString(Mode,"")=="audio"){Debug.Log(ok?"HOLLOW_15D1_AUDIO_OK":"HOLLOW_15D1_AUDIO_FAILED");EditorApplication.Exit(ok?0:1);return;}
            if(SessionState.GetString(Mode,"")=="polish"){Debug.Log(ok?"HOLLOW_15D_FOCUSED_OK":"HOLLOW_15D_FOCUSED_FAILED");EditorApplication.Exit(ok?0:1);return;}
            if(SessionState.GetString(Mode,"")=="journey"){SaveJourney();Debug.Log(ok?"HOLLOW_14F_JOURNEY_OK":"HOLLOW_14F_JOURNEY_FAILED");EditorApplication.Exit(ok?0:1);return;}
            Debug.Log(ok?"HOLLOW_14E_"+(SessionState.GetString(Mode,"")=="full"?"RUNTIME_GATES":"LIFECYCLE")+"_OK":"HOLLOW_14E_FIVE_REGIONS_FAILED");EditorApplication.Exit(ok?0:1);
        }
        static IEnumerator Wait(int count){for(int i=0;i<count;i++)yield return null;}
        static void Require(bool ok,string why){if(!ok)throw new Exception("FIVE14E: "+why);}
        static void Pass(string name){assertions.Add(name);Debug.Log("HOLLOW_14E_SCENARIO_OK "+name);}
        static T Field<T>(object obj,string name)=>(T)obj.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(obj);
        static void Place(Vector3 p){Require(!tracing,"fixture placement forbidden in traversal");var body=world.player.GetComponent<CharacterController>();body.enabled=false;world.player.transform.SetPositionAndRotation(p,Quaternion.identity);body.enabled=true;world.player.ResetCombat();Physics.SyncTransforms();world.gameplayCamera.GetComponent<IsometricCameraFollow>().SnapToTarget();}
        static Vector3 Local(float x,float z)=>FiveRegionSetup.HeartOffset+new Vector3(x,.05f,z);
        static void Ownership()
        {
            Require(Object.FindObjectsByType<PlayerCombat>(FindObjectsInactive.Include).Length==1&&Object.FindObjectsByType<Camera>().Length==1&&Object.FindObjectsByType<AudioListener>().Length==1&&Object.FindObjectsByType<PlayerInput>().Length==1&&Object.FindObjectsByType<Stage01HUD>().Length==1&&Object.FindObjectsByType<WorldSession>().Length==1,"one authoritative owner set");
            Require(Field<MonoBehaviour>(world.hud,"stage")==world.Session.Current.Status as MonoBehaviour,"current HUD status");
            Require(Field<StageInteractable[]>(world.player.GetComponent<StageInteraction>(),"targets").SequenceEqual(world.Session.Current.GetComponentsInChildren<StageInteractable>(true)),"current interaction targets");
            Require(UnityEngine.SceneManagement.SceneManager.sceneCount==6,"bootstrap plus five resident scenes");
        }
        static void Metrics()
        {
            Directory.CreateDirectory(Evidence);var ordered=frameTimes.OrderBy(v=>v).ToArray();
            var lights=Object.FindObjectsByType<Light>();var renderers=Object.FindObjectsByType<Renderer>();
            File.WriteAllLines(Evidence+"/editor-metrics.txt",new[]{"Editor only; fixed simulation delta 1/60; wall-clock frame intervals; not Windows build FPS",
                "loadMilliseconds="+string.Join(",",world.LoadMilliseconds),"allocatedAfterLoad="+string.Join(",",world.AllocatedAfterLoad),
                "wallFrameCount="+ordered.Length,"wallFrameMedianMs="+ordered[ordered.Length/2],"wallFrameP95Ms="+ordered[(int)(ordered.Length*.95f)],
                "allocatedBytes="+UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong(),"reservedBytes="+UnityEngine.Profiling.Profiler.GetTotalReservedMemoryLong(),
                "renderers="+renderers.Length,"enabledRenderers="+renderers.Count(r=>r.enabled),"lights="+lights.Length,"shadowLights="+lights.Count(l=>l.shadows!=LightShadows.None),
                "enemyBrains="+Object.FindObjectsByType<TheHollowBelow.Enemies.EnemyBrain>().Length,"bosses="+Object.FindObjectsByType<TheHollowBelow.Enemies.LastWarden>().Length,
                "hudAuthorities="+Object.FindObjectsByType<Stage01HUD>().Length,"sessions="+Object.FindObjectsByType<WorldSession>().Length});
        }
    }
}

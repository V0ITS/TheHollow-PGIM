using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
    public static partial class FourRegionChecks
    {
        const string Flag="Hollow.FourRegions14D",Mode="Hollow.FourRegions14D.Mode";
        static IEnumerator routine;static int frame;static double deadline;static bool failed;
        static FourRegionWorld world;
        static Gamepad pad;static readonly Stack<IEnumerator> routines=new Stack<IEnumerator>();
        static string Evidence {get{var args=Environment.GetCommandLineArgs();int at=Array.IndexOf(args,"-hollowRun");return (args.Contains("-hollow15D")?"Docs/Evidence/Phase15D/":args.Contains("-hollow14E")?"Docs/Evidence/Phase14E/":"Docs/Evidence/Phase14D/")+(at>=0?args[at+1]:"interactive");}}
        public static void RunContracts()
        {
            var go=new GameObject("14D contract");go.SetActive(false);var coordinator=go.AddComponent<FourRegionWorld>();
            bool rejected=false;try{coordinator.ValidateReferences();}catch(InvalidOperationException){rejected=true;}
            Require(rejected,"missing ownership rejected");Require(coordinator.LoadMilliseconds.Length==4&&coordinator.AllocatedAfterLoad.Length==4,"four metrics slots");
            var links=go.AddComponent<SanctumNavigationLinks>();Require(links.archiveStart==new Vector3(12,-6,286)&&links.sanctumEnd==FourRegionSetup.SanctumOffset,"portal/link arithmetic");
            Object.DestroyImmediate(go);FourRegionSetup.ValidateOutputContract();
            if(File.Exists(FourRegionSetup.Bootstrap))
            {
                var files=Directory.GetFiles(FourRegionWorld.Folder,"*",SearchOption.AllDirectories);var bytes=files.Select(File.ReadAllBytes).ToArray();
                FourRegionSetup.Generate();
                Require(files.SequenceEqual(Directory.GetFiles(FourRegionWorld.Folder,"*",SearchOption.AllDirectories)),"rerun file census");
                for(int i=0;i<files.Length;i++)Require(bytes[i].SequenceEqual(File.ReadAllBytes(files[i])),"read-only rerun bytes "+files[i]);
                Debug.Log("HOLLOW_14D_GENERATOR_NO_WRITE_OK");
            }
            Debug.Log("HOLLOW_14D_CONTRACTS_OK");
        }
        public static void Run()=>Begin("full");
        public static void RunWorld()=>Begin("world");
        public static void RunLifecycle()=>FourRegionLifecycleChecks.Run();
        public static void RunBoss()=>Begin("boss");
        public static void RunTimeline()=>Begin("timeline");
        static void Begin(string mode)
        {EditorSceneManager.OpenScene(FourRegionSetup.Bootstrap);SessionState.SetString(Mode,mode);SessionState.SetBool(Flag,true);Attach();EditorApplication.EnterPlaymode();}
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
            if(state!=PlayModeStateChange.EnteredPlayMode)return;failed=false;frame=-1;routine=Dispatch();routines.Clear();routines.Push(routine);Time.captureDeltaTime=1f/60;
            InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;pad=InputSystem.AddDevice<Gamepad>();
            var loop=PlayerLoop.GetCurrentPlayerLoop();
            for(int i=0;i<loop.subSystemList.Length;i++)if(loop.subSystemList[i].type==typeof(UnityEngine.PlayerLoop.Update))
            {var list=loop.subSystemList[i].subSystemList.ToList();list.Add(new PlayerLoopSystem{type=typeof(FourRegionChecks),updateDelegate=Advance});loop.subSystemList[i].subSystemList=list.ToArray();}
            PlayerLoop.SetPlayerLoop(loop);
        }
        static IEnumerator Dispatch()
        {
            for(int i=0;i<3600;i++){world=Object.FindAnyObjectByType<FourRegionWorld>();if(world!=null&&world.Ready)break;yield return null;}
            Require(world!=null&&world.Ready,"four-region initialization timeout");
            world.player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad",pad);yield return Wait(10);
            string mode=SessionState.GetString(Mode,"");
            if(mode=="world"||mode=="full")yield return WorldTests();
            if(mode=="boss"||mode=="full")yield return BossTests();
            if(mode=="timeline"||mode=="full")yield return TimelineTests();
            Require(mode=="world"||mode=="boss"||mode=="timeline"||mode=="full","known executed mode");
        }
        static void Advance(){if(!SessionState.GetBool(Flag,false)||frame==Time.frameCount)return;frame=Time.frameCount;try{InputSystem.Update();while(routines.Count>0){var current=routines.Peek();if(!current.MoveNext()){routines.Pop();continue;}if(current.Current is IEnumerator nested){routines.Push(nested);continue;}break;}if(routines.Count==0)Finish(!failed);}catch(Exception e){Debug.LogException(e);Finish(false);}}
        static void Finish(bool ok){if(!SessionState.GetBool(Flag,false))return;SessionState.SetBool(Flag,false);Time.timeScale=1;Directory.CreateDirectory(Evidence);File.WriteAllLines(Evidence+"/continuous-traversal.tsv",trace);string mode=SessionState.GetString(Mode,"");Debug.Log(ok?"HOLLOW_14D_"+(mode=="full"?"RUNTIME_GATES":mode.ToUpperInvariant())+"_OK":"HOLLOW_14D_FOUR_REGIONS_FAILED");EditorApplication.Exit(ok?0:1);}
        static IEnumerator Wait(int count){for(int i=0;i<count;i++)yield return null;}
        static void Require(bool ok,string why){if(!ok)throw new Exception("FOUR14D: "+why);}
    }
}

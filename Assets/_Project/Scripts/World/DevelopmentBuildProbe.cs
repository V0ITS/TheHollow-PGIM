#if DEVELOPMENT_BUILD && !UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using TheHollowBelow.Player;
using TheHollowBelow.UI;
using Unity.Profiling;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace TheHollowBelow.World
{
    // Opt-in, development-player-only observer. No gameplay fixture or authority mutations.
    public sealed partial class DevelopmentBuildProbe : MonoBehaviour
    {
        [Serializable] class Summary
        {
            public string unity,platform,gpu,graphicsAPI,cpu,quality,region,inputDevices,company,product;
            public int width,height,systemMemoryMB,vSync,targetFrameRate,scenes,players,cameras,listeners,inputs,huds,sessions,errors,unsupportedShaders,missingScripts,audioSources,peakPlaying;
            public bool development,ready,focused;public float[] initialLoadMs;
            public double seconds,averageFPS,medianMs,p95Ms,p99Ms,maxMs,worldReadySeconds;public int frames,gc0,gc1,gc2;public long managedStart,managedEnd,workingSetStart,workingSetEnd,privateStart,privateEnd;
        }
        readonly List<ProfilerRecorder> recorders=new List<ProfilerRecorder>();readonly List<string> names=new List<string>();
        readonly List<string> units=new List<string>();int errors;string output;bool finished;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Install()
        {
            var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,"-hollowQAOutput");
            if(i<0)return;if(i+1>=args.Length)throw new ArgumentException("Missing QA output path");
            var probe=new GameObject("Development QA observer").AddComponent<DevelopmentBuildProbe>();probe.output=Path.GetFullPath(args[i+1]);
            DontDestroyOnLoad(probe.gameObject);
        }
        void OnEnable()=>Application.logMessageReceived+=Log;
        void Log(string message,string stack,LogType type){if(type==LogType.Exception||type==LogType.Error||type==LogType.Assert)errors++;}
        void OnDisable(){Application.logMessageReceived-=Log;foreach(var r in recorders)r.Dispose();recorders.Clear();}
        IEnumerator Start()
        {
            bool foundation=Environment.GetCommandLineArgs().Contains("-hollowFoundation");
            if(foundation)
            {
                // Explicit QA process only: avoid OS foreground arbitration; record focus per frame.
                Application.runInBackground=true;
                InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
            }
            Directory.CreateDirectory(output);double timeout=Time.realtimeSinceStartupAsDouble+60;FiveRegionWorld world=null;
            while(Time.realtimeSinceStartupAsDouble<timeout){if(foundation){var menu=Object.FindAnyObjectByType<MainMenuPresentation>();if(menu!=null&&!menu.Loading)menu.StartGame();}world=Object.FindAnyObjectByType<FiveRegionWorld>();if(world!=null&&world.Ready)break;yield return null;}
            if(world==null||!world.Ready){Debug.LogError("HOLLOW_16_STARTUP_TIMEOUT");Application.Quit(2);yield break;}
            double readyAt=Time.realtimeSinceStartupAsDouble;
            var input=world.player.GetComponent<PlayerInput>();
            if(input.actions==null||!input.actions.FindAction("Gameplay/Move",true).enabled)Debug.LogError("QA input action unavailable");
            var handles=new List<ProfilerRecorderHandle>();ProfilerRecorderHandle.GetAvailable(handles);var desc=handles.Select(ProfilerRecorderHandle.GetDescription).ToArray();
            File.WriteAllLines(Path.Combine(output,"available-counters.tsv"),new[]{"category\tname\tunit"}.Concat(desc.Select(d=>d.Category.Name+"\t"+d.Name+"\t"+d.UnitType)));
            foreach(string name in new[]{"Main Thread","Render Thread","CPU Render Thread Frame Time","GC Allocated In Frame","Total Used Memory","Total Reserved Memory","Audio Used Memory","Draw Calls Count","Batches Count","Triangles Count","AnimationClipPlayable.EvaluateClip","AudioManager.Update","DSP CPU","GPU Frame Time","Gfx.WaitForPresentOnGfxThread","Gfx.WaitForRenderThread","WaitForTargetFPS","Physics.Simulate","PreUpdate.AIUpdate","PreLateUpdate.AIUpdatePostScript","BehaviourUpdate","LateBehaviourUpdate","ParticleSystem.Update","GC.Collect"})
            {
                int at=Array.FindIndex(desc,d=>d.Name==name);if(at<0)continue;var d=desc[at];var r=ProfilerRecorder.StartNew(d.Category,d.Name,1);
                if(!r.Valid){r.Dispose();continue;}recorders.Add(r);names.Add(name);units.Add(d.UnitType.ToString());
            }
            yield return new WaitForSecondsRealtime(10);
            var args=Environment.GetCommandLineArgs();bool journey=Array.IndexOf(args,"-hollowJourney")>=0;
            int durationAt=Array.IndexOf(args,"-hollowSeconds");double requested=durationAt>=0?double.Parse(args[durationAt+1],CultureInfo.InvariantCulture):30;
            requested=Math.Max(30,Math.Min(requested,300));
            const int capacity=180000;var times=new double[capacity];var values=new long[capacity,recorders.Count];var sampled=new bool[capacity,recorders.Count];
            var positions=new Vector3[capacity];var regions=new string[capacity];var segments=new string[capacity];var collections=new int[capacity];var voices=new int[capacity];var focus=new bool[capacity];var states=new int[capacity];
            var sources=world.hud.GetComponents<AudioSource>();int peak=0,count=0;bool focused=true;
            var process=System.Diagnostics.Process.GetCurrentProcess();process.Refresh();long ws=process.WorkingSet64,priv=process.PrivateMemorySize64,managed=GC.GetTotalMemory(false);
            int gc0=GC.CollectionCount(0),gc1=GC.CollectionCount(1),gc2=GC.CollectionCount(2);
            double start=Time.realtimeSinceStartupAsDouble,previous=start;
            if(foundation)StartCoroutine(DriveFoundation(world));
            else if(journey)StartCoroutine(DriveJourney(world));
            while((foundation?!foundationDone:journey?!journeyDone:Time.realtimeSinceStartupAsDouble-start<requested)&&count<capacity&&Time.realtimeSinceStartupAsDouble-start<1200)
            {
                yield return null;double now=Time.realtimeSinceStartupAsDouble;times[count]=(now-previous)*1000;previous=now;focused&=Application.isFocused;
                for(int c=0;c<recorders.Count;c++){sampled[count,c]=recorders[c].Count>0;values[count,c]=recorders[c].LastValue;}
                if(count%120==0)sources=world.hud.GetComponents<AudioSource>();
                int playing=0;foreach(var source in sources)if(source.isPlaying)playing++;peak=Math.Max(peak,playing);
                positions[count]=world.player.transform.position;regions[count]=world.Session.Current.Id;segments[count]=foundation?foundationSegment:journey?journeySegment:"idle";collections[count]=GC.CollectionCount(0);voices[count]=playing;focus[count]=Application.isFocused;states[count]=(int)world.player.State;count++;
            }
            double duration=previous-start;process.Refresh();long endManaged=GC.GetTotalMemory(false),endWs=process.WorkingSet64,endPriv=process.PrivateMemorySize64;
            int delta0=GC.CollectionCount(0)-gc0,delta1=GC.CollectionCount(1)-gc1,delta2=GC.CollectionCount(2)-gc2;
            var ordered=times.Take(count).OrderBy(t=>t).ToArray();int unsupported=0,missing=0;
            foreach(var renderer in Object.FindObjectsByType<Renderer>())foreach(var material in renderer.sharedMaterials)if(material!=null&&(material.shader==null||!material.shader.isSupported))unsupported++;
            foreach(var transform in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include))missing+=transform.GetComponents<Component>().Count(c=>c==null);
            var summary=new Summary{unity=Application.unityVersion,platform=Application.platform.ToString(),gpu=SystemInfo.graphicsDeviceName,graphicsAPI=SystemInfo.graphicsDeviceType.ToString(),cpu=SystemInfo.processorType,systemMemoryMB=SystemInfo.systemMemorySize,quality=QualitySettings.names[QualitySettings.GetQualityLevel()],region=world.Session.Current.Id,inputDevices=string.Join(";",InputSystem.devices.Select(d=>d.layout+":"+d.displayName)),company=Application.companyName,product=Application.productName,width=Screen.width,height=Screen.height,vSync=QualitySettings.vSyncCount,targetFrameRate=Application.targetFrameRate,scenes=SceneManager.sceneCount,players=Object.FindObjectsByType<PlayerCombat>(FindObjectsInactive.Include).Length,cameras=Object.FindObjectsByType<Camera>().Length,listeners=Object.FindObjectsByType<AudioListener>().Length,inputs=Object.FindObjectsByType<PlayerInput>().Length,huds=Object.FindObjectsByType<Stage01HUD>().Length,sessions=Object.FindObjectsByType<WorldSession>().Length,errors=errors,unsupportedShaders=unsupported,missingScripts=missing,audioSources=sources.Length,peakPlaying=peak,development=Debug.isDebugBuild,ready=world.Ready,focused=focused,initialLoadMs=world.LoadMilliseconds,seconds=duration,averageFPS=count/duration,medianMs=ordered[count/2],p95Ms=ordered[(int)(count*.95)],p99Ms=ordered[(int)(count*.99)],maxMs=ordered[count-1],frames=count,gc0=delta0,gc1=delta1,gc2=delta2,managedStart=managed,managedEnd=endManaged,workingSetStart=ws,workingSetEnd=endWs,privateStart=priv,privateEnd=endPriv};
            File.WriteAllText(Path.Combine(output,"runtime-summary.json"),JsonUtility.ToJson(summary,true));
            summary.worldReadySeconds=readyAt;File.WriteAllText(Path.Combine(output,"runtime-summary.json"),JsonUtility.ToJson(summary,true));
            using(var file=new StreamWriter(Path.Combine(output,"frames.tsv")))
            {
                file.WriteLine("frame\twallMs\t"+string.Join("\t",names));
                for(int i=0;i<count;i++){file.Write(i+"\t"+times[i].ToString("R",CultureInfo.InvariantCulture));for(int c=0;c<names.Count;c++)file.Write("\t"+(sampled[i,c]?values[i,c].ToString():"NA"));file.WriteLine();}
            }
            File.WriteAllLines(Path.Combine(output,"counter-units.tsv"),names.Select((n,i)=>n+"\t"+units[i]));
            using(var file=new StreamWriter(Path.Combine(output,"runtime-trace.tsv")))
            {
                file.WriteLine("frame\tsegment\tregion\tx\ty\tz\tgc0\tvoices\tfocused\tcombatState");
                for(int i=0;i<count;i++)file.WriteLine(string.Join("\t",i,segments[i],regions[i],positions[i].x.ToString("R",CultureInfo.InvariantCulture),positions[i].y.ToString("R",CultureInfo.InvariantCulture),positions[i].z.ToString("R",CultureInfo.InvariantCulture),collections[i],voices[i],focus[i],states[i]));
            }
            if(journey)File.WriteAllLines(Path.Combine(output,"journey-assertions.txt"),journeyAssertions);
            yield return new WaitForEndOfFrame();var texture=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(output,"runtime-smoke.png"),texture.EncodeToPNG());Object.Destroy(texture);
            bool ok=errors==0&&(!foundation||foundationDone)&&(!journey||journeyDone&&journeyPassed)&&summary.scenes==6&&summary.players==1&&summary.cameras==1&&summary.listeners==1&&summary.inputs==1&&summary.huds==1&&summary.sessions==1&&unsupported==0&&missing==0;
            finished=true;Debug.Log(ok?"HOLLOW_16_RUNTIME_SMOKE_OK":"HOLLOW_16_RUNTIME_SMOKE_FAILED");Application.Quit(ok?0:3);
        }
        void Update(){if(!finished&&Time.realtimeSinceStartup>1300){Debug.LogError("HOLLOW_16_QA_TIMEOUT");Application.Quit(4);}}
    }
}
#endif

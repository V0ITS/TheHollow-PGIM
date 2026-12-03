using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheHollowBelow.Memory;
using UnityEditor;
using UnityEngine;
using Unity.Profiling;
using Unity.Profiling.LowLevel.Unsafe;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static partial class FiveRegionChecks
    {
        static string presentationSink;
        static IEnumerator PresentationTests()
        {
            Directory.CreateDirectory(Evidence);
            var memory=world.player.GetComponent<PlayerMemory>();var hud=world.hud;
            var definitions=AssetDatabase.FindAssets("t:MemoryEchoDefinition",new[]{"Assets/_Project/ScriptableObjects/Memories"}).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<MemoryEchoDefinition>).ToArray();
            Require(hud.JournalText=="No memories recovered yet.","15F empty Journal");
            memory.RestoreSession(definitions);SelectNarrative(definitions[0]);
            string first=hud.JournalText;Require(ReferenceEquals(first,hud.JournalText)&&first.Contains(definitions[0].Reflection),"15F cached content/identity");
            SelectNarrative(definitions[1]);Require(hud.JournalText.Contains(definitions[1].Lore)&&!ReferenceEquals(first,hud.JournalText),"15F entry invalidation");
            memory.RestoreSession(Array.Empty<MemoryEchoDefinition>());Require(hud.JournalText=="No memories recovered yet.","15F removal invalidation");
            memory.RestoreSession(definitions);SelectNarrative(definitions[0]);Require(hud.JournalText==first,"15F restoration content");
            Pass("15F-01-cache-entry-empty-restore-identity");
            var echo=definitions[0];
            Func<string> uncached=()=>echo.DisplayName+"\n"+echo.Category+" Echo | "+echo.Source+"\n\n"+echo.Description+"\n\n"+echo.Lore+(string.IsNullOrWhiteSpace(echo.Reflection)?"":"\n\nEthan's reflection\n"+echo.Reflection)+(string.IsNullOrWhiteSpace(echo.AbilityUnlockId)?"":"\n\nUnlocked: "+echo.AbilityUnlockId);
            Require(uncached()==hud.JournalText,"15F identical benchmark payload");
            long start=GC.GetAllocatedBytesForCurrentThread();var calibration=new byte[65536];GC.KeepAlive(calibration);long calibrated=GC.GetAllocatedBytesForCurrentThread()-start;
            var bench=new List<string>{"round\tvariant\treads\telapsedTicks\tallocatedBytes\tallocationCalibrationBytes","# StopwatchFrequency="+System.Diagnostics.Stopwatch.Frequency};
            for(int round=0;round<6;round++)for(int order=0;order<2;order++)
            {
                bool cached=(round+order)%2==0;Func<string> get=cached?(()=>hud.JournalText):uncached;
                for(int i=0;i<100;i++)presentationSink=get();
                var watch=new System.Diagnostics.Stopwatch();long before=GC.GetAllocatedBytesForCurrentThread();watch.Start();
                for(int i=0;i<10000;i++)presentationSink=get();watch.Stop();long bytes=GC.GetAllocatedBytesForCurrentThread()-before;
                bench.Add(round+"\t"+(cached?"cached":"uncached-identical15E")+"\t10000\t"+watch.ElapsedTicks+"\t"+bytes+"\t"+calibrated);
            }
            File.WriteAllLines(Evidence+"/journal-benchmark.tsv",bench);Pass("15F-02-controlled-identical-text-benchmark");
            memory.RestoreSession(Array.Empty<MemoryEchoDefinition>());SelectEmptyJournal();
            yield return PresentationCounters();
            // Existing actual-play assertions cover defeat, rollback, committed restore, region rebind,
            // optional pickup, deduplication and both endings against the new cached getter.
            yield return NarrativeTests();Pass("15F-03-cache-context-gameplay-rollback-endings");
        }
        static void SelectEmptyJournal()=>typeof(TheHollowBelow.UI.Stage01HUD).GetField("selectedEcho",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(world.hud,0);
        static IEnumerator PresentationCounters()
        {
            var handles=new List<ProfilerRecorderHandle>();ProfilerRecorderHandle.GetAvailable(handles);
            var descriptions=handles.Select(ProfilerRecorderHandle.GetDescription).ToArray();
            File.WriteAllLines(Evidence+"/available-counters.tsv",new[]{"category\tname\tunit"}.Concat(descriptions.Select(d=>d.Category.Name+"\t"+d.Name+"\t"+d.UnitType)));
            string[] wanted={"Main Thread","Render Thread","GC Allocated In Frame","Total Used Memory","Total Reserved Memory","Audio Used Memory","DSP CPU","Total Audio CPU","Playing Audio Sources","Draw Calls Count","Batches Count","Triangles Count","Animation.Update","Animator.Update"};
            var recorders=new List<ProfilerRecorder>();var names=new List<string>();var units=new List<string>();
            try
            {
                foreach(string name in wanted)
                {
                    int at=Array.FindIndex(descriptions,d=>d.Name==name);if(at<0)continue;
                    var d=descriptions[at];var recorder=ProfilerRecorder.StartNew(d.Category,d.Name,1);
                    if(!recorder.Valid){recorder.Dispose();continue;}recorders.Add(recorder);names.Add(name);units.Add(d.UnitType.ToString());
                }
                File.WriteAllLines(Evidence+"/counter-coverage.txt",wanted.Select(n=>n+"="+(names.Contains(n)?"AVAILABLE":"UNAVAILABLE")));
                var sources=world.hud.GetComponents<AudioSource>();var clips=Resources.FindObjectsOfTypeAll<AudioClip>();
                var metrics=new List<string>{"Editor only; fixed 1/60 simulation; same position/state repeated windows; no Windows FPS or causal attribution.","clipCount="+clips.Length,"clipRuntimeBytes="+clips.Sum(c=>UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(c)),"audioSources="+sources.Length,"animators="+Object.FindObjectsByType<Animator>().Length,"legacyAnimations="+Object.FindObjectsByType<Animation>().Length};
                int peak=0;
                // Same world, camera and idle input; warm-up then two equal windows. Preallocated sample
                // buffers avoid per-frame TSV/string allocations. Counter scope can include Editor overhead.
                for(int window=0;window<2;window++)
                {
                    yield return Wait(60);var values=new long[120,recorders.Count];var valid=new bool[120,recorders.Count];var times=new double[120];
                    double previous=Time.realtimeSinceStartupAsDouble;
                    for(int sample=0;sample<120;sample++)
                    {
                        yield return null;double now=Time.realtimeSinceStartupAsDouble;times[sample]=(now-previous)*1000;previous=now;
                        int playing=0;foreach(var s in sources)if(s.isPlaying)playing++;peak=Math.Max(peak,playing);
                        for(int c=0;c<recorders.Count;c++){valid[sample,c]=recorders[c].Count>0;values[sample,c]=recorders[c].LastValue;}
                    }
                    var rows=new List<string>{"sample\tcounter\tunit\tvalue\thasSample"};
                    for(int sample=0;sample<120;sample++)for(int c=0;c<recorders.Count;c++)rows.Add(sample+"\t"+names[c]+"\t"+units[c]+"\t"+values[sample,c]+"\t"+valid[sample,c]);
                    File.WriteAllLines(Evidence+"/idle-window-"+window+".tsv",rows);Array.Sort(times);
                    metrics.Add("window"+window+"MedianMs="+times[60]);metrics.Add("window"+window+"P95Ms="+times[114]);
                }
                metrics.Add("idlePeakPlaying="+peak);metrics.Add("allocationCaveat=GC API requires nonzero calibration; recorder includes harness/Editor, not isolated UI allocations. Unavailable/unsampled DSP or animation counters are not zero cost.");
                File.WriteAllLines(Evidence+"/presentation-metrics.txt",metrics);
                Require(sources.Length<=10,"15F bounded audio");Ownership();Pass("15F-04-counter-availability-repeat-windows-authority");
            }
            finally{foreach(var recorder in recorders)recorder.Dispose();}
        }
    }
}

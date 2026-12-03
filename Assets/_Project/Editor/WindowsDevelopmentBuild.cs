using System;
using System.IO;
using System.Linq;
using TheHollowBelow.World;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace TheHollowBelow.Editor
{
    public static class WindowsDevelopmentBuild
    {
        const string Evidence="Docs/Evidence/Phase16";
        public static readonly string[] Scenes={"Assets/_Project/World14E/FiveRegions.unity",FirstConnectionWorld.FirstPath,ThreeRegionWorld.SecondPath,FourRegionWorld.ThirdPath,FiveRegionWorld.FourthPath,FiveRegionWorld.FifthPath};
        static string Label {get{var a=Environment.GetCommandLineArgs();int i=Array.IndexOf(a,"-hollowBuildLabel");return i>=0?a[i+1]:"interactive";}}
        [Serializable] class Audit
        {
            public string unity,activeTarget,backend,company,product,pipeline,quality,graphicsAPIs;
            public bool platformSupported,autoGraphics,development,scriptDebugging,autoconnectProfiler;
            public string[] scenes,originalEnabledScenes,dependencies;public int width,height;public string fullscreen;
        }
        [Serializable] class Result {public string result,platform,options,output;public int errors,warnings;public long bytes;public double seconds;}
        public static void Build()
        {
            try
            {
                Directory.CreateDirectory(Evidence);string prefix=Evidence+"/"+Label;
                if(File.Exists(prefix+"-audit.json")||File.Exists(prefix+"-build.json"))throw new InvalidOperationException("Refuse evidence overwrite");
                var target=BuildTarget.StandaloneWindows64;var named=NamedBuildTarget.Standalone;
                if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,target))throw new InvalidOperationException("Windows build support missing");
                if(EditorUserBuildSettings.activeBuildTarget!=target)throw new InvalidOperationException("Expected Windows64 active platform; explicit platform switch required");
                foreach(string path in Scenes)if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null)throw new InvalidOperationException("Missing scene "+path);
                var scene=EditorSceneManager.OpenScene(Scenes[0]);var worlds=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<FiveRegionWorld>(true)).ToArray();
                if(worlds.Length!=1)throw new InvalidOperationException("Entry is not a single FiveRegionWorld");worlds[0].ValidateReferences();
                foreach(string path in Scenes)
                {
                    var loaded=EditorSceneManager.OpenScene(path);
                    foreach(var root in loaded.GetRootGameObjects())foreach(var transform in root.GetComponentsInChildren<Transform>(true))
                        if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(transform.gameObject)>0)throw new InvalidOperationException("Missing script "+path+"/"+transform.name);
                }
                var deps=AssetDatabase.GetDependencies(Scenes,true);var pipeline=GraphicsSettings.defaultRenderPipeline;
                if(pipeline==null||!pipeline.GetType().Name.Contains("Universal"))throw new InvalidOperationException("URP missing");
                var audio=AssetDatabase.FindAssets("t:AudioClip",new[]{"Assets/_Project"});if(audio.Length!=18)throw new InvalidOperationException("Expected18 existing gameplay+UI clips, found "+audio.Length);
                var audit=new Audit{unity=Application.unityVersion,activeTarget=EditorUserBuildSettings.activeBuildTarget.ToString(),backend=PlayerSettings.GetScriptingBackend(named).ToString(),company=PlayerSettings.companyName,product=PlayerSettings.productName,pipeline=AssetDatabase.GetAssetPath(pipeline),quality=QualitySettings.names[QualitySettings.GetQualityLevel()],graphicsAPIs=string.Join(",",PlayerSettings.GetGraphicsAPIs(target)),autoGraphics=PlayerSettings.GetUseDefaultGraphicsAPIs(target),platformSupported=true,development=true,scriptDebugging=false,autoconnectProfiler=false,scenes=Scenes,originalEnabledScenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),dependencies=deps,width=PlayerSettings.defaultScreenWidth,height=PlayerSettings.defaultScreenHeight,fullscreen=PlayerSettings.fullScreenMode.ToString()};
                File.WriteAllText(prefix+"-audit.json",JsonUtility.ToJson(audit,true));
                const string directory="Builds/Development",owner="Builds/Development/.phase16-owned";
                if(Directory.Exists(directory)&&Directory.EnumerateFileSystemEntries(directory).Any()&&!File.Exists(owner))throw new InvalidOperationException("Unowned build directory");
                Directory.CreateDirectory(directory);File.WriteAllText(owner,"Phase16 controlled Windows development output; rebuild in place only.\n");
                string output=directory+"/TheHollowBelow_Development.exe";
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=Scenes,locationPathName=output,target=target,options=BuildOptions.Development|BuildOptions.StrictMode});
                var summary=report.summary;File.WriteAllText(prefix+"-build.json",JsonUtility.ToJson(new Result{result=summary.result.ToString(),platform=summary.platform.ToString(),options=summary.options.ToString(),output=summary.outputPath,errors=(int)summary.totalErrors,warnings=(int)summary.totalWarnings,bytes=(long)summary.totalSize,seconds=summary.totalTime.TotalSeconds},true));
                File.WriteAllLines(prefix+"-messages.txt",report.steps.SelectMany(s=>s.messages.Select(m=>m.type+" "+m.content)));
                if(summary.result!=BuildResult.Succeeded||summary.totalErrors!=0)throw new InvalidOperationException("Build did not succeed");
                Debug.Log("HOLLOW_16_BUILD_OK");EditorApplication.Exit(0);
            }
            catch(Exception ex){Debug.LogException(ex);EditorApplication.Exit(1);}
        }
    }
}

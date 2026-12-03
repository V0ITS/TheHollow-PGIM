using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using TheHollowBelow.UI;

namespace TheHollowBelow.Editor
{
    public static class AnimationB2
    {
        public static void Check(){EditorSceneManager.OpenScene(MainMenuPresentation.ScenePath);EditorApplication.EnterPlaymode();}
        public static void BuildFoundation()
        {
            try
            {
                var args=Environment.GetCommandLineArgs();int at=Array.IndexOf(args,"-hollowBuildOutput");
                if(at<0)throw new Exception("Explicit QA output required");
                string folder=Path.GetFullPath(args[at+1]);
                string allowed=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Temp","opencode","HollowQA");
                if(!string.Equals(folder,allowed,StringComparison.OrdinalIgnoreCase))throw new Exception("QA output must be controlled temp HollowQA");
                string owner=Path.Combine(folder,".foundation-owned");
                if(Directory.Exists(folder)&&Directory.EnumerateFileSystemEntries(folder).Any()&&!File.Exists(owner))throw new Exception("Unowned QA output");
                Directory.CreateDirectory(folder);File.WriteAllText(owner,"Reusable foundation QA build; no accepted outputs here.");
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{MainMenuPresentation.ScenePath}.Concat(WindowsDevelopmentBuild.Scenes).ToArray(),locationPathName=Path.Combine(folder,"TheHollowBelow_QA.exe"),target=BuildTarget.StandaloneWindows64,options=BuildOptions.Development|BuildOptions.StrictMode});
                var s=report.summary;
                Debug.Log("FOUNDATION_BUILD result="+s.result+" errors="+s.totalErrors+" warnings="+s.totalWarnings+" bytes="+s.totalSize);
                EditorApplication.Exit(s.result==BuildResult.Succeeded&&s.totalErrors==0?0:1);
            }
            catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
        }
        public static void Build()
        {
            try
            {
                const string folder="Builds/Phase20B2QA";
                if(Directory.Exists(folder)&&Directory.EnumerateFileSystemEntries(folder).Any())throw new Exception("Refuse B2 output overwrite");
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{MainMenuPresentation.ScenePath}.Concat(WindowsDevelopmentBuild.Scenes).ToArray(),locationPathName=folder+"/TheHollowBelow_Phase20B2QA.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.Development|BuildOptions.StrictMode});
                var s=report.summary;
                File.WriteAllText("Docs/Evidence/Phase20/b2-build.json",JsonUtility.ToJson(new Record{result=s.result.ToString(),errors=(int)s.totalErrors,warnings=(int)s.totalWarnings,bytes=(long)s.totalSize},true));
                if(s.result!=BuildResult.Succeeded||s.totalErrors!=0)throw new Exception("B2 build failed");
                Debug.Log("HOLLOW_B2_BUILD_OK");EditorApplication.Exit(0);
            }
            catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
        }
        [Serializable] class Record{public string result;public int errors,warnings;public long bytes;}
    }
}

using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    public static partial class VisualPolish19
    {
        // Isolated technical QA output. The accepted Development build is never a target.
        public static void BuildQA()
        {
            try
            {
                const string directory="Builds/Phase19QA",owner=directory+"/.phase19-owned";
                if(Directory.Exists(directory)&&Directory.EnumerateFileSystemEntries(directory).Any()&&!File.Exists(owner))throw new InvalidOperationException("Unowned QA output");
                if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.StandaloneWindows64)throw new InvalidOperationException("Expected Windows64");
                Directory.CreateDirectory(directory);File.WriteAllText(owner,"Phase19 development-only validation output; reuse in place. Not a final release.\n");
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=WindowsDevelopmentBuild.Scenes,locationPathName=directory+"/TheHollowBelow_Phase19QA.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.Development|BuildOptions.StrictMode});
                var s=report.summary;
                File.WriteAllText(Evidence+"/qa-build-summary.json",JsonUtility.ToJson(new QABuildSummary{result=s.result.ToString(),errors=(int)s.totalErrors,warnings=(int)s.totalWarnings,bytes=(long)s.totalSize,seconds=s.totalTime.TotalSeconds,output=s.outputPath,options=s.options.ToString(),scenes=WindowsDevelopmentBuild.Scenes},true));
                File.WriteAllLines(Evidence+"/qa-build-messages.txt",report.steps.SelectMany(step=>step.messages.Select(m=>m.type+" "+m.content)));
                if(s.result!=BuildResult.Succeeded||s.totalErrors!=0)throw new InvalidOperationException("QA build failed");
                Debug.Log("HOLLOW_19_QA_BUILD_OK");EditorApplication.Exit(0);
            }
            catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
        }
        [Serializable] sealed class QABuildSummary {public string result,output,options;public string[] scenes;public int errors,warnings;public long bytes;public double seconds;}
    }
}

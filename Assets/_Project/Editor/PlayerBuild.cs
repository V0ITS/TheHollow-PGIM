using System.Linq;
using UnityEditor;
using UnityEngine;
namespace TheHollowBelow.Editor
{
    // Builds the playable Windows game into D:/the hollow/Builds (ignored by git).
    public static class PlayerBuild
    {
        [MenuItem("The Hollow/Build Game (Windows)")]
        public static void BuildFromMenu()
        {
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            var r = BuildPipeline.BuildPlayer(scenes, "D:/the hollow/Builds/TheHollowBelow.exe", BuildTarget.StandaloneWindows64, BuildOptions.ShowBuiltPlayer);
            Debug.Log("HOLLOW_BUILD " + r.summary.result + " -> D:/the hollow/Builds/TheHollowBelow.exe");
        }
        public static void Run()
        {
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            var r = BuildPipeline.BuildPlayer(scenes, "D:/the hollow/Builds/TheHollowBelow.exe", BuildTarget.StandaloneWindows64, BuildOptions.None);
            Debug.Log("HOLLOW_BUILD " + r.summary.result + " size=" + r.summary.totalSize);
            // Exit only for command-line (batch) builds; from a running Editor the build leaves it open.
            if (Application.isBatchMode) EditorApplication.Exit(r.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1);
        }
    }
}

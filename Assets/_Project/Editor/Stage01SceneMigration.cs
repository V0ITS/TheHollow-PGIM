using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    /// <summary>Explicit, user-approved one-time migration. Never called by normal stage generation.</summary>
    public static class Stage01SceneMigration
    {
        public const string LegacyPath = "Assets/_Project/Scenes/Phase01_SetupDiagnostics.unity";
        public const string StagePath = "Assets/_Project/Scenes/Stage01_ForsakenGate.unity";
        public static void Run()
        {
            if (!Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Migration requires batch Edit Mode.");
            if (File.Exists(LegacyPath)) throw new InvalidOperationException("Migration destination already exists; nothing overwritten.");
            string text = File.ReadAllText(StagePath);
            if (!text.Contains("Ethan_Placeholder_Static") || !text.Contains("SetupInputProbe"))
                throw new InvalidOperationException("Source is not the expected Phase 1 diagnostic scene.");
            byte[] before = File.ReadAllBytes(StagePath);
            string guid = AssetDatabase.AssetPathToGUID(StagePath);
            string error = AssetDatabase.MoveAsset(StagePath, LegacyPath);
            if (!string.IsNullOrEmpty(error)) throw new InvalidOperationException(error);
            if (!before.SequenceEqual(File.ReadAllBytes(LegacyPath)) || AssetDatabase.AssetPathToGUID(LegacyPath) != guid)
                throw new InvalidOperationException("Migration did not preserve bytes/GUID.");
            var scenes = EditorBuildSettings.scenes;
            foreach (var scene in scenes) if (scene.path == StagePath) scene.path = LegacyPath;
            EditorBuildSettings.scenes = scenes;
            AssetDatabase.SaveAssets();
            ProjectSetup.ValidateSetup();
            Debug.Log("HOLLOW_SCENE_MIGRATION_OK: diagnostic scene bytes/GUID preserved; setup references valid.");
        }
    }
}

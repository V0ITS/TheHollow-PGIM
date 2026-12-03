using TheHollowBelow.Core;
using UnityEditor;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    /// <summary>Batch-mode smoke check of scene lifecycle, not a visual/input playtest.</summary>
    public static class SetupPlayModeCheck
    {
        private const string Running = "Hollow.SetupCheck.Running";
        private const string Failed = "Hollow.SetupCheck.Failed";
        private static double deadline;

        public static void Run()
        {
            ProjectSetup.ValidateSetup();
            SessionState.SetBool(Running, true);
            SessionState.SetBool(Failed, false);
            Attach();
            EditorApplication.EnterPlaymode();
        }

        [InitializeOnLoadMethod]
        private static void Attach()
        {
            if (!SessionState.GetBool(Running, false)) return;
            Application.logMessageReceived -= OnLog;
            Application.logMessageReceived += OnLog;
            EditorApplication.playModeStateChanged -= OnState;
            EditorApplication.playModeStateChanged += OnState;
            deadline = EditorApplication.timeSinceStartup + 60;
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
        }

        private static void OnLog(string message, string stackTrace, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
                SessionState.SetBool(Failed, true);
        }

        private static void OnState(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode)
            {
                var probe = Object.FindAnyObjectByType<SetupInputProbe>();
                if (probe == null || !probe.isActiveAndEnabled)
                    SessionState.SetBool(Failed, true);
                deadline = EditorApplication.timeSinceStartup + 3;
            }
            if (state == PlayModeStateChange.EnteredEditMode)
            {
                bool failed = SessionState.GetBool(Failed, false);
                SessionState.SetBool(Running, false);
                Debug.Log(failed ? "HOLLOW_PLAYMODE_FAILED" : "HOLLOW_PLAYMODE_OK: scene berjalan 3 detik dan kembali ke Edit Mode tanpa runtime error.");
                EditorApplication.Exit(failed ? 1 : 0);
            }
        }

        private static void Tick()
        {
            if (EditorApplication.timeSinceStartup < deadline) return;
            if (EditorApplication.isPlaying)
            {
                deadline = EditorApplication.timeSinceStartup + 60;
                EditorApplication.ExitPlaymode();
            }
            else
            {
                SessionState.SetBool(Running, false);
                Debug.LogError("HOLLOW_PLAYMODE_FAILED: timeout transisi Play Mode.");
                EditorApplication.Exit(1);
            }
        }
    }
}

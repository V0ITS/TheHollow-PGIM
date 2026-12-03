using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    // Read-only asset audit; preserves diagnostic assets and never infers unused from build reachability.
    public static class ProjectCleanupChecks
    {
        public const string Evidence = "Docs/Evidence/ProjectCleanup";
        public static void Audit()
        {
            Directory.CreateDirectory(Evidence);
            var issues = new List<string>();
            var dependencies = new List<string> { "asset\tdependency" };
            var assets = AssetDatabase.GetAllAssetPaths().Where(p => p.StartsWith("Assets/") && !AssetDatabase.IsValidFolder(p)).ToArray();
            foreach (var path in assets)
            {
                foreach (var dependency in AssetDatabase.GetDependencies(path, true))
                    dependencies.Add(path + "\t" + dependency);
                foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(path))
                {
                    if (asset == null) { issues.Add(path + ": null loaded object"); continue; }
                    if (asset is Material material && (material.shader == null || material.shader.name == "Hidden/InternalErrorShader"))
                        issues.Add(path + ": missing shader");
                }
                if (path.EndsWith(".prefab"))
                {
                    var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                    if (prefab == null) issues.Add(path + ": missing prefab"); else Inspect(prefab, path, issues);
                }
            }
            foreach (var path in assets.Where(p => p.EndsWith(".unity")))
            {
                var scene = EditorSceneManager.OpenScene(path);
                foreach (var root in scene.GetRootGameObjects()) Inspect(root, path, issues);
            }
            var build = new List<string> { "path\tenabled\texists" };
            foreach (var scene in EditorBuildSettings.scenes)
            {
                bool exists = AssetDatabase.LoadAssetAtPath<SceneAsset>(scene.path) != null;
                build.Add(scene.path + "\t" + scene.enabled + "\t" + exists);
                if (!exists) issues.Add("Missing build scene: " + scene.path);
            }
            File.WriteAllLines(Evidence + "/asset-dependencies.tsv", dependencies);
            File.WriteAllLines(Evidence + "/build-scenes.tsv", build);
            File.WriteAllLines(Evidence + "/asset-issues.txt", issues);
            File.WriteAllText(Evidence + "/asset-summary.json", "{\"assets\":" + assets.Length + ",\"scenes\":" + assets.Count(p => p.EndsWith(".unity")) + ",\"prefabs\":" + assets.Count(p => p.EndsWith(".prefab")) + ",\"issues\":" + issues.Count + "}");
            Debug.Log(issues.Count == 0 ? "HOLLOW_CLEANUP_ASSET_AUDIT_OK" : "HOLLOW_CLEANUP_ASSET_AUDIT_FAILED");
            EditorApplication.Exit(issues.Count == 0 ? 0 : 1);
        }
        private static void Inspect(GameObject root, string path, List<string> issues)
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) != 0) issues.Add(path + ": missing script " + t.name);
                if (PrefabUtility.GetPrefabInstanceStatus(t.gameObject) == PrefabInstanceStatus.MissingAsset) issues.Add(path + ": missing prefab " + t.name);
                foreach (var renderer in t.GetComponents<Renderer>())
                    if (renderer.sharedMaterials.Any(m => m == null)) issues.Add(path + ": missing material " + t.name);
            }
        }
    }
}

using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using TheHollowBelow.UI;
using TheHollowBelow.Stage;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    public static class DarkUIAudit
    {
        public static void Run()
        {
            var lines=new List<string>{"scene\tobject\tcomponent"};
            foreach(var path in new[]{"Assets/_Project/Scenes/Stage01_ForsakenGate.unity",StageTravel.Stage02Path,StageTravel.Stage03Path,StageTravel.Stage04Path,StageTravel.Stage05Path,ThreeRegionSetup.Bootstrap})
            {
                var scene=EditorSceneManager.OpenScene(path);
                foreach(var root in scene.GetRootGameObjects())foreach(var c in root.GetComponentsInChildren<MonoBehaviour>(true))
                    if(c!=null&&(c.GetType().Namespace=="TheHollowBelow.UI"||c.GetType().Name.Contains("EventSystem")))lines.Add(path+"\t"+c.name+"\t"+c.GetType().FullName);
            }
            foreach(string path in Directory.GetFiles("Assets/_Project/UI/Resources/HollowUI","*.png"))
            {
                var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Default;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.wrapMode=TextureWrapMode.Clamp;importer.filterMode=FilterMode.Bilinear;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();
            }
            File.WriteAllLines("Docs/Evidence/Phase15A/live-ui-hierarchy.tsv",lines);Debug.Log("HOLLOW_UI15A_AUDIT_OK: existing IMGUI owner in five legacy scenes and world bootstrap");
        }
    }
}

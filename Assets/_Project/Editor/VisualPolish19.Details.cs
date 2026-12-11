using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static partial class VisualPolish19
    {
        public static void Details()
        {
            try
            {
                Import();int count=0;
                foreach(var path in AssetDatabase.FindAssets("t:Scene",new[]{"Assets/_Project/Scenes","Assets/_Project/World14B","Assets/_Project/World14C","Assets/_Project/World14D","Assets/_Project/World14E"}).Select(AssetDatabase.GUIDToAssetPath))
                {
                    var scene=EditorSceneManager.OpenScene(path);var roots=scene.GetRootGameObjects();
                    foreach(var r in roots.SelectMany(g=>g.GetComponentsInChildren<MeshRenderer>(true)).ToArray())
                    {
                        string id=null;
                        if(r.name=="FloatingFracture")id="Graveyard_pillar-obelisk";
                        else if(r.name=="BrokenSanctumColumn")id="Ruins_Column_Round_Short";
                        else if(r.name=="FallenCapital")id="Ruins_Bricks";
                        if(id==null||r.transform.Find("CarvedDetail19")!=null)continue;
                        // Use the unscaled detail group, not the rotated/scaled legacy primitive.
                        var b=r.bounds;var obj=Prop(r.transform.parent,id,Vector3.zero,Mathf.Max(b.size.x,b.size.z),r.name=="FloatingFracture"?1.55f:b.size.y);obj.name=r.name+"Carved19";
                        new GameObject("CarvedDetail19").transform.SetParent(r.transform,false);
                        var bounds=LivingDungeonSetup.BoundsOf(obj);var center=b.center;
                        if(r.name=="FloatingFracture")
                        {
                            var region=r.GetComponentInParent<TheHollowBelow.World.HeartProductionRegion>();center.y=(region!=null?region.transform.position.y:0)+.05f;
                        }
                        else center.y=b.min.y;
                        obj.transform.position+=new Vector3(center.x-bounds.center.x,center.y-bounds.min.y,center.z-bounds.center.z);
                        if(r.name=="FloatingFracture")foreach(var material in obj.GetComponentsInChildren<Renderer>())material.sharedMaterials=material.sharedMaterials.Select(_=>AssetDatabase.LoadAssetAtPath<Material>(LivingDungeonSetup.Art+"/HollowCrystal.mat")).ToArray();
                        r.enabled=false;PrefabUtility.RecordPrefabInstancePropertyModifications(r);count++;
                    }
                    // BrokenNameRune belongs on the face of its tablet, not a floating floor glyph.
                    foreach(var r in roots.SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).Where(t=>t.name=="BrokenNameRune"))
                    {var glyph=r.Find("InlaidSigil19");if(glyph!=null){glyph.position=r.position+Vector3.back*.006f;glyph.rotation=Quaternion.Euler(-90,0,0);var s=r.lossyScale;glyph.localScale=new Vector3(.18f/Mathf.Abs(s.x),.18f/Mathf.Abs(s.y),.18f/Mathf.Abs(s.z));}}
                    EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
                }
                AssetDatabase.SaveAssets();File.WriteAllText(Evidence+"/visual-details.txt","Primitive architectural details replaced="+count);Debug.Log("HOLLOW_19_VISUAL_DETAILS_OK");EditorApplication.Exit(0);
            }
            catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
        }
    }
}

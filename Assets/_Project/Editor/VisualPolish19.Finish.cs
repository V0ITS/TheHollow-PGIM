using System;
using System.IO;
using System.Linq;
using TheHollowBelow.Stage;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace TheHollowBelow.Editor
{
    public static partial class VisualPolish19
    {
        static bool PlaceArenaLandmark(Transform prop)
        {
            var p=prop.localPosition;
            if(Mathf.Abs(Mathf.Abs(p.x)-8.1f)>.01f&&Mathf.Abs(Mathf.Abs(p.x)-10.8f)>.01f)return false;
            bool entrance=Mathf.Abs(p.z-24)<.01f,exit=Mathf.Abs(p.z-36)<.01f;
            if(!entrance&&!exit)return false;
            // Keep landmarks inside the side walls but outside the protected z23..42 combat footprint.
            p.x=Mathf.Sign(p.x)*8.1f;prop.localPosition=p;
            var b=LivingDungeonSetup.BoundsOf(prop.gameObject);var parent=prop.parent;
            float edge=parent.InverseTransformPoint(entrance?b.max:b.min).z;
            p.z+=(entrance?22.5f:42.5f)-edge;prop.localPosition=p;
            PrefabUtility.RecordPrefabInstancePropertyModifications(prop);return true;
        }
        public static void ArenaClearance()
        {
            try
            {
                var report=new System.Collections.Generic.List<string>();
                foreach(var path in AssetDatabase.FindAssets("t:Scene",new[]{"Assets/_Project/Scenes","Assets/_Project/World14B","Assets/_Project/World14C","Assets/_Project/World14D","Assets/_Project/World14E"}).Select(AssetDatabase.GUIDToAssetPath))
                {
                    var scene=EditorSceneManager.OpenScene(path);int count=0;
                    foreach(var t in scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).Where(t=>t.name=="ArtDirection19"))
                        foreach(Transform prop in t)if(PlaceArenaLandmark(prop))count++;
                    if(count==0)continue;
                    EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);report.Add(path+"\t"+count);
                }
                File.WriteAllLines(Evidence+"/arena-clearance.tsv",report);Debug.Log("HOLLOW_19_ARENA_CLEARANCE_OK");EditorApplication.Exit(0);
            }
            catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
        }
        public static void GlyphContrast()
        {
            try
            {
                var shader=Shader.Find("TheHollowBelow/GroundGlyph19");if(shader==null)throw new Exception("Missing ground glyph shader");
                foreach(string name in new[]{"MemorySigil","HollowSigil","PhaseRune","StrikeRibbon"})
                {
                    var m=AssetDatabase.LoadAssetAtPath<Material>(Art+"/"+name+".mat");var texture=m.GetTexture("_BaseMap");var color=m.GetColor("_BaseColor");
                    m.shader=shader;m.SetTexture("_BaseMap",texture);m.SetColor("_BaseColor",color);m.SetFloat("_MaskGain",4);m.renderQueue=3000;EditorUtility.SetDirty(m);
                }
                AssetDatabase.SaveAssets();Debug.Log("HOLLOW_19_GLYPH_CONTRAST_OK");EditorApplication.Exit(0);
            }
            catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
        }
        static void MeshMaterial(string name,Color color)
        {
            var m=AssetDatabase.LoadAssetAtPath<Material>(Art+"/"+name+".mat");
            var texture=m.GetTexture("_BaseMap");m.shader=Shader.Find("Universal Render Pipeline/Unlit");
            m.SetTexture("_BaseMap",texture);m.SetColor("_BaseColor",color);
            m.SetFloat("_Surface",1);m.SetFloat("_Blend",0);m.SetFloat("_SrcBlend",5);m.SetFloat("_DstBlend",10);m.SetFloat("_ZWrite",0);m.SetFloat("_Cull",0);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");m.SetOverrideTag("RenderType","Transparent");m.renderQueue=3000;EditorUtility.SetDirty(m);
        }
        static void AlignBase(GameObject obj,Bounds target)
        {
            var b=LivingDungeonSetup.BoundsOf(obj);obj.transform.position+=new Vector3(target.center.x-b.center.x,target.min.y-b.min.y,target.center.z-b.center.z);
        }
        static void CutawayReplacement(GameObject[] roots,Renderer[] old,GameObject replacement)
        {
            foreach(var owner in roots.SelectMany(g=>g.GetComponentsInChildren<AtmosphereOcclusion>(true)))
            {
                if(owner.candidates==null||!owner.candidates.Any(old.Contains))continue;
                owner.candidates=owner.candidates.Concat(replacement.GetComponentsInChildren<Renderer>(true)).Distinct().ToArray();EditorUtility.SetDirty(owner);
            }
            foreach(var r in old){r.enabled=false;PrefabUtility.RecordPrefabInstancePropertyModifications(r);}
        }
        public static void Finish()
        {
            try
            {
                Import();
                MeshMaterial("MemorySigil",new Color(.3f,.8f,.86f,.8f));MeshMaterial("HollowSigil",new Color(.65f,.42f,.9f,.8f));
                MeshMaterial("PhaseRune",Color.white);MeshMaterial("StrikeRibbon",Color.white);
                MeshMaterial("WeatheredFloorInlay",new Color(.42f,.38f,.29f,.32f));
                var report=new System.Collections.Generic.List<string>();
                foreach(var path in AssetDatabase.FindAssets("t:Scene",new[]{"Assets/_Project/Scenes","Assets/_Project/World14B","Assets/_Project/World14C","Assets/_Project/World14D","Assets/_Project/World14E"}).Select(AssetDatabase.GUIDToAssetPath))
                {
                    var scene=EditorSceneManager.OpenScene(path);var roots=scene.GetRootGameObjects();int count=0;
                    foreach(var t in roots.SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray())
                    {
                        bool pillar=t.name.StartsWith("StonePillar"),arch=t.name.StartsWith("StoneArchway");
                        if(!pillar&&!arch)continue;
                        var existing=t.Find(arch?"CarvedArch19":"CarvedPillar19");
                        var old=t.GetComponentsInChildren<MeshRenderer>(true).Where(r=>existing==null||!r.transform.IsChildOf(existing)).ToArray();
                        if(old.Length==0)continue;
                        if(existing==null)
                        {
                            var b=old[0].bounds;foreach(var r in old.Skip(1))b.Encapsulate(r.bounds);
                            var obj=Prop(t,arch?"Ruins_Arch_Gothic":"Ruins_Column_Round",Vector3.zero,Mathf.Max(b.size.x,b.size.z),b.size.y);
                            obj.name=arch?"CarvedArch19":"CarvedPillar19";AlignBase(obj,b);existing=obj.transform;count++;
                        }
                        CutawayReplacement(roots,old,existing.gameObject);
                    }
                    foreach(var r in roots.SelectMany(g=>g.GetComponentsInChildren<MeshRenderer>(true)).ToArray())
                    {
                        if(r.name=="ArchiveRune"&&r.transform.Find("InlaidSigil19")==null){Sigil(r,cyan);r.transform.Find("InlaidSigil19").position+=Vector3.up*.12f;count++;}
                        string id=r.name=="StoneReadingDesk"?"Fantasy_Table_Large":r.name=="OpenBook"?"Fantasy_Book_Stack_1":null;
                        if(id==null||r.transform.Find("Furniture19")!=null)continue;
                        var b=r.bounds;var obj=Prop(r.transform.parent,id,Vector3.zero,r.name=="OpenBook"?.65f:b.size.x,r.name=="OpenBook"?.18f:b.size.y);obj.name=r.name+"Craft19";AlignBase(obj,b);
                        new GameObject("Furniture19").transform.SetParent(r.transform,false);CutawayReplacement(roots,new[]{r},obj);count++;
                    }
                    foreach(var t in roots.SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).Where(t=>t.name=="ArtDirection19"))
                    {
                        foreach(Transform prop in t)PlaceArenaLandmark(prop);
                    }
                    report.Add(path+"\t"+count+" architecture/furniture/rune replacements");
                    EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
                }
                AssetDatabase.SaveAssets();File.WriteAllLines(Evidence+"/visual-finish.tsv",report);Debug.Log("HOLLOW_19_VISUAL_FINISH_OK");EditorApplication.Exit(0);
            }
            catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
        }
    }
}

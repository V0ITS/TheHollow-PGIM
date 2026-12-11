using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static partial class VisualPolish19
    {
        public static void Refine()
        {
            try
            {
                Import();
                var glyph=AssetDatabase.LoadAssetAtPath<Mesh>(Art+"/SigilPlane.asset");glyph.colors=Enumerable.Repeat(Color.white,glyph.vertexCount).ToArray();EditorUtility.SetDirty(glyph);
                string src="D:/THEHOLLOWenvironment/kenney_particle-pack/PNG (Transparent)/flame_01.png",dst=Art+"/flame_01.png";
                if(!File.Exists(dst))File.Copy(src,dst);AssetDatabase.Refresh();var importer=(TextureImporter)AssetImporter.GetAtPath(dst);importer.alphaIsTransparency=true;importer.wrapMode=TextureWrapMode.Clamp;importer.SaveAndReimport();
                var flame=Effect("TorchFlame","flame_01",new Color(1,.64f,.22f,.85f));
                var inlay=Effect("WeatheredFloorInlay","circle_03",new Color(.62f,.49f,.3f,.48f));
                int torches=0,arenas=0;
                foreach(var path in AssetDatabase.FindAssets("t:Scene",new[]{"Assets/_Project/Scenes","Assets/_Project/World14B","Assets/_Project/World14C","Assets/_Project/World14D","Assets/_Project/World14E"}).Select(AssetDatabase.GUIDToAssetPath))
                {
                    var scene=EditorSceneManager.OpenScene(path);var roots=scene.GetRootGameObjects();
                    foreach(var r in roots.SelectMany(g=>g.GetComponentsInChildren<MeshRenderer>(true)).Where(r=>r.name=="Flame"&&r.transform.parent!=null&&r.transform.parent.name.StartsWith("WallTorch")).ToArray())
                    {
                        if(r.transform.parent.Find("TorchFlame19")!=null)continue;
                        var obj=new GameObject("TorchFlame19",typeof(ParticleSystem));obj.transform.SetParent(r.transform.parent,false);obj.transform.localPosition=r.transform.localPosition;
                        var ps=obj.GetComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var main=ps.main;main.maxParticles=8;main.startLifetime=.45f;main.startSpeed=.2f;main.startSize=new ParticleSystem.MinMaxCurve(.2f,.35f);main.startColor=new Color(1,.8f,.45f,.85f);main.simulationSpace=ParticleSystemSimulationSpace.Local;
                        var emission=ps.emission;emission.rateOverTime=12;var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Cone;shape.angle=8;shape.radius=.035f;obj.transform.localRotation=Quaternion.Euler(-90,0,0);
                        var size=ps.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.EaseInOut(0,1,1,.1f));
                        var color=ps.colorOverLifetime;color.enabled=true;var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(new Color(1,.3f,.08f),1)},new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(1,.15f),new GradientAlphaKey(0,1)});color.color=gradient;
                        var renderer=ps.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=flame;renderer.shadowCastingMode=ShadowCastingMode.Off;ps.Play();r.enabled=false;PrefabUtility.RecordPrefabInstancePropertyModifications(r);torches++;
                    }
                    foreach(var renderer in roots.SelectMany(g=>g.GetComponentsInChildren<MeshRenderer>(true)).Where(r=>r.name=="InlaidSigil19"))renderer.transform.position+=Vector3.up*.12f;
                    foreach(var boss in roots.SelectMany(g=>g.GetComponentsInChildren<TheHollowBelow.Enemies.LastWarden>(true)))
                    {
                        var parent=boss.transform.parent;string name=boss.name+"ArenaInlay19";
                        if(parent!=null&&parent.Find(name)!=null||parent==null&&GameObject.Find(name)!=null)continue;
                        var obj=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));obj.transform.SetParent(parent,false);obj.transform.position=new Vector3((boss.ArenaMin.x+boss.ArenaMax.x)*.5f,boss.transform.position.y-.02f,(boss.ArenaMin.y+boss.ArenaMax.y)*.5f);
                        // Serialized boss bounds in inactive derived scenes are local until BindWorld.
                        if(parent!=null)obj.transform.position=new Vector3(boss.transform.position.x,boss.transform.position.y+.12f,boss.transform.position.z-1.5f);
                        obj.transform.localScale=Vector3.one*8;obj.GetComponent<MeshFilter>().sharedMesh=AssetDatabase.LoadAssetAtPath<Mesh>(Art+"/SigilPlane.asset");var renderer=obj.GetComponent<MeshRenderer>();renderer.sharedMaterial=inlay;renderer.shadowCastingMode=ShadowCastingMode.Off;arenas++;
                    }
                    EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
                }
                AssetDatabase.SaveAssets();File.WriteAllText(Evidence+"/visual-refine.txt","torches="+torches+" arenaInlays="+arenas+"\nNo additional lights or collision; supplied Kenney flame/circle textures.");Debug.Log("HOLLOW_19_VISUAL_REFINE_OK");EditorApplication.Exit(0);
            }
            catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
        }
    }
}

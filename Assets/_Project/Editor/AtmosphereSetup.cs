using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheHollowBelow.Stage;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static class AtmosphereSetup
    {
        const string Art="Assets/_Project/Art/Atmosphere12C5";
        static readonly Color Warm=new Color(1,.68f,.38f);
        public static void InstallGate()
        {
            int stage=EnemyVarietySetup.Gate;var scene=EditorSceneManager.OpenScene(EnemyVarietySetup.Scenes[stage-1]);
            if(GameObject.Find("Atmosphere12C5")!=null)throw new Exception("Already polished stage "+stage);
            Directory.CreateDirectory(Art);AssetDatabase.Refresh();
            var root=GameObject.Find("LivingDungeon12C4");var added=new GameObject("Atmosphere12C5");var changes=new List<string>();
            var ambient=new[]{new Color(.29f,.32f,.38f),new Color(.26f,.34f,.36f),new Color(.3f,.31f,.39f),new Color(.31f,.33f,.39f),new Color(.29f,.31f,.41f)};
            RenderSettings.ambientLight=ambient[stage-1];
            foreach(var l in Object.FindObjectsByType<Light>())
            {
                if(l.type==LightType.Directional){l.color=stage==5?new Color(.76f,.81f,1):new Color(.83f,.89f,1);l.intensity=stage>=4?1.05f:.95f;l.shadowStrength=.72f;}
                else if(l.type==LightType.Point)
                {
                    l.color=stage==2?new Color(.46f,.76f,.8f):stage==5?new Color(.53f,.56f,1):l.name.Contains("Rune")?new Color(.48f,.66f,1):Warm;
                    l.intensity=l.name.Contains("Rune")?1.6f:3.1f;l.range=9;l.shadows=LightShadows.None;
                }
                PrefabUtility.RecordPrefabInstancePropertyModifications(l);
                changes.Add("light\t"+l.name+"\t"+l.color+" intensity="+l.intensity+" range="+l.range);
            }
            // Two shadowless focal lights per scene: under-lit furnished areas and boss silhouette fill.
            Vector3[] focal=stage==1?new[]{new Vector3(7.8f,2.8f,34),new Vector3(23,2.8f,42)}:
                stage==2?new[]{new Vector3(16,2.8f,34),new Vector3(12,3,60)}:
                stage==3?new[]{new Vector3(11.5f,2.8f,35),new Vector3(11.5f,2.8f,41)}:
                new[]{new Vector3(stage==4?4:-4,2.8f,5),new Vector3(0,5,33)};
            foreach(var p in focal)
            {
                var light=new GameObject("FocalLight",typeof(Light)).GetComponent<Light>();light.transform.SetParent(added.transform);light.transform.position=p;light.type=LightType.Point;
                light.color=stage==2?new Color(.49f,.76f,.8f):stage==5?new Color(.6f,.64f,1):Warm;light.intensity=p.y==5?3:2.3f;light.range=p.y==5?15:7;light.shadows=LightShadows.None;
            }
            // Shared original materials remain untouched. Soft continuous grain reduces the stamped grid contrast.
            var grain=Texture("StoneGrain",false);
            var materialCache=new Dictionary<Material,Material>();
            foreach(var r in Object.FindObjectsByType<MeshRenderer>())
            {
                if(!r.sharedMaterials.Any(m=>m!=null&&(m.name=="Stage"+stage+"WornFloor"||m.name=="Stage"+stage+"Masonry")))continue;
                r.sharedMaterials=r.sharedMaterials.Select(m=>
                {
                    if(!materialCache.TryGetValue(m,out var clone))
                    {
                        clone=new Material(m);clone.name=m.name+"Soft";clone.SetTexture("_BaseMap",grain);clone.SetTextureScale("_BaseMap",m.name.Contains("Floor")?Vector2.one:new Vector2(2,2));
                        clone.SetColor("_BaseColor",m.GetColor("_BaseColor")*1.08f);clone.SetFloat("_Smoothness",stage==2?.3f:.16f);AssetDatabase.CreateAsset(clone,Art+"/"+clone.name+".mat");materialCache[m]=clone;
                    }
                    return clone;
                }).ToArray();PrefabUtility.RecordPrefabInstancePropertyModifications(r);
            }
            foreach(Transform room in root.transform)
            {
                var props=room.Cast<Transform>().Where(t=>t.GetComponent<ParticleSystem>()==null).ToArray();
                // Keep tabletop items together as the low tables are raised from .51 to .76 metres.
                foreach(var table in props.Where(t=>t.name.Contains("Table_Large")))
                {
                    float top=LivingDungeonSetup.BoundsOf(table.gameObject).max.y;var scale=table.localScale;scale.y*=1.48f;table.localScale=scale;
                    float lift=LivingDungeonSetup.BoundsOf(table.gameObject).max.y-top;
                    foreach(var item in props.Where(t=>t!=table&&Mathf.Abs(t.position.z-table.position.z)<.1f&&Mathf.Abs(t.position.x-table.position.x)<.85f&&t.position.y>.4f))item.position+=Vector3.up*lift;
                }
                foreach(var t in props)
                {
                    string before=t.position+" "+t.localScale+" "+t.eulerAngles;
                    if(t.name.Contains("BookStand")){var s=t.localScale;s.y*=.54f;t.localScale=s;}
                    if(t.name.Contains("Bookcase")&&t.position.x<0){var s=t.localScale;s.y*=.7f;t.localScale=s;}
                    if(t.name.Contains("Bookcase")&&t.position.x>0&&t.position.z<70)t.Rotate(0,180,0); // Open shelves face the actual southwest camera, backs face wall.
                    if(stage==2&&t.name.Contains("grate")){var s=t.localScale;s.y*=.28f;t.localScale=s;}
                    if(stage==4&&room.name.Contains("Entrance")&&t.name.Contains("Statue"))t.Rotate(0,-25,0);
                    if(stage==5&&t.name.Contains("obelisk"))t.Rotate(0,t.position.x<0?-12:12,0);
                    if(stage==1&&t.name.Contains("WeaponStand")){var s=t.localScale;s.y*=1.2f;t.localScale=s;}
                    if(t.name.Contains("Chair"))t.Rotate(0,stage==3&&t.position.z>36?-12:8,0);
                    if(t.name.Contains("Barrel")||t.name.Contains("Bricks"))t.Rotate(0,t.position.x<0?-13:17,0);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(t);
                    changes.Add("prop\t"+room.name+"/"+t.name+"\t"+before+" => "+t.position+" "+t.localScale+" "+t.eulerAngles);
                }
            }
            var particleMat=new Material(AssetDatabase.LoadAssetAtPath<Material>(LivingDungeonSetup.Art+"/Motes.mat"));particleMat.name="SoftMotesStage"+stage;particleMat.SetTexture("_BaseMap",Texture("SoftParticle",true));AssetDatabase.CreateAsset(particleMat,Art+"/"+particleMat.name+".mat");
            int index=0;
            foreach(var ps in root.GetComponentsInChildren<ParticleSystem>())
            {
                ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var main=ps.main;main.useUnscaledTime=false;
                bool ember=(stage==1||stage==4)&&index++==1;
                main.startColor=stage==2?new Color(.53f,.76f,.82f,.42f):stage==5?new Color(.57f,.57f,.92f,.4f):stage==3&&ps.transform.position.z>70?new Color(.47f,.66f,.9f,.4f):ember?new Color(1,.56f,.2f,.55f):new Color(.78f,.74f,.64f,.32f);
                main.startSize=stage==2?.045f:ember?.055f:.065f;main.startLifetime=stage==2?1.3f:ember?2.4f:4;
                var emission=ps.emission;emission.rateOverTime=stage==2?3:ember?.8f:1.5f;
                var fade=ps.colorOverLifetime;fade.enabled=true;var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(1,.2f),new GradientAlphaKey(0,1)});fade.color=gradient;
                if(stage!=2){var velocity=ps.velocityOverLifetime;velocity.enabled=true;velocity.space=ParticleSystemSimulationSpace.World;velocity.y=new ParticleSystem.MinMaxCurve(ember?.24f:.035f);}
                ps.GetComponent<ParticleSystemRenderer>().sharedMaterial=particleMat;ps.Play();
            }
            // Only selected opaque static architecture/furniture can be cut away. Never gates, labels, actors, effects or floor.
            var occlusion=added.AddComponent<AtmosphereOcclusion>();
            occlusion.candidates=Object.FindObjectsByType<MeshRenderer>().Where(r=>
            {
                string path=PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(r);
                return r.bounds.size.y>.65f&&(path.EndsWith("/StonePillar.prefab")||path.EndsWith("/StoneWall.prefab")||r.transform.IsChildOf(root.transform));
            }).Cast<Renderer>().ToArray();
            changes.Add("occlusionCandidates\t"+occlusion.candidates.Length);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            File.WriteAllLines(AtmosphereAudit.Evidence+"/stage"+stage+"-polish.tsv",changes);Debug.Log("HOLLOW_ATMOSPHERE_INSTALL_OK stage="+stage);EditorApplication.Exit(0);
        }
        static Texture2D Texture(string name,bool particle)
        {
            string path=Art+"/"+name+".png";if(!File.Exists(path))
            {
                int size=particle?64:256;var texture=new Texture2D(size,size,TextureFormat.RGBA32,false);
                for(int y=0;y<size;y++)for(int x=0;x<size;x++)
                {
                    float n=.8f+.12f*Mathf.PerlinNoise(x*.035f,y*.035f)+.05f*Mathf.PerlinNoise(x*.21f,y*.21f);
                    float radius=Vector2.Distance(new Vector2(x,y),Vector2.one*(size-1)*.5f)/(size*.5f);
                    texture.SetPixel(x,y,particle?new Color(1,1,1,Mathf.Pow(Mathf.Clamp01(1-radius),2)):new Color(n,n,n,1));
                }
                texture.Apply();File.WriteAllBytes(path,texture.EncodeToPNG());Object.DestroyImmediate(texture);AssetDatabase.ImportAsset(path);
                var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.alphaSource=TextureImporterAlphaSource.FromInput;importer.wrapMode=particle?TextureWrapMode.Clamp:TextureWrapMode.Repeat;importer.mipmapEnabled=true;importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}

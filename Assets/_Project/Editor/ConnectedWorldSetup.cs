using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheHollowBelow.Stage;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    // Additive, scene-only visual migration; original collision, navigation and gameplay stay authoritative.
    public static class ConnectedWorldSetup
    {
        const string Art="Assets/_Project/Art/ConnectedWorld12C6";
        static readonly string[] Themes={"Fortress","Floodworks","Archive","Sanctum","Core"};
        static readonly Color[] Colors={new Color(.4f,.37f,.3f),new Color(.27f,.37f,.35f),new Color(.38f,.36f,.34f),new Color(.44f,.41f,.34f),new Color(.29f,.3f,.4f)};
        static readonly List<string> log=new List<string>();
        static Material Stone(int region)
        {
            string path=Art+"/"+Themes[region-1]+"Masonry.mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m!=null)return m;
            m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.name=Themes[region-1]+"Masonry";m.SetColor("_BaseColor",Colors[region-1]);m.SetFloat("_Smoothness",region==2?.32f:.15f);
            m.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Project/Art/Atmosphere12C5/StoneGrain.png"));m.enableInstancing=true;AssetDatabase.CreateAsset(m,path);return m;
        }
        static Transform Group(string name)
        {
            var root=GameObject.Find("ConnectedWorld12C6")??new GameObject("ConnectedWorld12C6");
            if(root.transform.Find(name)!=null)throw new Exception("Refusing duplicate installation "+name);
            var g=new GameObject(name).transform;g.SetParent(root.transform);return g;
        }
        static GameObject Prop(Transform parent,string id,Vector3 p,Vector3 dimensions,Material mat=null,float yaw=0)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(LivingDungeonSetup.Prefabs+"/"+id+".prefab");if(prefab==null)throw new Exception("Missing verified prefab "+id);
            var g=(GameObject)PrefabUtility.InstantiatePrefab(prefab);g.transform.SetParent(parent);g.transform.position=Vector3.zero;
            var b=LivingDungeonSetup.BoundsOf(g);g.transform.localScale=new Vector3(dimensions.x/b.size.x,dimensions.y/b.size.y,dimensions.z/b.size.z);
            g.transform.rotation=Quaternion.Euler(0,yaw,0);b=LivingDungeonSetup.BoundsOf(g);g.transform.position=p-new Vector3(b.center.x,b.min.y,b.center.z);
            if(mat!=null)foreach(var r in g.GetComponentsInChildren<Renderer>()){r.sharedMaterials=r.sharedMaterials.Select(_=>mat).ToArray();PrefabUtility.RecordPrefabInstancePropertyModifications(r);}
            PrefabUtility.RecordPrefabInstancePropertyModifications(g.transform);
            log.Add(parent.name+"\t"+id+"\t"+p+"\t"+LivingDungeonSetup.BoundsOf(g));return g;
        }
        static void Arch(Transform g,float x,float z,int region,float width=3.9f)
        {
            Prop(g,"Ruins_Arch_Gothic",new Vector3(x,0,z),new Vector3(width,3.7f,.62f),Stone(region));
            // Repeated split-ring ancestry is expressed as two low, worn pier bases.
            foreach(int side in new[]{-1,1})Prop(g,"Ruins_Column_Round_Short",new Vector3(x+side*(width*.5f+.25f),.02f,z),new Vector3(.48f,side<0?.65f:1.15f,.48f),Stone(region));
        }
        static void Boundary(int stage,int pair,bool entrance)
        {
            var scene=EditorSceneManager.OpenScene(EnemyVarietySetup.Scenes[stage-1]);var g=Group("Boundary"+pair+(entrance?"_Arrival":"_Descent"));
            float x=entrance?0:stage==2?12:0,z=entrance?2:new[]{54,74,88,50}[stage-1];
            // Recessed side-wall portal: visible ancestry without spanning the actor's camera channel.
            Prop(g,"Ruins_Arch_Gothic",new Vector3(x+1.85f,0,z),new Vector3(2.8f,3.4f,.38f),Stone(pair+1),90);
            Prop(g,"Ruins_Column_Round_Short",new Vector3(x+1.65f,.02f,z-1.55f),new Vector3(.4f,.75f,.4f),Stone(pair+1));
            // Detail is restricted to perimeter strips; the 2.4m central path stays visually clear.
            if(pair<=2)
            {
                Prop(g,"KayKit_floor_tile_big_grate",new Vector3(x+1.5f,.045f,z+1.4f),new Vector3(.65f,.025f,1.5f));
                Prop(g,"Ruins_Wall_Broken",new Vector3(x+1.8f,.02f,z-1.8f),new Vector3(.32f,1.05f,1.8f),Stone(2));
                Prop(g,pair==1?"Nature_Fern_1":"Fantasy_Book_Stack_1",new Vector3(x-1.55f,.04f,z+1.5f),new Vector3(.5f,.32f,.45f));
            }
            else
            {
                Prop(g,"Graveyard_altar-stone",new Vector3(x+1.65f,.02f,z+1.6f),new Vector3(.55f,.65f,.7f),Stone(pair));
                Prop(g,pair==3?"Fantasy_Book_Stack_1":"Nature_Rock_Medium_1",new Vector3(x-1.5f,.03f,z+1.5f),new Vector3(.5f,.35f,.6f));
                if(pair==4)Prop(g,"Graveyard_pillar-obelisk",new Vector3(x+1.65f,.68f,z+1.6f),new Vector3(.3f,.75f,.3f),AssetDatabase.LoadAssetAtPath<Material>(LivingDungeonSetup.Art+"/HollowCrystal.mat"));
            }
            RegisterOcclusion(g);EditorSceneManager.SaveScene(scene);
        }
        static void RegisterOcclusion(Transform group)
        {
            var occlusion=Object.FindAnyObjectByType<AtmosphereOcclusion>();
            // An arch has an empty opening: its whole-mesh AABB is not an opaque occluder.
            occlusion.candidates=occlusion.candidates.Concat(group.GetComponentsInChildren<Renderer>().Where(r=>r.bounds.size.y>.65f&&(!group.name.StartsWith("Boundary")||!PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(r).EndsWith("/Ruins_Arch_Gothic.prefab")))).Distinct().ToArray();EditorUtility.SetDirty(occlusion);
        }
        public static void RepairArchCandidates()
        {
            foreach(var path in EnemyVarietySetup.Scenes)
            {
                var scene=EditorSceneManager.OpenScene(path);var o=Object.FindAnyObjectByType<AtmosphereOcclusion>();
                o.candidates=o.candidates.Where(r=>!r.transform.root.name.Equals("ConnectedWorld12C6")||!PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(r).EndsWith("/Ruins_Arch_Gothic.prefab")).ToArray();EditorUtility.SetDirty(o);EditorSceneManager.SaveScene(scene);
            }
            EditorApplication.Exit(0);
        }
        public static void RefinePairOne()
        {
            for(int s=1;s<=2;s++)
            {
                var scene=EditorSceneManager.OpenScene(EnemyVarietySetup.Scenes[s-1]);var g=GameObject.Find("ConnectedWorld12C6").transform.GetChild(0);
                var arch=g.Cast<Transform>().Single(t=>t.name=="Ruins_Arch_Gothic");float z=s==1?54:2;
                var b=LivingDungeonSetup.BoundsOf(arch.gameObject);arch.localScale=Vector3.Scale(arch.localScale,new Vector3(2.8f/b.size.x,3.4f/b.size.y,.38f/b.size.z));arch.rotation=Quaternion.Euler(0,90,0);
                b=LivingDungeonSetup.BoundsOf(arch.gameObject);arch.position+=new Vector3(1.85f-b.center.x,-b.min.y,z-b.center.z);PrefabUtility.RecordPrefabInstancePropertyModifications(arch);
                EditorSceneManager.SaveScene(scene);
            }
            EditorApplication.Exit(0);
        }
        public static void InstallGate()
        {
            int gate=EnemyVarietySetup.Gate;Directory.CreateDirectory(Art);AssetDatabase.Refresh();log.Clear();
            if(gate<5){Boundary(gate,gate,false);Boundary(gate+1,gate,true);}else for(int s=1;s<=5;s++)Global(s);
            AssetDatabase.SaveAssets();File.WriteAllLines(ConnectedWorldChecks.Evidence+"/gate"+gate+"-installation.tsv",log);Debug.Log("HOLLOW_CONNECTED_INSTALL_OK gate="+gate);EditorApplication.Exit(0);
        }
        static void Global(int stage)
        {
            var scene=EditorSceneManager.OpenScene(EnemyVarietySetup.Scenes[stage-1]);var g=Group("Identity_"+Themes[stage-1]);
            // Original door frame renderers are replaced by a weathered Gothic shell at the same plane.
            // Original transforms/colliders and gate motion are untouched.
            var frames=Object.FindObjectsByType<MeshRenderer>().Select(r=>PrefabUtility.GetNearestPrefabInstanceRoot(r)).Where(o=>o!=null).Distinct().Where(o=>
            {var p=PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(o);return p.EndsWith("/Doorway.prefab")||p.EndsWith("/StoneArchway.prefab");}).ToArray();
            foreach(var frame in frames)
            {
                foreach(var r in frame.GetComponentsInChildren<Renderer>()){r.enabled=false;PrefabUtility.RecordPrefabInstancePropertyModifications(r);}
                Arch(g,frame.transform.position.x,frame.transform.position.z,stage);
            }
            // East/back perimeter landmarks occupy unintended empty prototype strips, never arena centres.
            if(stage==1)
            {
                Arch(g,7.8f,44,1,2.5f);Prop(g,"Fantasy_WeaponStand",new Vector3(7.8f,.03f,43.8f),new Vector3(1.2f,1.2f,.45f));
                Prop(g,"Fantasy_Banner_1",new Vector3(8.8f,1.4f,41),new Vector3(.7f,1.3f,.12f));
            }
            else if(stage==2)
            {
                Arch(g,16.5f,44,2,2.5f);Prop(g,"KayKit_floor_tile_big_grate",new Vector3(16.5f,.045f,44),new Vector3(1.7f,.03f,2.8f));
                Prop(g,"Fantasy_Chain_Coil",new Vector3(16.5f,.08f,43),new Vector3(.7f,.15f,.6f));
            }
            else if(stage==3)
            {
                Arch(g,12,37,3,2.5f);Prop(g,"Fantasy_Bookcase_2",new Vector3(12,.03f,37),new Vector3(1.5f,2.1f,.55f),null,180);
            }
            else
            {
                foreach(float z in new[]{25f,38f})
                {
                    Prop(g,"Ruins_Column_Round",new Vector3(10.5f,.03f,z),new Vector3(.75f,3.1f,.75f),Stone(stage));
                    Prop(g,stage==4?"Graveyard_altar-stone":"Graveyard_pillar-obelisk",new Vector3(10.6f,.03f,z+1.4f),new Vector3(.75f,stage==4?.9f:2,.7f),Stone(stage));
                }
            }
            foreach(var text in Object.FindObjectsByType<TextMesh>())
            {
                // These are essential clues, identities and choices, not debug labels.
                text.color=new Color(.87f,.82f,.66f,1);EditorUtility.SetDirty(text);
            }
            // Keep checkpoint/clue geometry and visibility; replace flat saturated prototype paint locally.
            foreach(var r in Object.FindObjectsByType<MeshRenderer>().Where(r=>r.name=="CheckpointRune"||r.name=="Inlaid clue marker"||r.name.StartsWith("InlaidShield")||r.name.StartsWith("InlaidEye")||r.name.StartsWith("InlaidFlame")))
            {r.sharedMaterial=Marker();PrefabUtility.RecordPrefabInstancePropertyModifications(r);}
            RegisterOcclusion(g);EditorSceneManager.SaveScene(scene);
        }
        static Material Marker()
        {
            string path=Art+"/InlaidVerdigris.mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m!=null)return m;
            m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.SetColor("_BaseColor",new Color(.28f,.43f,.41f));m.SetFloat("_Smoothness",.25f);m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",new Color(.025f,.09f,.085f));m.enableInstancing=true;AssetDatabase.CreateAsset(m,path);return m;
        }
    }
}

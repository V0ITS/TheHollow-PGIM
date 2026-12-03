using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using TheHollowBelow.AI;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Player;
using TheHollowBelow.Stage;
using TheHollowBelow.UI;
using TheHollowBelow.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static class FiveRegionSetup
    {
        public const string Bootstrap=FiveRegionWorld.Folder+"/FiveRegions.unity";
        public static readonly Vector3 Exit=new Vector3(12,-8,368),Entrance=new Vector3(0,0,-2);
        public static readonly Vector3 HeartOffset=Exit+new Vector3(0,-2,20)-Entrance;
        static readonly string[] Outputs={FiveRegionWorld.FourthPath,FiveRegionWorld.FifthPath,Bootstrap,
            FiveRegionWorld.Folder+"/SanctumThroughNav.asset",FiveRegionWorld.Folder+"/HeartNav.asset",FiveRegionWorld.Folder+"/HeartPassageNav.asset"};
        static string Evidence {get{var a=Environment.GetCommandLineArgs();int i=Array.IndexOf(a,"-hollowRun");return "Docs/Evidence/Phase14E/"+(i>=0?a[i+1]:"interactive");}}
        public static void Audit()
        {
            var lines=new List<string>{"scene\tobject\tposition\trotation\tscale\tcolliderCenter\tcolliderSize\tactiveSelf"};
            foreach(var path in new[]{FourRegionWorld.FourthPath,StageTravel.Stage05Path})
            {
                var scene=EditorSceneManager.OpenScene(path);
                foreach(var t in scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Transform>(true)))
                    if(t.name.StartsWith("StoneWall")||t.name.StartsWith("StoneFloor")||t.GetComponent<Checkpoint>()!=null||t.GetComponent<StageGate>()!=null||t.GetComponent<Stage05Choice>()!=null||t.GetComponent<WorldRegion>()!=null)
                    {
                        var c=t.GetComponent<BoxCollider>();
                        lines.Add(path+"\t"+t.name+"\t"+t.position.ToString("F3")+"\t"+t.eulerAngles.ToString("F3")+"\t"+t.lossyScale.ToString("F3")+"\t"+(c!=null?c.center.ToString("F3"):"")+"\t"+(c!=null?c.size.ToString("F3"):"")+"\t"+t.gameObject.activeSelf);
                    }
                if(scene.isDirty)throw new Exception("Audit dirtied source scene");
            }
            Directory.CreateDirectory(Evidence);File.WriteAllLines(Evidence+"/geometry.tsv",lines);
            Debug.Log("HOLLOW_14E_GEOMETRY_AUDIT_OK");
        }
        static void Preflight()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit mode required");
            foreach(var group in new[]{new[]{Outputs[0],Outputs[3]},new[]{Outputs[1],Outputs[4]},new[]{Outputs[2],Outputs[5]}})
            {
                int count=group.Count(File.Exists);if(count!=0&&count!=2)throw new Exception("Partial output requires inspection: "+string.Join(",",group));
                foreach(var path in group)if(File.Exists(path)!=File.Exists(path+".meta"))throw new Exception("Output/meta mismatch "+path);
            }
        }
        public static void Generate()
        {
            Preflight();Directory.CreateDirectory(FiveRegionWorld.Folder);AssetDatabase.Refresh();
            if(!File.Exists(Outputs[0]))
            {
                var scene=EditorSceneManager.OpenScene(FourRegionWorld.FourthPath);
                var root=scene.GetRootGameObjects().Single(r=>r.GetComponent<SanctumProductionRegion>()!=null);
                Portal(root,Exit,false);SaveNew(scene,Outputs[0]);Portal(root,Exit,true);
                var offset=root.transform.position;root.transform.position=Vector3.zero;
                root.GetComponentInChildren<EncounterNavigation>(true).ConfigureWorld(Bake(root,Outputs[3]));root.transform.position=offset;EditorSceneManager.SaveScene(scene);
            }
            if(!File.Exists(Outputs[1]))
            {
                var scene=EditorSceneManager.OpenScene(StageTravel.Stage05Path);var roots=scene.GetRootGameObjects();
                var geometry=roots.Single(r=>r.name=="Stage05Geometry");Portal(geometry,Entrance,false);SaveNew(scene,Outputs[1]);
                var active=roots.ToDictionary(r=>r,r=>r.activeSelf);foreach(var r in roots)r.SetActive(false);
                var root=new GameObject("HeartRegion");root.SetActive(false);root.AddComponent<WorldRegion>();var adapter=root.AddComponent<HeartProductionRegion>();adapter.ambient=RenderSettings.ambientLight;
                foreach(var r in roots)
                {
                    if(r.GetComponentInChildren<PlayerCombat>(true)!=null||r.GetComponentInChildren<Camera>(true)!=null||r.GetComponentInChildren<Stage01HUD>(true)!=null){Object.DestroyImmediate(r);continue;}
                    var light=r.GetComponent<Light>();if(light!=null&&light.type==LightType.Directional){adapter.directionalColor=light.color;adapter.directionalIntensity=light.intensity;Object.DestroyImmediate(r);continue;}
                    r.transform.SetParent(root.transform,true);r.SetActive(active[r]);
                }
                Portal(root,Entrance,true);root.GetComponentInChildren<EncounterNavigation>(true).ConfigureWorld(Bake(root,Outputs[4]));
                var pop=root.GetComponentInChildren<DungeonPopulation>(true);
                if(pop==null)throw new Exception("Missing authored Heart population");
                for(int i=0;i<pop.residents.Length;i++){pop.residents[i].stableId="resident."+i;pop.residents[i].position+=HeartOffset;}
                pop.arenaBoundary+=HeartOffset.z;root.transform.position=HeartOffset;EditorSceneManager.SaveScene(scene);
            }
            if(!File.Exists(Bootstrap))
            {
                var scene=EditorSceneManager.OpenScene(FourRegionSetup.Bootstrap);SaveNew(scene,Bootstrap);
                var old=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<FourRegionWorld>(true)).Single();
                var world=old.gameObject.AddComponent<FiveRegionWorld>();world.player=old.player;world.gameplayCamera=old.gameplayCamera;world.hud=old.hud;world.sun=old.sun;
                world.firstLock=old.firstLock;world.archiveLock=old.archiveLock;world.sanctumLock=old.sanctumLock;Object.DestroyImmediate(old);world.name="FiveRegionWorld";
                world.heartEnter=HeartOffset.z-1;world.heartLeave=HeartOffset.z-4;world.blendStart=Exit.z;world.blendEnd=HeartOffset.z;
                var passage=new GameObject("TheHeartPassage");
                var stone=AssetDatabase.LoadAssetAtPath<GameObject>(DungeonPrototypeGenerator.PrefabRoot+"/StoneFloor.prefab").GetComponentInChildren<Renderer>().sharedMaterial;
                var ramp=Box(passage.transform,"HeartPassageFloor",Exit+new Vector3(0,-1.2f,10),new Vector3(4.6f,.4f,20.8f),stone);ramp.transform.rotation=Quaternion.Euler(Mathf.Atan2(2,20)*Mathf.Rad2Deg,0,0);
                var cutaways=new List<Renderer>();
                for(int i=0;i<5;i++)
                {
                    var center=Exit+new Vector3(0,-.2f-i*.4f,2+i*4);
                    foreach(float x in new[]{-2.5f,2.5f})
                    {
                        var wall=Box(passage.transform,"HeartPassageCollision",center+new Vector3(x,1.3f,0),new Vector3(.6f,2.8f,4.2f),stone);wall.transform.rotation=ramp.transform.rotation;wall.GetComponent<Renderer>().enabled=false;
                        var face=Prefab(x<0?"StoneWallLow":"StoneWall",passage.transform,center+Vector3.right*x);face.transform.rotation=ramp.transform.rotation*Quaternion.Euler(0,90,0);
                        foreach(var c in face.GetComponentsInChildren<Collider>())Object.DestroyImmediate(c);cutaways.AddRange(face.GetComponentsInChildren<Renderer>());
                    }
                    if(i==1||i==3)cutaways.AddRange(Prefab("StoneArchway",passage.transform,center).GetComponentsInChildren<Renderer>());
                }
                passage.AddComponent<AtmosphereOcclusion>().candidates=cutaways.ToArray();
                var nav=new GameObject("HeartPassageNavigation");nav.transform.SetParent(passage.transform);nav.AddComponent<EncounterNavigation>().ConfigureWorld(Bake(passage,Outputs[5]));
                var links=passage.AddComponent<HeartNavigationLinks>();links.sanctumStart=Exit+Vector3.back*2;links.passageStart=Exit+new Vector3(0,-.2f,2);links.passageEnd=HeartOffset+new Vector3(0,.2f,-4);links.heartEnd=HeartOffset;
                world.heartLock=Box(passage.transform,"HeartProgressionSeal",Exit+new Vector3(0,1.5f,-1),new Vector3(4.5f,3,.25f),stone).GetComponent<Collider>();
                world.ValidateReferences();EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets();Validate();Debug.Log("HOLLOW_14E_DERIVED_CREATED_OK");
        }
        public static void Validate()
        {
            Preflight();if(Outputs.Any(p=>!File.Exists(p)))throw new Exception("Incomplete outputs");
            foreach(var path in new[]{Outputs[0],Outputs[1]})
            {
                var scene=EditorSceneManager.OpenScene(path);var roots=scene.GetRootGameObjects();var root=roots.Single(r=>r.GetComponent<WorldRegion>()!=null);
                if(root.activeSelf||root.transform.position!=(path==Outputs[0]?FourRegionSetup.SanctumOffset:HeartOffset))throw new Exception("Region placement/activation");
                if(roots.SelectMany(r=>r.GetComponentsInChildren<PlayerCombat>(true)).Any()||roots.SelectMany(r=>r.GetComponentsInChildren<Camera>(true)).Any()||roots.SelectMany(r=>r.GetComponentsInChildren<Stage01HUD>(true)).Any())throw new Exception("Duplicate authority");
                if(path==Outputs[1]&&root.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="ReleasedHeart").gameObject.activeSelf)throw new Exception("Release core initially active");
                NoMissing(roots);if(scene.isDirty)throw new Exception("Validation changed scene");
            }
            var boot=EditorSceneManager.OpenScene(Bootstrap);var all=boot.GetRootGameObjects();all.SelectMany(r=>r.GetComponentsInChildren<FiveRegionWorld>(true)).Single().ValidateReferences();
            if(all.SelectMany(r=>r.GetComponentsInChildren<PlayerCombat>(true)).Count()!=1||all.SelectMany(r=>r.GetComponentsInChildren<Camera>(true)).Count()!=1||all.SelectMany(r=>r.GetComponentsInChildren<AudioListener>(true)).Count()!=1||all.SelectMany(r=>r.GetComponentsInChildren<Stage01HUD>(true)).Count()!=1)throw new Exception("Bootstrap authority");
            NoMissing(all);if(boot.isDirty)throw new Exception("Validation changed bootstrap");Debug.Log("HOLLOW_14E_DERIVED_VALIDATED_OK");
        }
        static void NoMissing(GameObject[] roots){foreach(var t in roots.SelectMany(r=>r.GetComponentsInChildren<Transform>(true)))if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)!=0)throw new Exception("Missing script "+t.name);}
        static void SaveNew(UnityEngine.SceneManagement.Scene scene,string path){if(!Outputs.Contains(path)||File.Exists(path)||!EditorSceneManager.SaveScene(scene,path))throw new Exception("Refuse overwrite/save failure "+path);}
        static void Portal(GameObject root,Vector3 position,bool remove){var walls=root.GetComponentsInChildren<Transform>(true).Where(t=>t.name.StartsWith("StoneWall")&&Vector3.Distance(t.position,position)<.01f).ToArray();if(walls.Length!=1)throw new Exception("Measured endcap changed "+position);if(remove)Object.DestroyImmediate(walls[0].gameObject);}
        static GameObject Prefab(string name,Transform parent,Vector3 p){var go=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(DungeonPrototypeGenerator.PrefabRoot+"/"+name+".prefab"));go.transform.SetParent(parent);go.transform.position=p;return go;}
        static GameObject Box(Transform parent,string name,Vector3 p,Vector3 size,Material material){var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(parent);go.transform.position=p;go.transform.localScale=size;go.GetComponent<Renderer>().sharedMaterial=material;return go;}
        static NavMeshData Bake(GameObject root,string path)
        {
            if(!Outputs.Contains(path)||File.Exists(path))throw new Exception("Refuse nav overwrite");
            var sources=new List<NavMeshBuildSource>();Bounds bounds=new Bounds();bool first=true;
            foreach(var c in root.GetComponentsInChildren<BoxCollider>(true))if(c.enabled&&!c.isTrigger&&c.GetComponentInParent<Health>(true)==null&&c.GetComponentInParent<StageGate>(true)==null)
            {
                sources.Add(new NavMeshBuildSource{shape=NavMeshBuildSourceShape.Box,transform=c.transform.localToWorldMatrix*Matrix4x4.Translate(c.center),size=c.size,area=0});
                var b=new Bounds(c.transform.TransformPoint(c.center),Vector3.Scale(c.size,c.transform.lossyScale));if(first){bounds=b;first=false;}else bounds.Encapsulate(b);
            }
            bounds.Expand(new Vector3(4,12,4));var settings=NavMesh.GetSettingsByIndex(0);settings.agentRadius=.5f;settings.agentHeight=1.8f;settings.agentClimb=.15f;settings.overrideVoxelSize=true;settings.voxelSize=.05f;
            var data=NavMeshBuilder.BuildNavMeshData(settings,sources,bounds,Vector3.zero,Quaternion.identity);if(data==null)throw new Exception("Nav bake failed");AssetDatabase.CreateAsset(data,path);return data;
        }
    }
}

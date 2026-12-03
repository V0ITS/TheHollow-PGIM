using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using TheHollowBelow.AI;
using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using TheHollowBelow.Enemies;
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
    public static class FourRegionSetup
    {
        public const string Bootstrap=FourRegionWorld.Folder+"/FourRegions.unity";
        public static readonly Vector3 SanctumOffset=new Vector3(12,-8,310);
        static readonly string[] Outputs={FourRegionWorld.ThirdPath,FourRegionWorld.FourthPath,Bootstrap,
            FourRegionWorld.Folder+"/ArchiveThroughNav.asset",FourRegionWorld.Folder+"/SanctumNav.asset",FourRegionWorld.Folder+"/SanctumPassageNav.asset"};
        public static void ValidateOutputContract()
        {
            if(Outputs.Distinct().Count()!=6||Outputs.Any(p=>!p.StartsWith(FourRegionWorld.Folder+"/",StringComparison.Ordinal)))throw new Exception("Output path contract");
            if(SanctumOffset+new Vector3(0,0,-2)!=new Vector3(12,-8,308))throw new Exception("Portal geometry");
        }
        static void Preflight()
        {
            ValidateOutputContract();
            // Completed groups may be resumed read-only; an interrupted partial group is never silently overwritten.
            foreach(var group in new[]{new[]{Outputs[0],Outputs[3]},new[]{Outputs[1],Outputs[4]},new[]{Outputs[2],Outputs[5]}})
            {
                int count=group.Count(File.Exists);
                if(count!=0&&count!=group.Length)throw new Exception("Partial output group requires inspection: "+string.Join(",",group));
                foreach(var p in group)if(!File.Exists(p)&&File.Exists(p+".meta"))throw new Exception("Orphan output meta: "+p);
            }
            foreach(var p in Outputs.Where(File.Exists))
            {
                if(!File.Exists(p+".meta"))throw new Exception("Output meta missing: "+p);
                if(p.EndsWith(".asset")&&AssetDatabase.LoadAssetAtPath<NavMeshData>(p)==null)throw new Exception("Output is not navigation: "+p);
            }
        }
        public static void Generate(){GenerateRegions();GenerateBootstrap();Validate();}
        // Explicit repair for the reproduced inactive-parent gate bake; never invoked by normal reruns.
        public static void RepairInactiveGateBake()
        {
            Preflight();
            foreach(var pair in new[]{new[]{FourRegionWorld.ThirdPath,Outputs[3]},new[]{FourRegionWorld.FourthPath,Outputs[4]}})
            {
                ValidateRegion(pair[0]);var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
                var root=scene.GetRootGameObjects().Single(r=>r.GetComponent<WorldRegion>()!=null);root.transform.position=Vector3.zero;
                var replacement=BuildNavigation(root);var asset=AssetDatabase.LoadAssetAtPath<NavMeshData>(pair[1]);
                if(asset==null)throw new Exception("Missing repair target");EditorUtility.CopySerialized(replacement,asset);EditorUtility.SetDirty(asset);Object.DestroyImmediate(replacement);
            }
            AssetDatabase.SaveAssets();Debug.Log("HOLLOW_14D_NAV_REPAIR_OK");
        }
        public static void GenerateRegions()
        {
            Preflight();Directory.CreateDirectory(FourRegionWorld.Folder);AssetDatabase.Refresh();
            if(File.Exists(FourRegionWorld.ThirdPath))ValidateRegion(FourRegionWorld.ThirdPath);
            else
            {
                var scene=EditorSceneManager.OpenScene(ThreeRegionWorld.ThirdPath);SaveNew(scene,FourRegionWorld.ThirdPath);
                var root=scene.GetRootGameObjects().Single(r=>r.GetComponent<ArchiveProductionRegion>()!=null);
                OpenPortal(root,new Vector3(12,-6,288));var offset=root.transform.position;root.transform.position=Vector3.zero;
                root.GetComponentInChildren<EncounterNavigation>(true).ConfigureWorld(Bake(root,Outputs[3]));root.transform.position=offset;
                EditorSceneManager.SaveScene(scene);
            }
            if(File.Exists(FourRegionWorld.FourthPath))ValidateRegion(FourRegionWorld.FourthPath);
            else
            {
                var scene=EditorSceneManager.OpenScene(StageTravel.Stage04Path);SaveNew(scene,FourRegionWorld.FourthPath);
                var roots=scene.GetRootGameObjects();foreach(var r in roots)r.SetActive(false);
                var root=new GameObject("SanctumRegion");root.SetActive(false);root.AddComponent<WorldRegion>();
                var adapter=root.AddComponent<SanctumProductionRegion>();adapter.ambient=RenderSettings.ambientLight;
                foreach(var r in roots)
                {
                    if(r.GetComponentInChildren<PlayerCombat>(true)!=null||r.GetComponentInChildren<Camera>(true)!=null||r.GetComponentInChildren<Stage01HUD>(true)!=null)
                    {Object.DestroyImmediate(r);continue;}
                    var light=r.GetComponent<Light>();
                    if(light!=null&&light.type==LightType.Directional){adapter.directionalColor=light.color;adapter.directionalIntensity=light.intensity;Object.DestroyImmediate(r);continue;}
                    r.transform.SetParent(root.transform,true);r.SetActive(true);
                }
                OpenPortal(root,new Vector3(0,0,-2));root.GetComponentInChildren<EncounterNavigation>(true).ConfigureWorld(Bake(root,Outputs[4]));
                var pop=root.GetComponentInChildren<DungeonPopulation>(true);
                for(int i=0;i<pop.residents.Length;i++){pop.residents[i].stableId="resident."+i;pop.residents[i].position+=SanctumOffset;}
                pop.arenaBoundary+=SanctumOffset.z;root.transform.position=SanctumOffset;EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets();Debug.Log("HOLLOW_14D_REGIONS_CREATED_OK");
        }
        public static void GenerateBootstrap()
        {
            Preflight();if(!File.Exists(FourRegionWorld.ThirdPath)||!File.Exists(FourRegionWorld.FourthPath))throw new Exception("Generate regions first");
            if(File.Exists(Bootstrap)){Validate();return;}
            var scene=EditorSceneManager.OpenScene(ThreeRegionSetup.Bootstrap);SaveNew(scene,Bootstrap);
            var old=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<ThreeRegionWorld>(true)).Single();
            var world=old.gameObject.AddComponent<FourRegionWorld>();world.player=old.player;world.gameplayCamera=old.gameplayCamera;
            world.hud=old.hud;world.sun=old.sun;world.firstLock=old.firstLock;world.archiveLock=old.archiveLock;Object.DestroyImmediate(old);world.name="FourRegionWorld";
            var passage=new GameObject("TheSanctumPassage");
            var stone=AssetDatabase.LoadAssetAtPath<GameObject>(DungeonPrototypeGenerator.PrefabRoot+"/StoneFloor.prefab").GetComponentInChildren<Renderer>().sharedMaterial;
            var ramp=Box(passage.transform,"SanctumPassageFloor",new Vector3(12,-7.20f,298),new Vector3(4.6f,.4f,20.8f),stone);
            ramp.transform.rotation=Quaternion.Euler(Mathf.Atan2(2,20)*Mathf.Rad2Deg,0,0);
            var cutaways=new List<Renderer>();
            for(int i=0;i<5;i++)
            {
                float z=290+i*4,y=-6-(z-288)*.1f;
                foreach(float x in new[]{9.5f,14.5f})
                {
                    var wall=Box(passage.transform,"SanctumPassageCollision",new Vector3(x,y+1.3f,z),new Vector3(.6f,2.8f,4.2f),stone);
                    wall.transform.rotation=ramp.transform.rotation;wall.GetComponent<Renderer>().enabled=false;
                    var face=Prefab(x<12?"StoneWallLow":"StoneWall",passage.transform,new Vector3(x,y,z));face.transform.rotation=ramp.transform.rotation*Quaternion.Euler(0,90,0);
                    foreach(var c in face.GetComponentsInChildren<Collider>())Object.DestroyImmediate(c);cutaways.AddRange(face.GetComponentsInChildren<Renderer>());
                }
                if(i==1||i==3)cutaways.AddRange(Prefab("StoneArchway",passage.transform,new Vector3(12,y,z)).GetComponentsInChildren<Renderer>());
            }
            passage.AddComponent<AtmosphereOcclusion>().candidates=cutaways.ToArray();
            var nav=new GameObject("SanctumPassageNavigation");nav.transform.SetParent(passage.transform);
            nav.AddComponent<EncounterNavigation>().ConfigureWorld(Bake(passage,Outputs[5]));passage.AddComponent<SanctumNavigationLinks>();
            world.sanctumLock=Box(passage.transform,"SanctumProgressionSeal",new Vector3(12,-4.5f,287),new Vector3(4.5f,3,.25f),stone).GetComponent<Collider>();
            world.ValidateReferences();EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("HOLLOW_14D_DERIVED_CREATED_OK");
        }
        static void SaveNew(UnityEngine.SceneManagement.Scene scene,string destination)
        {if(!Outputs.Contains(destination)||File.Exists(destination))throw new Exception("Refuse scene overwrite "+destination);if(!EditorSceneManager.SaveScene(scene,destination))throw new Exception("Save failed "+destination);}
        static void ValidateRegion(string path)
        {
            var scene=EditorSceneManager.OpenScene(path);var roots=scene.GetRootGameObjects();
            var regions=roots.SelectMany(r=>r.GetComponentsInChildren<WorldRegion>(true)).ToArray();
            if(regions.Length!=1||regions[0].gameObject.activeSelf)throw new Exception("Inactive region required "+path);
            var region=regions[0];bool sanctum=path==FourRegionWorld.FourthPath;
            if(region.transform.position!=(sanctum?SanctumOffset:ThreeRegionSetup.ArchiveOffset))throw new Exception("Placement changed "+path);
            if(roots.SelectMany(r=>r.GetComponentsInChildren<PlayerCombat>(true)).Any()||roots.SelectMany(r=>r.GetComponentsInChildren<Camera>(true)).Any()||roots.SelectMany(r=>r.GetComponentsInChildren<Stage01HUD>(true)).Any())throw new Exception("Region has owner duplicate");
            if(sanctum)
            {
                if(region.GetComponent<SanctumProductionRegion>()==null)throw new Exception("Missing adapter");
                var boss=region.GetComponentInChildren<LastWarden>(true);
                if(boss==null||boss.ArenaMin!=new Vector2(-9,23)||boss.ArenaMax!=new Vector2(9,42))throw new Exception("Authored arena changed");
                var pop=region.GetComponentInChildren<DungeonPopulation>(true);
                if(pop.residents.Length!=2||pop.arenaBoundary!=328||pop.residents.Select(r=>r.stableId).Distinct().Count()!=2)throw new Exception("Resident contract");
                if(!region.GetComponentsInChildren<Transform>(true).Any(t=>t.name.StartsWith("StoneWall")&&Vector3.Distance(t.position,new Vector3(12,-8,368))<.1f))throw new Exception("Final endcap missing");
            }
            else if(region.GetComponent<ArchiveProductionRegion>()==null)throw new Exception("Missing Archive adapter");
            NoMissing(roots);if(scene.isDirty)throw new Exception("Read-only validation dirtied scene");
        }
        public static void Validate()
        {
            Preflight();if(Outputs.Any(p=>!File.Exists(p)))throw new Exception("Outputs incomplete");
            ValidateRegion(FourRegionWorld.ThirdPath);ValidateRegion(FourRegionWorld.FourthPath);
            var scene=EditorSceneManager.OpenScene(Bootstrap);var roots=scene.GetRootGameObjects();
            var world=roots.SelectMany(r=>r.GetComponentsInChildren<FourRegionWorld>(true)).Single();world.ValidateReferences();
            if(roots.SelectMany(r=>r.GetComponentsInChildren<PlayerCombat>(true)).Count()!=1||roots.SelectMany(r=>r.GetComponentsInChildren<Camera>(true)).Count()!=1||roots.SelectMany(r=>r.GetComponentsInChildren<Stage01HUD>(true)).Count()!=1||roots.SelectMany(r=>r.GetComponentsInChildren<AudioListener>(true)).Count()!=1)throw new Exception("Bootstrap authority count");
            NoMissing(roots);if(scene.isDirty)throw new Exception("Read-only validation dirtied bootstrap");
            Debug.Log("HOLLOW_14D_DERIVED_VALIDATED_OK");
        }
        static void NoMissing(GameObject[] roots)
        {foreach(var t in roots.SelectMany(r=>r.GetComponentsInChildren<Transform>(true)))if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)!=0)throw new Exception("Missing script "+t.name);}
        static void OpenPortal(GameObject root,Vector3 position)
        {var walls=root.GetComponentsInChildren<Transform>(true).Where(t=>t.name.StartsWith("StoneWall")&&Vector3.Distance(t.position,position)<.1f).ToArray();if(walls.Length!=1)throw new Exception("Expected one endcap at "+position);Object.DestroyImmediate(walls[0].gameObject);}
        static GameObject Prefab(string name,Transform parent,Vector3 position)
        {var go=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(DungeonPrototypeGenerator.PrefabRoot+"/"+name+".prefab"));go.transform.SetParent(parent);go.transform.position=position;return go;}
        static GameObject Box(Transform parent,string name,Vector3 position,Vector3 size,Material material)
        {var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(parent);go.transform.position=position;go.transform.localScale=size;go.GetComponent<Renderer>().sharedMaterial=material;return go;}
        static NavMeshData Bake(GameObject root,string path)
        {
            if(!Outputs.Contains(path)||File.Exists(path))throw new Exception("Refuse nav overwrite "+path);
            var data=BuildNavigation(root);AssetDatabase.CreateAsset(data,path);return data;
        }
        static NavMeshData BuildNavigation(GameObject root)
        {
            var sources=new List<NavMeshBuildSource>();Bounds bounds=new Bounds();bool first=true;
            foreach(var c in root.GetComponentsInChildren<BoxCollider>(true))if(c.enabled&&!c.isTrigger&&c.GetComponentInParent<Health>(true)==null&&c.GetComponentInParent<StageGate>(true)==null)
            {
                sources.Add(new NavMeshBuildSource{shape=NavMeshBuildSourceShape.Box,transform=c.transform.localToWorldMatrix*Matrix4x4.Translate(c.center),size=c.size,area=0});
                var b=new Bounds(c.transform.TransformPoint(c.center),Vector3.Scale(c.size,c.transform.lossyScale));if(first){bounds=b;first=false;}else bounds.Encapsulate(b);
            }
            bounds.Expand(new Vector3(4,12,4));var settings=NavMesh.GetSettingsByIndex(0);settings.agentRadius=.5f;settings.agentHeight=1.8f;settings.agentClimb=.15f;settings.overrideVoxelSize=true;settings.voxelSize=.05f;
            var data=NavMeshBuilder.BuildNavMeshData(settings,sources,bounds,Vector3.zero,Quaternion.identity);if(data==null)throw new Exception("Navigation bake failed");return data;
        }
    }
}

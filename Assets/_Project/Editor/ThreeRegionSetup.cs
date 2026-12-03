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
    public static class ThreeRegionSetup
    {
        public const string Bootstrap=ThreeRegionWorld.Folder+"/ThreeRegions.unity";
        public static readonly Vector3 ArchiveOffset=new Vector3(12,-6,190);
        public static void Generate()
        {
            if(File.Exists(Bootstrap))throw new InvalidOperationException("Refuse overwrite of derived world.");
            Directory.CreateDirectory(ThreeRegionWorld.Folder);
            var scene=EditorSceneManager.OpenScene(FirstConnectionWorld.SecondPath);
            EditorSceneManager.SaveScene(scene,ThreeRegionWorld.SecondPath);
            var drowned=scene.GetRootGameObjects().Single(r=>r.GetComponent<ProductionRegion>()!=null);
            OpenPortal(drowned,new Vector3(12,-4,166));
            // Bake in region-local coordinates; EncounterNavigation applies the offset once at registration.
            var offset=drowned.transform.position;drowned.transform.position=Vector3.zero;
            drowned.GetComponentInChildren<EncounterNavigation>(true).ConfigureWorld(Bake(drowned,"DrownedThroughNav"));
            drowned.transform.position=offset;EditorSceneManager.SaveScene(scene);

            scene=EditorSceneManager.OpenScene(StageTravel.Stage03Path);
            EditorSceneManager.SaveScene(scene,ThreeRegionWorld.ThirdPath);
            var roots=scene.GetRootGameObjects();foreach(var root in roots)root.SetActive(false);
            var archive=new GameObject("ArchiveRegion");archive.SetActive(false);archive.AddComponent<WorldRegion>();
            var adapter=archive.AddComponent<ArchiveProductionRegion>();adapter.ambient=RenderSettings.ambientLight;
            foreach(var root in roots)
            {
                if(root.GetComponentInChildren<PlayerCombat>(true)!=null||root.GetComponentInChildren<Camera>(true)!=null||root.GetComponentInChildren<Stage01HUD>(true)!=null)
                {Object.DestroyImmediate(root);continue;}
                var light=root.GetComponent<Light>();
                if(light!=null&&light.type==LightType.Directional)
                {adapter.directionalColor=light.color;adapter.directionalIntensity=light.intensity;Object.DestroyImmediate(root);continue;}
                root.transform.SetParent(archive.transform,true);root.SetActive(true);
            }
            OpenPortal(archive,new Vector3(0,0,-2));
            archive.GetComponentInChildren<EncounterNavigation>(true).ConfigureWorld(Bake(archive,"ArchiveNav"));
            var population=archive.GetComponentInChildren<DungeonPopulation>(true);
            for(int i=0;i<population.residents.Length;i++){population.residents[i].stableId="resident."+i;population.residents[i].position+=ArchiveOffset;}
            population.arenaBoundary+=ArchiveOffset.z;archive.transform.position=ArchiveOffset;
            EditorSceneManager.SaveScene(scene);

            BuildBootstrap();
        }
        // Resume only the unfinished newly-created bootstrap; never overwrite an accepted scene.
        public static void FinishBootstrap()
        {
            var scene=EditorSceneManager.OpenScene(Bootstrap);
            if(scene.GetRootGameObjects().Any(r=>r.GetComponent<ThreeRegionWorld>()!=null))throw new Exception("Already generated");
            BuildBootstrap();
        }
        private static void BuildBootstrap()
        {
            var scene=EditorSceneManager.OpenScene(FirstConnectionSetup.Bootstrap);
            EditorSceneManager.SaveScene(scene,Bootstrap);
            var old=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<FirstConnectionWorld>(true)).Single();
            var world=old.gameObject.AddComponent<ThreeRegionWorld>();world.player=old.player;world.gameplayCamera=old.gameplayCamera;
            world.hud=old.hud;world.sun=old.sun;world.firstLock=old.passageLock;Object.DestroyImmediate(old);world.name="ThreeRegionWorld";
            var passage=new GameObject("TheForgottenPassage");
            var stone=AssetDatabase.LoadAssetAtPath<Material>(DungeonPrototypeGenerator.MaterialRoot+"/Stone.mat");
            if(stone==null)stone=AssetDatabase.LoadAssetAtPath<GameObject>(DungeonPrototypeGenerator.PrefabRoot+"/StoneFloor.prefab").GetComponentInChildren<Renderer>().sharedMaterial;
            var ramp=Box(passage.transform,"ForgottenPassageFloor",new Vector3(12,-5.21f,177),new Vector3(4.6f,.4f,22.8f),stone);
            ramp.transform.rotation=Quaternion.Euler(Mathf.Atan2(2,22)*Mathf.Rad2Deg,0,0);
            var cutaways=new List<Renderer>();
            for(int i=0;i<6;i++)
            {
                float z=167+i*4,y=-4-(z-166)*2/22;
                foreach(float x in new[]{9.5f,14.5f})
                {
                    var wall=Box(passage.transform,"PassageCollision",new Vector3(x,y+1.3f,z),new Vector3(.6f,2.8f,4.2f),stone);
                    wall.transform.rotation=ramp.transform.rotation;wall.GetComponent<Renderer>().enabled=false;
                    var face=Prefab(x<12?"StoneWallLow":"StoneWall",passage.transform,new Vector3(x,y,z));
                    face.transform.rotation=ramp.transform.rotation*Quaternion.Euler(0,90,0);
                    foreach(var c in face.GetComponentsInChildren<Collider>())Object.DestroyImmediate(c);
                    cutaways.AddRange(face.GetComponentsInChildren<Renderer>());
                }
                if(i==1||i==4)
                {
                    var arch=Prefab("StoneArchway",passage.transform,new Vector3(12,y,z));
                    cutaways.AddRange(arch.GetComponentsInChildren<Renderer>());
                }
            }
            // Reuse scholarly furnishings at the destination, outside the central walking lane.
            var shelf=Prefab("ArchiveBookshelf",passage.transform,new Vector3(14,-5.65f,184));
            shelf.transform.rotation=Quaternion.Euler(0,90,0);shelf.transform.localScale=Vector3.one*.65f;
            cutaways.AddRange(shelf.GetComponentsInChildren<Renderer>());
            var wet=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Dungeon/ShallowWater.mat");
            var drain=Box(passage.transform,"FloodedDrain",new Vector3(13.75f,-4.34f,170),new Vector3(.35f,.025f,7),wet);
            Object.DestroyImmediate(drain.GetComponent<Collider>());drain.transform.rotation=ramp.transform.rotation;
            passage.AddComponent<AtmosphereOcclusion>().candidates=cutaways.ToArray();
            var nav=new GameObject("ForgottenPassageNavigation");nav.transform.SetParent(passage.transform);
            nav.AddComponent<EncounterNavigation>().ConfigureWorld(Bake(passage,"ForgottenPassageNav"));
            passage.AddComponent<ArchiveNavigationLinks>();
            world.archiveLock=Box(passage.transform,"ArchiveProgressionSeal",new Vector3(12,-2.5f,165),new Vector3(4.5f,3,.25f),stone).GetComponent<Collider>();
            EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            Debug.Log("HOLLOW_14C_DERIVED_CREATED_OK: retained production Archive, offset (12,-6,190), original 14B untouched");
        }
        private static void OpenPortal(GameObject root,Vector3 position)
        {
            var walls=root.GetComponentsInChildren<Transform>(true).Where(t=>t.name.StartsWith("StoneWall")&&Vector3.Distance(t.position,position)<.1f).ToArray();
            if(walls.Length!=1)throw new Exception("Expected one endcap at "+position+", found "+walls.Length);
            Object.DestroyImmediate(walls[0].gameObject);
        }
        private static GameObject Prefab(string name,Transform parent,Vector3 position)
        {string path=name=="ArchiveBookshelf"?"Assets/_Project/Prefabs/Dungeon/ArchiveBookshelf.prefab":DungeonPrototypeGenerator.PrefabRoot+"/"+name+".prefab";var go=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path));go.transform.SetParent(parent);go.transform.position=position;return go;}
        private static GameObject Box(Transform parent,string name,Vector3 position,Vector3 size,Material material)
        {var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(parent);go.transform.position=position;go.transform.localScale=size;go.GetComponent<Renderer>().sharedMaterial=material;return go;}
        private static NavMeshData Bake(GameObject root,string name)
        {
            var sources=new List<NavMeshBuildSource>();Bounds bounds=new Bounds();bool first=true;
            foreach(var c in root.GetComponentsInChildren<BoxCollider>(true))
                if(c.enabled&&!c.isTrigger&&c.GetComponentInParent<Health>()==null&&c.GetComponent<StageGate>()==null)
                {
                    sources.Add(new NavMeshBuildSource{shape=NavMeshBuildSourceShape.Box,transform=c.transform.localToWorldMatrix*Matrix4x4.Translate(c.center),size=c.size,area=0});
                    var b=new Bounds(c.transform.TransformPoint(c.center),Vector3.Scale(c.size,c.transform.lossyScale));if(first){bounds=b;first=false;}else bounds.Encapsulate(b);
                }
            bounds.Expand(new Vector3(4,12,4));
            var settings=NavMesh.GetSettingsByIndex(0);settings.agentRadius=.5f;settings.agentHeight=1.8f;settings.agentClimb=.15f;settings.overrideVoxelSize=true;settings.voxelSize=.05f;
            var data=NavMeshBuilder.BuildNavMeshData(settings,sources,bounds,Vector3.zero,Quaternion.identity);
            if(data==null)throw new Exception("Navigation bake failed "+name);
            AssetDatabase.CreateAsset(data,ThreeRegionWorld.Folder+"/"+name+".asset");return data;
        }
    }
}

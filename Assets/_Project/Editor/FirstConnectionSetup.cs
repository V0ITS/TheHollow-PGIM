using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheHollowBelow.AI;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using TheHollowBelow.Stage;
using TheHollowBelow.UI;
using TheHollowBelow.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static class FirstConnectionSetup
    {
        public const string Bootstrap=FirstConnectionWorld.Folder+"/FirstConnection.unity";
        public static void DressPassage()
        {
            var scene=EditorSceneManager.OpenScene(Bootstrap);var corridor=GameObject.Find("AncientDrainageDescent");
            if(corridor.transform.Find("AuthoredMasonryCladding")!=null)return;
            const string backup="Docs/Evidence/Phase14B/bootstrap-before-cladding.unity.txt";
            if(!File.Exists(backup))File.Copy(Bootstrap,backup);
            var root=new GameObject("AuthoredMasonryCladding");root.transform.SetParent(corridor.transform);
            var renderers=corridor.GetComponent<AtmosphereOcclusion>().candidates.ToList();
            foreach(var wall in corridor.GetComponentsInChildren<Transform>().Where(t=>t.name=="DrainageMasonry"))
            {
                wall.GetComponent<Renderer>().enabled=false;
                // Collision stays continuous. Reuse the production stone facade; low foreground courses keep Ethan readable.
                bool near=wall.position.x<0;
                var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(DungeonPrototypeGenerator.PrefabRoot+(near?"/StoneWallLow.prefab":"/StoneWall.prefab"));
                var face=(GameObject)PrefabUtility.InstantiatePrefab(prefab);face.transform.SetParent(root.transform);
                face.transform.position=new Vector3(wall.position.x,wall.position.y-1.3f,wall.position.z);
                face.transform.rotation=Quaternion.Euler(Mathf.Atan2(4,20)*Mathf.Rad2Deg,0,0)*Quaternion.Euler(0,90,0);
                foreach(var collider in face.GetComponentsInChildren<Collider>())Object.DestroyImmediate(collider);
                renderers.AddRange(face.GetComponentsInChildren<Renderer>());
            }
            corridor.GetComponent<AtmosphereOcclusion>().candidates=renderers.ToArray();EditorSceneManager.SaveScene(scene);
        }
        [MenuItem("Tools/The Hollow Below/Phase14B/Create First Connection")]
        public static void Generate()
        {
            Directory.CreateDirectory(FirstConnectionWorld.Folder);Directory.CreateDirectory("Docs/Evidence/Phase14B");
            if(File.Exists(Bootstrap))return;
            var audit=new List<string>{"region\ttype\tname\tlocal-position\tworld-position"};
            for(int index=0;index<2;index++)
            {
                var scene=EditorSceneManager.OpenScene(index==0?Stage01Generator.ScenePath:StageTravel.Stage02Path);
                // Save to a new path BEFORE editing; original YAML and GUID are never saved.
                EditorSceneManager.SaveScene(scene,index==0?FirstConnectionWorld.FirstPath:FirstConnectionWorld.SecondPath);
                var roots=scene.GetRootGameObjects();foreach(var root in roots)root.SetActive(false);
                var rootRegion=new GameObject(index==0?"ForsakenRegion":"DrownedRegion");rootRegion.SetActive(false);
                var adapter=rootRegion.AddComponent<ProductionRegion>();adapter.regionId=index==0?"forsaken":"drowned";
                adapter.ambient=RenderSettings.ambientLight;rootRegion.AddComponent<WorldRegion>();
                foreach(var root in roots)
                {
                    if(root.GetComponentInChildren<PlayerCombat>(true)!=null || root.GetComponentInChildren<Camera>(true)!=null || root.GetComponentInChildren<Stage01HUD>(true)!=null)
                    {Object.DestroyImmediate(root);continue;}
                    var light=root.GetComponent<Light>();
                    if(light!=null&&light.type==LightType.Directional)
                    {adapter.directionalColor=light.color;adapter.directionalIntensity=light.intensity;Object.DestroyImmediate(root);continue;}
                    root.transform.SetParent(rootRegion.transform,true);root.SetActive(true);
                }
                foreach(var legacy in rootRegion.GetComponentsInChildren<Stage01RpgSession>(true))Object.DestroyImmediate(legacy);
                // Open only the authored end-cap wall prefab at each connecting portal.
                foreach(var t in rootRegion.GetComponentsInChildren<Transform>(true).ToArray())
                    if(t!=null&&t.name.StartsWith("StoneWall")&&Mathf.Abs(t.position.x)<.1f&&Mathf.Abs(t.position.z-(index==0?62:-2))<.1f)
                    {audit.Add(index+"\tportal-removed\t"+t.name+"\t"+t.position+"\tderived-only");Object.DestroyImmediate(t.gameObject);}
                var nav=rootRegion.GetComponentInChildren<EncounterNavigation>(true);
                var data=Bake(rootRegion,index==0?"ForsakenNav":"DrownedNav");nav.ConfigureWorld(data);
                Vector3 offset=index==0?Vector3.zero:new Vector3(0,-4,84);
                var pop=rootRegion.GetComponentInChildren<DungeonPopulation>(true);
                for(int i=0;i<pop.residents.Length;i++){pop.residents[i].stableId="resident."+i;pop.residents[i].position+=offset;}
                pop.arenaBoundary+=offset.z;
                foreach(var c in rootRegion.GetComponentsInChildren<Component>(true))
                    if(c is Checkpoint||c is EnemyBrain||c is StageGate||c is EncounterNavigation)
                        audit.Add(index+"\t"+c.GetType().Name+"\t"+c.name+"\t"+c.transform.position+"\t"+(c.transform.position+offset));
                rootRegion.transform.position=offset;
                EditorSceneManager.SaveScene(scene);
            }
            File.WriteAllLines("Docs/Evidence/Phase14B/coordinate-audit.tsv",audit);
            var source=EditorSceneManager.OpenScene(Stage01Generator.ScenePath);
            var player=Object.FindAnyObjectByType<PlayerCombat>();var camera=Camera.main;var hud=Object.FindAnyObjectByType<Stage01HUD>();
            var sun=Object.FindObjectsByType<Light>().Single(l=>l.type==LightType.Directional);
            var bootstrap=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
            foreach(var root in new[]{player.transform.root.gameObject,camera.transform.root.gameObject,hud.transform.root.gameObject,sun.gameObject})
            {root.SetActive(false);SceneManager.MoveGameObjectToScene(root,bootstrap);}
            EditorSceneManager.CloseScene(source,true);SceneManager.SetActiveScene(bootstrap);
            player.GetComponent<PlayerMemory>().BindWorld();player.GetComponent<EchoEnergy>().BindWorld();
            var world=new GameObject("FirstConnectionWorld").AddComponent<FirstConnectionWorld>();
            world.player=player;world.gameplayCamera=camera;world.hud=hud;world.sun=sun;sun.gameObject.SetActive(true);
            var corridor=new GameObject("AncientDrainageDescent");
            var stone=AssetDatabase.LoadAssetAtPath<Material>(DungeonPrototypeGenerator.MaterialRoot+"/Stone.mat");
            if(stone==null)stone=AssetDatabase.LoadAssetAtPath<GameObject>(DungeonPrototypeGenerator.PrefabRoot+"/StoneFloor.prefab").GetComponentInChildren<Renderer>().sharedMaterial;
            var wet=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Dungeon/ShallowWater.mat");
            // 20m / 4m descent, continuous sloped box collider with overlap at both authored floors.
            var ramp=Box(corridor.transform,"DrainageRamp",new Vector3(0,-2.22f,72),new Vector3(4.6f,.4f,20.8f),stone);
            ramp.transform.rotation=Quaternion.Euler(Mathf.Atan2(4,20)*Mathf.Rad2Deg,0,0);
            var cutaways=new List<Renderer>();
            for(int i=0;i<5;i++)
            {
                float z=64+i*4,y=-.4f-i*.8f;
                foreach(float x in new[]{-2.5f,2.5f})
                {
                    var wall=Box(corridor.transform,"DrainageMasonry",new Vector3(x,y+1.3f,z),new Vector3(.6f,2.8f,4.2f),stone);
                    wall.transform.rotation=ramp.transform.rotation;cutaways.Add(wall.GetComponent<Renderer>());
                    var pillar=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(DungeonPrototypeGenerator.PrefabRoot+"/StonePillar.prefab"));
                    pillar.transform.SetParent(corridor.transform);pillar.transform.position=new Vector3(x,y,z-1.8f);pillar.transform.localScale*=.65f;
                    cutaways.AddRange(pillar.GetComponentsInChildren<Renderer>());
                }
                if(i>=2){var drain=Box(corridor.transform,"WetDrain",new Vector3(1.7f,y+.04f,z),new Vector3(.4f,.03f,3.8f),wet);Object.DestroyImmediate(drain.GetComponent<Collider>());drain.transform.rotation=ramp.transform.rotation;}
            }
            corridor.AddComponent<AtmosphereOcclusion>().candidates=cutaways.ToArray();
            var navObject=new GameObject("CorridorNavigation");navObject.transform.SetParent(corridor.transform);
            navObject.AddComponent<EncounterNavigation>().ConfigureWorld(Bake(corridor,"CorridorNav"));
            corridor.AddComponent<ConnectionNavigationLinks>();
            var lockObject=Box(corridor.transform,"PassageSeal",new Vector3(0,1.5f,61),new Vector3(4.5f,3,.25f),stone);
            world.passageLock=lockObject.GetComponent<Collider>();
            EditorSceneManager.SaveScene(bootstrap,Bootstrap);AssetDatabase.SaveAssets();
            Debug.Log("HOLLOW_14B_DERIVED_CREATED_OK: two production copies, original content retained, transformed navigation and descent");
        }
        private static GameObject Box(Transform parent,string name,Vector3 position,Vector3 size,Material material)
        {var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(parent);go.transform.position=position;go.transform.localScale=size;go.GetComponent<Renderer>().sharedMaterial=material;return go;}
        private static NavMeshData Bake(GameObject root,string name)
        {
            var sources=new List<NavMeshBuildSource>();
            foreach(var col in root.GetComponentsInChildren<BoxCollider>(true))
                if(col.enabled&&!col.isTrigger&&col.GetComponentInParent<Health>()==null&&col.GetComponent<StageGate>()==null)
                    sources.Add(new NavMeshBuildSource{shape=NavMeshBuildSourceShape.Box,transform=col.transform.localToWorldMatrix*Matrix4x4.Translate(col.center),size=col.size,area=0});
            var settings=NavMesh.GetSettingsByIndex(0);settings.agentRadius=.5f;settings.agentHeight=1.8f;settings.agentClimb=.15f;settings.overrideVoxelSize=true;settings.voxelSize=.05f;
            var data=NavMeshBuilder.BuildNavMeshData(settings,sources,new Bounds(new Vector3(10,0,45),new Vector3(65,24,110)),Vector3.zero,Quaternion.identity);
            if(data==null)throw new Exception("Navigation bake failed: "+name);
            AssetDatabase.CreateAsset(data,FirstConnectionWorld.Folder+"/"+name+".asset");return data;
        }
    }
}

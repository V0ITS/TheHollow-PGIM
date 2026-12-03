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
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace TheHollowBelow.Editor
{
    public static class Stage04Generator
    {
        public const string ScenePath = StageTravel.Stage04Path;
        public static Dictionary<Vector2Int,string> Layout()
        {
            var cells = new Dictionary<Vector2Int,string>();
            Add(cells,"SanctumEntrance",-1,0,3,3); Add(cells,"GuardianApproach",-1,3,3,3);
            Add(cells,"WardenArena",-2,6,5,5); Add(cells,"SealedPassage",0,11,1,4); return cells;
        }
        private static void Add(Dictionary<Vector2Int,string> cells,string name,int x,int z,int w,int h)
        { for (int i=x;i<x+w;i++) for (int j=z;j<z+h;j++) cells.Add(new Vector2Int(i,j),name); }
        [MenuItem("Tools/The Hollow Below/Generate Stage 4")]
        public static void Generate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Edit Mode required.");
            if (File.Exists(ScenePath)) { Debug.Log("HOLLOW_STAGE04_PRESERVED: existing scene inspected ("+File.ReadAllText(ScenePath).Length+" characters); all content retained."); return; }
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var source = EditorSceneManager.OpenScene(Stage01Generator.ScenePath);
            var playerObject = UnityEngine.Object.Instantiate(UnityEngine.Object.FindAnyObjectByType<PlayerCombat>().gameObject); playerObject.name = "Ethan";
            var cameraObject = UnityEngine.Object.Instantiate(Camera.main.gameObject); cameraObject.name = "Main Camera";
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
            SceneManager.MoveGameObjectToScene(playerObject,scene); SceneManager.MoveGameObjectToScene(cameraObject,scene);
            EditorSceneManager.CloseScene(source,true); SceneManager.SetActiveScene(scene);
            var player = playerObject.GetComponent<PlayerCombat>(); player.transform.SetPositionAndRotation(new Vector3(0,.05f,0),Quaternion.identity);
            Assign(cameraObject.GetComponent<IsometricCameraFollow>(),"target",player.transform); Assign(player.GetComponent<PlayerController>(),"movementCamera",cameraObject.transform); cameraObject.GetComponent<IsometricCameraFollow>().SnapToTarget();
            var stage = new GameObject("Stage04Progress",typeof(Stage04Progress)).GetComponent<Stage04Progress>(); Assign(stage,"player",player);
            Assign(player.GetComponent<PlayerMemory>(),"stage",stage); Assign(player.GetComponent<EchoEnergy>(),"stage",stage);
            var cells = Layout(); var geometry = new GameObject("Stage04Geometry").transform;
            var regions = cells.Values.Distinct().ToDictionary(n=>n,n=>new GameObject(n).transform); foreach (var region in regions.Values) region.SetParent(geometry);
            foreach (var cell in cells)
            {
                Vector3 p = new Vector3(cell.Key.x*4,0,cell.Key.y*4); var parent = regions[cell.Value]; Place("StoneFloor",p,parent);
                foreach (var d in new[] { Vector2Int.up,Vector2Int.right,Vector2Int.down,Vector2Int.left })
                    if (!cells.ContainsKey(cell.Key+d)) Place(d.x<0 || d.y<0 ? "StoneWallLow" : "StoneWall",p+new Vector3(d.x*2,0,d.y*2),parent,d.x!=0?90:0);
            }
            var cyan = Mat("ArchiveCyan"); var gold = Material("SanctumGold",new Color(.72f,.46f,.19f));
            var details = new GameObject("Stage04Details").transform;
            foreach (float z in new[] { 8f,20f,42f }) Place("StoneArchway",new Vector3(0,0,z),details);
            foreach (float x in new[] { -4f,4f })
            {
                Statue(details,new Vector3(x,0,12),Mat("DarkStone"),gold);
                Place("StoneRubble",new Vector3(x,0,4),details);
                var broken = Part(details,"BrokenSanctumColumn",new Vector3(x,.65f,18),new Vector3(.8f,1.3f,.8f),Mat("DarkStone")); broken.AddComponent<BoxCollider>();
                Part(details,"FallenCapital",new Vector3(x,.3f,19.2f),new Vector3(1.2f,.6f,.9f),Mat("AgedStone"));
            }
            foreach (float z in new[] { 6f,16f,23f,41f,48f }) Part(details,"ColdSealRune",new Vector3(0,.035f,z),new Vector3(1.5f,.03f,.2f),cyan);
            foreach (float x in new[] { -8.7f,8.7f })
            {
                Part(details,"ArenaBoundaryRune",new Vector3(x,.035f,32),new Vector3(.12f,.03f,17),cyan);
                Place("WallTorch",new Vector3(x,1.4f,39),details);
            }
            var light = new GameObject("SanctumFill",typeof(Light)).GetComponent<Light>(); light.type = LightType.Directional; light.color = new Color(.7f,.8f,.9f); light.intensity = 1.2f;
            light.shadows = LightShadows.Soft; light.transform.rotation = Quaternion.Euler(55,-25,0);
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(.29f,.31f,.36f); RenderSettings.fog = false;
            var start = Checkpoint("SanctumEntranceCheckpoint",new Vector3(0,.05f,0),cyan);
            Checkpoint("WardenApproachCheckpoint",new Vector3(0,.05f,20),cyan);
            Assign(stage,"startingCheckpoint",start); Assign(player.GetComponent<PlayerRespawn>(),"activeCheckpoint",start);
            var bossObj = new GameObject("TheLastWarden",typeof(Health),typeof(NavMeshAgent),typeof(StaggerSystem),typeof(LastWarden),typeof(CapsuleCollider)); bossObj.transform.position = new Vector3(0,.05f,34);
            var boss = bossObj.GetComponent<LastWarden>(); Assign(boss,"target",player.GetComponent<Health>()); Assign(stage,"boss",boss);
            var hp = new SerializedObject(bossObj.GetComponent<Health>()); hp.FindProperty("maxHP").intValue = 240; hp.FindProperty("defense").intValue = 2; hp.ApplyModifiedPropertiesWithoutUndo();
            var capsule = bossObj.GetComponent<CapsuleCollider>(); capsule.center = Vector3.up*1.2f; capsule.height = 2.4f; capsule.radius = .5f;
            var agent = bossObj.GetComponent<NavMeshAgent>(); agent.radius = .45f; agent.height = 2.4f; agent.baseOffset = 0;
            var model = new GameObject("ArmoredGuardian").transform; model.SetParent(bossObj.transform,false);
            Part(model,"Armor",Vector3.up*1.45f,new Vector3(1.15f,1.3f,.65f),Mat("DarkStone"));
            Part(model,"Helm",Vector3.up*2.35f,new Vector3(.7f,.7f,.65f),Mat("DarkStone"));
            Part(model,"CyanVisor",new Vector3(0,2.4f,.34f),new Vector3(.5f,.08f,.05f),cyan);
            foreach (float x in new[] { -.72f,.72f }) Part(model,"Pauldron",new Vector3(x,1.9f,0),new Vector3(.6f,.45f,.8f),gold);
            foreach (float x in new[] { -.32f,.32f }) Part(model,"Greave",new Vector3(x,.4f,0),new Vector3(.4f,.8f,.5f),Mat("DarkStone"));
            var sword = new GameObject("WardenBlade").transform; sword.SetParent(model,false); sword.localPosition = new Vector3(.9f,1.3f,.35f);
            Part(sword,"Blade",new Vector3(0,.6f,0),new Vector3(.18f,1.8f,.12f),gold); Part(sword,"Guard",Vector3.zero,new Vector3(.7f,.12f,.2f),cyan); Assign(boss,"weapon",sword);
            var rune = Part(model,"LastStandRune",new Vector3(0,1.6f,.34f),new Vector3(.15f,.8f,.05f),gold); Assign(boss,"lastStandRune",rune); rune.SetActive(false);
            var line = new GameObject("StrikeTelegraph",typeof(LineRenderer)).GetComponent<LineRenderer>(); line.transform.SetParent(bossObj.transform,false);
            line.sharedMaterial = TelegraphMaterial(); line.useWorldSpace = true; line.widthMultiplier = .08f; line.shadowCastingMode = ShadowCastingMode.Off; line.receiveShadows = false; line.enabled = false; Assign(boss,"telegraph",line);
            Assign(bossObj.AddComponent<EnemyExperienceReward>(),"recipient",player.GetComponent<PlayerRpg>());
            var gateObj = new GameObject("SanctumGate",typeof(StageGate),typeof(BoxCollider),typeof(NavMeshObstacle)); gateObj.transform.position = new Vector3(0,0,42);
            var gateVisual = Place("IronGate",gateObj.transform.position,gateObj.transform); foreach (var c in gateVisual.GetComponentsInChildren<Collider>()) c.enabled = false;
            var barrier = gateObj.GetComponent<BoxCollider>(); barrier.center = Vector3.up*1.8f; barrier.size = new Vector3(4,3.6f,.35f);
            var obstacle = gateObj.GetComponent<NavMeshObstacle>(); obstacle.shape = NavMeshObstacleShape.Box; obstacle.center = barrier.center; obstacle.size = barrier.size; obstacle.carving = true;
            var gate = gateObj.GetComponent<StageGate>(); Assign(gate,"visual",gateVisual.transform); Assign(gate,"barrier",barrier); Assign(gate,"obstacle",obstacle); Assign(stage,"gate",gate);
            Assign(stage,"guardianBlade",AssetDatabase.LoadAssetAtPath<ItemDefinition>("Assets/_Project/ScriptableObjects/Items/GuardianBlade.asset"));
            var reward = new GameObject("GuardianBladeReward",typeof(Stage04Sword)); reward.transform.position = new Vector3(0,0,46);
            var rewardVisual = new GameObject("GuardianBladeVisual"); rewardVisual.transform.SetParent(reward.transform,false);
            Part(rewardVisual.transform,"Blade",Vector3.up*1.2f,new Vector3(.15f,1.5f,.12f),gold); Part(rewardVisual.transform,"Guard",Vector3.up*.6f,new Vector3(.7f,.1f,.2f),cyan);
            Assign(reward.GetComponent<Stage04Sword>(),"stage",stage); Assign(reward.GetComponent<Stage04Sword>(),"visual",rewardVisual); rewardVisual.SetActive(false);
            var targets = new SerializedObject(player.GetComponent<StageInteraction>()); targets.FindProperty("targets").arraySize = 1; targets.FindProperty("targets").GetArrayElementAtIndex(0).objectReferenceValue = reward.GetComponent<Stage04Sword>(); targets.ApplyModifiedPropertiesWithoutUndo();
            var exit = new GameObject("SanctumExit",typeof(BoxCollider),typeof(Stage04Zone)); exit.transform.position = new Vector3(0,1,54); exit.GetComponent<BoxCollider>().isTrigger = true; exit.GetComponent<BoxCollider>().size = new Vector3(3.5f,2,2); Assign(exit.GetComponent<Stage04Zone>(),"stage",stage);
            Assign(new GameObject("Stage04HUD",typeof(Stage01HUD)).GetComponent<Stage01HUD>(),"stage",stage);
            Bake(gateObj);
            if (!PrefabUtility.IsPartOfPrefabInstance(playerObject)) PrefabUtility.ConvertToPrefabInstance(playerObject,AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Player/Ethan.prefab"),
                new ConvertToPrefabInstanceSettings { objectMatchMode = ObjectMatchMode.ByHierarchy,componentsNotMatchedBecomesOverride = true,gameObjectsNotMatchedBecomesOverride = true,recordPropertyOverridesOfMatches = true },InteractionMode.AutomatedAction);
            EditorSceneManager.SaveScene(scene,ScenePath); AssetDatabase.SaveAssets();
            var scenes = EditorBuildSettings.scenes.ToList(); if (!scenes.Any(s=>s.path==ScenePath)) scenes.Add(new EditorBuildSettingsScene(ScenePath,true)); EditorBuildSettings.scenes = scenes.ToArray();
            Debug.Log("HOLLOW_STAGE04_GENERATED: compact sanctuary, two-phase Warden, Guardian Blade, checkpoints, gate and navigation.");
        }
        private static void Statue(Transform parent,Vector3 p,Material stone,Material gold)
        {
            var root = new GameObject("AncientGuardianStatue").transform; root.SetParent(parent); root.position = p;
            Part(root,"Plinth",Vector3.up*.2f,new Vector3(1.4f,.4f,1.4f),stone);
            Part(root,"Guardian",Vector3.up*1.3f,new Vector3(.8f,1.8f,.6f),stone);
            Part(root,"Helm",Vector3.up*2.45f,new Vector3(.65f,.6f,.65f),stone);
            Part(root,"OathBlade",new Vector3(0,1.1f,.5f),new Vector3(.15f,1.8f,.15f),gold);
            var box = root.gameObject.AddComponent<BoxCollider>(); box.center = Vector3.up*1.4f; box.size = new Vector3(1.4f,2.8f,1.4f);
        }
        private static void Bake(GameObject gate)
        {
            var sources = new List<NavMeshBuildSource>();
            foreach (var c in UnityEngine.Object.FindObjectsByType<BoxCollider>()) if (c.enabled && !c.isTrigger && c.gameObject != gate && c.GetComponentInParent<Health>() == null)
                sources.Add(new NavMeshBuildSource { shape = NavMeshBuildSourceShape.Box,transform = c.transform.localToWorldMatrix*Matrix4x4.Translate(c.center),size = c.size,area = 0 });
            var settings = NavMesh.GetSettingsByIndex(0); settings.agentRadius = .5f; settings.agentHeight = 1.8f; settings.agentClimb = .15f; settings.overrideVoxelSize = true; settings.voxelSize = .05f;
            var data = NavMeshBuilder.BuildNavMeshData(settings,sources,new Bounds(new Vector3(0,2,28),new Vector3(32,12,68)),Vector3.zero,Quaternion.identity);
            if (data == null) throw new InvalidOperationException("Sanctum navigation bake failed.");
            AssetDatabase.CreateAsset(data,AssetDatabase.GenerateUniqueAssetPath("Assets/_Project/Navigation/Stage04NavMesh.asset")); Assign(new GameObject("StageNavigation",typeof(EncounterNavigation)).GetComponent<EncounterNavigation>(),"data",data);
        }
        private static Checkpoint Checkpoint(string name,Vector3 p,Material material)
        { var obj = new GameObject(name,typeof(BoxCollider),typeof(Checkpoint)); obj.transform.position = p; var box = obj.GetComponent<BoxCollider>(); box.isTrigger = true; box.center = Vector3.up; box.size = new Vector3(2,2,2); Part(obj.transform,"CheckpointRune",Vector3.up*.01f,new Vector3(1.5f,.02f,1.5f),material); return obj.GetComponent<Checkpoint>(); }
        private static Material TelegraphMaterial()
        {
            const string path = "Assets/_Project/Materials/Dungeon/WardenTelegraph.mat"; var material = AssetDatabase.LoadAssetAtPath<Material>(path); if (material != null) return material;
            material = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")); AssetDatabase.CreateAsset(material,path); return material;
        }
        private static Material Material(string name,Color color)
        { string path = "Assets/_Project/Materials/Dungeon/"+name+".mat"; var mat = AssetDatabase.LoadAssetAtPath<Material>(path); if (mat != null) return mat; mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); mat.SetColor("_BaseColor",color); AssetDatabase.CreateAsset(mat,path); return mat; }
        private static Material Mat(string name) => AssetDatabase.LoadAssetAtPath<Material>(DungeonPrototypeGenerator.MaterialRoot+"/"+name+".mat");
        private static GameObject Place(string name,Vector3 p,Transform parent,float yaw = 0)
        { var obj = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(DungeonPrototypeGenerator.PrefabRoot+"/"+name+".prefab")); obj.transform.SetParent(parent); obj.transform.position = p; obj.transform.rotation = Quaternion.Euler(0,yaw,0); return obj; }
        private static GameObject Part(Transform parent,string name,Vector3 p,Vector3 size,Material material)
        { if (material == null) throw new InvalidOperationException("Missing material for "+name); var obj = GameObject.CreatePrimitive(PrimitiveType.Cube); obj.name = name; obj.transform.SetParent(parent,false); obj.transform.localPosition = p; obj.transform.localScale = size; obj.GetComponent<Renderer>().sharedMaterial = material; UnityEngine.Object.DestroyImmediate(obj.GetComponent<Collider>()); return obj; }
        private static void Assign(UnityEngine.Object obj,string name,UnityEngine.Object value)
        { var data = new SerializedObject(obj); data.FindProperty(name).objectReferenceValue = value; data.ApplyModifiedPropertiesWithoutUndo(); PrefabUtility.RecordPrefabInstancePropertyModifications(obj); }
    }
}

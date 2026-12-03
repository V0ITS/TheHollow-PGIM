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
    public static class Stage05Generator
    {
        public const string ScenePath = StageTravel.Stage05Path;
        public const string EchoPath = "Assets/_Project/ScriptableObjects/Memories/HeartWitness.asset";
        public static Dictionary<Vector2Int,string> Layout()
        {
            var cells = new Dictionary<Vector2Int,string>();
            Add(cells,"TheDescent",-1,0,3,3); Add(cells,"TheForgottenPath",-1,3,3,3);
            Add(cells,"TheHollowCore",-2,6,5,5); Add(cells,"TheFinalChoice",-1,11,3,4); return cells;
        }
        private static void Add(Dictionary<Vector2Int,string> cells,string name,int x,int z,int w,int h)
        { for(int i=x;i<x+w;i++) for(int j=z;j<z+h;j++) cells.Add(new Vector2Int(i,j),name); }
        [MenuItem("Tools/The Hollow Below/Generate Stage 5")]
        public static void Generate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Edit Mode required.");
            if (File.Exists(ScenePath)) { Debug.Log("HOLLOW_STAGE05_PRESERVED: existing scene retained byte-for-byte, including manual changes."); return; }
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var source = EditorSceneManager.OpenScene(Stage01Generator.ScenePath);
            var playerObject = UnityEngine.Object.Instantiate(UnityEngine.Object.FindAnyObjectByType<PlayerCombat>().gameObject); playerObject.name = "Ethan";
            var cameraObject = UnityEngine.Object.Instantiate(Camera.main.gameObject); cameraObject.name = "Main Camera";
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
            SceneManager.MoveGameObjectToScene(playerObject,scene); SceneManager.MoveGameObjectToScene(cameraObject,scene);
            EditorSceneManager.CloseScene(source,true); SceneManager.SetActiveScene(scene);
            var player = playerObject.GetComponent<PlayerCombat>(); player.transform.SetPositionAndRotation(new Vector3(0,.05f,0),Quaternion.identity);
            Assign(cameraObject.GetComponent<IsometricCameraFollow>(),"target",player.transform); Assign(player.GetComponent<PlayerController>(),"movementCamera",cameraObject.transform); cameraObject.GetComponent<IsometricCameraFollow>().SnapToTarget();
            var stage = new GameObject("Stage05Progress",typeof(Stage05Progress)).GetComponent<Stage05Progress>(); Assign(stage,"player",player);
            Assign(player.GetComponent<PlayerMemory>(),"stage",stage); Assign(player.GetComponent<EchoEnergy>(),"stage",stage);
            var geometry = new GameObject("Stage05Geometry").transform; var cells = Layout();
            var regions = cells.Values.Distinct().ToDictionary(n=>n,n=>new GameObject(n).transform); foreach(var region in regions.Values) region.SetParent(geometry);
            foreach(var cell in cells)
            {
                var p = new Vector3(cell.Key.x*4,0,cell.Key.y*4); var parent = regions[cell.Value]; Place("StoneFloor",p,parent);
                foreach(var d in new[] { Vector2Int.up,Vector2Int.right,Vector2Int.down,Vector2Int.left })
                    if (!cells.ContainsKey(cell.Key+d)) Place(d.x<0 || d.y<0 ? "StoneWallLow" : "StoneWall",p+new Vector3(d.x*2,0,d.y*2),parent,d.x!=0?90:0);
            }
            var cyan = Mat("ArchiveCyan"); var dark = Mat("DarkStone"); var violet = Material("HeartViolet",new Color(.42f,.16f,.65f)); var orange = Mat("SanctumGold");
            var details = new GameObject("Stage05Details").transform;
            foreach(float z in new[] { 8f,20f,42f }) Place("StoneArchway",new Vector3(0,0,z),details);
            foreach(float x in new[] { -4f,4f })
            {
                Place("StoneRubble",new Vector3(x,0,4),details);
                Part(details,"ErasedNameTablet",new Vector3(x,.65f,12),new Vector3(.8f,1.3f,.4f),dark);
                for(int i=0;i<3;i++) Part(details,"BrokenNameRune",new Vector3(x+.15f*(i-1),.9f-i*.2f,11.77f),new Vector3(.17f,.05f,.03f),cyan);
                Part(details,"FloatingFracture",new Vector3(x,2.4f,17),new Vector3(.7f,1.3f,.7f),violet).transform.rotation = Quaternion.Euler(12,25,18);
            }
            foreach(float z in new[] { 6f,16f,23f,41f,48f }) Part(details,"MemoryRune",new Vector3(0,.035f,z),new Vector3(1.5f,.03f,.2f),cyan);
            foreach(float x in new[] { -8.7f,8.7f }) { Part(details,"ArenaBoundaryRune",new Vector3(x,.035f,32),new Vector3(.12f,.03f,17),violet); Place("WallTorch",new Vector3(x,1.4f,39),details); }
            var light = new GameObject("HeartFill",typeof(Light)).GetComponent<Light>(); light.type = LightType.Directional; light.color = new Color(.72f,.75f,.92f); light.intensity = 1.2f; light.shadows = LightShadows.Soft; light.transform.rotation = Quaternion.Euler(55,-25,0);
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(.29f,.28f,.36f); RenderSettings.fog = false;
            var start = Checkpoint("DescentCheckpoint",new Vector3(0,.05f,0),cyan); Checkpoint("HollowApproachCheckpoint",new Vector3(0,.05f,20),cyan);
            Assign(stage,"startingCheckpoint",start); Assign(player.GetComponent<PlayerRespawn>(),"activeCheckpoint",start);
            var bossObj = new GameObject("TheUnremembered",typeof(Health),typeof(NavMeshAgent),typeof(StaggerSystem),typeof(LastWarden),typeof(CapsuleCollider)); bossObj.transform.position = new Vector3(0,.05f,34);
            var boss = bossObj.GetComponent<LastWarden>(); Assign(boss,"target",player.GetComponent<Health>()); Assign(stage,"boss",boss);
            var hp = new SerializedObject(bossObj.GetComponent<Health>()); hp.FindProperty("maxHP").intValue = 280; hp.FindProperty("defense").intValue = 2; hp.ApplyModifiedPropertiesWithoutUndo();
            var config = new SerializedObject(boss); config.FindProperty("bossName").stringValue = "The Unremembered"; config.FindProperty("firstPhaseName").stringValue = "The Awakening"; config.FindProperty("secondPhaseName").stringValue = "The Unraveling"; config.FindProperty("defeatCue").stringValue = "The entity falters. The seal awaits your choice.";
            var strikes = new[] { new LastWarden.Strike("Memory Strike",18,2.4f,90,.85f,1.3f,1.1f,true),new LastWarden.Strike("Hollow Sweep",21,3,190,1.15f,1.6f,1.35f,true),new LastWarden.Strike("Forgotten Pulse",25,3.6f,360,1.5f,1.9f,1.7f,false) };
            for(int i=0;i<strikes.Length;i++)
            {
                var p = config.FindProperty("strikes").GetArrayElementAtIndex(i); var s = strikes[i]; p.FindPropertyRelative("name").stringValue = s.name; p.FindPropertyRelative("power").intValue = s.power; p.FindPropertyRelative("parryable").boolValue = s.parryable;
                p.FindPropertyRelative("range").floatValue = s.range; p.FindPropertyRelative("arc").floatValue = s.arc; p.FindPropertyRelative("windup").floatValue = s.windup; p.FindPropertyRelative("recovery").floatValue = s.recovery; p.FindPropertyRelative("lastStandRecovery").floatValue = s.lastStandRecovery;
            }
            config.ApplyModifiedPropertiesWithoutUndo();
            var capsule = bossObj.GetComponent<CapsuleCollider>(); capsule.center = Vector3.up*1.4f; capsule.height = 2.8f; capsule.radius = .5f;
            var agent = bossObj.GetComponent<NavMeshAgent>(); agent.radius = .45f; agent.height = 2.8f;
            var model = new GameObject("FracturedIdentity").transform; model.SetParent(bossObj.transform,false);
            Part(model,"VoidSpine",Vector3.up*1.65f,new Vector3(.45f,2.1f,.4f),dark);
            Part(model,"FacelessShard",Vector3.up*2.95f,new Vector3(.55f,.75f,.45f),violet).transform.localRotation = Quaternion.Euler(0,0,45);
            foreach(float x in new[] { -.8f,.8f }) Part(model,"FloatingMantle",new Vector3(x,1.8f,0),new Vector3(.3f,1.8f,.5f),dark).transform.localRotation = Quaternion.Euler(0,0,x*25);
            var hand = new GameObject("MemoryClaw").transform; hand.SetParent(model,false); hand.localPosition = new Vector3(.75f,1.2f,.45f); Part(hand,"Claw",Vector3.zero,new Vector3(.18f,.9f,.18f),cyan); Assign(boss,"weapon",hand);
            var rune = Part(model,"UnravelingCore",new Vector3(0,1.8f,.24f),new Vector3(.3f,1.5f,.1f),orange); Assign(boss,"lastStandRune",rune); rune.SetActive(false);
            var line = new GameObject("StrikeTelegraph",typeof(LineRenderer)).GetComponent<LineRenderer>(); line.transform.SetParent(bossObj.transform,false); line.sharedMaterial = Mat("WardenTelegraph"); line.useWorldSpace = true; line.widthMultiplier = .09f; line.shadowCastingMode = ShadowCastingMode.Off; line.receiveShadows = false; line.enabled = false; Assign(boss,"telegraph",line);
            Assign(bossObj.AddComponent<EnemyExperienceReward>(),"recipient",player.GetComponent<PlayerRpg>());
            var gateObj = new GameObject("HeartSealGate",typeof(StageGate),typeof(BoxCollider),typeof(NavMeshObstacle)); gateObj.transform.position = new Vector3(0,0,42);
            var visual = Part(gateObj.transform,"SealBarrier",new Vector3(0,1.8f,0),new Vector3(12,3.6f,.12f),violet);
            var barrier = gateObj.GetComponent<BoxCollider>(); barrier.center = Vector3.up*1.8f; barrier.size = new Vector3(12,3.6f,.35f);
            var obstacle = gateObj.GetComponent<NavMeshObstacle>(); obstacle.shape = NavMeshObstacleShape.Box; obstacle.center = barrier.center; obstacle.size = barrier.size; obstacle.carving = true;
            var gate = gateObj.GetComponent<StageGate>(); Assign(gate,"visual",visual.transform); Assign(gate,"barrier",barrier); Assign(gate,"obstacle",obstacle); Assign(stage,"gate",gate);
            var sealedCore = new GameObject("ContainedHeart"); sealedCore.transform.position = new Vector3(0,0,55); Part(sealedCore.transform,"AncientSeal",Vector3.up*1.2f,new Vector3(1.5f,2.4f,1.5f),dark); Part(sealedCore.transform,"BoundMemory",Vector3.up*2.5f,new Vector3(.7f,.7f,.7f),cyan); Assign(stage,"sealedCore",sealedCore);
            var releasedCore = new GameObject("ReleasedHeart"); releasedCore.transform.position = sealedCore.transform.position; foreach(float x in new[] { -1.1f,1.1f }) Part(releasedCore.transform,"BrokenSeal",new Vector3(x,.6f,0),new Vector3(.7f,1.2f,.7f),violet); Assign(stage,"releasedCore",releasedCore); releasedCore.SetActive(false);
            var targets = new List<StageInteractable>();
            foreach(var ending in new[] { HollowEnding.Seal,HollowEnding.Release })
            {
                var obj = new GameObject(ending == HollowEnding.Seal ? "TheSealChoice" : "TheReleaseChoice",typeof(Stage05Choice)); obj.transform.position = new Vector3(ending == HollowEnding.Seal ? -3 : 3,0,50);
                Assign(obj.GetComponent<Stage05Choice>(),"stage",stage); var data = new SerializedObject(obj.GetComponent<Stage05Choice>()); data.FindProperty("choice").enumValueIndex = (int)ending; data.ApplyModifiedPropertiesWithoutUndo();
                Part(obj.transform,"ChoiceRune",Vector3.up*.04f,new Vector3(1.6f,.06f,1.6f),ending == HollowEnding.Seal ? cyan : violet);
                var label = new GameObject("ChoiceLabel",typeof(TextMesh)).GetComponent<TextMesh>(); label.transform.SetParent(obj.transform,false); label.transform.localPosition = Vector3.up*1.5f; label.transform.rotation = cameraObject.transform.rotation; label.text = Stage05Progress.EndingTitle(ending); label.anchor = TextAnchor.MiddleCenter; label.characterSize = .12f; label.fontSize = 32; targets.Add(obj.GetComponent<Stage05Choice>());
            }
            var echo = AssetDatabase.LoadAssetAtPath<MemoryEchoDefinition>(EchoPath);
            if (echo == null)
            {
                echo = ScriptableObject.CreateInstance<MemoryEchoDefinition>(); var data = new SerializedObject(echo);
                data.FindProperty("stableId").stringValue = "memory.heart.witness"; data.FindProperty("displayName").stringValue = "Names Beneath the Stone"; data.FindProperty("description").stringValue = "An erased inscription remembers the final seal.";
                data.FindProperty("lore").stringValue = "We carved our names where the darkness could not reach. The Unremembered wore them away. The Last Warden stayed at the seal. If a stranger ever reaches the Heart, let the choice be theirs—not another inherited oath."; data.FindProperty("source").stringValue = "The Forgotten Path"; data.FindProperty("category").enumValueIndex = (int)EchoCategory.Story; data.FindProperty("narrativeFlag").stringValue = "memory.heart.witness"; data.ApplyModifiedPropertiesWithoutUndo(); AssetDatabase.CreateAsset(echo,EchoPath);
            }
            var pickup = new GameObject("HeartWitnessEcho",typeof(MemoryEchoPickup)); pickup.transform.position = new Vector3(-3,0,15); Assign(pickup.GetComponent<MemoryEchoPickup>(),"definition",echo); Assign(pickup.GetComponent<MemoryEchoPickup>(),"recipient",player.GetComponent<PlayerMemory>()); Assign(pickup.GetComponent<MemoryEchoPickup>(),"visual",Part(pickup.transform,"WitnessShard",Vector3.up,new Vector3(.3f,.7f,.3f),cyan)); targets.Add(pickup.GetComponent<MemoryEchoPickup>());
            var interaction = new SerializedObject(player.GetComponent<StageInteraction>()); interaction.FindProperty("targets").arraySize = targets.Count; for(int i=0;i<targets.Count;i++) interaction.FindProperty("targets").GetArrayElementAtIndex(i).objectReferenceValue = targets[i]; interaction.ApplyModifiedPropertiesWithoutUndo();
            Assign(new GameObject("Stage05HUD",typeof(Stage01HUD)).GetComponent<Stage01HUD>(),"stage",stage);
            Bake(gateObj);
            if (!PrefabUtility.IsPartOfPrefabInstance(playerObject)) PrefabUtility.ConvertToPrefabInstance(playerObject,AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Player/Ethan.prefab"),new ConvertToPrefabInstanceSettings { objectMatchMode = ObjectMatchMode.ByHierarchy,componentsNotMatchedBecomesOverride = true,gameObjectsNotMatchedBecomesOverride = true,recordPropertyOverridesOfMatches = true },InteractionMode.AutomatedAction);
            EditorSceneManager.SaveScene(scene,ScenePath); AssetDatabase.SaveAssets(); var scenes = EditorBuildSettings.scenes.ToList(); if (!scenes.Any(s=>s.path==ScenePath)) scenes.Add(new EditorBuildSettingsScene(ScenePath,true)); EditorBuildSettings.scenes = scenes.ToArray();
            Debug.Log("HOLLOW_STAGE05_GENERATED: Heart, Unremembered, optional witness, two deliberate endings and navigation.");
        }
        private static void Bake(GameObject gate)
        {
            var sources = new List<NavMeshBuildSource>(); foreach(var c in UnityEngine.Object.FindObjectsByType<BoxCollider>()) if(c.enabled && !c.isTrigger && c.gameObject != gate && c.GetComponentInParent<Health>() == null) sources.Add(new NavMeshBuildSource { shape = NavMeshBuildSourceShape.Box,transform = c.transform.localToWorldMatrix*Matrix4x4.Translate(c.center),size = c.size,area = 0 });
            var settings = NavMesh.GetSettingsByIndex(0); settings.agentRadius = .5f; settings.agentHeight = 1.8f; settings.agentClimb = .15f; settings.overrideVoxelSize = true; settings.voxelSize = .05f;
            var data = NavMeshBuilder.BuildNavMeshData(settings,sources,new Bounds(new Vector3(0,2,28),new Vector3(32,12,68)),Vector3.zero,Quaternion.identity); if(data == null) throw new InvalidOperationException("Heart navigation bake failed.");
            AssetDatabase.CreateAsset(data,AssetDatabase.GenerateUniqueAssetPath("Assets/_Project/Navigation/Stage05NavMesh.asset")); Assign(new GameObject("StageNavigation",typeof(EncounterNavigation)).GetComponent<EncounterNavigation>(),"data",data);
        }
        private static Checkpoint Checkpoint(string name,Vector3 p,Material material)
        { var obj = new GameObject(name,typeof(BoxCollider),typeof(Checkpoint)); obj.transform.position = p; var box = obj.GetComponent<BoxCollider>(); box.isTrigger = true; box.center = Vector3.up; box.size = new Vector3(2,2,2); Part(obj.transform,"CheckpointRune",Vector3.up*.01f,new Vector3(1.5f,.02f,1.5f),material); return obj.GetComponent<Checkpoint>(); }
        private static Material Material(string name,Color color)
        { string path = DungeonPrototypeGenerator.MaterialRoot+"/"+name+".mat"; var mat = AssetDatabase.LoadAssetAtPath<Material>(path); if(mat != null) return mat; mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); mat.SetColor("_BaseColor",color); AssetDatabase.CreateAsset(mat,path); return mat; }
        private static Material Mat(string name) => AssetDatabase.LoadAssetAtPath<Material>(DungeonPrototypeGenerator.MaterialRoot+"/"+name+".mat");
        private static GameObject Place(string name,Vector3 p,Transform parent,float yaw = 0)
        { var obj = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(DungeonPrototypeGenerator.PrefabRoot+"/"+name+".prefab")); obj.transform.SetParent(parent); obj.transform.position = p; obj.transform.rotation = Quaternion.Euler(0,yaw,0); return obj; }
        private static GameObject Part(Transform parent,string name,Vector3 p,Vector3 size,Material material)
        { if(material == null) throw new InvalidOperationException("Missing material for "+name); var obj = GameObject.CreatePrimitive(PrimitiveType.Cube); obj.name = name; obj.transform.SetParent(parent,false); obj.transform.localPosition = p; obj.transform.localScale = size; obj.GetComponent<Renderer>().sharedMaterial = material; UnityEngine.Object.DestroyImmediate(obj.GetComponent<Collider>()); return obj; }
        private static void Assign(UnityEngine.Object obj,string name,UnityEngine.Object value)
        { var data = new SerializedObject(obj); data.FindProperty(name).objectReferenceValue = value; data.ApplyModifiedPropertiesWithoutUndo(); PrefabUtility.RecordPrefabInstancePropertyModifications(obj); }
    }
}

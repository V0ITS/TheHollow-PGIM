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
    public static class Stage03Generator
    {
        public const string ScenePath = StageTravel.Stage03Path;
        public const string PuzzlePath = "Assets/_Project/ScriptableObjects/Memories/ArchiveReconstruction.asset";
        public static Dictionary<Vector2Int, string> Layout()
        {
            var cells = new Dictionary<Vector2Int, string>();
            Add(cells, "ArchiveEntrance", -1, 0, 3, 3);
            Add(cells, "HallOfRecords", -1, 3, 4, 5);
            Add(cells, "ShatteredReadingRoom", -2, 8, 6, 5);
            Add(cells, "ChamberOfForgottenNames", -1, 13, 4, 5);
            Add(cells, "SealedArchive", -1, 18, 3, 3);
            Add(cells, "SealedArchive", 0, 21, 1, 4);
            return cells;
        }
        private static void Add(Dictionary<Vector2Int, string> cells, string name, int x, int z, int w, int h)
        { for (int i = x; i < x + w; i++) for (int j = z; j < z + h; j++) cells.Add(new Vector2Int(i, j), name); }
        [MenuItem("Tools/The Hollow Below/Generate Stage 3")]
        public static void Generate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Edit Mode required.");
            if (File.Exists(ScenePath))
            {
                // Inspect serialized target without opening, saving, or disturbing a customized/dirty scene.
                string content = File.ReadAllText(ScenePath);
                Debug.Log("HOLLOW_STAGE03_PRESERVED: existing scene inspected (" + content.Length + " characters); all content retained."); return;
            }
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var puzzle = CreatePuzzle(); puzzle.Validate();
            var source = EditorSceneManager.OpenScene(Stage01Generator.ScenePath);
            var playerObject = UnityEngine.Object.Instantiate(UnityEngine.Object.FindAnyObjectByType<PlayerCombat>().gameObject); playerObject.name = "Ethan";
            var cameraObject = UnityEngine.Object.Instantiate(Camera.main.gameObject); cameraObject.name = "Main Camera";
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.MoveGameObjectToScene(playerObject, scene); SceneManager.MoveGameObjectToScene(cameraObject, scene);
            EditorSceneManager.CloseScene(source, true); SceneManager.SetActiveScene(scene);
            var player = playerObject.GetComponent<PlayerCombat>(); player.transform.SetPositionAndRotation(new Vector3(0, .05f, 0), Quaternion.identity);
            Assign(cameraObject.GetComponent<IsometricCameraFollow>(), "target", player.transform);
            Assign(player.GetComponent<PlayerController>(), "movementCamera", cameraObject.transform); cameraObject.GetComponent<IsometricCameraFollow>().SnapToTarget();
            var stage = new GameObject("Stage03Progress", typeof(Stage03Progress)).GetComponent<Stage03Progress>();
            Assign(stage, "player", player); Assign(stage, "puzzle", puzzle);
            Assign(player.GetComponent<PlayerMemory>(), "stage", stage); Assign(player.GetComponent<EchoEnergy>(), "stage", stage);
            var cells = Layout(); var geometry = new GameObject("Stage03Geometry").transform;
            var regions = cells.Values.Distinct().ToDictionary(n => n, n => new GameObject(n).transform);
            foreach (var region in regions.Values) region.SetParent(geometry);
            var directions = new[] { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };
            foreach (var cell in cells)
            {
                Vector3 p = new Vector3(cell.Key.x * 4, 0, cell.Key.y * 4); var parent = regions[cell.Value]; Place("StoneFloor", p, parent);
                foreach (var d in directions) if (!cells.ContainsKey(cell.Key + d))
                    Place(d.x < 0 || d.y < 0 ? "StoneWallLow" : "StoneWall", p + new Vector3(d.x * 2, 0, d.y * 2), parent, d.x != 0 ? 90 : 0);
            }
            var violet = ArchiveMaterial("ArchiveViolet", new Color(.28f, .16f, .40f));
            var cyan = ArchiveMaterial("ArchiveCyan", new Color(.16f, .75f, .85f));
            var details = new GameObject("Stage03Details").transform;
            var shelf = Shelf(violet);
            foreach (var p in new[] { new Vector3(-4,0,4), new Vector3(8,0,16), new Vector3(-4,0,16), new Vector3(12,0,36), new Vector3(-8,0,44), new Vector3(8,0,56) })
            { var obj = (GameObject)PrefabUtility.InstantiatePrefab(shelf); obj.transform.SetParent(details); obj.transform.position = p; }
            foreach (var p in new[] { new Vector3(4,0,36), new Vector3(-4,0,44) })
            {
                Place("StonePillar", p, details);
                var desk = Part(details, "StoneReadingDesk", p + new Vector3(0,.65f,2), new Vector3(2.4f,1.3f,1.2f), Mat("DarkStone"));
                desk.AddComponent<BoxCollider>();
                Part(details, "OpenBook", p + new Vector3(0,1.34f,2), new Vector3(.8f,.08f,.5f), violet);
            }
            Place("StoneRubble", new Vector3(-7,0,34), details);
            foreach (float z in new[] { 10f, 30f, 50f, 70f, 82f }) Place("StoneArchway", new Vector3(0,0,z), details);
            foreach (var p in new[] { new Vector3(5.7f,1.6f,6), new Vector3(9.7f,1.6f,25), new Vector3(13.7f,1.6f,46), new Vector3(9.7f,1.6f,66), new Vector3(1.7f,1.6f,89) }) Place("WallTorch", p, details);
            foreach (float z in new[] { 8f, 28f, 48f, 68f, 80f })
            {
                Part(details, "ArchiveRune", new Vector3(0,.025f,z), new Vector3(1.2f,.03f,.3f), cyan);
                var glow = new GameObject("ColdRuneLight", typeof(Light)).GetComponent<Light>(); glow.transform.position = new Vector3(0,2,z);
                glow.type = LightType.Point; glow.color = new Color(.3f,.65f,1); glow.range = 7; glow.intensity = 1.3f; glow.shadows = LightShadows.None;
            }
            var light = new GameObject("ArchiveFill", typeof(Light)).GetComponent<Light>(); light.type = LightType.Directional;
            light.color = new Color(.65f,.61f,.85f); light.intensity = 1.1f; light.shadows = LightShadows.Soft; light.transform.rotation = Quaternion.Euler(55,-25,0);
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(.28f,.27f,.36f); RenderSettings.fog = false;
            var start = Checkpoint("ArchiveEntranceCheckpoint", new Vector3(0,.05f,0), cyan);
            Checkpoint("ForgottenNamesCheckpoint", new Vector3(0,.05f,70), cyan);
            Assign(stage,"startingCheckpoint",start); Assign(player.GetComponent<PlayerRespawn>(),"activeCheckpoint",start);
            var enemies = new List<UnityEngine.Object>();
            foreach (var p in new[] { new Vector3(4,.05f,20), new Vector3(-4,.05f,39), new Vector3(4,.05f,60) })
            {
                var obj = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(EnemyCombatTestGenerator.Root + "/ArcaneWisp.prefab"));
                obj.transform.position = p; Assign(obj.GetComponent<EnemyBrain>(),"target",player.GetComponent<Health>());
                Assign(obj.AddComponent<EnemyExperienceReward>(),"recipient",player.GetComponent<PlayerRpg>()); enemies.Add(obj.GetComponent<EnemyBrain>());
            }
            Array(stage,"enemies",enemies.ToArray());
            var gateObj = new GameObject("ArchiveGate", typeof(StageGate), typeof(BoxCollider), typeof(NavMeshObstacle)); gateObj.transform.position = new Vector3(0,0,82);
            var gateVisual = Place("IronGate",gateObj.transform.position,gateObj.transform);
            foreach (var collider in gateVisual.GetComponentsInChildren<Collider>()) collider.enabled = false;
            var barrier = gateObj.GetComponent<BoxCollider>(); barrier.center = Vector3.up * 1.8f; barrier.size = new Vector3(4,3.6f,.35f);
            var obstacle = gateObj.GetComponent<NavMeshObstacle>(); obstacle.shape = NavMeshObstacleShape.Box; obstacle.center = barrier.center; obstacle.size = barrier.size; obstacle.carving = true;
            var gate = gateObj.GetComponent<StageGate>(); Assign(gate,"visual",gateVisual.transform); Assign(gate,"barrier",barrier); Assign(gate,"obstacle",obstacle); Assign(stage,"gate",gate);
            var targets = new List<UnityEngine.Object>();
            var positions = new[] { new Vector3(-4,0,26), new Vector3(8,0,46), new Vector3(-4,0,66) };
            for (int i = 0; i < 3; i++)
            {
                var symbol = (ArchiveSymbol)i;
                var echo = new GameObject(symbol + "Memory", typeof(MemoryEchoPickup)); echo.transform.position = positions[i];
                var visual = Glyph(echo.transform, symbol, cyan); visual.transform.localPosition = Vector3.up;
                Assign(echo.GetComponent<MemoryEchoPickup>(),"definition",puzzle.Fragment(symbol)); Assign(echo.GetComponent<MemoryEchoPickup>(),"recipient",player.GetComponent<PlayerMemory>()); Assign(echo.GetComponent<MemoryEchoPickup>(),"visual",visual);
                Label(echo.transform, symbol + " Memory", cameraObject.transform.rotation, 2.1f); targets.Add(echo.GetComponent<MemoryEchoPickup>());
                var obj = new GameObject(symbol + "Pedestal",typeof(Stage03Symbol)); obj.transform.position = new Vector3(-4 + i*4,0,76);
                var pedestal = obj.GetComponent<Stage03Symbol>(); Assign(pedestal,"stage",stage);
                var data = new SerializedObject(pedestal); data.FindProperty("symbol").enumValueIndex = i; data.ApplyModifiedPropertiesWithoutUndo();
                Part(obj.transform,"StoneBase",Vector3.up*.35f,new Vector3(1,.7f,1),violet);
                var glyph = Glyph(obj.transform,symbol,cyan); glyph.transform.localPosition = Vector3.up*1.3f; glyph.transform.rotation = cameraObject.transform.rotation;
                var active = Part(obj.transform,"RestoredHalo",Vector3.up*.75f,new Vector3(1.25f,.09f,1.25f),Mat("MagicalBlue")); Assign(pedestal,"activatedVisual",active); active.SetActive(false);
                Label(obj.transform,symbol.ToString(),cameraObject.transform.rotation,2.3f); targets.Add(pedestal);
            }
            Array(player.GetComponent<StageInteraction>(),"targets",targets.ToArray());
            Zone("ArchiveDiscovery",new Vector3(0,1,12),new Vector3(11,2,2),stage,false);
            Zone("ArchiveExit",new Vector3(0,1,94),new Vector3(3.5f,2,2),stage,true);
            Assign(new GameObject("Stage03HUD",typeof(Stage01HUD)).GetComponent<Stage01HUD>(),"stage",stage);
            Bake(gateObj);
            if (!PrefabUtility.IsPartOfPrefabInstance(playerObject)) PrefabUtility.ConvertToPrefabInstance(playerObject,AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Player/Ethan.prefab"),
                new ConvertToPrefabInstanceSettings { objectMatchMode = ObjectMatchMode.ByHierarchy, componentsNotMatchedBecomesOverride = true, gameObjectsNotMatchedBecomesOverride = true, recordPropertyOverridesOfMatches = true },InteractionMode.AutomatedAction);
            EditorSceneManager.SaveScene(scene,ScenePath); AssetDatabase.SaveAssets();
            var scenes = EditorBuildSettings.scenes.ToList(); if (!scenes.Any(s => s.path == ScenePath)) scenes.Add(new EditorBuildSettingsScene(ScenePath,true)); EditorBuildSettings.scenes = scenes.ToArray();
            Debug.Log("HOLLOW_STAGE03_GENERATED: five areas, three unchanged Wisps, three memories, reconstruction, checkpoints, gate and navigation.");
        }
        private static ArchiveReconstructionDefinition CreatePuzzle()
        {
            var existing = AssetDatabase.LoadAssetAtPath<ArchiveReconstructionDefinition>(PuzzlePath); if (existing != null) return existing;
            var puzzle = ScriptableObject.CreateInstance<ArchiveReconstructionDefinition>(); AssetDatabase.CreateAsset(puzzle,PuzzlePath);
            string[] names = { "The First Seal", "The Forgotten Names", "The Last Guardian" };
            string[] ids = { "first-seal", "forgotten-names", "last-guardian" };
            string[] lore = { "The ancient guardians built this dungeon to contain a dangerous entity, not to imprison the innocent. They raised a shield for the world outside.",
                "Those exposed to The Unremembered forgot their names, then the lives those names belonged to. The watchful eye recorded what its keepers could no longer remember.",
                "The Last Warden remained behind, a flame against oblivion, to protect the final seal. Ethan is an outsider to this ancient oath, not a forgotten guardian." };
            string[] fields = { "shieldFragment", "eyeFragment", "flameFragment" };
            for (int i = 0; i < 3; i++)
            {
                string path = "Assets/_Project/ScriptableObjects/Memories/Archive" + ((ArchiveSymbol)i) + ".asset";
                var echo = AssetDatabase.LoadAssetAtPath<MemoryEchoDefinition>(path);
                if (echo == null)
                {
                    echo = ScriptableObject.CreateInstance<MemoryEchoDefinition>(); var data = new SerializedObject(echo);
                    data.FindProperty("stableId").stringValue = "echo.archive." + ids[i]; data.FindProperty("displayName").stringValue = names[i];
                    data.FindProperty("description").stringValue = "Archive fragment — " + (ArchiveSymbol)i;
                    data.FindProperty("lore").stringValue = lore[i]; data.FindProperty("source").stringValue = "The Forgotten Archive";
                    data.FindProperty("category").enumValueIndex = (int)EchoCategory.Story; data.FindProperty("narrativeFlag").stringValue = "memory.archive." + ids[i];
                    data.FindProperty("reconstruction").objectReferenceValue = puzzle; data.ApplyModifiedPropertiesWithoutUndo(); AssetDatabase.CreateAsset(echo,path);
                }
                Assign(puzzle,fields[i],echo);
            }
            return puzzle;
        }
        private static GameObject Glyph(Transform parent, ArchiveSymbol symbol, Material material)
        {
            var root = new GameObject(symbol + "Glyph"); root.transform.SetParent(parent,false);
            if (symbol == ArchiveSymbol.Shield)
            {
                Part(root.transform,"ShieldTop",new Vector3(0,.15f,0),new Vector3(.65f,.5f,.15f),material);
                var tip = Part(root.transform,"ShieldPoint",new Vector3(0,-.2f,0),new Vector3(.4f,.4f,.15f),material); tip.transform.localRotation = Quaternion.Euler(0,0,45);
            }
            else if (symbol == ArchiveSymbol.Eye)
            {
                foreach (float sign in new[] { -1f,1f }) foreach (float side in new[] { -1f,1f })
                { var edge = Part(root.transform,"EyeLid",new Vector3(side*.18f,sign*.12f,0),new Vector3(.45f,.08f,.12f),material); edge.transform.localRotation = Quaternion.Euler(0,0,-side*sign*30); }
                Part(root.transform,"Pupil",Vector3.zero,new Vector3(.15f,.25f,.18f),material);
            }
            else
            {
                for (int i = 0; i < 3; i++)
                { var flame = Part(root.transform,"FlameTongue",new Vector3((i-1)*.2f,i==1?.15f:0,0),new Vector3(.18f,i==1?.85f:.5f,.15f),material); flame.transform.localRotation = Quaternion.Euler(0,0,(1-i)*-18); }
            }
            return root;
        }
        private static GameObject Shelf(Material bookMaterial)
        {
            const string path = "Assets/_Project/Prefabs/Dungeon/ArchiveBookshelf.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path); if (existing != null) return existing;
            var obj = new GameObject("ArchiveBookshelf");
            foreach (float x in new[] { -1.1f,1.1f }) Part(obj.transform,"Upright",new Vector3(x,1,0),new Vector3(.15f,2,.7f),Mat("OldWood"));
            foreach (float y in new[] { .1f,.8f,1.5f,2f }) Part(obj.transform,"Shelf",new Vector3(0,y,0),new Vector3(2.3f,.12f,.7f),Mat("OldWood"));
            for (int i = 0; i < 7; i++) Part(obj.transform,"Book",new Vector3(-.85f+i*.28f,1.12f,0),new Vector3(.17f,.5f,.42f),bookMaterial);
            var box = obj.AddComponent<BoxCollider>(); box.center = Vector3.up; box.size = new Vector3(2.4f,2,.8f);
            var prefab = PrefabUtility.SaveAsPrefabAsset(obj,path); UnityEngine.Object.DestroyImmediate(obj); return prefab;
        }
        private static void Label(Transform parent,string value,Quaternion rotation,float y)
        { var obj = new GameObject("SymbolLabel",typeof(TextMesh)); obj.transform.SetParent(parent,false); obj.transform.localPosition = Vector3.up*y; obj.transform.rotation = rotation;
          var text = obj.GetComponent<TextMesh>(); text.text = value; text.characterSize = .14f; text.fontSize = 40; text.anchor = TextAnchor.MiddleCenter; }
        private static void Bake(GameObject gate)
        {
            var sources = new List<NavMeshBuildSource>();
            foreach (var c in UnityEngine.Object.FindObjectsByType<BoxCollider>()) if (c.enabled && !c.isTrigger && c.gameObject != gate && c.GetComponentInParent<Health>() == null)
                sources.Add(new NavMeshBuildSource { shape = NavMeshBuildSourceShape.Box,transform = c.transform.localToWorldMatrix*Matrix4x4.Translate(c.center),size = c.size,area = 0 });
            var settings = NavMesh.GetSettingsByIndex(0); settings.agentRadius = .5f; settings.agentHeight = 1.8f; settings.agentClimb = .15f; settings.overrideVoxelSize = true; settings.voxelSize = .05f;
            var data = NavMeshBuilder.BuildNavMeshData(settings,sources,new Bounds(new Vector3(2,2,48),new Vector3(40,12,110)),Vector3.zero,Quaternion.identity);
            if (data == null) throw new InvalidOperationException("Archive navigation bake failed.");
            AssetDatabase.CreateAsset(data,AssetDatabase.GenerateUniqueAssetPath("Assets/_Project/Navigation/Stage03NavMesh.asset")); Assign(new GameObject("StageNavigation",typeof(EncounterNavigation)).GetComponent<EncounterNavigation>(),"data",data);
        }
        private static Checkpoint Checkpoint(string name,Vector3 p,Material material)
        { var obj = new GameObject(name,typeof(BoxCollider),typeof(Checkpoint)); obj.transform.position = p; var box = obj.GetComponent<BoxCollider>(); box.isTrigger = true; box.center = Vector3.up; box.size = new Vector3(2,2,2);
          Part(obj.transform,"CheckpointRune",Vector3.up*.01f,new Vector3(1.5f,.02f,1.5f),material); return obj.GetComponent<Checkpoint>(); }
        private static void Zone(string name,Vector3 p,Vector3 size,Stage03Progress stage,bool exit)
        { var obj = new GameObject(name,typeof(BoxCollider),typeof(Stage03Zone)); obj.transform.position = p; var box = obj.GetComponent<BoxCollider>(); box.isTrigger = true; box.size = size;
          Assign(obj.GetComponent<Stage03Zone>(),"stage",stage); var data = new SerializedObject(obj.GetComponent<Stage03Zone>()); data.FindProperty("exit").boolValue = exit; data.ApplyModifiedPropertiesWithoutUndo(); }
        private static Material ArchiveMaterial(string name,Color color)
        { string path = "Assets/_Project/Materials/Dungeon/"+name+".mat"; var mat = AssetDatabase.LoadAssetAtPath<Material>(path); if (mat != null) return mat;
          mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); mat.SetColor("_BaseColor",color); AssetDatabase.CreateAsset(mat,path); return mat; }
        private static Material Mat(string name) => AssetDatabase.LoadAssetAtPath<Material>(DungeonPrototypeGenerator.MaterialRoot+"/"+name+".mat");
        private static GameObject Place(string name,Vector3 p,Transform parent)
        { var obj = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(DungeonPrototypeGenerator.PrefabRoot+"/"+name+".prefab")); obj.transform.SetParent(parent); obj.transform.position = p; return obj; }
        private static GameObject Place(string name,Vector3 p,Transform parent,float yaw)
        { var obj = Place(name,p,parent); obj.transform.rotation = Quaternion.Euler(0,yaw,0); return obj; }
        private static GameObject Part(Transform parent,string name,Vector3 p,Vector3 size,Material material)
        { var obj = GameObject.CreatePrimitive(PrimitiveType.Cube); obj.name = name; obj.transform.SetParent(parent,false); obj.transform.localPosition = p; obj.transform.localScale = size;
          obj.GetComponent<Renderer>().sharedMaterial = material; UnityEngine.Object.DestroyImmediate(obj.GetComponent<Collider>()); return obj; }
        private static void Assign(UnityEngine.Object obj,string name,UnityEngine.Object value)
        { var data = new SerializedObject(obj); data.FindProperty(name).objectReferenceValue = value; data.ApplyModifiedPropertiesWithoutUndo(); PrefabUtility.RecordPrefabInstancePropertyModifications(obj); }
        private static void Array(UnityEngine.Object obj,string name,UnityEngine.Object[] values)
        { var data = new SerializedObject(obj); var a = data.FindProperty(name); a.arraySize = values.Length; for (int i = 0; i < values.Length; i++) a.GetArrayElementAtIndex(i).objectReferenceValue = values[i]; data.ApplyModifiedPropertiesWithoutUndo(); }
    }
}

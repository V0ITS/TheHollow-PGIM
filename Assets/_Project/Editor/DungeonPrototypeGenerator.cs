using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheHollowBelow.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace TheHollowBelow.Editor
{
    /// <summary>Authored layout compiled into editable prefab instances. No runtime generation.</summary>
    public static class DungeonPrototypeGenerator
    {
        public const string ScenePath = "Assets/_Project/Scenes/DungeonPrototype.unity";
        public const string PrefabRoot = "Assets/_Project/Prefabs/Dungeon/Prototype";
        public const string MaterialRoot = "Assets/_Project/Materials/Dungeon";
        private const float Grid = 4f;
        private static readonly Vector2Int[] Directions = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };
        private static readonly string[] Names = { "StoneFloor", "StoneWall", "StoneWallLow", "StoneCorner", "StonePillar",
            "DungeonCorridor", "Doorway", "IronGate", "StoneArchway", "WallTorch", "WoodenCrate", "WoodenBarrel", "StoneRubble", "AncientRuins" };
        private static Dictionary<string, Material> materials;
        private static Dictionary<string, GameObject> modules;

        public static Dictionary<Vector2Int, string> Layout()
        {
            var cells = new Dictionary<Vector2Int, string>();
            AddRoom(cells, "EntranceRoom", -1, 0, 4, 4);
            AddRoom(cells, "MainHall", -2, 6, 6, 6);
            AddRoom(cells, "SideRoom", -8, 12, 4, 4);
            AddRoom(cells, "ExitRoom", 5, 12, 4, 4);
            for (int z = 4; z <= 5; z++) cells[new Vector2Int(0, z)] = "EntranceCorridor";
            for (int z = 12; z <= 14; z++) cells[new Vector2Int(0, z)] = "BranchCorridor";
            for (int x = -4; x <= 4; x++) cells[new Vector2Int(x, 14)] = "BranchCorridor";
            return cells;
        }

        private static void AddRoom(Dictionary<Vector2Int, string> cells, string name, int x, int z, int width, int depth)
        {
            for (int i = x; i < x + width; i++)
                for (int j = z; j < z + depth; j++) cells.Add(new Vector2Int(i, j), name);
        }

        [MenuItem("Tools/The Hollow Below/Generate Dungeon Prototype")]
        public static void Generate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Generate in Edit Mode, not Play Mode.");
            if (!(GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset))
                throw new InvalidOperationException("The existing URP pipeline is required.");
            var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Player/Ethan.prefab");
            if (playerPrefab == null) throw new InvalidOperationException("Phase 2 Ethan prefab is required.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Directory.CreateDirectory(PrefabRoot);
            Directory.CreateDirectory(MaterialRoot);
            AssetDatabase.Refresh();
            CreateMaterials();
            modules = new Dictionary<string, GameObject>();
            foreach (string name in Names) modules.Add(name, CreateModule(name));
            AssetDatabase.SaveAssets();
            if (File.Exists(ScenePath))
            {
                Debug.Log("HOLLOW_DUNGEON_PRESERVED: existing scene and existing assets retained; only missing module assets created.");
                return;
            }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var geometry = new GameObject("DungeonGeometry").transform;
            var cells = Layout();
            var regions = cells.Values.Distinct().ToDictionary(n => n, n => new GameObject(n).transform);
            foreach (var region in regions.Values) region.SetParent(geometry);
            foreach (var entry in cells.OrderBy(c => c.Key.y).ThenBy(c => c.Key.x))
            {
                Vector3 center = new Vector3(entry.Key.x * Grid, 0, entry.Key.y * Grid);
                bool corridor = entry.Value.EndsWith("Corridor", StringComparison.Ordinal);
                bool horizontal = corridor && entry.Key.y == 14 && entry.Key.x != 0;
                Place(corridor ? "DungeonCorridor" : "StoneFloor", center, regions[entry.Value], horizontal ? 90 : 0);
                foreach (var direction in Directions)
                {
                    if (cells.ContainsKey(entry.Key + direction)) continue;
                    Vector3 edge = center + new Vector3(direction.x, 0, direction.y) * (Grid / 2);
                    // Camera looks from southwest. Low visual foreground walls preserve sightlines;
                    // collision remains full-height so the perimeter is still solid.
                    bool foreground = direction.x < 0 || direction.y < 0;
                    Place(foreground ? "StoneWallLow" : "StoneWall", edge, regions[entry.Value], direction.x != 0 ? 90 : 0);
                }
            }

            var detail = new GameObject("DungeonDecorations").transform;
            foreach (var position in new[] { new Vector3(-4,0,28), new Vector3(8,0,28), new Vector3(-4,0,40), new Vector3(8,0,40) })
                Place("StonePillar", position + new Vector3(1.5f, 0, 1.5f), detail);
            Place("StoneCorner", new Vector3(9.8f, 0, 13.8f), detail);
            Place("StoneCorner", new Vector3(13.8f, 0, 45.8f), detail);
            Place("Doorway", new Vector3(0,0,14), detail);
            Place("StoneArchway", new Vector3(0,0,22), detail);
            Place("StoneArchway", new Vector3(0,0,46), detail);
            Place("Doorway", new Vector3(-18,0,56), detail, 90);
            Place("StoneArchway", new Vector3(18,0,56), detail, 90);
            var gate = Place("IronGate", new Vector3(18,3.1f,56), detail, 90);
            gate.name = "IronGate_Raised_Placeholder";
            Place("WoodenCrate", new Vector3(7,0,10.5f), detail, 12);
            Place("WoodenBarrel", new Vector3(8,0,8.5f), detail);
            Place("StoneRubble", new Vector3(-6.5f,0,43), detail, 25);
            Place("AncientRuins", new Vector3(-29,0,51), detail, 20);
            Place("StoneRubble", new Vector3(-30,0,59), detail);
            Place("WoodenCrate", new Vector3(-21,0,49), detail, -15);
            Place("AncientRuins", new Vector3(30,0,58), detail);

            var lights = new GameObject("DungeonLighting").transform;
            Place("WallTorch", new Vector3(7,1.6f,13.7f), lights);
            Place("WallTorch", new Vector3(-5,1.6f,45.7f), lights);
            Place("WallTorch", new Vector3(9,1.6f,45.7f), lights);
            Place("WallTorch", new Vector3(-28,1.6f,61.7f), lights);
            Place("WallTorch", new Vector3(28,1.6f,61.7f), lights);
            Place("WallTorch", new Vector3(0,1.6f,57.7f), lights);
            var key = new GameObject("Cool Dungeon Fill", typeof(Light)).GetComponent<Light>();
            key.transform.SetParent(lights);
            key.type = LightType.Directional; key.intensity = 1.1f;
            key.color = new Color(0.64f,0.76f,1); key.shadows = LightShadows.Soft;
            key.transform.rotation = Quaternion.Euler(55,-25,0);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.32f,0.38f,0.49f);
            RenderSettings.fog = false;

            var markers = new GameObject("DesignMarkers_NoGameplay").transform;
            Marker("EntranceSpawn", new Vector3(0,0.05f,0), markers);
            Marker("MainHall_CombatSpace", new Vector3(0,0,32), markers);
            Marker("BranchJunction", new Vector3(0,0,56), markers);
            Marker("SideRoom_FuturePuzzle", new Vector3(-24,0,56), markers);
            Marker("Exit_FutureTransition", new Vector3(24,0,56), markers);
            var entrance = Place("StoneArchway", new Vector3(0,0,-1.6f), detail);
            entrance.name = "EntranceLandmark";
            var exit = Place("AncientRuins", new Vector3(31,0,52), detail);
            exit.name = "ExitBlueLandmark";

            var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            player.transform.position = new Vector3(0,0.05f,0);
            var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true; camera.orthographicSize = 10;
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(0.025f,0.03f,0.045f);
            camera.GetUniversalAdditionalCameraData();
            var follow = cameraObject.AddComponent<IsometricCameraFollow>();
            Assign(follow, "target", player.transform);
            Assign(player.GetComponent<PlayerController>(), "movementCamera", camera.transform);
            follow.SnapToTarget();
            foreach (var renderer in geometry.GetComponentsInChildren<Renderer>())
                GameObjectUtility.SetStaticEditorFlags(renderer.gameObject, StaticEditorFlags.BatchingStatic);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log($"HOLLOW_DUNGEON_GENERATED: {cells.Count} grid cells, four rooms, branching corridors, {Names.Length} reusable modules.");
        }

        private static void CreateMaterials()
        {
            materials = new Dictionary<string, Material>();
            AddMaterial("DarkStone", new Color(0.17f,0.2f,0.25f));
            AddMaterial("MediumStone", new Color(0.35f,0.39f,0.44f));
            AddMaterial("AgedStone", new Color(0.43f,0.43f,0.39f));
            AddMaterial("Iron", new Color(0.09f,0.11f,0.14f));
            AddMaterial("OldWood", new Color(0.3f,0.18f,0.09f));
            AddMaterial("TorchFlame", new Color(1,0.4f,0.06f), true);
            AddMaterial("MagicalBlue", new Color(0.08f,0.55f,0.8f), true);
        }

        private static void AddMaterial(string name, Color color, bool emissive = false)
        {
            string path = MaterialRoot + "/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) throw new InvalidOperationException("URP Lit shader unavailable.");
                material = new Material(shader) { name = name };
                material.SetColor("_BaseColor", color);
                material.SetFloat("_Smoothness", name == "Iron" ? 0.35f : 0.12f);
                if (name == "Iron") material.SetFloat("_Metallic", 0.65f);
                if (emissive) { material.EnableKeyword("_EMISSION"); material.SetColor("_EmissionColor", color * 1.5f); }
                AssetDatabase.CreateAsset(material, path);
            }
            materials.Add(name, material);
        }

        private static GameObject CreateModule(string name)
        {
            string path = PrefabRoot + "/" + name + ".prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;
            var root = new GameObject(name);
            try
            {
                switch (name)
                {
                    case "StoneFloor": case "DungeonCorridor":
                        Cube(root,"Slab", new Vector3(0,-0.25f,0),new Vector3(4,0.5f,4),"MediumStone");
                        for (int x = 0; x < 2; x++) for (int z = 0; z < 2; z++)
                            Cube(root,"InsetTile",new Vector3(x*2-1,0.012f,z*2-1),new Vector3(1.94f,0.02f,1.94f),"AgedStone",false);
                        if (name == "DungeonCorridor")
                        {
                            Cube(root,"WestCoping",new Vector3(-1.9f,0.08f,0),new Vector3(0.18f,0.16f,4),"DarkStone");
                            Cube(root,"EastCoping",new Vector3(1.9f,0.08f,0),new Vector3(0.18f,0.16f,4),"DarkStone");
                        }
                        break;
                    case "StoneWall": case "StoneWallLow":
                        float height = name == "StoneWall" ? 3.6f : 0.8f;
                        Cube(root,"WallBody",new Vector3(0,height/2,0),new Vector3(4,height,0.4f),"DarkStone",false);
                        Cube(root,"Coping",new Vector3(0,height,0),new Vector3(4,0.12f,0.5f),"AgedStone",false);
                        Cube(root,"Base",new Vector3(0,0.15f,0),new Vector3(4,0.3f,0.5f),"MediumStone",false);
                        for (int i=0; i<4; i++)
                            Cube(root,"Masonry",new Vector3(i-1.5f,height/2,-0.21f),new Vector3(0.94f,height-0.3f,0.04f),"MediumStone",false);
                        var wall = root.AddComponent<BoxCollider>(); wall.center = new Vector3(0,1.8f,0); wall.size = new Vector3(4,3.6f,0.5f);
                        break;
                    case "StoneCorner": case "StonePillar":
                        Cube(root,"Foot",new Vector3(0,0.18f,0),new Vector3(1.15f,0.36f,1.15f),"AgedStone");
                        Cube(root,"Shaft",new Vector3(0,1.75f,0),new Vector3(0.8f,3.15f,0.8f),"MediumStone");
                        Cube(root,"Capital",new Vector3(0,3.4f,0),new Vector3(1.2f,0.3f,1.2f),"AgedStone");
                        break;
                    case "Doorway": case "StoneArchway":
                        for (int i=-1;i<=1;i+=2) Cube(root,"Jamb",new Vector3(i*1.75f,1.5f,0),new Vector3(0.5f,3,0.65f),"AgedStone");
                        Cube(root,"Lintel",new Vector3(0,3.2f,0),new Vector3(4,0.4f,0.7f),"MediumStone");
                        if (name == "StoneArchway")
                            for (int i=-2;i<=2;i++) Cube(root,"ArchStone",new Vector3(i*0.6f,3.5f-Mathf.Abs(i)*0.1f,0),new Vector3(0.55f,0.4f,0.8f),"AgedStone",false);
                        break;
                    case "IronGate":
                        for (int i=-3;i<=3;i++) Cube(root,"Bar",new Vector3(i*0.42f,1.35f,0),new Vector3(0.09f,2.7f,0.1f),"Iron",false);
                        for (int i=0;i<2;i++) Cube(root,"Rail",new Vector3(0,0.4f+i*1.8f,0),new Vector3(2.9f,0.16f,0.14f),"Iron",false);
                        var gate = root.AddComponent<BoxCollider>(); gate.center = new Vector3(0,1.35f,0); gate.size = new Vector3(2.9f,2.7f,0.18f);
                        break;
                    case "WallTorch":
                        Cube(root,"Bracket",Vector3.zero,new Vector3(0.16f,0.6f,0.25f),"Iron",false);
                        Cube(root,"Handle",new Vector3(0,0.1f,-0.25f),new Vector3(0.13f,0.6f,0.13f),"OldWood",false);
                        var flame = Cube(root,"Flame",new Vector3(0,0.55f,-0.25f),new Vector3(0.22f,0.42f,0.22f),"TorchFlame",false);
                        flame.transform.localRotation = Quaternion.Euler(0,45,12);
                        var light = new GameObject("WarmLight", typeof(Light)).GetComponent<Light>();
                        light.transform.SetParent(root.transform,false); light.transform.localPosition = new Vector3(0,0.55f,-0.5f);
                        light.type = LightType.Point; light.range = 7; light.intensity = 2.5f;
                        light.color = new Color(1,0.46f,0.12f); light.shadows = LightShadows.None;
                        break;
                    case "WoodenCrate":
                        Cube(root,"Box",new Vector3(0,0.5f,0),Vector3.one,"OldWood");
                        for (int i=-1;i<=1;i+=2) Cube(root,"Band",new Vector3(i*0.35f,0.5f,0),new Vector3(0.08f,1.04f,1.04f),"Iron",false);
                        break;
                    case "WoodenBarrel":
                        // Simple eight-sided barrel with a reusable generated mesh.
                        var barrel = new GameObject("FacetedBarrel",typeof(MeshFilter),typeof(MeshRenderer));
                        barrel.transform.SetParent(root.transform,false);
                        barrel.GetComponent<MeshFilter>().sharedMesh = BarrelMesh();
                        barrel.GetComponent<MeshRenderer>().sharedMaterial = materials["OldWood"];
                        var barrelCollider = root.AddComponent<BoxCollider>(); barrelCollider.center = new Vector3(0,0.6f,0); barrelCollider.size = new Vector3(0.9f,1.2f,0.9f);
                        Cube(root,"TopBand",new Vector3(0,1.05f,0),new Vector3(0.85f,0.08f,0.85f),"Iron",false);
                        Cube(root,"BottomBand",new Vector3(0,0.15f,0),new Vector3(0.85f,0.08f,0.85f),"Iron",false);
                        break;
                    case "StoneRubble":
                        for (int i=0;i<4;i++)
                        {
                            var rock=Cube(root,"BrokenStone",new Vector3((i%2)*0.7f-0.35f,0.2f,(i/2)*0.6f-0.3f),new Vector3(0.65f,0.4f,0.5f),"AgedStone");
                            rock.transform.localRotation=Quaternion.Euler(5+i*3,i*37,8);
                        }
                        break;
                    case "AncientRuins":
                        Cube(root,"Plinth",new Vector3(0,0.2f,0),new Vector3(1.5f,0.4f,1.2f),"DarkStone");
                        var shard=Cube(root,"BrokenMonolith",new Vector3(0,1.1f,0),new Vector3(0.65f,1.5f,0.6f),"AgedStone");
                        shard.transform.localRotation=Quaternion.Euler(0,8,12);
                        Cube(root,"BlueRune",new Vector3(0,1.1f,-0.34f),new Vector3(0.12f,0.65f,0.05f),"MagicalBlue",false);
                        break;
                }
                return PrefabUtility.SaveAsPrefabAsset(root,path);
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }

        private static Mesh BarrelMesh()
        {
            string path = PrefabRoot + "/BarrelMesh.asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh != null) return mesh;
            var vertices=new List<Vector3>(); var triangles=new List<int>();
            for (int i=0;i<8;i++)
            {
                float a=i*Mathf.PI/4, b=(i+1)*Mathf.PI/4;
                int n=vertices.Count;
                vertices.Add(new Vector3(Mathf.Cos(a)*0.45f,0,Mathf.Sin(a)*0.45f));
                vertices.Add(new Vector3(Mathf.Cos(a)*0.45f,1.2f,Mathf.Sin(a)*0.45f));
                vertices.Add(new Vector3(Mathf.Cos(b)*0.45f,1.2f,Mathf.Sin(b)*0.45f));
                vertices.Add(new Vector3(Mathf.Cos(b)*0.45f,0,Mathf.Sin(b)*0.45f));
                triangles.AddRange(new[]{n,n+1,n+2,n,n+2,n+3});
                int cap=vertices.Count;
                vertices.Add(new Vector3(0,1.2f,0)); vertices.Add(vertices[n+2]); vertices.Add(vertices[n+1]);
                triangles.AddRange(new[]{cap,cap+1,cap+2});
            }
            mesh=new Mesh { name="EightSidedBarrel" }; mesh.SetVertices(vertices); mesh.SetTriangles(triangles,0);
            mesh.RecalculateNormals(); mesh.RecalculateBounds(); AssetDatabase.CreateAsset(mesh,path); return mesh;
        }

        private static GameObject Cube(GameObject root,string name,Vector3 position,Vector3 size,string material,bool collision=true)
        {
            var obj=GameObject.CreatePrimitive(PrimitiveType.Cube); obj.name=name;
            obj.transform.SetParent(root.transform,false); obj.transform.localPosition=position; obj.transform.localScale=size;
            obj.GetComponent<Renderer>().sharedMaterial=materials[material];
            if (!collision) UnityEngine.Object.DestroyImmediate(obj.GetComponent<Collider>());
            return obj;
        }

        private static GameObject Place(string name,Vector3 position,Transform parent,float yaw=0)
        {
            var obj=(GameObject)PrefabUtility.InstantiatePrefab(modules[name]); obj.transform.SetParent(parent);
            obj.transform.SetPositionAndRotation(position,Quaternion.Euler(0,yaw,0)); return obj;
        }

        private static void Marker(string name,Vector3 position,Transform parent)
        {
            var obj=new GameObject(name); obj.transform.SetParent(parent); obj.transform.position=position;
        }

        private static void Assign(UnityEngine.Object component,string field,UnityEngine.Object value)
        {
            var serialized=new SerializedObject(component); serialized.FindProperty(field).objectReferenceValue=value;
            serialized.ApplyModifiedPropertiesWithoutUndo(); PrefabUtility.RecordPrefabInstancePropertyModifications(component);
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheHollowBelow.Stage;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace TheHollowBelow.Editor
{
    // Explicit additive migration. Original generators and collision remain authoritative.
    public static class LivingDungeonSetup
    {
        public const string Art="Assets/_Project/Art/LivingDungeon";
        public const string Prefabs="Assets/_Project/Prefabs/Dungeon/LivingDungeon";
        public const string Evidence="D:/HollowEnvironment12C4/Evidence";
        private static Transform root,room;
        private static int count;
        private static readonly List<Renderer> pulses=new List<Renderer>();
        private static readonly List<Light> lights=new List<Light>();
        private static Material stone,wet,moss,crystal,metal;
        public static void Import()
        {
            Directory.CreateDirectory(Art);Directory.CreateDirectory(Prefabs);
            foreach(var line in File.ReadAllLines(Evidence+"/selection.tsv"))
            {
                var row=line.Split('\t');string dest=Art+"/"+row[2];Directory.CreateDirectory(Path.GetDirectoryName(dest));
                if(!File.Exists(dest))File.Copy(row[1],dest);
            }
            AssetDatabase.Refresh();
            foreach(var line in File.ReadAllLines(Evidence+"/selection.tsv"))
            {
                var row=line.Split('\t');string path=Art+"/"+row[2];
                if(AssetImporter.GetAtPath(path) is ModelImporter model)
                {model.importAnimation=false;model.materialImportMode=ModelImporterMaterialImportMode.ImportStandard;model.isReadable=false;model.addCollider=false;model.SaveAndReimport();}
                else if(AssetImporter.GetAtPath(path) is TextureImporter texture)
                {texture.maxTextureSize=1024;texture.textureCompression=TextureImporterCompression.Compressed;texture.mipmapEnabled=true;if(path.Contains("_Normal"))texture.textureType=TextureImporterType.NormalMap;texture.SaveAndReimport();}
            }
            stone=Mat("WeatheredLimestone",new Color(.32f,.34f,.31f));wet=Mat("WetBasalt",new Color(.17f,.25f,.25f),.45f);
            moss=Mat("Moss",new Color(.19f,.26f,.15f));metal=Mat("OldIron",new Color(.21f,.23f,.23f),.25f);
            crystal=Mat("HollowCrystal",new Color(.26f,.42f,.5f),.4f);crystal.EnableKeyword("_EMISSION");crystal.SetColor("_EmissionColor",new Color(.13f,.5f,.65f));EditorUtility.SetDirty(crystal);
            var probe=new List<string>{"model\toriginalBounds\tvertices\tsubmeshes\tmaterials"};
            foreach(var line in File.ReadAllLines(Evidence+"/selection.tsv"))
            {
                var row=line.Split('\t');if(row[0]=="Texture")continue;
                string path=Art+"/"+row[2],group=row[0].Split('/')[0],name=Path.GetFileNameWithoutExtension(path);
                var container=new GameObject(name);var model=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path),container.transform);
                var renderers=model.GetComponentsInChildren<Renderer>();var b=BoundsOf(model);
                probe.Add(row[0]+"\t"+b+"\t"+model.GetComponentsInChildren<MeshFilter>().Sum(m=>m.sharedMesh.vertexCount)+"\t"+model.GetComponentsInChildren<MeshFilter>().Sum(m=>m.sharedMesh.subMeshCount)+"\t"+string.Join(",",renderers.SelectMany(r=>r.sharedMaterials).Select(m=>m.name).Distinct()));
                foreach(var renderer in renderers)
                {
                    renderer.sharedMaterials=renderer.sharedMaterials.Select(m=>MapMaterial(group,m)).ToArray();
                    renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=true;
                }
                foreach(var c in model.GetComponentsInChildren<Collider>())UnityEngine.Object.DestroyImmediate(c);
                // Normalize longest horizontal dimension; placements specify metres explicitly.
                float width=Mathf.Max(b.size.x,b.size.z);if(width<.001f)throw new Exception("Empty model "+name);
                model.transform.localScale/=width;b=BoundsOf(model);model.transform.localPosition-=new Vector3(b.center.x,b.min.y,b.center.z);
                foreach(var t in container.GetComponentsInChildren<Transform>())GameObjectUtility.SetStaticEditorFlags(t.gameObject,StaticEditorFlags.BatchingStatic);
                PrefabUtility.SaveAsPrefabAsset(container,Prefabs+"/"+group+"_"+name+".prefab");UnityEngine.Object.DestroyImmediate(container);
            }
            File.WriteAllLines(Evidence+"/model-probes.tsv",probe);AssetDatabase.SaveAssets();Debug.Log("HOLLOW_ENVIRONMENT_IMPORT_OK models=37");EditorApplication.Exit(0);
        }
        private static Material MapMaterial(string group,Material source)
        {
            if(group=="Fantasy")
            {
                if(source.name.Contains("Page"))return Mat("OldParchment",new Color(.63f,.57f,.41f));
                if(source.name.Contains("Banner"))return Mat("FadedBanner",new Color(.24f,.12f,.105f));
                string kind=new[]{"Furniture","Metal","Cloth","Props"}.FirstOrDefault(k=>source.name.Contains(k))??"Props";
                var m=Mat("Trim"+kind,new Color(.72f,.73f,.7f),kind=="Metal"?.3f:.12f);
                m.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Art+"/Fantasy/T_Trim_"+kind+"_BaseColor.png"));
                m.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Art+"/Fantasy/T_Trim_"+kind+"_Normal.png"));m.EnableKeyword("_NORMALMAP");EditorUtility.SetDirty(m);return m;
            }
            if(group=="Graveyard"||group=="KayKit")
            {
                var m=Mat(group+"Palette",new Color(.55f,.6f,.58f));m.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Art+"/"+group+"/"+(group=="Graveyard"?"colormap.png":"dungeon_texture.png")));EditorUtility.SetDirty(m);return m;
            }
            if(group=="Nature")return source.name.ToLowerInvariant().Contains("rock")?stone:source.name.ToLowerInvariant().Contains("bark")?Mat("RootWood",new Color(.23f,.19f,.15f)):moss;
            if(source.name.ToLowerInvariant().Contains("wood"))return Mat("RootWood",new Color(.23f,.19f,.15f));
            return stone;
        }
        private static Material Mat(string name,Color color,float smooth=.12f)
        {
            string path=Art+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m!=null)return m;
            m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.SetColor("_BaseColor",color);m.SetFloat("_Smoothness",smooth);m.enableInstancing=true;AssetDatabase.CreateAsset(m,path);return m;
        }
        public static Bounds BoundsOf(GameObject obj)
        {var rs=obj.GetComponentsInChildren<Renderer>();if(rs.Length==0)throw new Exception("No renderer "+obj.name);var b=rs[0].bounds;foreach(var r in rs.Skip(1))b.Encapsulate(r.bounds);return b;}
        private static void Room(string name){room=new GameObject(name).transform;room.SetParent(root,false);}
        private static GameObject Prop(string id,float x,float z,float width=1,float yaw=0,float y=.035f)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs+"/"+id+".prefab");if(prefab==null)throw new Exception("Missing "+id);
            var o=(GameObject)PrefabUtility.InstantiatePrefab(prefab);o.transform.SetParent(room);o.transform.SetPositionAndRotation(new Vector3(x,y,z),Quaternion.Euler(0,yaw,0));o.transform.localScale=Vector3.one*width;
            float cap=id.Contains("Column")?(x<0?1.1f:3.2f):3;
            var bounds=BoundsOf(o);if(bounds.size.y>cap)o.transform.localScale=new Vector3(width,width*cap/bounds.size.y,width);
            count++;return o;
        }
        private static void Tint(GameObject o,Material mat){foreach(var r in o.GetComponentsInChildren<Renderer>())r.sharedMaterials=r.sharedMaterials.Select(_=>mat).ToArray();}
        private static void Candle(float x,float z,float y=.035f)
        {var holder=Prop("Fantasy_CandleStick",x,z,.32f,0,y);Prop("Fantasy_Candle_1",x,z,.12f,0,BoundsOf(holder).max.y);}
        private static void Supplies(float x,float z,float yaw=0)
        {Prop("Fantasy_Shelf_Simple",x,z,1.6f,yaw,1.25f);Prop("Fantasy_Crate_Wooden",x-.85f,z-.55f,.7f,12);Prop("Fantasy_Barrel",x+.9f,z-.5f,.65f);Prop("Fantasy_Chain_Coil",x+.6f,z-1,.35f);}
        private static void Desk(float x,float z)
        {
            var table=Prop("Fantasy_Table_Large",x,z,1.8f);float top=BoundsOf(table).max.y;
            Prop("Fantasy_Book_Stack_1",x-.3f,z,.35f,15,top+.01f);Prop("Fantasy_Scroll_1",x+.35f,z,.4f,65,top+.01f);Candle(x+.65f,z,top+.01f);
            Prop("Fantasy_Chair_1",x,z-.8f,.55f,180);
        }
        private static void Rubble(float x,float z,float yaw=0){Prop("Ruins_Bricks",x,z,1.2f,yaw);Prop("Ruins_Pot1_Broken",x+.6f,z-.3f,.4f,yaw+25);}
        private static void Crystal(float x,float z,float size=1)
        {
            var o=Prop("Graveyard_pillar-obelisk",x,z,size);Tint(o,crystal);foreach(var r in o.GetComponentsInChildren<Renderer>())pulses.Add(r);
            Prop("Nature_Rock_Medium_1",x+(x<0?-.7f:.7f),z+.2f,.8f);
        }
        private static void Motes(float x,float z,bool drip=false)
        {
            var obj=new GameObject(drip?"ReservoirDrips":"SuspendedMotes");obj.transform.SetParent(room);obj.transform.position=new Vector3(x,drip?3:1.4f,z);
            var ps=obj.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=ps.main;main.maxParticles=16;main.startLifetime=drip?1.3f:4;main.startSpeed=drip?.9f:.04f;main.startSize=drip?.035f:.045f;main.startColor=drip?new Color(.45f,.65f,.7f,.35f):new Color(.6f,.7f,.65f,.25f);main.simulationSpace=ParticleSystemSimulationSpace.World;main.gravityModifier=drip?.15f:0;
            var emission=ps.emission;emission.rateOverTime=drip?3:2;var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Box;shape.scale=new Vector3(1.6f,.3f,1.6f);
            if(drip)obj.transform.rotation=Quaternion.Euler(90,0,0);
            string path=Art+"/Motes.mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(mat==null){mat=new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));mat.SetFloat("_Surface",1);mat.SetFloat("_Blend",0);mat.SetFloat("_SrcBlend",5);mat.SetFloat("_DstBlend",10);mat.SetFloat("_ZWrite",0);mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");mat.renderQueue=3000;AssetDatabase.CreateAsset(mat,path);}
            var renderer=ps.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=mat;renderer.shadowCastingMode=ShadowCastingMode.Off;ps.Play();
        }
        public static void InstallGate()
        {
            int stage=EnemyVarietySetup.Gate;var scene=EditorSceneManager.OpenScene(EnemyVarietySetup.Scenes[stage-1]);
            var existing=GameObject.Find("LivingDungeon12C4");if(existing!=null)throw new Exception("Already installed; inspect before replacing stage "+stage);
            root=new GameObject("LivingDungeon12C4").transform;count=0;pulses.Clear();lights.Clear();
            stone=AssetDatabase.LoadAssetAtPath<Material>(Art+"/WeatheredLimestone.mat");wet=AssetDatabase.LoadAssetAtPath<Material>(Art+"/WetBasalt.mat");moss=AssetDatabase.LoadAssetAtPath<Material>(Art+"/Moss.mat");crystal=AssetDatabase.LoadAssetAtPath<Material>(Art+"/HollowCrystal.mat");metal=AssetDatabase.LoadAssetAtPath<Material>(Art+"/OldIron.mat");
            if(stage==1)Fortress();else if(stage==2)Reservoir();else if(stage==3)Archive();else if(stage==4)Sanctum();else Heart();
            DressArchitecture(stage);
            var atmosphere=root.gameObject.AddComponent<LivingDungeonAtmosphere>();
            foreach(var l in UnityEngine.Object.FindObjectsByType<Light>())
            {
                if(l.type==LightType.Point){lights.Add(l);}
                else if(l.type==LightType.Directional){l.intensity=.88f;l.color=new Color(.82f,.88f,1);}
            }
            atmosphere.flickerLights=lights.ToArray();atmosphere.pulseRenderers=pulses.ToArray();
            RenderSettings.ambientLight=stage==2?new Color(.24f,.3f,.31f):stage>=3?new Color(.27f,.27f,.34f):new Color(.3f,.28f,.25f);
            EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            File.WriteAllText(Evidence+"/stage"+stage+"-installation.json","{\"stage\":"+stage+",\"props\":"+count+",\"rooms\":"+root.childCount+",\"particles\":"+root.GetComponentsInChildren<ParticleSystem>().Length+",\"flickerLights\":"+lights.Count+",\"pulseRenderers\":"+pulses.Count+"}");
            Debug.Log("HOLLOW_ENVIRONMENT_INSTALLED stage="+stage+" props="+count);EditorApplication.Exit(0);
        }
        public static void RefineGate()
        {
            int stage=EnemyVarietySetup.Gate;var scene=EditorSceneManager.OpenScene(EnemyVarietySetup.Scenes[stage-1]);
            DressArchitecture(stage);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();EditorApplication.Exit(0);
        }
        public static void RepairHeartClearance()
        {
            var scene=EditorSceneManager.OpenScene(EnemyVarietySetup.Scenes[4]);
            var room=GameObject.Find("LivingDungeon12C4/Core_OuterResonance");
            foreach(Transform t in room.transform)if(PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(t).EndsWith("/Nature_Rock_Medium_1.prefab")&&t.position.x<0)
            {t.position=new Vector3(-11.5f,t.position.y,t.position.z);PrefabUtility.RecordPrefabInstancePropertyModifications(t);Debug.Log("Moved perimeter rock "+t.position);}
            EditorSceneManager.SaveScene(scene);EditorApplication.Exit(0);
        }
        private static void DressArchitecture(int stage)
        {
            // Scene-only presentation overrides. Original prefabs, material assets and all colliders stay intact.
            string texturePath=Art+"/WornStone.png";
            if(!File.Exists(texturePath))
            {
                var texture=new Texture2D(256,256,TextureFormat.RGB24,false);
                for(int y=0;y<256;y++)for(int x=0;x<256;x++)
                {
                    float n=Mathf.PerlinNoise(x*.12f,y*.12f)*.18f+Mathf.PerlinNoise(x*.037f,y*.037f)*.16f;
                    float seam=(x<3||y<3||x>252||y>252)?.54f:1;
                    float crack=Mathf.Abs(y-125-12*Mathf.Sin(x*.035f))<.65f&&x<110?.72f:1;
                    texture.SetPixel(x,y,new Color((.68f+n)*seam*crack,(.69f+n)*seam*crack,(.67f+n)*seam*crack));
                }
                texture.Apply();File.WriteAllBytes(texturePath,texture.EncodeToPNG());UnityEngine.Object.DestroyImmediate(texture);AssetDatabase.ImportAsset(texturePath);
            }
            Color[] colors={new Color(.32f,.3f,.265f),new Color(.23f,.32f,.31f),new Color(.3f,.29f,.35f),new Color(.37f,.34f,.28f),new Color(.255f,.265f,.32f)};
            var floor=Mat("Stage"+stage+"WornFloor",colors[stage-1],stage==2?.36f:.14f);floor.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath));EditorUtility.SetDirty(floor);
            var wall=Mat("Stage"+stage+"Masonry",colors[stage-1]*.82f);wall.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath));wall.SetTextureScale("_BaseMap",new Vector2(4,3));EditorUtility.SetDirty(wall);
            int floors=0,walls=0;
            foreach(var renderer in UnityEngine.Object.FindObjectsByType<MeshRenderer>())
            {
                string prefab=PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(renderer);
                if(prefab.EndsWith("/StoneFloor.prefab")){renderer.sharedMaterials=renderer.sharedMaterials.Select(_=>floor).ToArray();floors++;}
                else if(prefab.EndsWith("/StoneWall.prefab")||prefab.EndsWith("/StoneWallLow.prefab")||prefab.EndsWith("/StonePillar.prefab"))
                {renderer.sharedMaterials=renderer.sharedMaterials.Select(_=>wall).ToArray();walls++;}
            }
            File.WriteAllText(Evidence+"/stage"+stage+"-surfaces.json","{\"floorRenderers\":"+floors+",\"wallRenderers\":"+walls+"}");
        }
        private static void Fortress()
        {
            Room("Awakening_AbandonedWatch");Desk(-4,6);Prop("Fantasy_WeaponStand",4,8,1.3f,180);Prop("Ruins_Skull",-4,3,.35f);Motes(-3,6);
            Room("Corridor_BrokenDefence");Prop("Fantasy_Banner_1",5.6f,14,1,90,1.1f);Prop("Graveyard_bench-damaged",5,26,1.4f,90);Rubble(-1.3f,12);
            Room("Hall_GarrisonMess");Desk(7.9f,33);Prop("Fantasy_Bench",7.7f,36,1.5f,90);Prop("Fantasy_WeaponStand",8.2f,42,1.5f,90);Prop("Ruins_Column_Round_Short",8.7f,29,.8f);Prop("Ruins_Column_Round_Short",-8.7f,29,.8f);Prop("Fantasy_Banner_1",8.7f,38,1.1f,90,1.4f);Rubble(-8.8f,43);Motes(8,37);
            Room("Storage_AbandonedQuartermaster");Supplies(22,43);Supplies(31.8f,33,90);Prop("Fantasy_Workbench",32,43,1.8f,90);Prop("Fantasy_Anvil",32,41,.8f);Prop("Fantasy_Barrel",21,33,.85f);Prop("Fantasy_Crate_Wooden",22,33,.7f);Prop("Graveyard_debris-wood",32,37,1.1f);Motes(31,43);
            Room("Gate_LastBarricade");Prop("Fantasy_Chain_Coil",-3.5f,44,.65f);Prop("Graveyard_bench-damaged",5.8f,44,1.6f);Prop("Ruins_Wall_Broken",-7.8f,45,2.3f);Prop("Fantasy_Vase_Rubble_Medium",7,44,1);
            Room("Passage_ForgottenVigil");Candle(1.35f,51);Candle(-1.35f,55);Prop("Ruins_Skull",1.3f,54,.35f);Motes(0,54);
        }
        private static void Reservoir()
        {
            Room("Entrance_FloodLine");Tint(Prop("Ruins_Wall_Broken",4.6f,7,1.8f,90),wet);Prop("Nature_Fern_1",4.5f,3,.8f);Rubble(-4.5f,7);Prop("Graveyard_rocks",-4.8f,3,1.2f);Motes(4,7,true);
            Room("Corridor_ServiceDrain");Prop("KayKit_floor_tile_big_grate",4.5f,14,1.2f,0,.04f);Prop("Nature_Grass_Wispy_Short",5,18,.6f);Prop("Nature_Rock_Medium_1",5,26,1.1f);Prop("Nature_Fern_1",5.3f,22,.65f);Motes(4.5f,22,true);
            Room("Reservoir_CollapsedAqueduct");
            foreach(float z in new[]{30f,42f}){Tint(Prop("Ruins_Column_Round_Short",17,z,1.2f),wet);Prop("Nature_Fern_1",16.5f,z+1.3f,.85f);}
            Tint(Prop("Ruins_Wall_Broken",-8.7f,45,2.1f),wet);Prop("Nature_DeadTree_1",17,35,1.8f);Prop("Nature_Rock_Medium_1",-8.7f,35,1.5f);Prop("Fantasy_Barrel",16.5f,32,.85f,40);Prop("Graveyard_debris-wood",-8.5f,40,1.3f);Prop("KayKit_floor_tile_big_grate",16.7f,48,1.2f);Prop("Nature_Grass_Wispy_Short",-8.3f,29,1);Motes(16,34,true);Motes(-8,44,true);
            Room("LeverChamber_Maintenance");Prop("Fantasy_Workbench",17,56,1.4f,90);Prop("Fantasy_Chain_Coil",17,58,.55f);Prop("KayKit_floor_tile_big_grate",7.1f,63,1);Prop("Nature_Fern_1",7,57,.7f);Prop("Fantasy_Barrel",7,65,.65f);Motes(17,62,true);
            Room("Drainage_Seepage");Prop("Nature_Grass_Wispy_Short",13.3f,72,.55f);Prop("Nature_Fern_1",10.7f,76,.6f);Prop("KayKit_floor_tile_big_grate",13.3f,78,.7f);Motes(13,74,true);
        }
        private static void Archive()
        {
            Room("Entrance_CatalogueDesk");Desk(-4.3f,7);Prop("Fantasy_BookStand",4.6f,7,1);Motes(-3,7);
            Room("Records_ShelvedHistories");foreach(float z in new[]{14f,20f}){Prop("Fantasy_Bookcase_2",9,z,1.5f,90);Candle(8.5f,z+1.2f);}
            Prop("Fantasy_Bookcase_2",-5,18,1.6f,270);Prop("Fantasy_Book_Stack_1",-4.8f,21,.6f);Prop("Fantasy_Scroll_1",8.5f,28,.5f);Motes(8,19);
            Room("ReadingRoom_InterruptedStudy");Desk(12,34);Desk(12,40);Prop("Fantasy_Bookcase_2",-8.8f,44,1.8f);Prop("Graveyard_bench-damaged",-8.8f,40,1.6f,90);Prop("Graveyard_debris-wood",12,46,1.3f);Prop("Fantasy_Book_Stack_1",12,47,.65f);Prop("Fantasy_Scroll_1",11.5f,45,.5f);Motes(11,38);
            Room("Names_MemorialStacks");foreach(float z in new[]{53f,59f,66f}){Prop("Fantasy_Bookcase_2",9,z,1.6f,90);Candle(8.8f,z+1.4f);}
            Prop("Fantasy_BookStand",-5,59,1);Prop("Fantasy_Book_Stack_1",-5,61,.5f);Motes(8.5f,57);
            Room("SealedArchive_RitualStudy");Prop("Fantasy_Bookcase_2",-4.7f,80,1.5f);Prop("Fantasy_Bookcase_2",4.7f,80,1.5f);Crystal(-4.8f,73,.45f);Candle(4.8f,73);Motes(0,80);
            Room("Exit_LastScribe");Prop("Fantasy_Book_Stack_1",1.3f,86,.55f);Candle(-1.3f,89);Prop("Fantasy_Scroll_1",1.3f,91,.4f);
        }
        private static void Sanctum()
        {
            Room("Entrance_VotiveChapel");var altar=Prop("Graveyard_altar-stone",4.7f,5,1.5f,90);Candle(4.4f,7);Prop("Graveyard_detail-chalice",4.7f,5,.28f,0,BoundsOf(altar).max.y);Prop("Graveyard_bench-damaged",-4.8f,5,1.5f,90);Prop("Ruins_Statue_Stag",4.8f,8,1.1f);Motes(4,6);
            Room("Approach_BrokenOath");Prop("Ruins_Column_Round_Short",5,17,.9f);Prop("Fantasy_Banner_1",5.5f,12,.9f,90,1.2f);Prop("Fantasy_WeaponStand",-5,18,1.1f,270);Rubble(-5,9);Candle(5,19);
            Room("Arena_PerimeterOfWitnesses");
            foreach(float z in new[]{26f,32f,39f})
            {Prop("Ruins_Column_Round",10.8f,z,1.1f);Prop("Ruins_Statue_Stag",12.3f,z,1.2f,270);Prop("Ruins_Column_Round_Short",-10.8f,z,1.1f);Candle(-10.8f,z+1);}
            Prop("Ruins_Wall_Broken",12,36,2.4f,90);Prop("Ruins_Arch_Gothic",12,33,2.8f,90);Prop("Fantasy_Banner_1",10.8f,29,1,90,1.5f);Motes(10.8f,34);Motes(-10.8f,35);
            Room("Passage_SpentVigil");Candle(-1.35f,49);Candle(1.35f,51);Prop("Ruins_Skull",1.4f,48,.32f);
        }
        private static void Heart()
        {
            Room("Descent_PetrifiedRoots");Tint(Prop("Nature_DeadTree_1",4.8f,5,1.6f),wet);Crystal(-4.8f,5,.6f);Prop("Nature_Rock_Medium_1",4.8f,8,1.2f);Motes(-4,5);
            Room("Path_FracturedRitual");Crystal(5.2f,17,.65f);Prop("Graveyard_altar-stone",-5,19,1.1f,90);Prop("Ruins_Pot1_Broken",5,12,.6f);Prop("Nature_Grass_Wispy_Short",5,15,.65f);Motes(4.5f,17);
            Room("Core_OuterResonance");
            foreach(float z in new[]{26f,32f,39f}){Crystal(10.8f,z,.9f);Crystal(-10.8f,z,.65f);Tint(Prop("Ruins_Column_Round_Short",12,z+1,1.2f),wet);}
            Tint(Prop("Ruins_Wall_Broken",12,36,2.5f,90),wet);Prop("Nature_DeadTree_1",12,29,2);Motes(10.8f,35);Motes(-10.8f,29);
            Room("Choice_TwoSilentWitnesses");Crystal(5.1f,46,.5f);Crystal(-5.1f,46,.5f);Prop("Ruins_Column_Round_Short",5.2f,54,.8f);Prop("Ruins_Column_Round_Short",-5.2f,54,.8f);Motes(4.8f,54);
        }
    }
}

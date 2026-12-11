using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheHollowBelow.Enemies;
using TheHollowBelow.Stage;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static partial class VisualPolish19
    {
        public const string Art="Assets/_Project/Art/VisualPolish19",Evidence="Docs/Evidence/Phase19";
        const string Props="Assets/_Project/Prefabs/Dungeon/LivingDungeon/";
        static Material iron,stone,bronze,cyan,violet,warning,rune,sparks;
        static readonly List<string> changes=new List<string>();
        static void Set(Object target,string field,Object value){var so=new SerializedObject(target);so.FindProperty(field).objectReferenceValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
        static T Get<T>(Object target,string field) where T:Object=>new SerializedObject(target).FindProperty(field).objectReferenceValue as T;
        static Material Lit(string name,Color color,float metal=0)
        {
            var p=Art+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(p);if(m!=null)return m;
            m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.name=name;m.SetColor("_BaseColor",color);m.SetFloat("_Metallic",metal);m.SetFloat("_Smoothness",.28f);m.enableInstancing=true;AssetDatabase.CreateAsset(m,p);return m;
        }
        static Material Effect(string name,string texture,Color color)
        {
            var p=Art+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(p);if(m!=null)return m;
            m=new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));m.name=name;
            m.SetFloat("_Surface",1);m.SetFloat("_Blend",0);m.SetFloat("_SrcBlend",5);m.SetFloat("_DstBlend",10);m.SetFloat("_ZWrite",0);m.SetFloat("_Cull",0);m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");m.renderQueue=3000;
            m.SetColor("_BaseColor",color);if(texture!=null)m.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Art+"/"+texture+".png"));AssetDatabase.CreateAsset(m,p);return m;
        }
        static void Import()
        {
            Directory.CreateDirectory(Art);
            const string source="D:/THEHOLLOWenvironment/kenney_particle-pack/";
            foreach(string name in new[]{"magic_01","circle_03","spark_05","slash_02","smoke_01"})
            {string p=Art+"/"+name+".png";if(!File.Exists(p))File.Copy(source+"PNG (Transparent)/"+name+".png",p);}
            if(!File.Exists(Art+"/KENNEY-PARTICLE-LICENSE.txt"))File.Copy(source+"License.txt",Art+"/KENNEY-PARTICLE-LICENSE.txt");
            AssetDatabase.Refresh();
            foreach(string name in new[]{"magic_01","circle_03","spark_05","slash_02","smoke_01"})
            {
                var t=(TextureImporter)AssetImporter.GetAtPath(Art+"/"+name+".png");t.alphaIsTransparency=true;t.wrapMode=TextureWrapMode.Clamp;t.mipmapEnabled=true;t.maxTextureSize=256;t.SaveAndReimport();
            }
            iron=Lit("ForgedIron",new Color(.16f,.19f,.21f),.65f);stone=Lit("CarvedStone",new Color(.4f,.39f,.35f));bronze=Lit("AgedBronze",new Color(.43f,.29f,.13f),.6f);
            cyan=Effect("MemorySigil","magic_01",new Color(.28f,.69f,.78f,.48f));violet=Effect("HollowSigil","magic_01",new Color(.58f,.36f,.85f,.5f));
            warning=Effect("StrikeRibbon",null,Color.white);rune=Effect("PhaseRune","magic_01",Color.white);sparks=Effect("StrikeSparks","spark_05",Color.white);
        }
        static GameObject Part(Transform parent,string name,Vector3 position,Vector3 size,Material material,PrimitiveType type=PrimitiveType.Cube)
        {
            var obj=GameObject.CreatePrimitive(type);obj.name=name;obj.transform.SetParent(parent,false);obj.transform.localPosition=position;obj.transform.localScale=size;Object.DestroyImmediate(obj.GetComponent<Collider>());
            var r=obj.GetComponent<Renderer>();r.sharedMaterial=material;r.shadowCastingMode=ShadowCastingMode.Off;return obj;
        }
        static GameObject Prop(Transform parent,string id,Vector3 position,float width,float height=0,float yaw=0)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Props+id+".prefab");if(prefab==null)throw new Exception("Missing supplied asset "+id);
            var obj=(GameObject)PrefabUtility.InstantiatePrefab(prefab);obj.transform.SetParent(parent,false);obj.transform.localPosition=position;obj.transform.localRotation=Quaternion.Euler(0,yaw,0);
            var b=LivingDungeonSetup.BoundsOf(obj);float scale=width/Mathf.Max(b.size.x,b.size.z);obj.transform.localScale=Vector3.one*scale;
            b=LivingDungeonSetup.BoundsOf(obj);if(height>0)obj.transform.localScale=new Vector3(scale,scale*height/b.size.y,scale);
            return obj;
        }
        static void Gate(StageGate gate)
        {
            if(gate.transform.Find("GateCraft19")!=null)return;
            var old=Get<Transform>(gate,"visual");var barrier=Get<Collider>(gate,"barrier");var box=barrier as BoxCollider;
            if(old==null||box==null)throw new Exception("Gate geometry unavailable "+gate.name);
            foreach(var r in old.GetComponentsInChildren<Renderer>(true)){r.enabled=false;PrefabUtility.RecordPrefabInstancePropertyModifications(r);}
            float width=box.size.x,height=box.size.y;var root=new GameObject("GateCraft19").transform;root.SetParent(gate.transform,false);root.localPosition=new Vector3(box.center.x,box.center.y-height*.5f,box.center.z);
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*width*.5f;
                Prop(root,"Ruins_Column_Round",new Vector3(x+side*.25f,0,0),.65f,height+.35f);
                var hinge=new GameObject(side<0?"LeftHinge":"RightHinge").transform;hinge.SetParent(root,false);hinge.localPosition=new Vector3(x,0,0);
                float leaf=width*.5f;
                // Riveted iron frame, pointed bars and diagonal braces; no collider in presentation.
                for(int j=0;j<3;j++)Part(hinge,"ForgedRail",new Vector3(-side*leaf*.5f,.22f+j*(height-.5f)*.5f,0),new Vector3(leaf,.1f,.14f),iron);
                int bars=Mathf.Clamp(Mathf.CeilToInt(leaf/.38f),4,18);
                for(int j=0;j<=bars;j++)
                {
                    float bx=-side*leaf*j/bars;float h=height-.22f-.18f*Mathf.Abs(j/(float)bars-.5f);
                    Part(hinge,"IronSpindle",new Vector3(bx,h*.5f,0),new Vector3(.055f,h,.07f),iron);
                    var cap=Part(hinge,"SpearFinial",new Vector3(bx,h,0),new Vector3(.105f,.105f,.07f),bronze);cap.transform.localRotation=Quaternion.Euler(0,0,45);
                }
                for(int j=0;j<2;j++)Part(hinge,"HingeCollar",new Vector3(0,.45f+j*(height-1),0),new Vector3(.2f,.2f,.2f),bronze,PrimitiveType.Cylinder);
                Part(hinge,"LockBoss",new Vector3(-side*(leaf-.12f),height*.48f,-.1f),new Vector3(.22f,.32f,.1f),bronze);
                Set(gate,side<0?"leftLeaf":"rightLeaf",hinge);
            }
            changes.Add("gate\t"+gate.gameObject.scene.path+"\t"+gate.name+"\thinged leaves, grounded supports\t"+width+"x"+height);
        }
        static void Sigil(Renderer old,Material material)
        {
            var parent=old.transform;var obj=new GameObject("InlaidSigil19",typeof(MeshFilter),typeof(MeshRenderer));obj.transform.SetParent(parent,false);
            // Undo primitive scaling so glyphs have useful world proportions rather than bar aspect ratio.
            var scale=parent.lossyScale;obj.transform.localScale=new Vector3(1/Mathf.Max(.001f,Mathf.Abs(scale.x)),1/Mathf.Max(.001f,Mathf.Abs(scale.y)),1/Mathf.Max(.001f,Mathf.Abs(scale.z)));
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(Art+"/SigilPlane.asset");
            if(mesh==null){mesh=new Mesh{name="Inlaid rune plane"};mesh.vertices=new[]{new Vector3(-.65f,0,-.65f),new Vector3(-.65f,0,.65f),new Vector3(.65f,0,.65f),new Vector3(.65f,0,-.65f)};mesh.uv=new[]{Vector2.zero,Vector2.up,Vector2.one,Vector2.right};mesh.triangles=new[]{0,1,2,0,2,3};mesh.RecalculateNormals();AssetDatabase.CreateAsset(mesh,Art+"/SigilPlane.asset");}
            obj.GetComponent<MeshFilter>().sharedMesh=mesh;var r=obj.GetComponent<MeshRenderer>();r.sharedMaterial=material;r.shadowCastingMode=ShadowCastingMode.Off;old.enabled=false;PrefabUtility.RecordPrefabInstancePropertyModifications(old);
        }
        public static void Install()
        {
            try
            {
                Import();
                // All existing stage/region variants share the same presentation contract.
                foreach(string path in AssetDatabase.FindAssets("t:Scene",new[]{"Assets/_Project/Scenes","Assets/_Project/World14B","Assets/_Project/World14C","Assets/_Project/World14D","Assets/_Project/World14E"}).Select(AssetDatabase.GUIDToAssetPath))
                {
                    var scene=EditorSceneManager.OpenScene(path);var roots=scene.GetRootGameObjects();
                    var gates=roots.SelectMany(r=>r.GetComponentsInChildren<StageGate>(true)).ToArray();var bosses=roots.SelectMany(r=>r.GetComponentsInChildren<LastWarden>(true)).ToArray();
                    if(gates.Length==0&&bosses.Length==0)continue;
                    foreach(var gate in gates)Gate(gate);
                    foreach(var boss in bosses)
                    {
                        var legacy=Get<GameObject>(boss,"lastStandRune");if(legacy!=null)foreach(var r in legacy.GetComponentsInChildren<Renderer>(true))r.enabled=false;
                        var fx=boss.GetComponent<BossSkillPresentation>()??boss.gameObject.AddComponent<BossSkillPresentation>();fx.warningMaterial=warning;fx.runeMaterial=rune;fx.sparkMaterial=sparks;fx.accent=boss.name.Contains("Unremembered")?new Color(.6f,.35f,.95f):new Color(.95f,.68f,.3f);
                        changes.Add("boss\t"+path+"\t"+boss.name+"\tground arcs, impact crescent, particles, phase sigil");
                    }
                    var renderers=roots.SelectMany(r=>r.GetComponentsInChildren<MeshRenderer>(true)).ToArray();
                    foreach(var r in renderers)
                    {
                        if(r.transform.Find("InlaidSigil19")!=null)continue;
                        if(r.name=="ArenaBoundaryRune"){r.enabled=false;continue;}
                        if(r.name=="ColdSealRune"||r.name=="BrokenNameRune"||r.name=="MemoryRune"||r.name=="ChoiceRune"||r.name=="CheckpointRune")Sigil(r,path.Contains("Heart")?violet:cyan);
                    }
                    // Replace visible box arch geometry, retaining the authored collision and prefab identity.
                    foreach(var t in roots.SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).Where(t=>t.name.StartsWith("StoneArchway")&&t.Find("CarvedArch19")==null).ToArray())
                    {
                        var rs=t.GetComponentsInChildren<MeshRenderer>();if(rs.Length==0)continue;var b=LivingDungeonSetup.BoundsOf(t.gameObject);
                        var arch=Prop(t,"Ruins_Arch_Gothic",Vector3.zero,Mathf.Max(b.size.x,b.size.z),b.size.y);arch.name="CarvedArch19";
                        var a=LivingDungeonSetup.BoundsOf(arch);arch.transform.position+=new Vector3(b.center.x-a.center.x,b.min.y-a.min.y,b.center.z-a.center.z);
                        foreach(var r in rs){r.enabled=false;PrefabUtility.RecordPrefabInstancePropertyModifications(r);}
                    }
                    Dress(roots,path);
                    EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
                }
                AssetDatabase.SaveAssets();File.WriteAllLines(Evidence+"/visual-install.tsv",changes);Debug.Log("HOLLOW_19_VISUAL_INSTALL_OK");EditorApplication.Exit(0);
            }
            catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
        }
        static void Dress(GameObject[] roots,string path)
        {
            var existing=roots.SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).FirstOrDefault(t=>t.name=="LivingDungeon12C4");
            if(existing==null||existing.Find("ArtDirection19")!=null)return;
            var root=new GameObject("ArtDirection19").transform;root.SetParent(existing,false);
            bool wet=path.Contains("Drowned"),archive=path.Contains("Archive"),sanctum=path.Contains("Sanctum"),heart=path.Contains("Heart");
            // Dressing is constrained to existing perimeter furniture anchors; no path colliders are added.
            foreach(Transform room in existing.Cast<Transform>().Where(t=>t!=root).ToArray())
            {
                var anchors=room.Cast<Transform>().Where(t=>t.name.Contains("Column")||t.name.Contains("Bookcase")||t.name.Contains("obelisk")||t.name.Contains("WeaponStand")).Take(3).ToArray();
                foreach(var anchor in anchors)
                {
                    var local=existing.InverseTransformPoint(anchor.position);float side=local.x<0?-1:1;
                    if(wet){Prop(root,"Nature_Fern_1",local+new Vector3(side*.35f,0,.55f),.6f);Prop(root,"Nature_Rock_Medium_1",local+new Vector3(0,0,-.6f),.45f);}
                    else if(archive){Prop(root,"Fantasy_Book_Stack_1",local+new Vector3(-side*.25f,0,.65f),.38f);Prop(root,"Fantasy_Scroll_1",local+new Vector3(-side*.35f,0,-.5f),.3f,0,35);}
                    else if(heart){Prop(root,"Nature_Rock_Medium_1",local+new Vector3(side*.2f,0,.6f),.7f);}
                    else {Prop(root,"Ruins_Pot1_Broken",local+new Vector3(side*.2f,0,.65f),.45f);Prop(root,"Fantasy_Chain_Coil",local+new Vector3(0,0,-.55f),.32f);}
                }
            }
            if(sanctum||heart)
            {
                // Perimeter landmarks flank the arena; central combat footprint remains open.
                foreach(int side in new[]{-1,1})
                {
                    Prop(root,heart?"Graveyard_pillar-obelisk":"Ruins_Statue_Stag",new Vector3(side*10.8f,.035f,24),heart?.85f:1.1f,heart?2.4f:2.1f,side<0?90:270);
                    Prop(root,"Graveyard_altar-stone",new Vector3(side*10.8f,.035f,36),1.2f,0,90);
                }
            }
            changes.Add("region\t"+path+"\t"+root.childCount+" supplied perimeter props; ground sigils and Gothic portals");
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheHollowBelow.Player;
using UnityEditor;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    public static class WeaponVisualPolishSetup
    {
        public const string Root="Assets/_Project/Art/Weapons/ProceduralPolish";
        [MenuItem("Tools/The Hollow Below/Weapon Styles/Configure Visual Polish")]
        public static void Run()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Edit Mode required");
            var player=PrefabUtility.LoadPrefabContents(EthanVisualSetup.PrefabPath);
            try
            {
                if(player.GetComponent<WeaponVisualPolish>()!=null)return;
                Directory.CreateDirectory(Root);AssetDatabase.Refresh();
                var steel=Material("WeatheredSteel",new Color(.54f,.62f,.69f),.65f,.42f);
                var iron=Material("DarkIron",new Color(.17f,.22f,.27f),.55f,.25f);
                var leather=Material("WarmLeather",new Color(.24f,.105f,.055f),0,.22f);
                var trim=Material("MutedBrass",new Color(.48f,.32f,.13f),.6f,.35f);
                var materials=new[]{steel,iron,leather,trim};
                var meshes=new[]{Build("Sword",0),Build("Greatsword",1),Build("BattleAxe",2)};
                var q=player.GetComponent<QuaterniusPresentation>();
                var anchors=new[]{player.transform.Find("VisualRoot/Body/RightArm/WeaponAnchor"),q.sword};
                foreach(var anchor in anchors)
                {
                    for(int s=0;s<3;s++)
                    {
                        var go=new GameObject("Polished"+((Combat.WeaponStyle)s));go.transform.SetParent(anchor,false);
                        go.AddComponent<MeshFilter>().sharedMesh=meshes[s];go.AddComponent<MeshRenderer>().sharedMaterials=materials;go.SetActive(s==0);
                    }
                }
                var presentation=player.AddComponent<WeaponVisualPolish>();presentation.anchors=anchors;
                var effect=AssetDatabase.LoadAssetAtPath<Material>(Root+"/SwingRibbon.mat");
                if(effect==null)
                {
                    effect=new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));effect.SetColor("_BaseColor",Color.white);
                    effect.SetFloat("_Surface",1);effect.SetFloat("_Blend",0);effect.SetFloat("_SrcBlend",5);effect.SetFloat("_DstBlend",10);effect.SetFloat("_ZWrite",0);
                    effect.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");effect.renderQueue=3000;AssetDatabase.CreateAsset(effect,Root+"/SwingRibbon.mat");
                }
                presentation.effectMaterial=effect;
                var bones=q.model.GetComponentsInChildren<Transform>(true).ToDictionary(t=>t.name);
                var polish=player.AddComponent<HumanoidPolish>();
                polish.leftElbow=bones["lowerarm_l"];polish.rightElbow=bones["lowerarm_r"];
                polish.leftKnee=bones["calf_l"];polish.rightKnee=bones["calf_r"];
                polish.leftHand=bones["hand_l"];polish.rightHand=bones["hand_r"];polish.chest=bones["spine_03"];
                foreach(var renderer in q.model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    var source=renderer.sharedMaterials;var copies=new Material[source.Length];
                    for(int i=0;i<source.Length;i++)
                    {
                        string path=Root+"/Ethan_"+source[i].name+".mat";var copy=AssetDatabase.LoadAssetAtPath<Material>(path);
                        if(copy==null)
                        {
                            copy=new Material(source[i]);
                            if(source[i].name=="Ranger")copy.SetColor("_BaseColor",new Color(.82f,.81f,.77f));
                            if(source[i].name=="Hair")copy.SetColor("_BaseColor",new Color(.48f,.34f,.24f));
                            copy.SetFloat("_Smoothness",.24f);AssetDatabase.CreateAsset(copy,path);
                        }
                        copies[i]=copy;
                    }
                    renderer.sharedMaterials=copies;
                }
                string guid=AssetDatabase.AssetPathToGUID(EthanVisualSetup.PrefabPath);
                PrefabUtility.SaveAsPrefabAsset(player,EthanVisualSetup.PrefabPath);AssetDatabase.SaveAssets();
                if(guid!=AssetDatabase.AssetPathToGUID(EthanVisualSetup.PrefabPath))throw new InvalidOperationException("Prefab GUID changed");
                Debug.Log("WEAPON_VISUAL_POLISH_SETUP: procedural meshes, local materials, bind-relative bones; existing assets retained");
            }
            finally{PrefabUtility.UnloadPrefabContents(player);}
        }
        private static Material Material(string name,Color color,float metallic,float smoothness)
        {
            var path=Root+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m!=null)return m;
            m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.SetColor("_BaseColor",color);m.SetFloat("_Metallic",metallic);m.SetFloat("_Smoothness",smoothness);
            AssetDatabase.CreateAsset(m,path);return m;
        }
        private sealed class Geometry
        {
            public readonly List<Vector3> vertices=new List<Vector3>();
            public readonly List<int>[] indices={new List<int>(),new List<int>(),new List<int>(),new List<int>()};
            public void Triangle(Vector3 a,Vector3 b,Vector3 c,int material)
            {int first=vertices.Count;vertices.Add(a);vertices.Add(b);vertices.Add(c);indices[material].Add(first);indices[material].Add(first+1);indices[material].Add(first+2);}
            public void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int m){Triangle(a,b,c,m);Triangle(a,c,d,m);}
            // Octagonal sections give a real bevel silhouette; one shared mesh, no primitive colliders.
            public void Bar(Vector3 center,float width,float depth,float length,int m)
            {
                var ring=new[]{new Vector2(-.35f,-.5f),new Vector2(.35f,-.5f),new Vector2(.5f,-.35f),new Vector2(.5f,.35f),new Vector2(.35f,.5f),new Vector2(-.35f,.5f),new Vector2(-.5f,.35f),new Vector2(-.5f,-.35f)};
                for(int i=0;i<8;i++)
                {
                    Vector3 a=center+new Vector3(ring[i].x*width,ring[i].y*depth,-length*.5f),b=center+new Vector3(ring[(i+1)%8].x*width,ring[(i+1)%8].y*depth,-length*.5f);
                    Vector3 c=b+Vector3.forward*length,d=a+Vector3.forward*length;
                    Quad(a,b,c,d,m);Triangle(center-Vector3.forward*length*.5f,b,a,m);Triangle(center+Vector3.forward*length*.5f,d,c,m);
                }
            }
            public void Blade(float start,float end,float width)
            {
                Vector3[] bottom={new Vector3(-width,0,start),new Vector3(0,-.032f,start),new Vector3(width,0,start),new Vector3(0,.032f,start)};
                Vector3[] top={new Vector3(-width*.7f,0,end-.18f),new Vector3(0,-.022f,end-.18f),new Vector3(width*.7f,0,end-.18f),new Vector3(0,.022f,end-.18f)};
                for(int i=0;i<4;i++){Quad(bottom[i],bottom[(i+1)%4],top[(i+1)%4],top[i],0);Triangle(top[i],top[(i+1)%4],new Vector3(0,0,end),0);}
            }
            public void Axe()
            {
                // Convex swept head with inset faces and beveled perimeter.
                Vector2[] outline={new Vector2(-.10f,.72f),new Vector2(.34f,.60f),new Vector2(.46f,.77f),new Vector2(.46f,1.02f),new Vector2(.28f,1.10f),new Vector2(-.10f,.94f)};
                Vector2 center=new Vector2(.18f,.86f);
                for(int side=-1;side<=1;side+=2)for(int i=0;i<outline.Length;i++)
                {
                    Vector2 p=outline[i],n=outline[(i+1)%outline.Length],ip=Vector2.Lerp(p,center,.16f),inn=Vector2.Lerp(n,center,.16f);
                    Vector3 a=new Vector3(p.x,0,p.y),b=new Vector3(n.x,0,n.y),c=new Vector3(inn.x,side*.055f,inn.y),d=new Vector3(ip.x,side*.055f,ip.y),mid=new Vector3(center.x,side*.055f,center.y);
                    if(side>0){Quad(a,d,c,b,0);Triangle(d,mid,c,1);}else{Quad(a,b,c,d,0);Triangle(d,c,mid,1);}
                }
            }
        }
        public static void RebuildMeshes(){Build("Sword",0,true);Build("Greatsword",1,true);Build("BattleAxe",2,true);AssetDatabase.SaveAssets();}
        private static Mesh Build(string name,int style,bool force=false)
        {
            string path=Root+"/"+name+".asset";var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(mesh!=null && !force)return mesh;
            var g=new Geometry();float gripLength=style==1?.38f:.22f;
            g.Bar(new Vector3(0,0,-.03f),.034f,.032f,gripLength,2);
            for(int i=0;i<(style==1?7:4);i++)g.Bar(new Vector3(0,0,-gripLength*.5f+i*.05f),.039f,.037f,.012f,1);
            g.Bar(new Vector3(0,0,-gripLength*.5f-.04f),.052f,.048f,.05f,3);
            if(style==2){g.Bar(new Vector3(0,0,.46f),.06f,.055f,1.03f,2);g.Axe();g.Bar(new Vector3(0,0,.87f),.12f,.11f,.19f,3);}
            else
            {
                float guard=style==1?.20f:.12f;
                g.Bar(new Vector3(0,0,guard),style==1?.36f:.24f,.045f,.04f,1);
                g.Bar(new Vector3(0,0,guard+.012f),.055f,.05f,.06f,3);
                g.Blade(guard+.05f,style==1?1.38f:1.02f,style==1?.09f:.06f);
                // Narrow inset steel detail and restrained brass makers' mark; no emissive bloom.
                g.Bar(new Vector3(0,-.034f,guard+.25f),.015f,.008f,.20f,1);
                g.Bar(new Vector3(0,.034f,guard+.16f),.027f,.008f,.045f,3);
            }
            bool fresh=mesh==null;if(fresh)mesh=new Mesh{name="Procedural_"+name};else mesh.Clear();mesh.SetVertices(g.vertices);mesh.subMeshCount=4;
            for(int i=0;i<4;i++)mesh.SetTriangles(g.indices[i],i);mesh.RecalculateNormals();mesh.RecalculateBounds();if(fresh)AssetDatabase.CreateAsset(mesh,path);else EditorUtility.SetDirty(mesh);
            Debug.Log("POLISH_MESH "+name+" vertices="+mesh.vertexCount+" triangles="+g.indices.Sum(i=>i.Count/3));return mesh;
        }
    }
}

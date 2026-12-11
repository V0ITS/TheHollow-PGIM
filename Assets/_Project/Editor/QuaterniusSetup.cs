using System;
using System.Linq;
using System.IO;
using TheHollowBelow.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    public static class QuaterniusSetup
    {
        public const string Root = "Assets/_Project/Art/Characters/Ethan/Quaternius";
        public static void Run()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Edit Mode required");
            var player=PrefabUtility.LoadPrefabContents(EthanVisualSetup.PrefabPath);
            string guid=AssetDatabase.AssetPathToGUID(EthanVisualSetup.PrefabPath);
            try
            {
                if(player.GetComponent<QuaterniusPresentation>()!=null)return;
                var visual=player.transform.Find("VisualRoot");
                var model=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/MaleRanger.fbx"),visual);
                model.name="QuaterniusEthan"; model.transform.localPosition=Vector3.zero; model.transform.localRotation=Quaternion.identity;
                var skeleton=model.GetComponentsInChildren<Transform>().ToDictionary(t=>t.name);
                var animator=model.GetComponent<Animator>();
                if(animator.avatar==null || !animator.avatar.isValid || !animator.avatar.isHuman)throw new InvalidOperationException("Invalid Ranger humanoid");
                animator.applyRootMotion=false; animator.enabled=false;
                foreach(var r in model.GetComponentsInChildren<SkinnedMeshRenderer>())
                {
                    if(r.name.Contains("Hood") || r.name.Contains("Pauldron"))r.gameObject.SetActive(false);
                    r.sharedMaterials=r.sharedMaterials.Select(m=>Material(m.name)).ToArray();
                }
                foreach(string source in new[]{"BaseMale","Hair"})
                {
                    var obj=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/"+source+".fbx"));
                    foreach(var r in obj.GetComponentsInChildren<SkinnedMeshRenderer>())
                    {
                        Mesh mesh=r.sharedMesh;
                        if(r.name=="SuperHero_Male")
                        {
                            string path=Root+"/HeadNeckOnly.asset"; mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
                            if(mesh==null)
                            {
                                mesh=UnityEngine.Object.Instantiate(r.sharedMesh); mesh.name="EthanHeadOnly";
                                var verts=mesh.vertices; var tris=mesh.triangles; var skin=mesh.boneWeights;
                                Func<int,bool> headVertex=i=>
                                {
                                    var w=skin[i]; int[] ids={w.boneIndex0,w.boneIndex1,w.boneIndex2,w.boneIndex3}; float[] ws={w.weight0,w.weight1,w.weight2,w.weight3};
                                    for(int j=0;j<4;j++)if(ws[j]>.001f && r.bones[ids[j]].name!="Head" && r.bones[ids[j]].name!="neck_01")return false;
                                    return r.transform.TransformPoint(verts[i]).y>1.49f;
                                };
                                var keep=new System.Collections.Generic.List<int>();
                                for(int i=0;i<tris.Length;i+=3)
                                    if(headVertex(tris[i]) && headVertex(tris[i+1]) && headVertex(tris[i+2]))
                                    {keep.Add(tris[i]);keep.Add(tris[i+1]);keep.Add(tris[i+2]);}
                                if(keep.Count<300)throw new InvalidOperationException("Head extraction empty");
                                mesh.triangles=keep.ToArray(); mesh.RecalculateBounds(); AssetDatabase.CreateAsset(mesh,path);
                            }
                        }
                        var copy=new GameObject(r.name).AddComponent<SkinnedMeshRenderer>(); copy.transform.SetParent(model.transform,false);
                        copy.transform.localPosition=r.transform.position; copy.transform.localRotation=r.transform.rotation; copy.transform.localScale=r.transform.lossyScale;
                        copy.sharedMesh=mesh;
                        copy.bones=r.bones.Select(b=>skeleton[b.name]).ToArray(); copy.rootBone=skeleton[r.rootBone.name];
                        // Only retained head vertices may use base bones whose bind transforms match the outfit.
                        var weights=mesh.boneWeights;
                        foreach(int i in mesh.triangles.Distinct())
                        {
                            var w=weights[i]; int[] indices={w.boneIndex0,w.boneIndex1,w.boneIndex2,w.boneIndex3}; float[] values={w.weight0,w.weight1,w.weight2,w.weight3};
                            for(int j=0;j<4;j++)if(values[j]>.001f && (Vector3.Distance(r.bones[indices[j]].position,copy.bones[indices[j]].position)>.002f || Quaternion.Angle(r.bones[indices[j]].rotation,copy.bones[indices[j]].rotation)>.2f))
                                throw new InvalidOperationException("Incompatible retained head bind: "+r.name+" "+r.bones[indices[j]].name);
                        }
                        copy.sharedMaterials=r.sharedMaterials.Select(m=>Material(m.name)).ToArray(); copy.localBounds=new Bounds(Vector3.up*.9f,new Vector3(2,2,2));
                    }
                    UnityEngine.Object.DestroyImmediate(obj);
                }
                model.transform.localRotation=Quaternion.Euler(0,180,0);
                var adapter=player.AddComponent<QuaterniusPresentation>(); adapter.model=model.transform;
                adapter.bones=new[]{skeleton["upperarm_l"],skeleton["upperarm_r"],skeleton["thigh_l"],skeleton["thigh_r"]};
                adapter.bones[0].rotation=Quaternion.AngleAxis(80,Vector3.forward)*adapter.bones[0].rotation;
                adapter.bones[1].rotation=Quaternion.AngleAxis(-80,Vector3.forward)*adapter.bones[1].rotation;
                adapter.rest=adapter.bones.Select(b=>b.rotation).ToArray();
                var sword=UnityEngine.Object.Instantiate(visual.Find("Body/RightArm/WeaponAnchor").gameObject,skeleton["hand_r"]);
                sword.name="QuaterniusWeaponAnchor"; sword.transform.position=skeleton["hand_r"].position+Vector3.down*.055f;
                sword.transform.rotation=Quaternion.LookRotation(Vector3.down,Vector3.forward); adapter.sword=sword.transform;
                PrefabUtility.SaveAsPrefabAsset(player,EthanVisualSetup.PrefabPath);
                if(guid!=AssetDatabase.AssetPathToGUID(EthanVisualSetup.PrefabPath))throw new InvalidOperationException("Prefab GUID changed");
                AssetDatabase.SaveAssets(); Debug.Log("HOLLOW_QUATERNIUS_SETUP_OK");
            }
            finally {PrefabUtility.UnloadPrefabContents(player);}
        }
        private static Material Material(string name)
        {
            string texture=name.Contains("Superhero")?"Skin":name.Contains("Regular")?"Hands":name.Contains("Eyes")?"Eyes":name.Contains("Hair")?"Hair":"Ranger";
            string path=Root+"/"+texture+".mat"; var mat=AssetDatabase.LoadAssetAtPath<Material>(path); if(mat!=null)return mat;
            var importer=(TextureImporter)AssetImporter.GetAtPath(Root+"/"+texture+".png"); importer.maxTextureSize=1024; importer.mipmapEnabled=true; importer.SaveAndReimport();
            mat=new Material(Shader.Find("Universal Render Pipeline/Lit")); mat.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"/"+texture+".png"));
            mat.SetFloat("_Smoothness",.18f); mat.SetColor("_BaseColor",texture=="Ranger"?new Color(.42f,.4f,.37f):texture=="Hair"?new Color(.25f,.18f,.14f):Color.white);
            AssetDatabase.CreateAsset(mat,path);return mat;
        }
        public static void Integrate() { Run(); EditorApplication.Exit(0); }
        public static void Audit()
        {
            foreach (string name in new[] { "BaseMale", "MaleRanger", "Hair" })
            {
                string path = Root + "/" + name + ".fbx";
                var importer = (ModelImporter)AssetImporter.GetAtPath(path);
                importer.isReadable = true;
                importer.animationType = name == "Hair" ? ModelImporterAnimationType.Generic : ModelImporterAnimationType.Human;
                importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                importer.SaveAndReimport();
                var obj = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path));
                var animator = obj.GetComponent<Animator>();
                Debug.Log("QUATERNIUS_AUDIT " + name + " avatar=" + (animator != null && animator.avatar != null && animator.avatar.isValid && animator.avatar.isHuman));
                foreach(var r in obj.GetComponentsInChildren<SkinnedMeshRenderer>())
                    Debug.Log("QUATERNIUS_MESH " + r.name + " vertices=" + r.sharedMesh.vertexCount + " bounds=" + r.bounds + " materials=" + string.Join(",",r.sharedMaterials.Select(m=>m.name)));
                foreach (var t in obj.GetComponentsInChildren<Transform>())
                    if(new[]{"Head","neck_01","hand_r","upperarm_r","pelvis"}.Contains(t.name)) Debug.Log("QUATERNIUS_BONE " + t.name + " position="+t.position+" rotation="+t.rotation.eulerAngles);
                UnityEngine.Object.DestroyImmediate(obj);
            }
            EditorApplication.Exit(0);
        }
    }
}

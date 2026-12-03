using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using TheHollowBelow.Player;

namespace TheHollowBelow.Editor
{
    public static class HumanoidAnimationSetup
    {
        public const string Root="Assets/_Project/Art/Animations/QuaterniusUAL";
        public static readonly string[] Names={"Idle_Loop","Walk_Loop","Jog_Fwd_Loop","Sword_Regular_A","Sword_Regular_B","Sword_Regular_C"};
        public static AnimationClip[] Clips()=>Names.Select((n,i)=>AssetDatabase.LoadAllAssetsAtPath(Root+"/UAL"+(i<3?"1":"2")+"_Standard.fbx").OfType<AnimationClip>().Single(c=>c.name==n)).ToArray();
        public static void Install(bool sword)
        {
            var player=PrefabUtility.LoadPrefabContents(EthanVisualSetup.PrefabPath);
            string guid=AssetDatabase.AssetPathToGUID(EthanVisualSetup.PrefabPath);
            try
            {
                var component=player.GetComponent<HumanoidAnimation>();
                if(component==null)component=player.AddComponent<HumanoidAnimation>();
                var selected=Clips();
                if(component.clips!=null && component.clips.SequenceEqual(selected) && component.swordEnabled==sword)return;
                component.clips=selected;component.swordEnabled=sword;
                PrefabUtility.SaveAsPrefabAsset(player,EthanVisualSetup.PrefabPath);
                if(guid!=AssetDatabase.AssetPathToGUID(EthanVisualSetup.PrefabPath))throw new InvalidOperationException("Prefab GUID changed");
            }
            finally{PrefabUtility.UnloadPrefabContents(player);}
        }
        public static void Import()
        {
            for(int pack=1;pack<=2;pack++)
            {
                var importer=(ModelImporter)AssetImporter.GetAtPath(Root+"/UAL"+pack+"_Standard.fbx");
                importer.animationType=ModelImporterAnimationType.Human;importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
                importer.bakeAxisConversion=true;importer.importCameras=importer.importLights=false;
                importer.materialImportMode=ModelImporterMaterialImportMode.None;
                importer.animationCompression=ModelImporterAnimationCompression.Off;
                importer.clipAnimations=importer.defaultClipAnimations.Where(c=>Names.Contains(c.name.Split('|').Last())).Select(c=>
                {
                    c.name=c.name.Split('|').Last();c.loopTime=c.name.EndsWith("Loop");c.loopPose=c.loopTime;
                    c.lockRootRotation=true;c.lockRootHeightY=true;c.lockRootPositionXZ=true;
                    c.keepOriginalOrientation=true;c.keepOriginalPositionY=true;c.keepOriginalPositionXZ=true;
                    c.events=Array.Empty<AnimationEvent>();return c;
                }).ToArray();
                importer.SaveAndReimport();
                var avatar=AssetDatabase.LoadAllAssetsAtPath(importer.assetPath).OfType<Avatar>().Single();
                if(!avatar.isValid || !avatar.isHuman)throw new InvalidOperationException("Invalid source Avatar");
            }
            foreach(var c in Clips())if(!c.humanMotion || c.events.Length!=0)throw new InvalidOperationException("Invalid clip "+c.name);
        }
        public static void Preview()
        {
            try
            {
                Import();EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                var player=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(EthanVisualSetup.PrefabPath));
                foreach(var r in player.GetComponentsInChildren<Renderer>(true))r.enabled=false;
                var rig=player.GetComponent<QuaterniusPresentation>();rig.model.localRotation=Quaternion.identity;
                // Camera.Render repeatedly in one editor frame can reuse the skinning buffer.
                // Bake each sampled pose explicitly so the contact sheet reflects the current bones.
                var skins=rig.model.GetComponentsInChildren<SkinnedMeshRenderer>();
                var baked=skins.Select(r=>new Mesh()).ToArray();
                for(int s=0;s<skins.Length;s++)
                {
                    var copy=new GameObject("SampledSkin",typeof(MeshFilter),typeof(MeshRenderer));
                    copy.transform.SetParent(skins[s].transform,false);
                    copy.GetComponent<MeshFilter>().sharedMesh=baked[s];
                    copy.GetComponent<MeshRenderer>().sharedMaterials=skins[s].sharedMaterials;
                }
                rig.sword.Find("PolishedSword").gameObject.SetActive(true);rig.sword.Find("PolishedSword").GetComponent<Renderer>().enabled=true;
                var light=new GameObject("PreviewLight",typeof(Light)).GetComponent<Light>();light.type=LightType.Directional;light.intensity=2;light.transform.rotation=Quaternion.Euler(35,-30,0);RenderSettings.ambientLight=Color.gray;
                var camera=new GameObject("PreviewCamera",typeof(Camera)).GetComponent<Camera>();camera.transform.position=new Vector3(3,2.3f,4);camera.transform.LookAt(Vector3.up*.9f);camera.orthographic=true;camera.orthographicSize=1.3f;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.15f,.17f,.2f);
                var animator=rig.model.GetComponent<Animator>();animator.enabled=true;animator.applyRootMotion=false;animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                foreach(var clip in Clips())
                {
                    var graph=PlayableGraph.Create("Preview");graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
                    var playable=AnimationClipPlayable.Create(graph,clip);playable.SetApplyFootIK(false);
                    var output=AnimationPlayableOutput.Create(graph,"Ethan",animator);output.SetSourcePlayable(playable);graph.Play();
                    var sheet=new Texture2D(320*6,400,TextureFormat.RGB24,false);var rt=new RenderTexture(320,400,24);
                    try
                    {
                        for(int i=0;i<6;i++)
                        {
                            playable.SetTime(clip.length*i/6.0);graph.Evaluate(0);
                            for(int s=0;s<skins.Length;s++)skins[s].BakeMesh(baked[s]);
                            camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;
                            sheet.ReadPixels(new Rect(0,0,320,400),i*320,0);sheet.Apply();
                            Debug.Log("HUMANOID_PREVIEW "+clip.name+" time="+(clip.length*i/6f)+" hand="+animator.GetBoneTransform(HumanBodyBones.RightHand).position+" head="+animator.GetBoneTransform(HumanBodyBones.Head).position);
                        }
                        File.WriteAllBytes("C:/Users/acer/AppData/Local/Temp/opencode/humanoid-preview-"+clip.name+".png",sheet.EncodeToPNG());
                    }
                    finally{camera.targetTexture=null;RenderTexture.active=null;graph.Destroy();UnityEngine.Object.DestroyImmediate(sheet);UnityEngine.Object.DestroyImmediate(rt);}
                }
                Debug.Log("HOLLOW_HUMANOID_PREVIEW_OK");EditorApplication.Exit(0);
            }
            catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
        }
    }
}

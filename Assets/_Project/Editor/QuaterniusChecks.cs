using System;
using System.IO;
using System.Linq;
using TheHollowBelow.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    public static class QuaterniusChecks
    {
        public static void Run()
        {
            QuaterniusSetup.Run();
            var paths=Directory.GetFiles("Assets/_Project","*",SearchOption.AllDirectories); var bytes=paths.Select(File.ReadAllBytes).ToArray();
            QuaterniusSetup.Run();
            for(int i=0;i<paths.Length;i++)if(!bytes[i].SequenceEqual(File.ReadAllBytes(paths[i])))throw new InvalidOperationException("Quaternius rerun changed "+paths[i]);
            SessionState.SetBool("Hollow.QuaterniusChecks.Run",true); AnimationChecks.Run();
        }
        public static void Verify(PlayerCombat player)
        {
            var q=player.GetComponent<QuaterniusPresentation>();
            if(q==null || !q.IsReady || q.sword.parent.name!="hand_r")throw new InvalidOperationException("QUATERNIUS_FAILED: presentation/hand");
            var animator=q.model.GetComponent<Animator>();
            if(!animator.avatar.isValid || !animator.avatar.isHuman || animator.applyRootMotion)throw new InvalidOperationException("QUATERNIUS_FAILED: humanoid/root motion");
            foreach(var r in q.model.GetComponentsInChildren<SkinnedMeshRenderer>())
                if(r.sharedMesh==null || r.bones.Any(b=>b==null) || r.sharedMaterials.Any(m=>m==null || m.shader.name!="Universal Render Pipeline/Lit"))throw new InvalidOperationException("QUATERNIUS_FAILED: mesh/bones/materials");
            q.enabled=false;
            if(q.model.gameObject.activeSelf || !player.transform.Find("VisualRoot/Body/Jacket").GetComponent<Renderer>().enabled)throw new InvalidOperationException("QUATERNIUS_FAILED: modular fallback");
            q.enabled=true; q.Apply();
            if(!q.model.gameObject.activeSelf || player.transform.Find("VisualRoot/Body/Jacket").GetComponent<Renderer>().enabled)throw new InvalidOperationException("QUATERNIUS_FAILED: duplicate body");
        }
        public static void Render()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var player=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(EthanVisualSetup.PrefabPath));
            foreach(var r in player.GetComponentsInChildren<Renderer>())r.enabled=false;
            var q=player.GetComponent<QuaterniusPresentation>();
            foreach(var r in q.model.GetComponentsInChildren<Renderer>())r.enabled=true;
            var light=new GameObject("PreviewLight",typeof(Light)).GetComponent<Light>(); light.type=LightType.Directional;light.intensity=2;light.transform.rotation=Quaternion.Euler(40,180,0);
            RenderSettings.ambientLight=Color.gray;
            var cam=new GameObject("PreviewCamera",typeof(Camera)).GetComponent<Camera>(); cam.transform.position=new Vector3(2,2.6f,4);cam.transform.LookAt(Vector3.up*.9f);cam.orthographic=true;cam.orthographicSize=1.35f;
            cam.backgroundColor=new Color(.13f,.13f,.16f); cam.clearFlags=CameraClearFlags.SolidColor;
            var rt=new RenderTexture(768,768,24);cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
            var image=new Texture2D(768,768,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,768,768),0,0);image.Apply();
            File.WriteAllBytes("C:/Users/acer/AppData/Local/Temp/opencode/quaternius-preview.png",image.EncodeToPNG());
            Debug.Log("QUATERNIUS_RENDER_CAPTURED"); EditorApplication.Exit(0);
        }
    }
}

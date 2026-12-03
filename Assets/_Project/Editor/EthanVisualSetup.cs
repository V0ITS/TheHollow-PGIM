using System;
using System.IO;
using System.Linq;
using TheHollowBelow.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    public static class EthanVisualSetup
    {
        public const string PrefabPath = "Assets/_Project/Prefabs/Player/Ethan.prefab";
        private const string Materials = "Assets/_Project/Materials/EthanVisual";
        [MenuItem("Tools/The Hollow Below/Apply Ethan Modular Visual")]
        public static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Edit Mode required");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var setup = EditorSceneManager.GetSceneManagerSetup();
            var paths = Directory.GetFiles("Assets/_Project/Scenes", "*.unity").Append(PrefabPath).ToArray();
            var guids = paths.Select(AssetDatabase.AssetPathToGUID).ToArray();
            try
            {
                var prefab = PrefabUtility.LoadPrefabContents(PrefabPath);
                try { if (Apply(prefab)) PrefabUtility.SaveAsPrefabAsset(prefab, PrefabPath); }
                finally { PrefabUtility.UnloadPrefabContents(prefab); }
                foreach (string path in paths.Where(p => p.EndsWith(".unity")))
                {
                    var scene = EditorSceneManager.OpenScene(path); bool changed = false;
                    foreach (var player in UnityEngine.Object.FindObjectsByType<PlayerController>()) changed |= Apply(player.gameObject);
                    if (changed) EditorSceneManager.SaveScene(scene);
                }
                AssetDatabase.SaveAssets();
                for (int i = 0; i < paths.Length; i++) if (guids[i] != AssetDatabase.AssetPathToGUID(paths[i])) throw new InvalidOperationException("GUID changed " + paths[i]);
                Debug.Log("HOLLOW_ETHAN_VISUAL_SETUP_OK: additive prefab/scene migration, GUIDs retained");
            }
            finally
            {
                if (setup.Any(s => s.isLoaded) && setup.Any(s => s.isActive)) EditorSceneManager.RestoreSceneManagerSetup(setup);
                else EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
        }
        private static bool Apply(GameObject player)
        {
            if (player.GetComponent<EthanVisualAnimator>() != null) return false;
            if (player.transform.Find("VisualRoot") != null) throw new InvalidOperationException("Unrecognized authored VisualRoot: " + player.name);
            var cloth = Mat("CharcoalCloth", new Color(.095f,.105f,.12f));
            var leather = Mat("WornLeather", new Color(.23f,.15f,.105f));
            var skin = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/EthanSkin.mat");
            var dark = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/EthanBoots.mat");
            var steel = AssetDatabase.LoadAssetAtPath<Material>(DungeonPrototypeGenerator.MaterialRoot + "/Iron.mat");
            var root = Joint(player.transform, "VisualRoot", Vector3.zero);
            var body = Joint(root, "Body", Vector3.zero);
            Part(body,"Jacket",new Vector3(0,1.22f,0),new Vector3(.52f,.55f,.3f),cloth);
            Part(body,"Hem",new Vector3(0,.96f,0),new Vector3(.48f,.16f,.32f),cloth);
            Part(body,"Belt",new Vector3(0,1.01f,0),new Vector3(.5f,.065f,.34f),leather);
            Part(body,"Buckle",new Vector3(0,1.01f,.18f),new Vector3(.09f,.065f,.025f),steel);
            Part(body,"Satchel",new Vector3(-.29f,1,0),new Vector3(.13f,.2f,.22f),leather);
            var strap=Part(body,"DiagonalStrap",new Vector3(0,1.27f,.161f),new Vector3(.075f,.5f,.035f),leather); strap.localRotation=Quaternion.Euler(0,0,-26);
            Part(body,"Neck",new Vector3(0,1.54f,0),new Vector3(.14f,.13f,.14f),skin);
            Part(body,"Face",new Vector3(0,1.7f,0),new Vector3(.27f,.32f,.255f),skin);
            Part(body,"Hair",new Vector3(0,1.84f,-.018f),new Vector3(.29f,.12f,.27f),dark);
            Part(body,"HairBack",new Vector3(0,1.72f,-.12f),new Vector3(.29f,.24f,.06f),dark);
            Part(body,"Nose",new Vector3(0,1.69f,.145f),new Vector3(.055f,.065f,.055f),skin);
            for(int s=-1;s<=1;s+=2)
            {
                Part(body,s<0?"LeftBrow":"RightBrow",new Vector3(s*.065f,1.75f,.133f),new Vector3(.065f,.019f,.018f),dark);
                var arm=Joint(body,s<0?"LeftArm":"RightArm",new Vector3(s*.31f,1.43f,0));
                Part(arm,"Sleeve",new Vector3(0,-.18f,0),new Vector3(.17f,.36f,.21f),cloth);
                Part(arm,"Cuff",new Vector3(0,-.39f,0),new Vector3(.145f,.14f,.18f),leather);
                Part(arm,"Hand",new Vector3(0,-.49f,0),new Vector3(.13f,.14f,.15f),skin);
                var leg=Joint(body,s<0?"LeftLeg":"RightLeg",new Vector3(s*.145f,.91f,0));
                Part(leg,"Trousers",new Vector3(0,-.28f,0),new Vector3(.22f,.56f,.25f),cloth);
                Part(leg,"Boot",new Vector3(0,-.7f,.035f),new Vector3(.235f,.34f,.33f),dark);
                Part(leg,"BootCuff",new Vector3(0,-.55f,0),new Vector3(.245f,.075f,.29f),leather);
                if(s==1)
                {
                    var anchor=Joint(arm,"WeaponAnchor",new Vector3(0,-.48f,.05f));
                    anchor.localRotation=Quaternion.Euler(85,0,0);
                    Part(anchor,"Grip",new Vector3(0,0,0),new Vector3(.07f,.07f,.23f),leather);
                    Part(anchor,"Guard",new Vector3(0,0,.14f),new Vector3(.28f,.055f,.06f),steel);
                    Part(anchor,"Blade",new Vector3(0,0,.6f),new Vector3(.085f,.035f,.85f),steel);
                }
            }
            player.AddComponent<EthanVisualAnimator>(); return true;
        }
        private static Transform Joint(Transform parent,string name,Vector3 position)
        { var obj=new GameObject(name).transform; obj.SetParent(parent,false); obj.localPosition=position; return obj; }
        private static Transform Part(Transform parent,string name,Vector3 position,Vector3 size,Material material)
        {
            var obj=GameObject.CreatePrimitive(PrimitiveType.Cube); obj.name=name; obj.transform.SetParent(parent,false);
            obj.transform.localPosition=position; obj.transform.localScale=size;
            UnityEngine.Object.DestroyImmediate(obj.GetComponent<Collider>()); obj.GetComponent<Renderer>().sharedMaterial=material; return obj.transform;
        }
        private static Material Mat(string name,Color color)
        {
            string path=Materials+"/"+name+".mat"; var mat=AssetDatabase.LoadAssetAtPath<Material>(path); if(mat!=null)return mat;
            Directory.CreateDirectory(Materials); AssetDatabase.Refresh(); mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.SetColor("_BaseColor",color); mat.SetFloat("_Smoothness",.18f); AssetDatabase.CreateAsset(mat,path); return mat;
        }
    }
}

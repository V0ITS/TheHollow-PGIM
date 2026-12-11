using System;
using System.IO;
using System.Linq;
using TheHollowBelow.UI;
using TheHollowBelow.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace TheHollowBelow.Editor
{
    public static class MainMenu20
    {
        // Connected world entry plus the five additive region scenes it streams.
        static readonly string[] GameScenes={MainMenuPresentation.GamePath,FirstConnectionWorld.FirstPath,ThreeRegionWorld.SecondPath,FourRegionWorld.ThirdPath,FiveRegionWorld.FourthPath,FiveRegionWorld.FifthPath};
        public static void Create()
        {
            try
            {
                if(File.Exists(MainMenuPresentation.ScenePath))throw new Exception("Menu exists; do not replace user work");
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                var owner=new GameObject("MainMenu").AddComponent<MainMenuPresentation>();
                owner.inputTemplate=AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Project/Settings/HollowInputActions.inputactions");
                owner.credits=AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Project/UI/MainMenuCredits.txt");
                var camera=new GameObject("Menu camera").AddComponent<Camera>();camera.tag="MainCamera";camera.gameObject.AddComponent<AudioListener>();
                camera.transform.position=new Vector3(11,6,-13);camera.transform.LookAt(new Vector3(2,2,0));camera.fieldOfView=42;camera.backgroundColor=new Color(.012f,.02f,.035f);camera.clearFlags=CameraClearFlags.SolidColor;
                var light=new GameObject("Moonlight").AddComponent<Light>();light.type=LightType.Directional;light.color=new Color(.55f,.65f,.78f);light.intensity=.8f;light.transform.rotation=Quaternion.Euler(50,-40,0);
                var echo=new GameObject("Echo glow").AddComponent<Light>();echo.type=LightType.Point;echo.color=new Color(.18f,.65f,1);echo.range=12;echo.intensity=1.4f;echo.transform.position=new Vector3(1,3,-1);owner.echoLight=echo;
                string props="Assets/_Project/Prefabs/Dungeon/LivingDungeon/";
                foreach(var item in new[]{("Ruins_Arch_Gothic",new Vector3(0,0,2)),("Ruins_Column_Round",new Vector3(-3,0,2)),("Ruins_Column_Round",new Vector3(3,0,2)),("Ruins_Bricks",new Vector3(4,0,-1))})
                {
                    var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(props+item.Item1+".prefab");if(prefab==null)throw new Exception(item.Item1);
                    var obj=(GameObject)PrefabUtility.InstantiatePrefab(prefab);obj.transform.position=item.Item2;
                }
                var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.name="Menu stone foundation";floor.transform.position=new Vector3(0,-.3f,0);floor.transform.localScale=new Vector3(30,.4f,30);
                floor.GetComponent<Renderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/VisualPolish19/CarvedStone.mat");
                UnityEngine.Object.DestroyImmediate(floor.GetComponent<Collider>());
                RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.12f,.16f,.22f);RenderSettings.fog=true;RenderSettings.fogColor=camera.backgroundColor;RenderSettings.fogMode=FogMode.Exponential;RenderSettings.fogDensity=.025f;
                EditorSceneManager.SaveScene(scene,MainMenuPresentation.ScenePath);
                EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(MainMenuPresentation.ScenePath,true)}.Concat(GameScenes.Select(p=>new EditorBuildSettingsScene(p,true))).Concat(EditorBuildSettings.scenes.Where(s=>s.path!=MainMenuPresentation.ScenePath&&!GameScenes.Contains(s.path))).ToArray();
                AssetDatabase.SaveAssets();Debug.Log("HOLLOW_20_MENU_CREATED");EditorApplication.Exit(0);
            }
            catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
        }
    }
}

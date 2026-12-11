using System;
using System.IO;
using System.Linq;
using TheHollowBelow.Save;
using TheHollowBelow.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    // Batch tool: builds the Ember Shrine art prefab from existing LivingDungeon props and dresses the
    // title-screen backdrop. Re-runnable: the prefab is overwritten and the "Backdrop21" root is rebuilt.
    // Unity.exe -batchmode -projectPath . -executeMethod TheHollowBelow.Editor.SaveShrineSetup.Run -quit
    public static class SaveShrineSetup
    {
        const string Props = "Assets/_Project/Prefabs/Dungeon/LivingDungeon/";
        const string ShrineFolder = "Assets/_Project/UI/Resources/HollowSave";
        static string ShrinePrefab => ShrineFolder + "/SaveShrine.prefab";

        public static void Run()
        {
            try { CreateShrinePrefab(); DressMenu(); AssetDatabase.SaveAssets(); Debug.Log("HOLLOW_21_SAVE_MENU_OK"); EditorApplication.Exit(0); }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        static GameObject Prop(Transform parent, string id, Vector3 position, float width, float yaw = 0, float heightCap = 0)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Props + id + ".prefab");
            if (prefab == null) throw new Exception("Missing prop " + id);
            var o = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            o.transform.SetParent(parent, false); o.transform.localPosition = position; o.transform.localRotation = Quaternion.Euler(0, yaw, 0);
            o.transform.localScale = Vector3.one * width;
            if (heightCap > 0) { var b = LivingDungeonSetup.BoundsOf(o); if (b.size.y > heightCap) o.transform.localScale = new Vector3(width, width * heightCap / b.size.y, width); }
            return o;
        }
        static float Top(GameObject o) => LivingDungeonSetup.BoundsOf(o).max.y;

        // Particles reuse the existing URP particle material (Motes.mat) so builds never fall back to magenta.
        static ParticleSystem Particles(Transform parent, string name, Vector3 position, Color color, float rate, float speed, float life, float size, Vector3 area, float gravity)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/LivingDungeon/Motes.mat")
                ?? AssetDatabase.FindAssets("Motes t:Material").Select(g => AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(g))).FirstOrDefault();
            if (material == null) throw new Exception("Motes.mat not found");
            var obj = new GameObject(name); obj.transform.SetParent(parent, false); obj.transform.localPosition = position;
            var ps = obj.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.loop = true; main.playOnAwake = true; main.startLifetime = new ParticleSystem.MinMaxCurve(life * .6f, life);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * .4f, speed); main.startSize = new ParticleSystem.MinMaxCurve(size * .5f, size);
            main.startColor = color; main.gravityModifier = gravity; main.maxParticles = 200; main.simulationSpace = ParticleSystemSimulationSpace.World; main.prewarm = true;
            var emission = ps.emission; emission.rateOverTime = rate;
            var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Box; shape.scale = area; shape.rotation = new Vector3(-90, 0, 0);
            var noise = ps.noise; noise.enabled = true; noise.strength = .35f; noise.frequency = .4f;
            var fade = ps.colorOverLifetime; fade.enabled = true; var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .2f), new GradientAlphaKey(0, 1) });
            fade.color = g;
            var renderer = obj.GetComponent<ParticleSystemRenderer>(); renderer.sharedMaterial = material; renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return ps;
        }

        public static void CreateShrinePrefab()
        {
            Directory.CreateDirectory(ShrineFolder);
            var root = new GameObject("SaveShrine");
            try
            {
                var altar = Prop(root.transform, "Graveyard_altar-stone", Vector3.zero, 1.25f, 90, 1.05f);
                float top = Top(altar);
                Prop(root.transform, "Graveyard_detail-chalice", new Vector3(0, top, 0), .3f);
                foreach (float side in new[] { -.95f, .95f })
                {
                    var holder = Prop(root.transform, "Fantasy_CandleStick", new Vector3(side, 0, .15f), .34f);
                    Prop(root.transform, "Fantasy_Candle_1", new Vector3(side, Top(holder), .15f), .13f);
                }
                Prop(root.transform, "Ruins_Skull", new Vector3(-.35f, 0, .62f), .26f, 160);
                Prop(root.transform, "Ruins_Pot1_Broken", new Vector3(.5f, 0, .55f), .32f, 35);
                Prop(root.transform, "Fantasy_Candle_1", new Vector3(.18f, 0, .7f), .12f);
                Particles(root.transform, "Rising embers", new Vector3(0, top + .1f, 0), new Color(1f, .55f, .2f, .9f), 9, .55f, 2.6f, .07f, new Vector3(.5f, .3f, .05f), -.05f);
                foreach (float side in new[] { -.95f, .95f }) Particles(root.transform, "Candle sparks", new Vector3(side, 1.05f, .15f), new Color(1f, .7f, .35f, .8f), 3, .3f, 1.4f, .04f, new Vector3(.05f, .05f, .02f), -.08f);
                var b = LivingDungeonSetup.BoundsOf(altar);
                var box = root.AddComponent<BoxCollider>(); box.center = new Vector3(0, b.size.y / 2, 0); box.size = new Vector3(b.size.x, b.size.y, b.size.z);
                PrefabUtility.SaveAsPrefabAsset(root, ShrinePrefab);
                Debug.Log("HOLLOW_21_SHRINE_PREFAB bounds=" + LivingDungeonSetup.BoundsOf(root).size);
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }

        // Keeper of Names NPC art: a weathered stag statue on a low plinth with two votive candles.
        public static void CreateKeeperPrefab()
        {
            const string folder = "Assets/_Project/UI/Resources/HollowNPC";
            if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets/_Project/UI/Resources", "HollowNPC");
            var root = new GameObject("KeeperStatue");
            try
            {
                var plinth = Prop(root.transform, "Graveyard_altar-stone", Vector3.zero, .9f, 0, .45f);
                var statue = Prop(root.transform, "Ruins_Statue_Stag", new Vector3(0, Top(plinth), 0), 1.1f, 0, 2.1f);
                foreach (float side in new[] { -.55f, .55f }) Prop(root.transform, "Fantasy_Candle_1", new Vector3(side, 0, .55f), .12f);
                Prop(root.transform, "Graveyard_detail-chalice", new Vector3(.25f, Top(plinth), .4f), .3f, 40);
                var b = LivingDungeonSetup.BoundsOf(root);
                var box = root.AddComponent<BoxCollider>(); box.center = new Vector3(0, b.size.y / 2, 0); box.size = new Vector3(Mathf.Min(b.size.x, 1.4f), b.size.y, Mathf.Min(b.size.z, 1.4f));
                PrefabUtility.SaveAsPrefabAsset(root, folder + "/KeeperStatue.prefab");
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }

        public static void DressMenu()
        {
            var scene = EditorSceneManager.OpenScene(MainMenuPresentation.ScenePath, OpenSceneMode.Single);
            foreach (var old in scene.GetRootGameObjects().Where(g => g.name == "Backdrop21")) UnityEngine.Object.DestroyImmediate(old);
            var root = new GameObject("Backdrop21").transform;
            // Front-on composition: arch frames the centred title; the shrine burns where the menu sits.
            var camera = scene.GetRootGameObjects().Select(g => g.GetComponent<Camera>()).First(c => c != null);
            camera.transform.position = new Vector3(0, 2.35f, -11.5f); camera.transform.LookAt(new Vector3(0, 2.9f, 4)); camera.fieldOfView = 42;
            camera.farClipPlane = 80;
            Prop(root, "Ruins_Statue_Stag", new Vector3(0, 0, 4.2f), 1.5f, 180, 2.6f);
            foreach (var (x, z) in new[] { (-6.2f, 5.5f), (6.2f, 5.5f), (-8.8f, 10.5f), (8.8f, 10.5f), (-4.5f, 15f), (4.5f, 15f) }) Prop(root, "Ruins_Column_Round", new Vector3(x, 0, z), 1.15f, x * 13, 3.6f);
            Prop(root, "Ruins_Column_Round_Short", new Vector3(-4.7f, 0, -1.6f), 1.05f, 20);
            Prop(root, "Ruins_Column_Round_Short", new Vector3(5f, 0, -2.4f), 1f, 140);
            Prop(root, "Ruins_Wall_Broken", new Vector3(-7.8f, 0, 2.5f), 3.2f, 72, 3.4f);
            Prop(root, "Ruins_Wall_Broken", new Vector3(8.2f, 0, 2.2f), 3.2f, -68, 3.4f);
            Prop(root, "Ruins_Wall_Broken", new Vector3(0.6f, 0, 13f), 4.2f, 4, 3.8f);
            Prop(root, "Graveyard_pillar-obelisk", new Vector3(-4.6f, 0, .8f), .75f, 15);
            Prop(root, "Graveyard_pillar-obelisk", new Vector3(4.8f, 0, .5f), .75f, -20);
            foreach (var (x, z) in new[] { (-1.9f, .4f), (1.9f, .4f), (-2.7f, -1.4f), (2.9f, -1.1f) })
            {
                var holder = Prop(root, "Fantasy_CandleStick", new Vector3(x, 0, z), .34f);
                Prop(root, "Fantasy_Candle_1", new Vector3(x, Top(holder), z), .13f);
                var glow = new GameObject("Candle glow").AddComponent<Light>(); glow.transform.SetParent(root, false);
                glow.transform.localPosition = new Vector3(x, Top(holder) + .35f, z); glow.type = LightType.Point; glow.color = new Color(1, .58f, .25f); glow.range = 3.2f; glow.intensity = .9f;
            }
            var shrineArt = AssetDatabase.LoadAssetAtPath<GameObject>(ShrinePrefab);
            var shrine = (GameObject)PrefabUtility.InstantiatePrefab(shrineArt); shrine.transform.SetParent(root, false);
            shrine.transform.localPosition = new Vector3(0, 0, 1.4f); shrine.transform.localRotation = Quaternion.Euler(0, 180, 0);
            var ember = new GameObject("Shrine ember").AddComponent<Light>(); ember.transform.SetParent(root, false);
            ember.transform.localPosition = new Vector3(0, 1.5f, 1); ember.type = LightType.Point; ember.color = new Color(1, .52f, .2f); ember.range = 7; ember.intensity = 2.2f;
            Prop(root, "Ruins_Skull", new Vector3(-1.1f, 0, -2.6f), .3f, 200);
            Prop(root, "Ruins_Skull", new Vector3(1.5f, 0, -3.2f), .26f, 120);
            Prop(root, "Ruins_Pot1_Broken", new Vector3(-4f, 0, .4f), .5f, 30);
            Prop(root, "Fantasy_Chain_Coil", new Vector3(-.9f, 0, -1f), .4f, 70);
            Prop(root, "Graveyard_debris-wood", new Vector3(2.6f, 0, -2.2f), 1.1f, 40);
            Prop(root, "Graveyard_rocks", new Vector3(-5.6f, 0, -3.2f), 1.3f, 10);
            Prop(root, "Nature_Rock_Medium_1", new Vector3(6.4f, 0, -1.8f), 1.4f, 80);
            Prop(root, "Nature_DeadTree_1", new Vector3(-10.5f, 0, 4.5f), 2.2f, 30, 6f);
            Prop(root, "Nature_DeadTree_1", new Vector3(11f, 0, 6f), 2.4f, 200, 6.5f);
            foreach (var (x, z) in new[] { (-3.2f, -2.8f), (3.9f, -3.6f), (-6.5f, .8f), (6.8f, 1.5f), (-1.2f, 3f), (1.8f, 2.6f) }) Prop(root, "Nature_Grass_Wispy_Short", new Vector3(x, 0, z), .9f, x * 40);
            Prop(root, "Nature_Fern_1", new Vector3(-2.2f, 0, 2.6f), .8f, 10);
            Prop(root, "Nature_Fern_1", new Vector3(2.9f, 0, 3.2f), .7f, 120);
            Prop(root, "Fantasy_Banner_1", new Vector3(-6.2f, 2.4f, 5f), 1f, 0);
            Prop(root, "Fantasy_Banner_1", new Vector3(6.2f, 2.4f, 5f), 1f, 0);
            var rim = new GameObject("Statue rim light").AddComponent<Light>(); rim.transform.SetParent(root, false);
            rim.transform.localPosition = new Vector3(0, 4.5f, 7); rim.type = LightType.Point; rim.color = new Color(.35f, .6f, 1f); rim.range = 9; rim.intensity = 1.6f;
            Particles(root, "Drifting dust", new Vector3(0, 2.5f, 2), new Color(.75f, .82f, .95f, .35f), 22, .12f, 9, .05f, new Vector3(16, 10, 5), -.002f);
            Particles(root, "Shrine embers", new Vector3(0, 1.1f, 1.4f), new Color(1f, .55f, .2f, .9f), 14, .7f, 3.4f, .08f, new Vector3(.8f, .4f, .1f), -.06f);
            RenderSettings.fogDensity = .045f;
            foreach (var l in scene.GetRootGameObjects().Select(g => g.GetComponent<Light>()).Where(l => l != null && l.type == LightType.Directional)) l.intensity = .42f;
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        }

        // Renders the menu camera to a PNG for composition review: -hollowCapture <absolute path>
        public static void Capture()
        {
            try
            {
                var args = Environment.GetCommandLineArgs(); int i = Array.IndexOf(args, "-hollowCapture");
                string path = i >= 0 && i + 1 < args.Length ? args[i + 1] : throw new Exception("-hollowCapture <path> required");
                var scene = EditorSceneManager.OpenScene(MainMenuPresentation.ScenePath, OpenSceneMode.Single);
                var camera = scene.GetRootGameObjects().Select(g => g.GetComponent<Camera>()).First(c => c != null);
                var target = new RenderTexture(1280, 720, 24); camera.targetTexture = target; camera.Render();
                RenderTexture.active = target; var image = new Texture2D(1280, 720, TextureFormat.RGB24, false); image.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); image.Apply();
                File.WriteAllBytes(path, image.EncodeToPNG()); camera.targetTexture = null; RenderTexture.active = null;
                Debug.Log("HOLLOW_21_CAPTURE " + path); EditorApplication.Exit(0);
            }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }
    }
}

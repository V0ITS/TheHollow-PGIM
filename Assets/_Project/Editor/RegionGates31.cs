using System.Linq;
using System.Text;
using TheHollowBelow.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TheHollowBelow.EditorTools
{
    // Replaces the plain stone slabs that sealed each region passage with a gate: gothic stone arch, iron portcullis,
    // a veil of light in the colour of the region beyond and a floor rune. The seal collider stays where it was.
    public static class RegionGates31
    {
        const string Scene = "Assets/_Project/World14E/FiveRegions.unity", Art = "Assets/_Project/Art/Enemies22/";
        const string ArchPrefab = "Assets/_Project/Prefabs/Dungeon/LivingDungeon/Ruins_Arch_Gothic.prefab", BarsPrefab = "Assets/_Project/Prefabs/Dungeon/LivingDungeon/Crypt_Bars.prefab";
        public static float ArchWidth = 5.2f, ArchHeight = 3.9f, ArchDepth = 2.2f, BarsWidth = 4.5f, BarsHeight = 3.1f;

        public static string Run()
        {
            var log = new StringBuilder();
            var scene = EditorSceneManager.OpenScene(Scene, OpenSceneMode.Single);
            var world = Object.FindAnyObjectByType<FiveRegionWorld>(FindObjectsInactive.Include);
            // Colour of the region each seal leads into: Drowned teal, Archive amber, Sanctum ember, Heart violet.
            var seals = new (Collider seal, Color color)[]
            {
                (world.firstLock, new Color(.3f, .85f, .95f)), (world.archiveLock, new Color(1f, .78f, .4f)),
                (world.sanctumLock, new Color(1f, .4f, .2f)), (world.heartLock, new Color(.65f, .4f, 1f)),
            };
            var veilMat = VeilMaterial(); var runeMat = RuneMaterial();
            foreach (var (seal, color) in seals)
            {
                foreach (var t in seal.transform.parent.Cast<Transform>().Where(t => t.name == "Gate31_" + seal.name).ToArray()) Object.DestroyImmediate(t.gameObject);
                var old = seal.GetComponent<RegionGate>(); if (old != null) Object.DestroyImmediate(old);
                var root = new GameObject("Gate31_" + seal.name).transform;
                root.SetParent(seal.transform.parent, false);
                var center = seal.bounds.center; float floor = seal.bounds.min.y;
                root.SetPositionAndRotation(new Vector3(center.x, floor, center.z), seal.transform.rotation);
                var arch = Place(ArchPrefab, root, "Arch", Vector3.zero, Quaternion.identity, new Vector3(ArchWidth, ArchHeight, ArchDepth));
                var bars = new GameObject("Portcullis").transform; bars.SetParent(root, false);
                // Crypt bars face along X; turned to span the passage, then tiled across its width.
                int panels = 3; float pw = BarsWidth / panels;
                for (int i = 0; i < panels; i++)
                    Place(BarsPrefab, bars, "Bars" + i, new Vector3(-BarsWidth / 2 + pw * (i + .5f), 0, 0), Quaternion.Euler(0, 90, 0), new Vector3(1.6f, BarsHeight / 1.56f, pw));
                var veil = Quad(root, "Veil", new Vector3(0, BarsHeight / 2, .25f), Quaternion.identity, new Vector3(BarsWidth, BarsHeight, 1), veilMat);
                var veilBack = Quad(veil.transform, "VeilBack", Vector3.zero, Quaternion.Euler(0, 180, 0), Vector3.one, veilMat); veilBack.enabled = false; Object.DestroyImmediate(veilBack.gameObject);
                var rune = Quad(root, "Rune", new Vector3(0, .03f, -1.4f), Quaternion.Euler(90, 0, 0), new Vector3(2.4f, 2.4f, 1), runeMat);
                var lightObj = new GameObject("GateGlow"); lightObj.transform.SetParent(root, false); lightObj.transform.localPosition = new Vector3(0, 2.2f, -1.2f);
                var light = lightObj.AddComponent<Light>(); light.type = LightType.Point; light.range = 7; light.intensity = 2.2f; light.color = color; light.shadows = LightShadows.None;
                var gate = seal.gameObject.AddComponent<RegionGate>();
                gate.bars = bars; gate.veil = veil; gate.rune = rune; gate.glow = light; gate.color = color; gate.lift = -(BarsHeight + .15f);
                var mr = seal.GetComponent<MeshRenderer>(); if (mr != null) mr.enabled = false;
                log.AppendLine(seal.name + " gate at " + root.position.ToString("F1") + " archBounds=" + Bounds(arch).size.ToString("F2"));
            }
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
            return log.ToString();
        }

        static Bounds Bounds(GameObject g) { var rs = g.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b; }

        static GameObject Place(string prefab, Transform parent, string name, Vector3 pos, Quaternion rot, Vector3 scale)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(prefab), parent);
            PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            go.name = name; go.transform.localPosition = pos; go.transform.localRotation = rot; go.transform.localScale = scale;
            foreach (var c in go.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
            go.isStatic = false;
            return go;
        }

        static Renderer Quad(Transform parent, string name, Vector3 pos, Quaternion rot, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad); go.name = name; Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false); go.transform.localPosition = pos; go.transform.localRotation = rot; go.transform.localScale = scale;
            var r = go.GetComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            return r;
        }

        static Material Additive(string matPath, string texPath, System.Func<int, int, int, Color> pixel, int w, int h)
        {
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(texPath) == null)
            {
                var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
                for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) t.SetPixel(x, y, pixel(x, y, w));
                System.IO.File.WriteAllBytes(texPath, t.EncodeToPNG()); Object.DestroyImmediate(t); AssetDatabase.ImportAsset(texPath);
                var ti = (TextureImporter)AssetImporter.GetAtPath(texPath); ti.alphaIsTransparency = true; ti.wrapMode = TextureWrapMode.Clamp; ti.SaveAndReimport();
            }
            var m = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            var source = AssetDatabase.LoadAssetAtPath<Material>(Art + "Boss30_AuraParticle.mat");
            if (m == null) { m = new Material(source); AssetDatabase.CreateAsset(m, matPath); } else m.CopyPropertiesFromMaterial(source);
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath); m.SetTexture("_BaseMap", tex); m.mainTexture = tex; m.SetColor("_BaseColor", Color.white);
            EditorUtility.SetDirty(m); return m;
        }

        // Veil: bright at the floor, thinning upward, with soft vertical streaks; fades at the sides.
        static Material VeilMaterial() => Additive(Art + "Gate31_Veil.mat", Art + "Gate31_Veil.png", (x, y, w) =>
        {
            float u = x / (float)(w - 1), v = y / 127f;
            float side = Mathf.SmoothStep(0, 1, Mathf.Min(u, 1 - u) / .18f);
            float streak = .65f + .35f * Mathf.PerlinNoise(u * 18, 3.1f);
            float a = side * streak * Mathf.Pow(1 - v, 1.6f);
            return new Color(1, 1, 1, Mathf.Clamp01(a));
        }, 128, 128);

        // Rune: two thin rings and a diamond, a seal mark on the floor before the gate.
        static Material RuneMaterial() => Additive(Art + "Gate31_Rune.mat", Art + "Gate31_Rune.png", (x, y, w) =>
        {
            float cx = x - w / 2f + .5f, cy = y - w / 2f + .5f, r = Mathf.Sqrt(cx * cx + cy * cy) / (w / 2f);
            float ring = Mathf.Max(Band(r, .92f, .025f), Band(r, .78f, .015f));
            float diamond = Band((Mathf.Abs(cx) + Mathf.Abs(cy)) / (w / 2f), .55f, .02f);
            float glow = Mathf.Clamp01(1 - r) * .18f;
            return new Color(1, 1, 1, Mathf.Clamp01(Mathf.Max(ring, diamond) + glow));
        }, 128, 128);
        static float Band(float v, float at, float width) => Mathf.Clamp01(1 - Mathf.Abs(v - at) / width);
    }
}

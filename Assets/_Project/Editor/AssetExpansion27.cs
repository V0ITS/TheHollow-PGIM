using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace TheHollowBelow.Editor
{
    // Phase 27 asset expansion: brings a curated set of the downloaded prop packs on D: into the project as
    // LivingDungeon prefabs (same convention as LivingDungeonSetup: 1 m normalized width, pivot at base centre,
    // no colliders, project palette materials). Placement lives in Dressing27.
    public static class AssetExpansion27
    {
        public const string Art = LivingDungeonSetup.Art, Prefabs = LivingDungeonSetup.Prefabs;
        const string Env = "D:/THEHOLLOWenvironment/";
        static readonly Dictionary<string, string> Source = new Dictionary<string, string>
        {
            { "Fantasy", Env + "Fantasy Props MegaKit[Standard]/Exports/FBX/" },
            { "Ruins", Env + "Ultimate Modular Ruins Pack - Aug 2021-20261026T011202Z-1-001/Ultimate Modular Ruins Pack - Aug 2021/FBX/" },
            { "Crypt", Env + "Modular Dungeon Pack - Jan 2018-20261026T011536Z-1-001/Modular Dungeon Pack - Jan 2018/FBX/" },
            { "Keep", Env + "Updated Modular Dungeon - May 2019-20261026T011340Z-1-001/Updated Modular Dungeon - May 2019/FBX/" },
            { "KayKit", Env + "KayKit_Dungeon_Pack_1.1_FREE/KayKit_Dungeon_Pack_1.1_FREE/Assets/fbx(unity)/" },
            { "Graveyard", Env + "kenney_graveyard-kit_5.0/Models/FBX format/" },
        };
        // group -> models. Chosen for the dark stone dungeon: furniture, books, ritual and decay dressing.
        public static readonly Dictionary<string, string[]> Selection = new Dictionary<string, string[]>
        {
            { "Fantasy", new[] { "Bed_Twin1", "Bed_Twin2", "Nightstand_Shelf", "Peg_Rack", "Shield_Wooden", "Sword_Bronze", "Axe_Bronze", "Dummy",
                "Chest_Wood", "Lantern_Wall", "Stool", "Mug", "Whetstone", "BookGroup_Medium_1", "BookGroup_Medium_2", "BookGroup_Medium_3",
                "BookGroup_Small_1", "Scroll_2", "Shelf_Arch", "Cabinet", "CandleStick_Triple", "CandleStick_Stand", "Chalice", "Coin_Pile",
                "Coin_Pile_2", "Crate_Metal", "Barrel_Holder", "Rope_1", "Rope_2", "Bucket_Wooden_1", "Cage_Small", "Cauldron", "Potion_1", "Potion_4", "Vase_2" } },
            { "Ruins", new[] { "Bookcase_Full", "Bookcase_Empty", "BearTrap_Open", "Candles_1", "Candles_2", "Pot2_Broken", "Pot3", "Flag_Wall", "Statue_Fox" } },
            { "Crypt", new[] { "Bones", "Bones2", "Bars", "Candelabrum", "Candelabrum_tall", "Book_Open", "Carpet", "Rock1", "Rock3", "Column_Broken" } },
            { "Keep", new[] { "Cobweb", "Cobweb2", "Banner_wall", "Sword_WallMount", "Pedestal", "Pedestal2", "Bucket", "Bag_Coins", "Coin_Pile", "Woodfire", "Table_Small" } },
            { "KayKit", new[] { "barrel_small_stack", "crates_stacked", "keg", "shelf_small_candles", "keyring_hanging", "rubble_large", "candle_triple" } },
            // urn-round, altar-wood and lantern-candle were dropped after the contact sheet: their palette colours clash.
            { "Graveyard", new[] { "candle-multiple", "coffin-old" } },
        };
        [MenuItem("Tools/The Hollow Below/Asset Expansion 27 (Import)")]
        public static string Import()
        {
            var log = new List<string>();
            foreach (var kv in Selection)
            {
                string dir = Art + "/" + kv.Key; Directory.CreateDirectory(dir);
                foreach (var name in kv.Value)
                {
                    string src = Source[kv.Key] + name + ".fbx", dst = dir + "/" + name + ".fbx";
                    if (!File.Exists(src)) throw new Exception("Missing source " + src);
                    if (!File.Exists(dst)) File.Copy(src, dst);
                }
            }
            AssetDatabase.Refresh();
            int made = 0;
            foreach (var kv in Selection)
                foreach (var name in kv.Value)
                {
                    string path = Art + "/" + kv.Key + "/" + name + ".fbx";
                    var importer = (ModelImporter)AssetImporter.GetAtPath(path);
                    if (importer.importAnimation || importer.addCollider || importer.materialImportMode != ModelImporterMaterialImportMode.ImportStandard)
                    { importer.importAnimation = false; importer.addCollider = false; importer.isReadable = false; importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard; importer.SaveAndReimport(); }
                    MakePrefab(kv.Key, name, path); made++;
                }
            AssetDatabase.SaveAssets();
            return "AssetExpansion27 prefabs=" + made;
        }
        static void MakePrefab(string group, string name, string path)
        {
            var container = new GameObject(name);
            var model = (GameObject)UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path), container.transform);
            foreach (var r in model.GetComponentsInChildren<Renderer>())
            {
                r.sharedMaterials = r.sharedMaterials.Select(m => Map(group, name, m)).ToArray();
                r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = true;
            }
            foreach (var c in model.GetComponentsInChildren<Collider>()) UnityEngine.Object.DestroyImmediate(c);
            var b = LivingDungeonSetup.BoundsOf(model); float width = Mathf.Max(b.size.x, b.size.z);
            if (width < .001f) throw new Exception("Empty model " + name);
            model.transform.localScale /= width; b = LivingDungeonSetup.BoundsOf(model);
            model.transform.localPosition -= new Vector3(b.center.x, b.min.y, b.center.z);
            foreach (var t in container.GetComponentsInChildren<Transform>()) GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.BatchingStatic);
            PrefabUtility.SaveAsPrefabAsset(container, Prefabs + "/" + group + "_" + name + ".prefab");
            UnityEngine.Object.DestroyImmediate(container);
        }
        static Color SourceColor(Material m) => m == null ? Color.gray : m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : m.HasProperty("_Color") ? m.color : Color.gray;
        static Material Map(string group, string model, Material source)
        {
            string n = (source != null ? source.name : "").ToLowerInvariant();
            // contact-sheet fixes: the bright red rug becomes the project's faded banner cloth, the blue coffin a stone sarcophagus
            if (model == "Carpet") return AssetDatabase.LoadAssetAtPath<Material>(Art + "/FadedBanner.mat") ?? Tinted(source, group);
            if (model.StartsWith("coffin")) return AssetDatabase.LoadAssetAtPath<Material>(Art + "/WeatheredLimestone.mat") ?? Tinted(source, group);
            if (group == "Fantasy")
            {
                if (n.Contains("page")) return Mat("OldParchment", new Color(.63f, .57f, .41f));
                if (n.Contains("banner")) return Mat("FadedBanner", new Color(.24f, .12f, .105f));
                string kind = new[] { "Furniture", "Metal", "Cloth", "Props" }.FirstOrDefault(k => n.Contains(k.ToLowerInvariant())) ?? "Props";
                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(Art + "/Fantasy/T_Trim_" + kind + "_BaseColor.png");
                if (tex == null) return Tinted(source, "Fantasy");
                var m = Mat("Trim" + kind, new Color(.72f, .73f, .7f), kind == "Metal" ? .3f : .12f);
                if (m.GetTexture("_BaseMap") == null)
                {
                    m.SetTexture("_BaseMap", tex); m.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Art + "/Fantasy/T_Trim_" + kind + "_Normal.png"));
                    m.EnableKeyword("_NORMALMAP"); EditorUtility.SetDirty(m);
                }
                return m;
            }
            if (group == "KayKit" || group == "Graveyard")
                return AssetDatabase.LoadAssetAtPath<Material>(Art + "/" + group + "Palette.mat") ?? Tinted(source, group);
            // Quaternius packs (Ruins, Crypt, Keep) use flat named colours. Stone and wood join the project's shared
            // materials so new dressing reads as the same dungeon; everything else keeps its hue, muted.
            if (n.Contains("stone") || n.Contains("rock") || n.Contains("brick") || n.Contains("grey") || n.Contains("gray"))
                return AssetDatabase.LoadAssetAtPath<Material>(Art + "/WeatheredLimestone.mat") ?? Tinted(source, group);
            if (n.Contains("web")) return Mat("Cobweb27", new Color(.62f, .62f, .6f), .05f);
            return Tinted(source, group);
        }
        static Material Tinted(Material source, string group)
        {
            var c = SourceColor(source); string n = source != null ? source.name : "Default";
            Color.RGBToHSV(c, out float h, out float s, out float v);
            bool glow = n.ToLowerInvariant().Contains("flame") || n.ToLowerInvariant().Contains("fire") || n.ToLowerInvariant().Contains("light");
            var muted = Color.HSVToRGB(h, s * .7f, glow ? v : Mathf.Min(v * .72f, .7f));
            var m = Mat(group + "_" + Safe(n), muted, .1f);
            if (glow && !m.IsKeywordEnabled("_EMISSION")) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", c * 1.4f); EditorUtility.SetDirty(m); }
            return m;
        }
        static string Safe(string s) => new string(s.Select(ch => char.IsLetterOrDigit(ch) ? ch : '_').ToArray());
        static Material Mat(string name, Color color, float smooth = .12f)
        {
            string dir = Art + "/Materials27"; Directory.CreateDirectory(dir);
            string shared = Art + "/" + name + ".mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(shared); if (existing != null) return existing;
            string path = dir + "/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path); if (m != null) return m;
            m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.SetColor("_BaseColor", color); m.SetFloat("_Smoothness", smooth);
            m.enableInstancing = true; AssetDatabase.CreateAsset(m, path); return m;
        }

        // QA: contact sheet of every phase-27 prefab seen from +Z (front check) and from above-right.
        public static string ContactSheet(string outPath)
        {
            var names = Selection.SelectMany(kv => kv.Value.Select(n => kv.Key + "_" + n)).ToList();
            int cols = 8, rows = Mathf.CeilToInt(names.Count / (float)cols), cell = 220;
            var sheet = new Texture2D(cols * cell, rows * cell, TextureFormat.RGB24, false);
            var camGo = new GameObject("SheetCam"); var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.12f, .12f, .13f); cam.orthographic = true;
            var lightGo = new GameObject("SheetLight"); var light = lightGo.AddComponent<Light>(); light.type = LightType.Directional; light.intensity = 1.3f;
            lightGo.transform.rotation = Quaternion.Euler(35, 200, 0);
            var rt = new RenderTexture(cell, cell, 24); cam.targetTexture = rt;
            var stage = new Vector3(0, -500, 0);
            for (int i = 0; i < names.Count; i++)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "/" + names[i] + ".prefab");
                var o = (GameObject)PrefabUtility.InstantiatePrefab(prefab); o.transform.position = stage;
                var b = LivingDungeonSetup.BoundsOf(o);
                // three-quarter view from the +Z side, so the face looking down +Z is the visible front
                cam.transform.position = b.center + new Vector3(.8f, .7f, 1.6f).normalized * 6; cam.transform.LookAt(b.center);
                cam.orthographicSize = Mathf.Max(b.size.y, b.size.x, b.size.z) * .62f; cam.Render();
                RenderTexture.active = rt; var tex = new Texture2D(cell, cell, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, cell, cell), 0, 0); tex.Apply(); RenderTexture.active = null;
                int cx = (i % cols) * cell, cy = (rows - 1 - i / cols) * cell; sheet.SetPixels(cx, cy, cell, cell, tex.GetPixels());
                UnityEngine.Object.DestroyImmediate(tex); UnityEngine.Object.DestroyImmediate(o);
            }
            sheet.Apply(); File.WriteAllBytes(outPath, sheet.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(camGo); UnityEngine.Object.DestroyImmediate(lightGo); UnityEngine.Object.DestroyImmediate(rt);
            return string.Join(",", names);
        }
    }
}

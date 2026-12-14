using System.Linq;
using System.Text;
using TheHollowBelow.Enemies;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TheHollowBelow.EditorTools
{
    // Bosses used to read as larger copies of regular foes (the Warden shares the skeleton outlaw rig, the
    // Unremembered the Abyssal Horror body). This gives each its own silhouette and palette: the Warden wears the
    // knight helm and pauldrons in dark iron, the Unremembered turns void-black with violet veins; both get BossAura.
    public static class BossIdentity30
    {
        const string Sanctum = "Assets/_Project/World14E/SanctumThroughRegion.unity", Heart = "Assets/_Project/World14E/HeartRegion.unity";
        const string Art = "Assets/_Project/Art/Monsters/LastWarden/", Mats = "Assets/_Project/Art/Enemies22/";

        public static string Run()
        {
            var log = new StringBuilder();
            Apply(Sanctum, "TheLastWarden", log, Warden);
            Apply(Heart, "TheUnremembered", log, Unremembered);
            AssetDatabase.SaveAssets();
            return log.ToString();
        }

        static void Apply(string path, string name, StringBuilder log, System.Action<LastWarden, StringBuilder> dress)
        {
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            try
            {
                var boss = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<LastWarden>(true)).Single(b => b.name == name);
                // Region content is authored inactive; measure the posed body with its hierarchy active, then restore.
                var inactive = boss.GetComponentsInParent<Transform>(true).Select(t => t.gameObject).Where(g => !g.activeSelf).ToArray();
                foreach (var g in inactive) g.SetActive(true);
                try { dress(boss, log); } finally { foreach (var g in inactive) g.SetActive(false); }
                EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            }
            finally { EditorSceneManager.CloseScene(scene, true); }
        }

        static Material Mat(string file, Material source, Color color, float metal, float smooth, Color emission)
        {
            string p = Mats + file + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(p);
            if (m == null) { m = new Material(source); AssetDatabase.CreateAsset(m, p); }
            else m.CopyPropertiesFromMaterial(source);
            m.SetColor("_BaseColor", color); m.SetFloat("_Metallic", metal); m.SetFloat("_Smoothness", smooth);
            if (emission.maxColorComponent > 0) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", emission); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; }
            else { m.SetColor("_EmissionColor", Color.black); m.DisableKeyword("_EMISSION"); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack; }
            EditorUtility.SetDirty(m); return m;
        }

        static Transform Bone(LastWarden boss, string n) => boss.GetComponentsInChildren<Transform>(true).First(t => t.name == n);

        // Removes what an earlier run attached so the script can be re-run.
        static void Clear(Transform root) { foreach (var t in root.GetComponentsInChildren<Transform>(true).Where(t => t.name.StartsWith("Boss30_")).ToArray()) if (t != null) Object.DestroyImmediate(t.gameObject); }

        static GameObject Attach(string asset, Transform bone, Vector3 worldCenter, float worldWidth, Quaternion worldRotation, Material mat, string label)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(asset));
            PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            go.name = label;
            foreach (var c in go.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
            go.transform.SetPositionAndRotation(Vector3.zero, worldRotation); go.transform.localScale = Vector3.one;
            var rs = go.GetComponentsInChildren<Renderer>(true);
            var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            float s = worldWidth / Mathf.Max(.001f, Mathf.Max(b.size.x, b.size.z));
            go.transform.localScale = Vector3.one * s;
            b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            go.transform.position += worldCenter - b.center;
            foreach (var r in rs) { r.sharedMaterials = r.sharedMaterials.Select(_ => mat).ToArray(); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; }
            go.transform.SetParent(bone, true);
            return go;
        }

        // Soft round glow for aura particles (the strike spark texture is a thin streak that reads as lightning).
        static Material AuraParticle(LastWarden boss)
        {
            const string texPath = "Assets/_Project/Art/Enemies22/Boss30_SoftGlow.png", matPath = "Assets/_Project/Art/Enemies22/Boss30_AuraParticle.mat";
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(texPath) == null)
            {
                const int n = 64; var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
                for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + .5f, y + .5f), new Vector2(n / 2f, n / 2f)) / (n / 2f);
                    float a = Mathf.Clamp01(1 - d); a = a * a * (3 - 2 * a); a *= a;
                    t.SetPixel(x, y, new Color(1, 1, 1, a));
                }
                System.IO.File.WriteAllBytes(texPath, t.EncodeToPNG()); Object.DestroyImmediate(t);
                AssetDatabase.ImportAsset(texPath);
                var ti = (TextureImporter)AssetImporter.GetAtPath(texPath); ti.alphaIsTransparency = true; ti.mipmapEnabled = true; ti.wrapMode = TextureWrapMode.Clamp; ti.SaveAndReimport();
            }
            var m = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            var source = boss.GetComponent<BossSkillPresentation>().sparkMaterial;
            if (m == null) { m = new Material(source); AssetDatabase.CreateAsset(m, matPath); } else m.CopyPropertiesFromMaterial(source);
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            m.SetTexture("_BaseMap", tex); m.mainTexture = tex; m.SetColor("_BaseColor", Color.white);
            EditorUtility.SetDirty(m); return m;
        }

        static void Aura(LastWarden boss, BossAura.Style style, Color aura, Color last, Color eyes)
        {
            var a = boss.GetComponent<BossAura>() ?? boss.gameObject.AddComponent<BossAura>();
            a.style = style; a.auraColor = aura; a.lastStandColor = last; a.eyeColor = eyes;
            a.particleMaterial = AuraParticle(boss);
            EditorUtility.SetDirty(a);
        }

        public static float HelmLift = .06f, HelmWidth = .17f, PadLift = .0f, PadWidth = .42f;
        static void Warden(LastWarden boss, StringBuilder log)
        {
            Clear(boss.transform);
            var body = boss.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r => r.name == "SkeletonBody");
            // Darkened, slightly metallic bone with a faint ember undertone: no regular skeleton is this colour.
            var bodyMat = Mat("Boss30_WardenBone", AssetDatabase.LoadAssetAtPath<Material>(Mats + "Outlaw_Warden.mat"), new Color(.42f, .38f, .36f), .35f, .35f, Color.black);
            foreach (var r in boss.GetComponentsInChildren<SkinnedMeshRenderer>(true).Where(r => r.name != "Axe00"))
                r.sharedMaterials = r.sharedMaterials.Select(_ => bodyMat).ToArray();
            var iron = Mat("Boss30_WardenIron", AssetDatabase.LoadAssetAtPath<Material>(Art + "LastWarden_Weathered.mat"), new Color(.24f, .23f, .25f), .8f, .5f, Color.black);
            var head = Bone(boss, "ORG-head"); var spine = Bone(boss, "ORG-spine");
            var sl = Bone(boss, "ORG-shoulder_L"); var sr = Bone(boss, "ORG-shoulder_R");
            // Sizes follow the body's height (the rig's shoulder bones sit close together near the collarbone).
            float height = body.bounds.size.y;
            var face = Quaternion.LookRotation(boss.transform.forward, Vector3.up);
            Vector3 skull = head.position + Vector3.up * height * HelmLift;
            Attach(Art + "Helmet1.fbx", head, skull, height * HelmWidth, face, iron, "Boss30_WardenHelm");
            Vector3 chestTop = (sl.position + sr.position) * .5f + Vector3.up * height * PadLift;
            Attach(Art + "ShoulderPads.fbx", spine, chestTop, height * PadWidth, face, iron, "Boss30_WardenPauldrons");
            log.AppendLine("height=" + height.ToString("F2") + " head=" + head.position + " shoulders=" + ((sl.position + sr.position) * .5f));
            Aura(boss, BossAura.Style.Ember, new Color(1f, .45f, .12f), new Color(1f, .16f, .05f), new Color(1f, .6f, .2f));
            log.AppendLine("Warden dressed");
        }

        static void Unremembered(LastWarden boss, StringBuilder log)
        {
            Clear(boss.transform);
            var body = boss.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r => r.name == "Body");
            // Void-black skin with a violet glow (the Abyssal Horror shares this body in a grey-green flesh tone).
            var mat = Mat("Boss30_UnrememberedVoid", AssetDatabase.LoadAssetAtPath<Material>(Mats + "Night_Unremembered.mat"), new Color(.07f, .06f, .1f), .1f, .6f, Color.black);
            body.sharedMaterials = body.sharedMaterials.Select(_ => mat).ToArray();
            Aura(boss, BossAura.Style.Void, new Color(.55f, .3f, 1f), new Color(.45f, .75f, 1f), new Color(.75f, .55f, 1f));
            log.AppendLine("Unremembered dressed");
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    // Replaces the chibi enemy presentations with realistic-proportion CC0 models (see Art/Enemies22/LICENSES-CC0.txt):
    // Skeleton Outlaw (own clips) for skeletons and spectral wisps; Nightmare Monsters retargeted with Quaternius UAL clips.
    // Unity.exe -batchmode -projectPath . -executeMethod TheHollowBelow.Editor.EnemyOverhaul22.Run -quit
    public static class EnemyOverhaul22
    {
        const string Root = "Assets/_Project/Art/Enemies22";
        const string Outlaw = Root + "/Outlaw/", Night = Root + "/Nightmare/", Ual = Root + "/UAL/";
        const string Enemies = "Assets/_Project/Prefabs/Enemies/";
        const string RangerPath = Root + "/Ranger/";

        public static void Run()
        {
            try
            {
                ConfigureImports(); var m = Materials();
                Rebuild(Enemies + "LostSkeleton.prefab", Spec.MakeOutlaw(1.85f, m["bone"], "Attack00"));
                Rebuild(Enemies + "Variety/SkeletonKnight.prefab", Spec.MakeOutlaw(2.0f, m["knight"], "Attack01", "Idle02"));
                Rebuild(Enemies + "Variety/SkeletonArcher.prefab", Spec.MakeOutlaw(1.8f, m["ash"], "Attack02", "Idle01"));
                Rebuild(Enemies + "ArcaneWisp.prefab", Spec.MakeOutlaw(1.6f, m["spectral"], "Attack02", "Idle01", floating: true));
                Rebuild(Enemies + "Variety/CursedSpirit.prefab", Spec.MakeOutlaw(1.65f, m["spectral"], "Attack02", "Idle01", floating: true));
                Rebuild(Enemies + "Variety/HollowShade.prefab", Spec.Human(Night + "Crawlmaster.fbx", 1.75f, m["ghoul"], "Zombie_Idle_Loop", "Zombie_Walk_Fwd_Loop", "Zombie_Scratch", "Hit_Chest", "Death01"));
                Rebuild(Enemies + "Variety/ArcaneGuardian.prefab", Spec.MakeOutlaw(2.45f, m["guardian"], "Attack01", "Idle02"));
                Rebuild(Enemies + "Variety/AbyssalHorror.prefab", Spec.Human(Night + "Gydedmany.fbx", 2.55f, m["abyss"], "Zombie_Idle_Loop", "Zombie_Walk_Fwd_Loop", "Zombie_Scratch", "Hit_Knockback", "Death01"));
                var hunter = Spec.Human(RangerPath + "Male_Ranger.fbx", 1.9f, m["hunter"], "Sword_Idle", "Walk_Loop", "Sword_Regular_A", "Hit_Chest", "Death01");
                hunter.Skin = m["hunterSkin"]; hunter.Sword = true; Rebuild(Enemies + "Variety/CorruptedKnight.prefab", hunter);
                AssetDatabase.SaveAssets();
                var warden = Spec.MakeOutlaw(2.55f, m["warden"], "Attack00", "Idle02");
                warden.Strikes = new[] { "Attack00", "Attack01", "Attack02" }.Select(Spec.OutlawClip).ToArray();
                Boss("Assets/_Project/World14E/SanctumThroughRegion.unity", "TheLastWarden", warden);
                var unremembered = Spec.Human(Night + "Gydedmany.fbx", 3.1f, m["unremembered"], "Idle_Loop", "Walk_Loop", "Zombie_Scratch", "Hit_Knockback", "Death01");
                unremembered.Strikes = new[] { "Zombie_Scratch", "Punch_Cross", "Sword_Regular_C" }.Select(Spec.UalClip).ToArray();
                Boss("Assets/_Project/World14E/HeartRegion.unity", "TheUnremembered", unremembered);
                Lineup();
                Debug.Log("HOLLOW_22_ENEMIES_OK"); EditorApplication.Exit(0);
            }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        // ---------------------------------------------------------------- imports
        static void ConfigureImports()
        {
            AssetDatabase.Refresh();
            string outlawModel = Outlaw + "SkeletonOutlaw.fbx";
            Generic(outlawModel, null);
            var avatar = AssetDatabase.LoadAllAssetsAtPath(outlawModel).OfType<Avatar>().First();
            foreach (var path in Directory.GetFiles(Outlaw, "SkeletonOutlaw@*.fbx")) Generic(path.Replace('\\', '/'), avatar);
            foreach (var path in new[] { Ual + "UAL1.fbx", Ual + "UAL2.fbx", Night + "Gydedmany.fbx", Night + "Crawlmaster.fbx", RangerPath + "Male_Ranger.fbx" }) Humanoid(path);
            foreach (var tex in Directory.GetFiles(Root, "*.*", SearchOption.AllDirectories).Where(p => p.EndsWith(".png") || p.EndsWith(".jpg")))
            {
                var ti = (TextureImporter)AssetImporter.GetAtPath(tex.Replace('\\', '/')); if (ti == null) continue;
                bool normal = tex.Contains("_NORM"); ti.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
                ti.maxTextureSize = 1024; ti.SaveAndReimport();
            }
        }
        static void Clips(ModelImporter importer, bool humanoid)
        {
            var clips = importer.defaultClipAnimations;
            foreach (var c in clips)
            {
                c.events = Array.Empty<AnimationEvent>();
                string n = c.name.ToLowerInvariant();
                c.loopTime = n.Contains("loop") || n.Contains("idle") || n.Contains("walk") || n.Contains("run") || n.Contains("sprint");
                c.lockRootRotation = c.lockRootHeightY = c.lockRootPositionXZ = true;
                c.keepOriginalOrientation = c.keepOriginalPositionY = c.keepOriginalPositionXZ = true;
                if (humanoid) c.heightFromFeet = false;
                else Polish23Setup.TrimClip(c); // Outlaw takes loop their action; keep one action per clip.
            }
            importer.clipAnimations = clips;
        }
        static void Common(ModelImporter m)
        {
            m.importCameras = m.importLights = false; m.addCollider = false; m.materialImportMode = ModelImporterMaterialImportMode.None;
            m.animationCompression = ModelImporterAnimationCompression.Optimal; m.importBlendShapes = false;
        }
        static void Generic(string path, Avatar source)
        {
            var m = (ModelImporter)AssetImporter.GetAtPath(path); Common(m);
            m.animationType = ModelImporterAnimationType.Generic; m.optimizeGameObjects = false;
            if (source != null) { m.avatarSetup = ModelImporterAvatarSetup.CopyFromOther; m.sourceAvatar = source; }
            else m.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            // Root motion goes to the hips' parent so walk/run cycles stay in place for the AI-driven actor.
            m.motionNodeName = "<Root Transform>";
            m.SaveAndReimport(); Clips(m, false); m.SaveAndReimport();
        }
        static readonly Dictionary<string, string> NightBones = new Dictionary<string, string>
        {
            { "Hips", "Hips" }, { "Spine", "Spine" }, { "Chest", "Chest" }, { "Neck", "Neck" }, { "Head", "Head" },
            { "LeftShoulder", "Left shoulder" }, { "LeftUpperArm", "Left arm" }, { "LeftLowerArm", "Left elbow" }, { "LeftHand", "Left wrist" },
            { "RightShoulder", "Right shoulder" }, { "RightUpperArm", "Right arm" }, { "RightLowerArm", "Right elbow" }, { "RightHand", "Right wrist" },
            { "LeftUpperLeg", "Left leg" }, { "LeftLowerLeg", "Left knee" }, { "LeftFoot", "Left ankle" },
            { "RightUpperLeg", "Right leg" }, { "RightLowerLeg", "Right knee" }, { "RightFoot", "Right ankle" },
        };
        static void Humanoid(string path)
        {
            var m = (ModelImporter)AssetImporter.GetAtPath(path); Common(m);
            m.animationType = ModelImporterAnimationType.Human; m.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel; m.optimizeGameObjects = false;
            m.SaveAndReimport();
            if (path.Contains("/Nightmare/"))
            {
                // Explicit mapping for the VRChat-style bone names; keep Unity's captured T-pose skeleton.
                var desc = m.humanDescription;
                desc.human = NightBones.Select(p => new HumanBone { humanName = p.Key, boneName = p.Value, limit = new HumanLimit { useDefaultValues = true } }).ToArray();
                m.humanDescription = desc; m.SaveAndReimport();
            }
            else { Clips(m, true); m.SaveAndReimport(); }
            var avatar = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().FirstOrDefault();
            Debug.Log("HOLLOW_22_AVATAR " + path + " human=" + (avatar != null && avatar.isHuman) + " valid=" + (avatar != null && avatar.isValid));
            if (avatar == null || !avatar.isValid || !avatar.isHuman) throw new Exception("Humanoid avatar failed: " + path);
        }

        // ---------------------------------------------------------------- materials
        static Dictionary<string, Material> Materials()
        {
            var bone = BoneTexture();
            var organic = AssetDatabase.LoadAssetAtPath<Texture2D>(Night + "Organic_Matter_002_COLOR.jpg");
            var organicN = AssetDatabase.LoadAssetAtPath<Texture2D>(Night + "Organic_Matter_002_NORM.jpg");
            var axe = AssetDatabase.LoadAssetAtPath<Texture2D>(Outlaw + "Axe00.png");
            var d = new Dictionary<string, Material>
            {
                ["bone"] = Lit("Outlaw_Bone", bone, null, new Color(.86f, .83f, .76f), .25f),
                ["knight"] = Lit("Outlaw_Knight", bone, null, new Color(.62f, .62f, .66f), .35f, .25f),
                ["ash"] = Lit("Outlaw_Ash", bone, null, new Color(.68f, .64f, .6f), .18f),
                ["axe"] = Lit("Outlaw_Axe", axe, null, new Color(.75f, .74f, .72f), .5f, .6f),
                ["ghoul"] = Lit("Night_Ghoul", organic, organicN, new Color(.5f, .47f, .42f), .3f),
                ["stone"] = Lit("Night_Guardian", organic, organicN, new Color(.42f, .45f, .5f), .2f),
                ["abyss"] = Lit("Night_Abyss", organic, organicN, new Color(.36f, .2f, .24f), .35f),
                ["guardian"] = Lit("Outlaw_Guardian", bone, null, new Color(.46f, .52f, .6f), .3f, .4f),
                ["unremembered"] = Lit("Night_Unremembered", organic, organicN, new Color(.2f, .19f, .22f), .3f),
                ["warden"] = Lit("Outlaw_Warden", bone, null, new Color(.56f, .57f, .62f), .35f, 0),
                ["hunter"] = Lit("Ranger_Oathless", AssetDatabase.LoadAssetAtPath<Texture2D>(RangerPath + "T_Ranger_3_BaseColor.png"), AssetDatabase.LoadAssetAtPath<Texture2D>(RangerPath + "T_Ranger_Normal.png"), new Color(.36f, .33f, .36f), .3f, 0, 1),
                ["hunterSkin"] = Lit("Ranger_HollowSkin", AssetDatabase.LoadAssetAtPath<Texture2D>(RangerPath + "T_Regular_Male_Dark_BaseColor.png"), null, new Color(.55f, .58f, .56f), .2f),
            };
            foreach (var key in new[] { "warden", "unremembered" }) d[key].DisableKeyword("_EMISSION");
            foreach (var key in new[] { "guardian" }) { d[key].EnableKeyword("_EMISSION"); d[key].SetColor("_EmissionColor", key == "warden" ? new Color(.05f, .01f, 0) : key == "guardian" ? new Color(0, .03f, .06f) : new Color(.03f, 0, .05f)); }
            var s = Lit("Outlaw_Spectral", bone, null, new Color(.55f, .85f, 1f, .55f), .6f);
            s.SetFloat("_Surface", 1); s.SetFloat("_Blend", 0); s.SetOverrideTag("RenderType", "Transparent");
            s.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); s.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            s.SetFloat("_ZWrite", 0); s.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); s.renderQueue = 3000;
            s.EnableKeyword("_EMISSION"); s.SetColor("_EmissionColor", new Color(.12f, .35f, .45f)); s.SetTexture("_EmissionMap", bone);
            s.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            d["spectral"] = s;
            foreach (var key in new[] { "bone", "knight", "ash" }) { d[key].EnableKeyword("_EMISSION"); d[key].SetColor("_EmissionColor", Color.black); }
            return d;
        }
        static Material Lit(string name, Texture2D tex, Texture2D normal, Color tint, float smooth, float metal = 0, float tiling = 2)
        {
            string path = Root + "/" + name + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) { mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(mat, path); }
            mat.shader = Shader.Find("Universal Render Pipeline/Lit");
            mat.SetTexture("_BaseMap", tex); mat.SetColor("_BaseColor", tint); mat.SetFloat("_Smoothness", smooth); mat.SetFloat("_Metallic", metal);
            if (normal != null) { mat.SetTexture("_BumpMap", normal); mat.EnableKeyword("_NORMALMAP"); mat.SetTextureScale("_BaseMap", Vector2.one * tiling); }
            EditorUtility.SetDirty(mat); return mat;
        }
        // Outlaw texture with the bright green crest re-dyed to dried blood, so the skeleton reads grim rather than punk.
        static Texture2D BoneTexture()
        {
            string src = Outlaw + "SkeletonOutlaw00.png", dst = Outlaw + "SkeletonOutlaw_Hollow.png";
            var ti = (TextureImporter)AssetImporter.GetAtPath(src); ti.isReadable = true; ti.SaveAndReimport();
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(src);
            var px = tex.GetPixels();
            for (int i = 0; i < px.Length; i++)
            {
                var c = px[i]; Color.RGBToHSV(c, out float h, out float s, out float v);
                if (h > .17f && h < .45f && s > .35f) px[i] = Color.HSVToRGB(.99f, .55f, v * .38f);
            }
            var o = new Texture2D(tex.width, tex.height, TextureFormat.RGBA32, true); o.SetPixels(px); o.Apply();
            File.WriteAllBytes(dst, o.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(o);
            ti.isReadable = false; ti.SaveAndReimport(); AssetDatabase.ImportAsset(dst);
            var di = (TextureImporter)AssetImporter.GetAtPath(dst); di.maxTextureSize = 2048; di.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(dst);
        }

        // ---------------------------------------------------------------- prefabs
        sealed class Spec
        {
            public string Model; public float Height; public Material Material, Skin; public bool Floating, IsOutlaw, Sword;
            public AnimationClip[] Strikes;
            public AnimationClip Idle, Walk, Attack, Hit, Death;
            public static AnimationClip OutlawClip(string n) => AssetDatabase.LoadAllAssetsAtPath(Outlaw + "SkeletonOutlaw@" + n + ".fbx").OfType<AnimationClip>().First(c => !c.name.StartsWith("__"));
            public static AnimationClip UalClip(string n)
            {
                foreach (var f in new[] { "UAL1.fbx", "UAL2.fbx" })
                {
                    var c = AssetDatabase.LoadAllAssetsAtPath(Ual + f).OfType<AnimationClip>().Where(x => !x.name.StartsWith("__preview__")).OrderBy(x => x.name == n ? 0 : 1).FirstOrDefault(x => x.name.EndsWith("|" + n) || x.name == n);
                    if (c != null) return c;
                }
                throw new Exception("Missing UAL clip " + n);
            }
            public static Spec MakeOutlaw(float h, Material m, string attack, string idle = "Idle00", bool floating = false) => new Spec
            { Model = EnemyOverhaul22.Outlaw + "SkeletonOutlaw.fbx", Height = h, Material = m, Floating = floating, IsOutlaw = true,
              Idle = OutlawClip(idle), Walk = OutlawClip(floating ? "Walk00" : "Run00"), Attack = OutlawClip(attack), Hit = OutlawClip("Damage00"), Death = OutlawClip(floating ? "Dead01" : "Dead00") };
            public static Spec Human(string model, float h, Material m, string idle, string walk, string attack, string hit, string death) => new Spec
            { Model = model, Height = h, Material = m, Idle = UalClip(idle), Walk = UalClip(walk), Attack = UalClip(attack), Hit = UalClip(hit), Death = UalClip(death) };
        }

        static void Rebuild(string prefabPath, Spec spec)
        {
            var root = PrefabUtility.LoadPrefabContents(prefabPath);
            try { Install(root, spec); PrefabUtility.SaveAsPrefabAsset(root, prefabPath); Debug.Log("HOLLOW_22_REBUILT " + prefabPath); }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        static void Boss(string scenePath, string name, Spec spec)
        {
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            var boss = UnityEngine.Object.FindObjectsByType<LastWarden>(FindObjectsInactive.Include, FindObjectsSortMode.None).Single(b => b.name == name);
            var so = new SerializedObject(boss); var rune = (GameObject)so.FindProperty("lastStandRune").objectReferenceValue;
            var v = boss.GetComponent<EnemyVisualAdapter>();
            if (rune != null && v.pivot != null && rune.transform.IsChildOf(v.pivot)) rune.transform.SetParent(boss.transform, true);
            Install(boss.gameObject, spec);
            v.strikeClips = spec.Strikes; v.attackClip = spec.Strikes[0];
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            Debug.Log("HOLLOW_22_BOSS " + name);
        }

        // Pose-correct measurement: sample the idle in AnimationMode (works for humanoid), bake skinned meshes, measure in pivot space.
        static Bounds Measure(GameObject model, Transform space, AnimationClip clip)
        {
            AnimationMode.StartAnimationMode();
            try
            {
                AnimationMode.BeginSampling(); AnimationMode.SampleAnimationClip(model, clip, 0); AnimationMode.EndSampling();
                bool any = false; var b = new Bounds();
                void Add(Vector3 world) { var p = space.InverseTransformPoint(world); if (!any) { b = new Bounds(p, Vector3.zero); any = true; } else b.Encapsulate(p); }
                foreach (var smr in model.GetComponentsInChildren<SkinnedMeshRenderer>())
                {
                    var mesh = new Mesh(); smr.BakeMesh(mesh, false);
                    foreach (var vtx in mesh.vertices) Add(smr.transform.position + smr.transform.rotation * vtx);
                    UnityEngine.Object.DestroyImmediate(mesh);
                }
                foreach (var mr in model.GetComponentsInChildren<MeshRenderer>())
                { var rb = mr.bounds; Add(rb.min); Add(rb.max); }
                return b;
            }
            finally { AnimationMode.StopAnimationMode(); }
        }

        static void Install(GameObject root, Spec spec)
        {
            var v = root.GetComponent<EnemyVisualAdapter>(); if (v == null) throw new Exception("No visual adapter on " + root.name);
            if (v.pivot != null) UnityEngine.Object.DestroyImmediate(v.pivot.gameObject);
            var pivot = new GameObject("MonsterPresentation22").transform; pivot.SetParent(root.transform, false);
            var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(spec.Model));
            PrefabUtility.UnpackPrefabInstance(model, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            model.transform.SetParent(pivot, false); model.name = "Model";
            var axe = AssetDatabase.LoadAssetAtPath<Material>(Root + "/Outlaw_Axe.mat");
            foreach (var r in model.GetComponentsInChildren<Renderer>(true))
            {
                string n = r.name.ToLowerInvariant();
                bool weapon = spec.IsOutlaw && n.Contains("axe");
                var mat = weapon && spec.Material.name != "Outlaw_Spectral" ? axe : spec.Skin != null && (n.Contains("head") && !n.Contains("hood") || n.Contains("arms") && !n.Contains("bracer")) ? spec.Skin : spec.Material;
                r.sharedMaterials = r.sharedMaterials.Select(_ => mat).ToArray();
                r.shadowCastingMode = spec.Floating ? UnityEngine.Rendering.ShadowCastingMode.Off : UnityEngine.Rendering.ShadowCastingMode.On;
            }
            var animator = model.GetComponent<Animator>(); if (animator == null) animator = model.AddComponent<Animator>();
            var b = Measure(model, pivot, spec.Idle);
            float scale = spec.Height / Mathf.Max(.01f, b.size.y);
            model.transform.localScale *= scale;
            model.transform.localPosition = new Vector3(-b.center.x * scale, -b.min.y * scale + (spec.Floating ? .55f : 0), -b.center.z * scale);
            if (spec.Sword)
            {
                var hand = model.GetComponentsInChildren<Transform>(true).First(x => x.name == "hand_r");
                var sword = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Art/Monsters/LastWarden/Sword.fbx"));
                PrefabUtility.UnpackPrefabInstance(sword, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
                foreach (var a in sword.GetComponentsInChildren<Animator>()) UnityEngine.Object.DestroyImmediate(a);
                sword.name = "OathlessBlade"; sword.transform.SetParent(hand, false);
                var sb = sword.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((x, y) => { x.Encapsulate(y); return x; });
                float len = Mathf.Max(sb.size.x, sb.size.y, sb.size.z);
                sword.transform.localScale *= 1.05f / Mathf.Max(.001f, len) * sword.transform.localScale.x / Mathf.Max(.0001f, sword.transform.lossyScale.x);
                sword.transform.localRotation = Quaternion.Euler(0, 0, 90); sword.transform.localPosition = Vector3.zero;
                foreach (var r in sword.GetComponentsInChildren<Renderer>()) r.sharedMaterials = r.sharedMaterials.Select(_ => AssetDatabase.LoadAssetAtPath<Material>(Root + "/Outlaw_Axe.mat")).ToArray();
            }
            v.pivot = pivot; v.animator = animator; v.presentation = spec.Floating ? EnemyVisualAdapter.Presentation.Ghost : EnemyVisualAdapter.Presentation.Skeleton;
            v.idle = spec.Idle; v.locomotion = spec.Walk; v.hit = spec.Hit; v.death = spec.Death; v.attackClip = spec.Attack; v.attackBone = null; v.strikeClips = null;
            var fb = root.GetComponent<EncounterFeedback>();
            if (fb != null) { var so = new SerializedObject(fb); var p = so.FindProperty("visual"); if (p != null) { p.objectReferenceValue = pivot; so.ApplyModifiedPropertiesWithoutUndo(); } }
            Debug.Log("HOLLOW_22_FIT " + root.name + " scale=" + scale.ToString("F3") + " size=" + b.size);
        }

        // ---------------------------------------------------------------- verification render
        static void Lineup()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            string[] names = { "LostSkeleton", "Variety/SkeletonKnight", "Variety/SkeletonArcher", "ArcaneWisp", "Variety/HollowShade", "Variety/ArcaneGuardian", "Variety/AbyssalHorror", "Variety/GiantSpider", "Variety/CorruptedKnight" };
            var actors = new List<EnemyVisualAdapter>();
            for (int i = 0; i < names.Length; i++)
            {
                var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Enemies + names[i] + ".prefab"));
                go.transform.position = new Vector3((i - (names.Length - 1) / 2f) * 1.9f, 0, 0); go.transform.rotation = Quaternion.Euler(0, 180 + (i % 2 == 0 ? 20 : -20), 0);
                actors.Add(go.GetComponent<EnemyVisualAdapter>());
            }
            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane); floor.transform.localScale = Vector3.one * 4;
            floor.GetComponent<Renderer>().sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = new Color(.18f, .18f, .2f) };
            var sun = new GameObject("Sun").AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = 1.6f; sun.transform.rotation = Quaternion.Euler(40, 150, 0); sun.shadows = LightShadows.Soft;
            RenderSettings.ambientLight = new Color(.35f, .36f, .42f);
            var cam = new GameObject("Cam").AddComponent<Camera>(); cam.transform.position = new Vector3(0, 1.6f, -10.5f); cam.transform.LookAt(new Vector3(0, 1.05f, 0)); cam.fieldOfView = 42;
            cam.backgroundColor = new Color(.08f, .08f, .1f); cam.clearFlags = CameraClearFlags.SolidColor;
            foreach (var (label, pick) in new (string, Func<EnemyVisualAdapter, AnimationClip>)[] { ("idle", a => a.idle), ("attack", a => a.attackClip) })
            {
                AnimationMode.StartAnimationMode(); AnimationMode.BeginSampling();
                foreach (var a in actors) { var c = pick(a) ?? a.idle; if (c != null) AnimationMode.SampleAnimationClip(a.animator.gameObject, c, label == "attack" ? c.length * .45f : 0); }
                AnimationMode.EndSampling();
                var rt = new RenderTexture(2200, 720, 24); cam.targetTexture = rt; cam.Render();
                RenderTexture.active = rt; var shot = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false); shot.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); shot.Apply();
                File.WriteAllBytes("D:/the hollow/Logs/qa/lineup_" + label + ".png", shot.EncodeToPNG());
                RenderTexture.active = null; cam.targetTexture = null; UnityEngine.Object.DestroyImmediate(rt); UnityEngine.Object.DestroyImmediate(shot);
                AnimationMode.StopAnimationMode();
            }
        }
    }
}

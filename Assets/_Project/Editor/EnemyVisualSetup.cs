using System;
using System.IO;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    public static class EnemyVisualSetup
    {
        public const string Root = "Assets/_Project/Art/Monsters";
        public const string Evidence = "D:/HollowMonster12C2/Evidence";
        const string Source = "D:/THEHOLLOWmonster/";
        const string K = "KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/";
        const string C = "Creatures_FBX/Creatures/";
        const string Q = "Knight by @Quaternius-20261026T005218Z-1-001/Knight by @Quaternius/";
        const string U = "Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/";
        public static readonly string[] Names = { "LostSkeleton", "MireCrawler", "ArcaneWisp", "LastWarden", "Unremembered" };
        public static int Gate => int.Parse(Environment.GetCommandLineArgs().SkipWhile(x => x != "-hollowGate").Skip(1).First());
        static string folder;
        static string Copy(string source, string name = null)
        {
            string dest = folder + "/" + (name ?? Path.GetFileName(source));
            if (!File.Exists(dest)) File.Copy(Source + source, dest);
            if (!File.ReadAllBytes(dest).SequenceEqual(File.ReadAllBytes(Source + source))) throw new Exception("Source mismatch " + dest);
            File.AppendAllText(Evidence + "/imports.tsv", source + "\t" + dest + "\n");
            AssetDatabase.ImportAsset(dest, ImportAssetOptions.ForceSynchronousImport);
            if (dest.EndsWith(".fbx"))
            {
                var importer = (ModelImporter)AssetImporter.GetAtPath(dest);
                importer.animationType = ModelImporterAnimationType.Generic;
                importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                importer.preserveHierarchy = true; importer.optimizeGameObjects = false;
                importer.importCameras = importer.importLights = false; importer.addCollider = false;
                importer.materialImportMode = ModelImporterMaterialImportMode.None;
                importer.animationCompression = ModelImporterAnimationCompression.Off;
                var clips = importer.defaultClipAnimations;
                foreach (var clip in clips) { clip.events = Array.Empty<AnimationEvent>(); clip.keepOriginalPositionXZ = true; clip.keepOriginalPositionY = true; clip.keepOriginalOrientation = true; clip.lockRootPositionXZ = true; clip.lockRootHeightY = true; clip.lockRootRotation = true; }
                importer.clipAnimations = clips; importer.SaveAndReimport();
            }
            else if (dest.EndsWith(".png"))
            { var importer = (TextureImporter)AssetImporter.GetAtPath(dest); importer.maxTextureSize = 1024; importer.SaveAndReimport(); }
            return dest;
        }
        static AnimationClip Clip(string path, string name) => AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().Single(c => c.name == name);
        static GameObject Model(string path, Transform parent)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path));
            PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            go.transform.SetParent(parent, false); return go;
        }
        static Transform Bone(GameObject model, string name) => model.GetComponentsInChildren<Transform>(true).Single(t => t.name == name);
        static void Attach(GameObject model, string path, string socket, Material material)
        {
            var go = Model(path, Bone(model, socket));
            // Knight bones carry FBX centimetre scale; props also contain their own x100 conversion.
            if (path.Contains("/LastWarden/"))
            {
                go.transform.localScale *= socket == "Palm.R" ? .007f : .01f;
                go.transform.localPosition = Vector3.up * (socket == "Head" ? .008f : socket == "Neck" ? .003f : 0);
            }
            foreach (var a in go.GetComponentsInChildren<Animator>()) UnityEngine.Object.DestroyImmediate(a);
            Paint(go, material);
        }
        static void Paint(GameObject go, Material material)
        { foreach (var r in go.GetComponentsInChildren<Renderer>(true)) r.sharedMaterials = r.sharedMaterials.Select(_ => material).ToArray(); }
        public static void InspectKnight()
        {
            EditorSceneManager.OpenScene(Stage04Generator.ScenePath);
            var v = UnityEngine.Object.FindAnyObjectByType<EnemyVisualAdapter>();
            v.idle.SampleAnimation(v.animator.gameObject, 0);
            foreach (var r in v.pivot.GetComponentsInChildren<Renderer>()) Debug.Log("KNIGHT_GEOMETRY " + r.name + " bounds=" + r.bounds + " pos=" + r.transform.position + " scale=" + r.transform.lossyScale + " parent=" + r.transform.parent.name);
            foreach (var t in v.pivot.GetComponentsInChildren<Transform>().Where(t => new[] { "Head", "Neck", "Palm.R", "Helmet1", "ShoulderPads", "Sword" }.Contains(t.name))) Debug.Log("KNIGHT_SOCKET " + t.name + " pos=" + t.position + " local=" + t.localPosition + " scale=" + t.lossyScale + " rot=" + t.eulerAngles);
            EditorApplication.Exit(0);
        }
        public static void RepairKnightAttachments()
        {
            EditorSceneManager.OpenScene(Stage04Generator.ScenePath);
            var v = UnityEngine.Object.FindAnyObjectByType<EnemyVisualAdapter>();
            foreach (string name in new[] { "Helmet1", "ShoulderPads", "Sword" })
            {
                var t = v.pivot.GetComponentsInChildren<Transform>().Single(t => t.name == name && (t.parent.name == "Head" || t.parent.name == "Neck" || t.parent.name == "Palm.R"));
                t.localScale = Vector3.one * (name == "Sword" ? .007f : .01f);
                t.localPosition = Vector3.up * (name == "Helmet1" ? .008f : name == "ShoulderPads" ? .003f : 0);
            }
            EditorSceneManager.SaveScene(v.gameObject.scene); AssetDatabase.SaveAssets(); EditorApplication.Exit(0);
        }
        public static void InstallGate()
        {
            int index = Gate - 1;
            Directory.CreateDirectory(Evidence); folder = Root + "/" + Names[index]; Directory.CreateDirectory(folder); AssetDatabase.Refresh();
            string path, texture = null;
            AnimationClip idle, move, hit = null, death, attack = null;
            if (index == 0)
            {
                path = Copy(K + "characters/fbx/Skeleton_Warrior.fbx");
                string general = Copy(K + "Animations/fbx/Rig_Medium/Rig_Medium_General.fbx");
                string movement = Copy(K + "Animations/fbx/Rig_Medium/Rig_Medium_MovementBasic.fbx");
                idle = Clip(general, "Idle_A"); move = Clip(movement, "Walking_A"); hit = Clip(general, "Hit_A"); death = Clip(general, "Death_A");
                texture = Copy(K + "characters/fbx/skeleton_texture.png"); Copy(K + "assets/fbx(unity)/Skeleton_Blade.fbx");
            }
            else if (index == 1)
            {
                path = Copy(C + "Beasts/Models/Leech.fbx");
                var paths = new[] { "Idle", "Crawl", "Lunge", "Hit", "Death" }.Select(n => Copy(C + "Beasts/Models/Anims/Leech@" + n + ".fbx")).ToArray();
                AnimationClip Only(int i) => AssetDatabase.LoadAllAssetsAtPath(paths[i]).OfType<AnimationClip>().Single(c => !c.name.StartsWith("__"));
                idle = Only(0); move = Only(1); attack = Only(2); hit = Only(3); death = Only(4); texture = Copy(C + "Beasts/Textures/T_Leech.png");
            }
            else if (index == 3)
            {
                path = Copy(Q + "FBX/KnightCharacter.fbx"); idle = Clip(path, "HumanArmature|Idle_swordRight"); move = Clip(path, "HumanArmature|Walking"); death = Clip(path, "HumanArmature|Death");
                foreach (string n in new[] { "Helmet1", "ShoulderPads", "Sword" }) Copy(Q + "FBX/" + n + ".fbx");
            }
            else
            {
                path = Copy(U + (index == 2 ? "Flying/FBX/Ghost_Skull.fbx" : "Big/FBX/Demon.fbx"));
                idle = Clip(path, "CharacterArmature|" + (index == 2 ? "Flying_Idle" : "Idle"));
                move = Clip(path, "CharacterArmature|" + (index == 2 ? "Fast_Flying" : "Walk"));
                hit = Clip(path, "CharacterArmature|HitReact"); death = Clip(path, "CharacterArmature|Death");
                if (index == 4) attack = Clip(path, "CharacterArmature|Punch");
                texture = Copy(U + "Atlas_Monsters.png");
            }
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); mat.name = Names[index] + "_Weathered";
            mat.SetColor("_BaseColor", new[] { new Color(.72f,.72f,.66f), new Color(.55f,.63f,.50f), new Color(.48f,.65f,.68f), new Color(.30f,.34f,.38f), new Color(.28f,.22f,.30f) }[index]);
            mat.SetFloat("_Smoothness", .22f); mat.SetFloat("_Metallic", index == 3 ? .55f : .08f);
            if (texture != null) mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(texture));
            if (index == 2 || index == 4) { mat.EnableKeyword("_EMISSION"); mat.SetColor("_EmissionColor", index == 2 ? new Color(.025f,.065f,.07f) : new Color(.025f,.006f,.035f)); }
            string matPath = folder + "/" + mat.name + ".mat";
            var existingMaterial = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (existingMaterial == null) AssetDatabase.CreateAsset(mat, matPath);
            else { EditorUtility.CopySerialized(mat, existingMaterial); UnityEngine.Object.DestroyImmediate(mat); mat = existingMaterial; }
            string prefab = "Assets/_Project/Prefabs/Enemies/" + Names[index] + ".prefab";
            GameObject actor;
            if (index < 3) actor = PrefabUtility.LoadPrefabContents(prefab);
            else { EditorSceneManager.OpenScene(index == 3 ? Stage04Generator.ScenePath : Stage05Generator.ScenePath); actor = UnityEngine.Object.FindAnyObjectByType<LastWarden>().gameObject; }
            if (actor.GetComponent<EnemyVisualAdapter>() != null) throw new Exception("Already installed; restore checkpoint before rerunning installer");
            var feedbackComponent = actor.GetComponent<EncounterFeedback>();
            var feedback = feedbackComponent != null ? new SerializedObject(feedbackComponent) : null;
            var bossData = index >= 3 ? new SerializedObject(actor.GetComponent<LastWarden>()) : null;
            var old = feedback != null ? (Transform)feedback.FindProperty("visual").objectReferenceValue : ((Transform)bossData.FindProperty("weapon").objectReferenceValue).parent;
            var rune = bossData != null ? (GameObject)bossData.FindProperty("lastStandRune").objectReferenceValue : null;
            // Keep legacy transforms/fileIDs for scene overrides and rollback, but hide their geometry.
            foreach (var renderer in old.GetComponentsInChildren<Renderer>(true)) if (rune == null || renderer.gameObject != rune) renderer.enabled = false;
            var pivot = new GameObject("MonsterPresentation").transform; pivot.SetParent(actor.transform, false);
            var model = Model(path, pivot); Paint(model, mat);
            var animator = model.GetComponent<Animator>() ?? model.AddComponent<Animator>();
            idle.SampleAnimation(model, 0);
            var renderers = model.GetComponentsInChildren<Renderer>(); var bounds = renderers[0].bounds;
            foreach (var r in renderers.Skip(1)) bounds.Encapsulate(r.bounds);
            float scale = index == 1 ? 1.35f / bounds.size.z : new[] { 1.65f, 1f, 1.05f, 2.25f, 2.6f }[index] / bounds.size.y;
            model.transform.localScale *= scale;
            model.transform.localPosition = new Vector3(-bounds.center.x * scale, -bounds.min.y * scale + (index == 2 ? .7f : 0), -bounds.center.z * scale);
            // Bounds above are world-space; compensate for scene-owned bosses' world origin.
            model.transform.localPosition += new Vector3(actor.transform.position.x * scale, actor.transform.position.y * scale, actor.transform.position.z * scale);
            var adapter = actor.AddComponent<EnemyVisualAdapter>(); adapter.presentation = (EnemyVisualAdapter.Presentation)index;
            adapter.pivot = pivot; adapter.animator = animator; adapter.idle = idle; adapter.locomotion = move; adapter.hit = hit; adapter.death = death; adapter.attackClip = attack;
            if (index == 0) { Attach(model, folder + "/Skeleton_Blade.fbx", "handslot.r", mat); adapter.attackBone = Bone(model, "upperarm.r"); }
            if (index == 3)
            {
                Attach(model, folder + "/Helmet1.fbx", "Head", mat); Attach(model, folder + "/ShoulderPads.fbx", "Neck", mat); Attach(model, folder + "/Sword.fbx", "Palm.R", mat);
                adapter.attackBone = Bone(model, "UpperArm.R");
            }
            if (feedback != null) { feedback.FindProperty("visual").objectReferenceValue = pivot; feedback.ApplyModifiedPropertiesWithoutUndo(); }
            if (index < 3) { PrefabUtility.SaveAsPrefabAsset(actor, prefab); PrefabUtility.UnloadPrefabContents(actor); }
            else EditorSceneManager.SaveScene(actor.scene);
            AssetDatabase.SaveAssets(); Debug.Log("HOLLOW_ENEMY_VISUAL_INSTALLED gate=" + (index + 1));
            EnemyVisualChecks.ValidateAssets(index + 1); EditorApplication.Exit(0);
        }
    }
}

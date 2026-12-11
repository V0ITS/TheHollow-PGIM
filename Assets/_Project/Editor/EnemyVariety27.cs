using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheHollowBelow.Enemies;
using UnityEditor;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    // Phase 27 enemy variety from already-downloaded packs (idempotent):
    // KayKit Skeletons props (CC0) give the shared Skeleton Outlaw body distinct silhouettes per role,
    // KevinIglesias Human Melee Animations FREE add humanoid hit/death/attack variants, and every
    // regular foe draws a random hit, death and (melee) attack clip from its variant set.
    public static class EnemyVariety27
    {
        const string KayKit = "D:/THEHOLLOWmonster/KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/";
        const string Kevin = "D:/THEHOLLOWanimation/KevinIglesias/Human Melee Animations FREE/Animations/Male/Combat/";
        const string Props = "Assets/_Project/Art/EnemyVariety/";
        const string KevinDir = "Assets/_Project/Art/Animations/KevinIglesias/";
        const string Outlaw = "Assets/_Project/Art/Enemies22/Outlaw/";
        const string Enemies = "Assets/_Project/Prefabs/Enemies/";
        const string Tag = "Kit27_";

        [MenuItem("Tools/The Hollow Below/Enemy Variety 27")]
        public static string Run()
        {
            var log = new System.Text.StringBuilder();
            foreach (var p in new[] { "Skeleton_Blade", "Skeleton_Staff", "Skeleton_Shield_Large_B", "Skeleton_Quiver" }) ImportProp(p);
            // Only hit/death: the KevinIglesias attack takes lean far off-axis on these rigs and hide the sword arm (checked in renders).
            foreach (var k in new[] { "HumanM@CombatDamage01", "HumanM@Death01" }) ImportKevin(k);
            AssetDatabase.Refresh();
            var iron = KitMaterial();

            System.Func<string, AnimationClip> O = n => AssetDatabase.LoadAllAssetsAtPath(Outlaw + "SkeletonOutlaw@" + n + ".fbx").OfType<AnimationClip>().First(c => !c.name.StartsWith("__"));
            System.Func<string, AnimationClip> K = n => AssetDatabase.LoadAllAssetsAtPath(KevinDir + n + ".fbx").OfType<AnimationClip>().First(c => !c.name.StartsWith("__"));
            var outlawHits = new[] { O("Damage00"), O("Damage01") }; var outlawDeaths = new[] { O("Dead00"), O("Dead01") };
            var outlawAttacks = new[] { O("Attack00"), O("Attack01"), O("Attack02") };

            Edit("LostSkeleton", log, (root, v) => { Variants(v, outlawHits, outlawDeaths, outlawAttacks); });
            Edit("Variety/SkeletonKnight", log, (root, v) =>
            {
                Variants(v, outlawHits, outlawDeaths, new[] { O("Attack00"), O("Attack01") });
                HideAxe(v, true);
                Hold(root, v, "Skeleton_Blade", "prop_R", iron, .95f, log);
                Shield(root, v, "Skeleton_Shield_Large_A", "prop_L", iron, .78f, log);
            });
            Edit("Variety/ArcaneGuardian", log, (root, v) =>
            {
                Variants(v, outlawHits, outlawDeaths, new[] { O("Attack00"), O("Attack01") });
                Shield(root, v, "Skeleton_Shield_Large_B", "prop_L", iron, .82f, log);
            });
            var wood = Solid("Kit27_Wood", new Color(.26f, .19f, .13f), 0, .2f);
            Edit("ArcaneWisp", log, (root, v) => { Variants(v, outlawHits, outlawDeaths, null); Staff(root, v, wood, 1.3f, log); });
            Edit("Variety/CursedSpirit", log, (root, v) =>
            {
                Variants(v, outlawHits, outlawDeaths, null);
                var violet = Recolor(BodyMaterial(v), "Spectral27_Violet", new Color(.62f, .42f, .9f));
                foreach (var r in v.animator.GetComponentsInChildren<Renderer>(true)) r.sharedMaterials = r.sharedMaterials.Select(m => m != null && m.name.Contains("pectral") ? violet : m).ToArray();
                Staff(root, v, wood, 1.3f, log);
            });
            Edit("Variety/SkeletonArcher", log, (root, v) => { Variants(v, outlawHits, outlawDeaths, null); Quiver(root, v, AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/Enemies22/Archer_Crossbow.mat") ?? wood, .62f, log); });

            System.Func<string, string, AnimationClip> U = (file, clip) => AssetDatabase.FindAssets(file + " t:Model").Select(AssetDatabase.GUIDToAssetPath).Where(p => Path.GetFileNameWithoutExtension(p) == file)
                .SelectMany(p => AssetDatabase.LoadAllAssetsAtPath(p).OfType<AnimationClip>()).First(c => c.name == clip);
            var kHits = new[] { K("HumanM@CombatDamage01"), U("UAL1", "Rig|Hit_Head") }; var kDeath = new[] { K("HumanM@Death01") };
            Edit("Variety/CorruptedKnight", log, (root, v) => Variants(v, kHits.Prepend(v.hit).ToArray(), kDeath.Prepend(v.death).ToArray(),
                new[] { v.attackClip, U("UAL2", "Armature|Sword_Regular_B") }));
            foreach (var n in new[] { "Variety/HollowShade", "Variety/AbyssalHorror" })
                Edit(n, log, (root, v) => Variants(v, kHits.Prepend(v.hit).ToArray(), kDeath.Prepend(v.death).ToArray(), null));
            AssetDatabase.SaveAssets();
            return log.ToString();
        }

        static void ImportProp(string name)
        {
            string dest = Props + name + ".fbx";
            if (!File.Exists(dest)) File.Copy(KayKit + "assets/fbx(unity)/" + name + ".fbx", dest);
            AssetDatabase.ImportAsset(dest, ImportAssetOptions.ForceSynchronousImport);
            var m = (ModelImporter)AssetImporter.GetAtPath(dest);
            m.importAnimation = false; m.animationType = ModelImporterAnimationType.None; m.addCollider = false;
            m.importCameras = m.importLights = false; m.materialImportMode = ModelImporterMaterialImportMode.None; m.SaveAndReimport();
        }

        static void ImportKevin(string rel)
        {
            string dest = KevinDir + Path.GetFileName(rel) + ".fbx";
            if (!File.Exists(dest)) File.Copy(Kevin + rel + ".fbx", dest);
            AssetDatabase.ImportAsset(dest, ImportAssetOptions.ForceSynchronousImport);
            var m = (ModelImporter)AssetImporter.GetAtPath(dest);
            m.animationType = ModelImporterAnimationType.Human; m.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            m.importCameras = m.importLights = false; m.materialImportMode = ModelImporterMaterialImportMode.None; m.addCollider = false;
            var clips = m.defaultClipAnimations;
            foreach (var c in clips)
            {
                c.loopTime = false; c.events = Array.Empty<AnimationEvent>();
                c.lockRootRotation = c.lockRootHeightY = c.lockRootPositionXZ = true;
                c.keepOriginalPositionY = c.keepOriginalPositionXZ = true;
                // The enemy rigs follow the UAL facing convention (model turned 180 in its pivot): turn these clips to match.
                c.keepOriginalOrientation = false; c.rotationOffset = 180;
            }
            m.clipAnimations = clips; m.SaveAndReimport();
        }

        static Material KitMaterial()
        {
            const string p = "Assets/_Project/Art/EnemyVariety/Kit27_Iron.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(p);
            if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, p); }
            m.SetColor("_BaseColor", new Color(.30f, .29f, .28f)); m.SetFloat("_Metallic", .55f); m.SetFloat("_Smoothness", .32f);
            EditorUtility.SetDirty(m); return m;
        }

        static Material Solid(string name, Color color, float metallic, float smooth)
        {
            string p = "Assets/_Project/Art/EnemyVariety/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(p);
            if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, p); }
            m.SetColor("_BaseColor", color); m.SetFloat("_Metallic", metallic); m.SetFloat("_Smoothness", smooth); EditorUtility.SetDirty(m); return m;
        }

        static Material BodyMaterial(EnemyVisualAdapter v) =>
            v.animator.GetComponentsInChildren<Renderer>(true).Where(r => r.enabled).Select(r => r.sharedMaterial).First(m => m != null);

        static Material Recolor(Material source, string name, Color tint)
        {
            string p = "Assets/_Project/Art/EnemyVariety/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(p);
            if (m == null) { m = new Material(source); AssetDatabase.CreateAsset(m, p); } else if (m != source) m.CopyPropertiesFromMaterial(source); // rerun: body already wears the recolour
            var c = source.GetColor("_BaseColor"); m.SetColor("_BaseColor", new Color(tint.r, tint.g, tint.b, c.a));
            if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", source.GetColor("_EmissionColor").maxColorComponent > 0 ? tint * .35f : Color.black);
            EditorUtility.SetDirty(m); return m;
        }

        static void Edit(string name, System.Text.StringBuilder log, Action<GameObject, EnemyVisualAdapter> change)
        {
            string path = Enemies + name + ".prefab"; var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var v = root.GetComponent<EnemyVisualAdapter>();
                foreach (var old in root.GetComponentsInChildren<Transform>(true).Where(t => t.name.StartsWith(Tag)).ToArray()) UnityEngine.Object.DestroyImmediate(old.gameObject);
                v.idle.SampleAnimation(v.animator.gameObject, v.idle.length * .3f);
                change(root, v);
                PrefabUtility.SaveAsPrefabAsset(root, path);
                log.Append(name + ": hit " + (v.hitVariants?.Length ?? 0) + ", death " + (v.deathVariants?.Length ?? 0) + ", attack " + (v.attackVariants?.Length ?? 0)
                    + (v.attackVariantContacts != null ? " [" + string.Join(" ", v.attackVariantContacts.Select(c => c.ToString("F2"))) + "]" : "") + "\n");
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        static void Variants(EnemyVisualAdapter v, AnimationClip[] hits, AnimationClip[] deaths, AnimationClip[] attacks)
        {
            v.hitVariants = hits?.Where(c => c != null).Distinct().ToArray();
            v.deathVariants = deaths?.Where(c => c != null).Distinct().ToArray();
            v.attackVariants = attacks?.Where(c => c != null).Distinct().ToArray();
            v.attackVariantContacts = v.attackVariants?.Select(Contact).ToArray();
            if (v.attackVariants != null && v.attackVariants.Length > 0)
            {
                int i = Array.IndexOf(v.attackVariants, v.attackClip);
                if (i >= 0) v.attackVariantContacts[i] = v.attackContact; // keep the hand-tuned value of the authored clip
            }
        }

        // Same rule as Polish23: contact = the frame of fastest pose change inside the swing.
        static float Contact(AnimationClip clip)
        {
            int frames = Mathf.Max(4, Mathf.RoundToInt(clip.length * clip.frameRate)); var energy = new float[frames + 1];
            foreach (var b in AnimationUtility.GetCurveBindings(clip))
            {
                if (b.propertyName.Contains("Scale") || b.propertyName.StartsWith("Root")) continue;
                var c = AnimationUtility.GetEditorCurve(clip, b); float prev = c.Evaluate(0);
                for (int f = 1; f <= frames; f++) { float x = c.Evaluate(f / (float)frames * clip.length); energy[f] += Mathf.Abs(x - prev); prev = x; }
            }
            int peak = 2; for (int f = 2; f <= frames - 2; f++) if (energy[f] > energy[peak]) peak = f;
            return Mathf.Clamp(peak / (float)frames, .15f, .7f);
        }

        static void HideAxe(EnemyVisualAdapter v, bool hide)
        { foreach (var r in v.animator.GetComponentsInChildren<Renderer>(true)) if (r.name.ToLowerInvariant().Contains("axe")) r.enabled = !hide; }

        static Transform Bone(EnemyVisualAdapter v, string name) => v.animator.GetComponentsInChildren<Transform>(true).First(t => t.name == name);

        static GameObject Place(string prop, Transform parent, Material mat)
        {
            var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Props + prop + ".fbx"));
            PrefabUtility.UnpackPrefabInstance(g, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            foreach (var a in g.GetComponentsInChildren<Animator>()) UnityEngine.Object.DestroyImmediate(a);
            g.name = Tag + prop; g.transform.SetParent(parent, false); g.transform.localPosition = Vector3.zero; g.transform.localRotation = Quaternion.identity;
            foreach (var r in g.GetComponentsInChildren<Renderer>()) { r.sharedMaterials = r.sharedMaterials.Select(_ => mat).ToArray(); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; }
            return g;
        }

        static Bounds WorldBounds(GameObject g) => g.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((a, b) => { a.Encapsulate(b); return a; });

        // Mesh-space extents of the prop (before any placement), used to find its long / flat axes.
        static Bounds LocalBounds(GameObject g)
        {
            var mf = g.GetComponentsInChildren<MeshFilter>().First(); var b = mf.sharedMesh.bounds; return b;
        }
        static Vector3 Axis(Bounds b, bool largest)
        {
            var s = b.size; int i = largest ? (s.x >= s.y && s.x >= s.z ? 0 : s.y >= s.z ? 1 : 2) : (s.x <= s.y && s.x <= s.z ? 0 : s.y <= s.z ? 1 : 2);
            var a = Vector3.zero; a[i] = 1; return a;
        }

        // Rotate so mesh-space localLong points along worldLong (localSide toward worldSide), then scale to a world length.
        static void Fit(GameObject g, float length, Vector3 localLong, Vector3 worldLong, Vector3 localSide, Vector3 worldSide)
        {
            var mf = g.GetComponentsInChildren<MeshFilter>().First().transform;
            var meshInG = Quaternion.Inverse(g.transform.rotation) * mf.rotation;
            var desired = Quaternion.LookRotation(worldLong, worldSide) * Quaternion.Inverse(Quaternion.LookRotation(localLong, localSide));
            g.transform.rotation = desired * Quaternion.Inverse(meshInG);
            float now = Vector3.Dot(Vector3.Scale(LocalBounds(g).size, Abs(mf.lossyScale)), Abs(localLong));
            g.transform.localScale *= length / Mathf.Max(.001f, now);
        }
        static Vector3 Abs(Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));

        // One-handed weapon: grip (mesh end nearest its pivot) in the hand, blade continuing along the original axe direction.
        static void Hold(GameObject root, EnemyVisualAdapter v, string prop, string bone, Material mat, float length, System.Text.StringBuilder log)
        {
            var hand = Bone(v, bone); var g = Place(prop, hand, mat); var b = LocalBounds(g);
            var axis = Axis(b, true); if (Vector3.Dot(b.center, axis) < 0) axis = -axis;
            // Idle guard: blade angled down and forward from the fist, then it follows the hand bone.
            Vector3 dir = (-root.transform.up * .75f + root.transform.forward * .6f + root.transform.right * .08f).normalized;
            var side = Vector3.Cross(dir, root.transform.right); if (side.sqrMagnitude < .01f) side = root.transform.forward;
            Fit(g, length, axis, dir, Axis(b, false), side.normalized);
            // Put the pivot-side end of the prop in the palm.
            var wb = WorldBounds(g); var grip = wb.center - dir * (Vector3.Dot(wb.size, Abs(dir)) * .5f - .06f);
            g.transform.position += hand.position - grip;
            log.Append("  " + prop + " on " + bone + "\n");
        }

        static void Shield(GameObject root, EnemyVisualAdapter v, string prop, string bone, Material mat, float size, System.Text.StringBuilder log)
        {
            var hand = Bone(v, bone); var g = Place(prop, hand, mat); var b = LocalBounds(g);
            var normal = Axis(b, false); var up = Axis(b, true);
            var outward = (-root.transform.right * .55f + root.transform.forward * .85f).normalized;
            Fit(g, size, up, root.transform.up, normal, outward);
            g.transform.position += hand.position + outward * .08f - WorldBounds(g).center;
            log.Append("  " + prop + " on " + bone + "\n");
        }

        static void Staff(GameObject root, EnemyVisualAdapter v, Material mat, float length, System.Text.StringBuilder log)
        {
            var hand = Bone(v, "prop_R"); var g = Place("Skeleton_Staff", hand, mat); var b = LocalBounds(g);
            var axis = Axis(b, true); if (Vector3.Dot(b.center, axis) < 0) axis = -axis;
            Fit(g, length, axis, root.transform.up, Axis(b, false), root.transform.forward);
            var wb = WorldBounds(g); var grip = wb.center - root.transform.up * (wb.size.y * .5f) + root.transform.up * (wb.size.y * .38f);
            g.transform.position += hand.position - grip;
            log.Append("  Skeleton_Staff on prop_R\n");
        }

        static void Quiver(GameObject root, EnemyVisualAdapter v, Material mat, float length, System.Text.StringBuilder log)
        {
            var chest = Bone(v, "ORG-chest"); var g = Place("Skeleton_Quiver", chest, mat); var b = LocalBounds(g);
            var axis = Axis(b, true);
            var lean = (root.transform.up + root.transform.right * .35f).normalized;
            Fit(g, length, axis, lean, Axis(b, false), -root.transform.forward);
            g.transform.position += chest.position - root.transform.forward * .2f - WorldBounds(g).center;
            log.Append("  Skeleton_Quiver on ORG-chest\n");
        }
    }
}

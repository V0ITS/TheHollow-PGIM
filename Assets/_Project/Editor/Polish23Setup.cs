using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheHollowBelow.Enemies;
using TheHollowBelow.Player;
using UnityEditor;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    // Combat/dungeon polish pass 23 (idempotent, re-runnable):
    // - Skeleton Outlaw FBX files each carry their action LOOPED across a 149-frame take (Attack00 = three swings,
    //   Dead00 = fall, stand back up, fall again...). Clips are trimmed to one action so a strike is one swing and a
    //   death ends on the ground instead of hovering on a re-rising frame.
    // - Per-clip contact points (fastest motion frame) so the authored swing lands on the gameplay hit.
    // - Casters (wisps) and the archer cast/shoot with the forward-thrust clip instead of a leaping axe attack; their
    //   axes are hidden and the archer carries the KayKit crossbow and fires a CrossbowBolt projectile.
    // - Ethan gets authored clips for heavy attacks, Greatsword/Battle Axe combos, Echo strike, Ember Flare and hits.
    // Unity.exe -batchmode -projectPath . -executeMethod TheHollowBelow.Editor.Polish23Setup.Run -quit
    public static class Polish23Setup
    {
        const string Outlaw = "Assets/_Project/Art/Enemies22/Outlaw/", Ual = "Assets/_Project/Art/Enemies22/UAL/";
        const string Enemies = "Assets/_Project/Prefabs/Enemies/";
        public const string BoltPrefab = Enemies + "CrossbowBoltProjectile.prefab";
        const string Vfx = "Assets/_Project/Art/VFX23/Resources/HollowVFX23";
        // Last frame of the first (complete) action in each looped take, measured by pose return-to-start / settling.
        public static readonly Dictionary<string, int> OutlawLastFrame = new Dictionary<string, int>
        {
            { "Attack00", 34 }, { "Attack01", 30 }, { "Attack02", 36 }, { "Damage00", 23 }, { "Damage01", 28 },
            { "Dead00", 45 }, { "Dead01", 48 }, { "Idle00", 59 }, { "Idle01", 81 }, { "Idle02", 54 }, { "Run00", 28 }, { "Walk00", 28 },
        };

        public static void Run()
        {
            try
            {
                ImportVfx(); TrimOutlaw(); var contact = Contacts();
                CreateBoltPrefab();
                foreach (var n in new[] { "LostSkeleton", "Variety/SkeletonKnight", "Variety/ArcaneGuardian" }) Enemy(n, contact, null, false, false);
                foreach (var n in new[] { "ArcaneWisp", "Variety/CursedSpirit" }) Enemy(n, contact, "Attack01", true, false);
                Enemy("Variety/SkeletonArcher", contact, "Attack01", true, true);
                Ethan();
                AssetDatabase.SaveAssets();
                Debug.Log("HOLLOW_23_SETUP_OK"); EditorApplication.Exit(0);
            }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        static void ImportVfx()
        {
            AssetDatabase.Refresh();
            foreach (var path in Directory.GetFiles(Vfx, "*.png"))
            {
                var ti = (TextureImporter)AssetImporter.GetAtPath(path.Replace('\\', '/'));
                ti.textureType = TextureImporterType.Default; ti.alphaSource = TextureImporterAlphaSource.FromInput; ti.alphaIsTransparency = true;
                ti.wrapMode = TextureWrapMode.Clamp; ti.mipmapEnabled = true; ti.maxTextureSize = 512; ti.sRGBTexture = true;
                ti.textureCompression = TextureImporterCompression.Compressed; ti.SaveAndReimport();
            }
        }

        // Applied here and by EnemyOverhaul22 whenever it rebuilds the Outlaw imports.
        public static void TrimClip(ModelImporterClipAnimation c)
        {
            if (!OutlawLastFrame.TryGetValue(c.name, out int last)) return;
            c.firstFrame = 0; c.lastFrame = last;
            c.loopPose = c.loopTime;
        }
        static void TrimOutlaw()
        {
            foreach (var path in Directory.GetFiles(Outlaw, "SkeletonOutlaw@*.fbx").Select(p => p.Replace('\\', '/')))
            {
                var m = (ModelImporter)AssetImporter.GetAtPath(path);
                var clips = m.clipAnimations; if (clips == null || clips.Length == 0) clips = m.defaultClipAnimations;
                foreach (var c in clips) TrimClip(c);
                m.clipAnimations = clips; m.SaveAndReimport();
                var clip = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().First(x => !x.name.StartsWith("__"));
                Debug.Log($"HOLLOW_23_TRIM {clip.name} frames={clip.length * clip.frameRate:F0} loop={clip.isLooping}");
            }
        }
        static AnimationClip OutlawClip(string n) => AssetDatabase.LoadAllAssetsAtPath(Outlaw + "SkeletonOutlaw@" + n + ".fbx").OfType<AnimationClip>().First(c => !c.name.StartsWith("__"));

        // Contact = the frame of fastest pose change inside the swing (skipping the very first/last frames).
        static Dictionary<string, float> Contacts()
        {
            var d = new Dictionary<string, float>();
            foreach (var n in new[] { "Attack00", "Attack01", "Attack02" })
            {
                var clip = OutlawClip(n); int frames = Mathf.RoundToInt(clip.length * clip.frameRate);
                var energy = new float[frames + 1];
                foreach (var b in AnimationUtility.GetCurveBindings(clip))
                {
                    if (b.propertyName.Contains("Scale")) continue;
                    var c = AnimationUtility.GetEditorCurve(clip, b); float prev = c.Evaluate(0);
                    for (int f = 1; f <= frames; f++) { float v = c.Evaluate(f / clip.frameRate); energy[f] += Mathf.Abs(v - prev); prev = v; }
                }
                int peak = 2; for (int f = 2; f <= frames - 2; f++) if (energy[f] > energy[peak]) peak = f;
                d[n] = Mathf.Clamp(peak / (float)frames, .15f, .7f);
                Debug.Log($"HOLLOW_23_CONTACT {n} peak={peak}/{frames} contact={d[n]:F2}");
            }
            return d;
        }

        static void CreateBoltPrefab()
        {
            var root = PrefabUtility.LoadPrefabContents(Enemies + "WispProjectile.prefab");
            try
            {
                root.name = "CrossbowBoltProjectile";
                var so = new SerializedObject(root.GetComponent<MagicProjectile>());
                so.FindProperty("look").enumValueIndex = (int)ProjectileLook.CrossbowBolt;
                // A bolt flies faster than a drifting spell (still slower than a sprint-dodge window allows).
                so.FindProperty("speed").floatValue = 6.5f;
                so.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, BoltPrefab);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        static Transform RightHand(Transform root)
        {
            var weapon = RangedCastPresentation.WeaponBone(root); if (weapon != null) return weapon;
            return null;
        }

        static void Enemy(string name, Dictionary<string, float> contact, string attack, bool hideAxe, bool crossbow)
        {
            string path = Enemies + name + ".prefab";
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var v = root.GetComponent<EnemyVisualAdapter>();
                if (attack != null) v.attackClip = OutlawClip(attack);
                v.idle = OutlawClip(v.idle.name); v.locomotion = OutlawClip(v.locomotion.name); v.hit = OutlawClip(v.hit.name); v.death = OutlawClip(v.death.name);
                v.attackContact = contact.TryGetValue(v.attackClip.name, out var c) ? c : .38f;
                foreach (var r in v.animator.GetComponentsInChildren<Renderer>(true))
                    if (r.name.ToLowerInvariant().Contains("axe")) r.enabled = !hideAxe;
                var hand = RightHand(v.animator.transform);
                Debug.Log($"HOLLOW_23_ENEMY {name} attack={v.attackClip.name} contact={v.attackContact:F2} hand={(hand != null ? hand.name : "none")}");
                if (crossbow)
                {
                    if (hand == null) throw new Exception("No right hand bone on " + name);
                    foreach (var old in root.GetComponentsInChildren<Transform>(true).Where(t => t.name == "Crossbow23").ToArray()) UnityEngine.Object.DestroyImmediate(old.gameObject);
                    var bow = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Art/EnemyVariety/Skeleton_Crossbow.fbx"));
                    PrefabUtility.UnpackPrefabInstance(bow, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
                    foreach (var a in bow.GetComponentsInChildren<Animator>()) UnityEngine.Object.DestroyImmediate(a);
                    bow.name = "Crossbow23"; bow.transform.SetParent(hand, false);
                    bow.transform.localPosition = CrossbowOffset; bow.transform.localRotation = Quaternion.Euler(CrossbowEuler);
                    var rs = bow.GetComponentsInChildren<Renderer>();
                    var bounds = rs.Select(r => r.bounds).Aggregate((x, y) => { x.Encapsulate(y); return x; });
                    float length = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
                    bow.transform.localScale *= .62f / Mathf.Max(.001f, length);
                    // Bone spaces of the FBX rig carry their own scale, so place the grip in world space: bounds centre on the hand.
                    bounds = rs.Select(r => r.bounds).Aggregate((x, y) => { x.Encapsulate(y); return x; });
                    bow.transform.position += hand.position - bounds.center + v.transform.forward * .12f;
                    Debug.Log($"HOLLOW_23_CROSSBOW handScale={hand.lossyScale.x:F3} length={length:F3} offset={(bounds.center - hand.position).magnitude:F2}");
                    var mat = CrossbowMaterial();
                    foreach (var r in rs) { r.sharedMaterials = r.sharedMaterials.Select(_ => mat).ToArray(); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; }
                    var brain = new SerializedObject(root.GetComponent<EnemyBrain>());
                    brain.FindProperty("projectilePrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(BoltPrefab).GetComponent<MagicProjectile>();
                    brain.ApplyModifiedPropertiesWithoutUndo();
                }
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        public static Vector3 CrossbowOffset = new Vector3(0, .06f, .02f), CrossbowEuler = new Vector3(0, 90, 0);
        static Material CrossbowMaterial()
        {
            const string p = "Assets/_Project/Art/Enemies22/Archer_Crossbow.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(p);
            if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, p); }
            m.SetColor("_BaseColor", new Color(.33f, .25f, .18f)); m.SetFloat("_Metallic", .25f); m.SetFloat("_Smoothness", .3f);
            EditorUtility.SetDirty(m); return m;
        }

        static AnimationClip UalClip(string n)
        {
            foreach (var f in new[] { "UAL1.fbx", "UAL2.fbx" })
            {
                var c = AssetDatabase.LoadAllAssetsAtPath(Ual + f).OfType<AnimationClip>().FirstOrDefault(x => !x.name.StartsWith("__") && (x.name.EndsWith("|" + n) || x.name == n));
                if (c != null) return c;
            }
            throw new Exception("Missing UAL clip " + n);
        }
        // The Universal Animation Library keeps its source facing, which is the back of the Quaternius Ethan model, so every
        // UAL pose played on Ethan was turned around. Ethan gets his own copies with a 180° orientation offset; the humanoid
        // enemies that share the UAL imports keep the originals untouched.
        const string EthanClips = "Assets/_Project/Art/Enemies22/UAL/Ethan23/";
        public static AnimationClip EthanClip(string n)
        {
            var src = UalClip(n); Directory.CreateDirectory(EthanClips);
            string path = EthanClips + n + ".anim";
            var copy = UnityEngine.Object.Instantiate(src); copy.name = n;
            var settings = AnimationUtility.GetAnimationClipSettings(src);
            settings.orientationOffsetY = 180; settings.keepOriginalOrientation = true; settings.loopBlendOrientation = true;
            AnimationUtility.SetAnimationClipSettings(copy, settings);
            var existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (existing != null) { EditorUtility.CopySerialized(copy, existing); UnityEngine.Object.DestroyImmediate(copy); copy = existing; EditorUtility.SetDirty(copy); }
            else AssetDatabase.CreateAsset(copy, path);
            if (!copy.humanMotion) throw new Exception("Ethan clip copy lost humanoid motion: " + n);
            return copy;
        }
        static HumanoidAnimation.ActionClip A(string clip, float start, float impact, float end) =>
            new HumanoidAnimation.ActionClip { clip = EthanClip(clip), start = start, impact = impact, end = end };
        // Normalized timings measured per clip (measured once on the 180°-corrected copies): start = guard or
        // chamber, impact = the frame the weapon hand snaps forward/down, end = back near guard.
        public static void Configure(HumanoidAnimation h)
        {
            h.swordHeavy = A("Punch_Cross", .1f, .27f, .75f);            // lunging power thrust
            h.greatswordHeavy = A("Melee_Hook", .2f, .55f, 1f);          // wound-up overhead hook
            h.axeHeavy = A("Sword_Attack", .08f, .3f, .75f);             // low spinning sweep (Spinning Strike, 360°)
            h.echoStrike = A("Melee_Hook", .35f, .55f, 1f);
            h.emberCast = A("Spell_Simple_Shoot", 0f, .55f, 1f);         // off hand thrust forward
            h.greatswordCombo = new[] { A("OverhandThrow", .08f, .27f, .8f), A("Punch_Cross", .1f, .27f, .75f), A("Zombie_Scratch", .12f, .37f, .9f) };
            h.axeCombo = new[] { A("TreeChopping_Loop", 0f, .16f, .55f), A("OverhandThrow", .08f, .27f, .8f), A("Sword_Attack", .08f, .3f, .75f) };
            h.hitClips = new[] { EthanClip("Hit_Chest"), EthanClip("Hit_Head") };
            h.dodgeClip = EthanClip("Sword_Dash_RM"); h.deathClip = EthanClip("Death01");
            h.wakeClip = EthanClip("LayToIdle"); h.interactClip = EthanClip("Interact"); h.pickupClip = EthanClip("PickUp_Table");
            h.chestClip = EthanClip("Chest_Open"); h.consumeClip = EthanClip("Consume");
        }
        static void Ethan()
        {
            string guid = AssetDatabase.AssetPathToGUID(EthanVisualSetup.PrefabPath);
            var player = PrefabUtility.LoadPrefabContents(EthanVisualSetup.PrefabPath);
            try
            {
                var h = player.GetComponent<HumanoidAnimation>(); if (h == null) throw new Exception("Ethan has no HumanoidAnimation");
                Configure(h);
                PrefabUtility.SaveAsPrefabAsset(player, EthanVisualSetup.PrefabPath);
                if (guid != AssetDatabase.AssetPathToGUID(EthanVisualSetup.PrefabPath)) throw new Exception("Ethan prefab GUID changed");
                Debug.Log("HOLLOW_23_ETHAN clips configured");
            }
            finally { PrefabUtility.UnloadPrefabContents(player); }
        }
    }
}

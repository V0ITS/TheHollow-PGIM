using System;
using System.Collections;
using System.IO;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheHollowBelow.Editor
{
    public static class EnemyVisualChecks
    {
        public const string Flag = "Hollow.EnemyVisual12C2";
        static void Require(bool value, string message) { if (!value) throw new Exception("ENEMY_VISUAL_FAILED: " + message); }
        public static void ValidateAssets(int count)
        {
            Directory.CreateDirectory(EnemyVisualSetup.Evidence);
            for (int i = 0; i < count; i++)
            {
                GameObject actor;
                string path = "Assets/_Project/Prefabs/Enemies/" + EnemyVisualSetup.Names[i] + ".prefab";
                if (i < 3) actor = PrefabUtility.LoadPrefabContents(path);
                else { EditorSceneManager.OpenScene(i == 3 ? Stage04Generator.ScenePath : Stage05Generator.ScenePath); actor = UnityEngine.Object.FindAnyObjectByType<LastWarden>().gameObject; }
                var v = actor.GetComponent<EnemyVisualAdapter>(); Require(v != null, "Adapter " + i);
                Require(v.animator.avatar != null && v.animator.avatar.isValid && !v.animator.avatar.isHuman, "Generic Avatar " + i);
                Require(v.pivot.GetComponentsInChildren<Animator>().Length == 1 && v.pivot.GetComponentsInChildren<Collider>().Length == 0, "Single animator/no visual collider " + i);
                foreach (var t in actor.GetComponentsInChildren<Transform>(true)) Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) == 0, "Missing script " + t.name);
                foreach (var r in v.pivot.GetComponentsInChildren<Renderer>()) Require(r.sharedMaterials.All(m => m != null && m.shader.name == "Universal Render Pipeline/Lit"), "URP material " + r.name);
                v.idle.SampleAnimation(v.animator.gameObject, 0);
                foreach (var r in v.pivot.GetComponentsInChildren<Renderer>()) Require(r.bounds.size.magnitude < 8, "Oversized attachment " + r.name);
                foreach (var clip in new[] { v.idle, v.locomotion, v.hit, v.death, v.attackClip }.Where(c => c != null).Distinct())
                {
                    Require(clip.events.Length == 0, "No gameplay events " + clip.name);
                    var bindings = AnimationUtility.GetCurveBindings(clip); Require(bindings.Length > 0, "No curves " + clip.name);
                    foreach (var binding in bindings) Require(string.IsNullOrEmpty(binding.path) || v.animator.transform.Find(binding.path) != null, "Binding " + clip.name + ":" + binding.path);
                    var bones = v.animator.GetComponentsInChildren<Transform>();
                    clip.SampleAnimation(v.animator.gameObject, 0);
                    var poses = bones.Select(b => b.localToWorldMatrix).ToArray();
                    clip.SampleAnimation(v.animator.gameObject, clip.length * .47f);
                    int moving = bones.Where((b, n) => b.localToWorldMatrix != poses[n]).Count();
                    Require(moving > 0, "Static animation " + clip.name);
                    File.AppendAllText(LivingDungeonChecks.Route(SessionState.GetBool(EnemyVarietyChecks.Flag,false)?EnemyVarietySetup.Evidence:EnemyVisualSetup.Evidence) + "/binding-probes.tsv", EnemyVisualSetup.Names[i] + "\t" + clip.name + "\t" + bindings.Length + "\t" + moving + "\n");
                }
                if (i < 3) PrefabUtility.UnloadPrefabContents(actor);
            }
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
            Debug.Log("HOLLOW_ENEMY_VISUAL_ASSETS_OK count=" + count);
        }
        public static void RunGate()
        {
            int gate = EnemyVisualSetup.Gate; ValidateAssets(gate);
            SessionState.SetInt(Flag + ".Count", gate); SessionState.SetBool(Flag, true);
            // Existing encounter suite owns input, the player loop, time and error handling.
            EnemyParryChecks.Run();
        }
        public static void RunIntegrated()
        {
            ValidateAssets(5); SessionState.SetInt(Flag + ".Count", 5); SessionState.SetBool(Flag, true);
            SessionState.SetBool("Hollow.Animation12B5A", true);
            SessionState.SetBool(HumanoidAnimationChecks.Flag, true);
            SessionState.SetBool(ComboCombatChecks.Flag, true);
            SessionState.SetBool(WeaponVisualPolishChecks.Flag, true);
            foreach (string name in new[] { "Rpg", "Memory", "Stage02", "Stage03", "Stage04", "Stage05", "CoreAcceptance", "PuzzlePolish", "Animation", "Quaternius", "WeaponStyles" }) SessionState.SetBool("Hollow." + name + "Checks.Run", true);
            Stage01Checks.Run();
        }
        static IEnumerator Wait(float seconds) { float end = Time.time + seconds; while (Time.time < end) yield return null; }
        public static IEnumerator Gameplay()
        {
            int count = SessionState.GetInt(Flag + ".Count", 0);
            for (int i = 0; i < count; i++)
            {
                string scene = i < 3 ? EnemyCombatTestGenerator.ScenePath : i == 3 ? Stage04Generator.ScenePath : Stage05Generator.ScenePath;
                var load = EditorSceneManager.LoadSceneAsyncInPlayMode(scene, new LoadSceneParameters(LoadSceneMode.Single)); while (!load.isDone) yield return null;
                for (int f = 0; f < 6; f++) yield return null;
                var player = UnityEngine.Object.FindAnyObjectByType<PlayerCombat>();
                var hp = player.GetComponent<Health>(); hp.GrantInvulnerability(float.MaxValue);
                EnemyBrain enemy = null; LastWarden boss = null; EnemyVisualAdapter v;
                if (i < 3)
                {
                    var all = UnityEngine.Object.FindObjectsByType<EnemyBrain>(FindObjectsInactive.Include, FindObjectsSortMode.None); enemy = all.Single(e => (int)e.Kind == i);
                    foreach (var e in all) if (e != enemy) e.gameObject.SetActive(false);
                    enemy.gameObject.SetActive(true); enemy.ResetEnemy(); enemy.Target = hp; v = enemy.GetComponent<EnemyVisualAdapter>();
                }
                else { boss = UnityEngine.Object.FindAnyObjectByType<LastWarden>(); v = boss.GetComponent<EnemyVisualAdapter>(); }
                Require(v != null && v.GraphReady, "Runtime graph " + i);
                var actor = v.transform; var health = v.GetComponent<Health>();
                Stage04Checks.Position(player, actor.position + Vector3.back * (i == 2 ? 5 : 1.4f));
                hp.GrantInvulnerability(float.MaxValue);
                EnemyState State() => enemy != null ? enemy.State : boss.State;
                for (int f = 0; f < 900 && State() != EnemyState.Windup; f++) yield return null;
                Require(State() == EnemyState.Windup, "Windup reached " + i);
                var wait = Wait(.1f); while (wait.MoveNext()) yield return null;
                Capture(v, "windup");
                for (int f = 0; f < 180 && State() != EnemyState.Attack; f++) yield return null;
                Require(State() == EnemyState.Attack, "Authoritative attack " + i);
                yield return null; Capture(v, "attack");
                Require(!v.animator.applyRootMotion && !v.animator.fireEvents, "No root motion/events " + i);
                if (boss != null)
                {
                    health.TakeDamage(health.MaxHP / 2 + 4); yield return null;
                    Require(boss.Phase == 2 && boss.IsTransitioning, "Phase transition " + i);
                    Capture(v, "phase2");
                }
                else { health.TakeDamage(3); yield return null; }
                health.ClearInvulnerability(); health.TakeDamage(9999); yield return null;
                Require(State() == EnemyState.Dead, "Dead " + i);
                wait = Wait(1.6f); while (wait.MoveNext()) yield return null;
                Require(v.ActiveClip == v.death.name, "Death clip " + i); Capture(v, "death");
                Require(v.GetComponentsInChildren<Collider>().All(c => !c.enabled), "Death colliders " + i);
                wait = Wait(1.5f); while (wait.MoveNext()) yield return null;
                Require(enemy == null || !enemy.gameObject.activeSelf, "Cleanup " + i);
                if (enemy != null) enemy.ResetEnemy(); else boss.ResetEncounter();
                Stage04Checks.Position(player, i < 3 ? new Vector3(0,.05f,0) : new Vector3(0,.05f,15));
                yield return null; yield return null;
                Require(v.GraphReady && !health.IsDead && v.ActiveClip != v.death.name, "Reset graph and pose " + i);
                Capture(v, "reset");
                Debug.Log("HOLLOW_ENEMY_VISUAL_RUNTIME_OK enemy=" + EnemyVisualSetup.Names[i]);
            }
        }
        static void Capture(EnemyVisualAdapter v, string label)
        {
            if(ParryAnimationChecks.NoCapture)return;
            var go = new GameObject("EnemyEvidenceCamera", typeof(Camera)); var camera = go.GetComponent<Camera>();
            Vector3 target = v.transform.position + Vector3.up * (v.presentation == EnemyVisualAdapter.Presentation.Leech ? .3f : 1.1f);
            camera.transform.position = target + v.transform.forward * 4.7f + v.transform.right * 2.1f + Vector3.up * 1.2f;
            camera.transform.LookAt(target); camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.055f,.06f,.075f); camera.fieldOfView = 40;
            var lightObject = new GameObject("EvidenceFill", typeof(Light)); var light = lightObject.GetComponent<Light>(); light.type = LightType.Directional; light.intensity = 1.3f; light.transform.rotation = camera.transform.rotation;
            var rt = new RenderTexture(960,720,24); var texture = new Texture2D(960,720,TextureFormat.RGB24,false); var old = RenderTexture.active;
            try { camera.targetTexture = rt; camera.Render(); RenderTexture.active = rt; texture.ReadPixels(new Rect(0,0,960,720),0,0); texture.Apply(); File.WriteAllBytes(LivingDungeonChecks.Route(SessionState.GetBool(EnemyVarietyChecks.Flag,false)?EnemyVarietySetup.Evidence:EnemyVisualSetup.Evidence) + "/" + v.presentation + "-" + label + ".png", texture.EncodeToPNG()); }
            finally { RenderTexture.active = old; camera.targetTexture = null; UnityEngine.Object.Destroy(rt); UnityEngine.Object.Destroy(texture); UnityEngine.Object.Destroy(go); UnityEngine.Object.Destroy(lightObject); }
        }
    }
}

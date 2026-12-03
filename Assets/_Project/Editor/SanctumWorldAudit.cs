using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Stage;
using TheHollowBelow.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    // Read-only EditMode audit: opens original scenes, never saves scenes/assets.
    public static class SanctumWorldAudit
    {
        public static void Run()
        {
            const string output = "Docs/Evidence/Phase14D/initial-scene-audit.tsv";
            if (File.Exists(output)) throw new InvalidOperationException("Refuse audit overwrite");
            var rows = new List<string> { "scene\ttype\tname\tposition\tdetail" };
            foreach (var path in new[] { ThreeRegionSetup.Bootstrap, FirstConnectionWorld.FirstPath,
                ThreeRegionWorld.SecondPath, ThreeRegionWorld.ThirdPath, StageTravel.Stage04Path })
            {
                var scene = EditorSceneManager.OpenScene(path);
                var all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToArray();
                var boxes = all.SelectMany(t => t.GetComponents<BoxCollider>()).Where(c => c.enabled && !c.isTrigger && c.GetComponentInParent<Health>() == null).ToArray();
                Bounds bounds = new Bounds(); bool first = true;
                foreach (var c in boxes)
                    for (int i = 0; i < 8; i++)
                    {
                        var corner = c.transform.TransformPoint(c.center + Vector3.Scale(c.size * .5f,
                            new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1)));
                        if (first) { bounds = new Bounds(corner, Vector3.zero); first = false; } else bounds.Encapsulate(corner);
                    }
                rows.Add(path + "\tbounds\tgeometry\t" + bounds.center.ToString("F3") + "\tmin=" + bounds.min.ToString("F3") + ";max=" + bounds.max.ToString("F3"));
                foreach (var root in scene.GetRootGameObjects()) rows.Add(path + "\troot\t" + root.name + "\t" + root.transform.position.ToString("F3") + "\tactive=" + root.activeSelf);
                foreach (var t in all)
                {
                    if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) != 0) throw new Exception("Missing script: " + path + "/" + t.name);
                    if (t.GetComponent<Checkpoint>() != null || t.GetComponent<LastWarden>() != null || t.GetComponent<StageGate>() != null || t.GetComponent<Stage04Sword>() != null || t.name.Contains("Exit") || t.name.StartsWith("StoneWall") && (Mathf.Abs(t.position.z - 288) < .1f || Mathf.Abs(t.position.z + 2) < .1f || Mathf.Abs(t.position.z - 58) < .1f))
                        rows.Add(path + "\tobject\t" + t.name + "\t" + t.position.ToString("F3") + "\t" + string.Join(",", t.GetComponents<Component>().Select(c => c.GetType().Name)));
                }
                foreach (var boss in all.SelectMany(t => t.GetComponents<LastWarden>()))
                {
                    var so = new SerializedObject(boss); var health = new SerializedObject(boss.GetComponent<Health>());
                    rows.Add(path + "\tboss\t" + boss.name + "\t" + boss.transform.position.ToString("F3") + "\tarenaMin=" + so.FindProperty("arenaMin").vector2Value + ";arenaMax=" + so.FindProperty("arenaMax").vector2Value + ";hp=" + health.FindProperty("maxHP").intValue + ";def=" + health.FindProperty("defense").intValue + ";threshold=" + so.FindProperty("phaseThreshold").floatValue);
                    var strikes = so.FindProperty("strikes");
                    for (int i = 0; i < strikes.arraySize; i++)
                    {
                        var s = strikes.GetArrayElementAtIndex(i);
                        rows.Add(path + "\tstrike\t" + s.FindPropertyRelative("name").stringValue + "\t-\t" + string.Join(";", new[] { "power", "range", "arc", "windup", "recovery", "lastStandRecovery", "parryable" }.Select(n => { var p = s.FindPropertyRelative(n); return n + "=" + (p.propertyType == SerializedPropertyType.Boolean ? p.boolValue.ToString() : p.propertyType == SerializedPropertyType.Integer ? p.intValue.ToString() : p.floatValue.ToString()); })));
                    }
                }
                foreach (var pop in all.SelectMany(t => t.GetComponents<DungeonPopulation>()))
                {
                    rows.Add(path + "\tpopulation\t" + pop.name + "\t-\tboundary=" + pop.arenaBoundary);
                    foreach (var resident in pop.residents) rows.Add(path + "\tresident\t" + resident.role + "\t" + resident.position.ToString("F3") + "\tpatrol=" + resident.patrolOffset + ";stable=" + resident.stableId);
                }
                rows.Add(path + "\tcounts\tcomponents\t-\ttransforms=" + all.Length + ";boxes=" + boxes.Length + ";missingScripts=0;dirty=" + scene.isDirty);
            }
            File.WriteAllLines(output, rows);
            Debug.Log("HOLLOW_14D_INITIAL_SCENE_AUDIT_OK originals never saved");
        }
    }
}

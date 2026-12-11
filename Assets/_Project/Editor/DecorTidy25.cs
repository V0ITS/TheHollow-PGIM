using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    // Decoration tidy pass 25 (idempotent, re-runnable). Six decoration passes (Stage details, Phase12 clues,
    // LivingDungeon12C4, ConnectedWorld12C6, ArtDirection19 ...) each placed props without checking the earlier ones,
    // so the five region scenes carried double archways, props inside one another, props sunk into walls and props
    // standing outside the walls. This pass removes, per region scene:
    // 1. a gothic arch that duplicates an existing StoneArchway/Doorway in the same spot;
    // 2. decoration with no floor under it (outside the playable walls);
    // 3. decoration buried in a wall that a small push (<= .6 m) cannot free (otherwise it is pushed out);
    // 4. the lower-priority prop of two that occupy the same space (older pass wins; small items resting on
    //    furniture are legitimate and kept).
    // Gameplay objects (anything carrying a project MonoBehaviour, or named like an interaction) are never touched.
    // Unity.exe -batchmode -projectPath . -executeMethod TheHollowBelow.Editor.DecorTidy25.Run -quit
    public static class DecorTidy25
    {
        public static readonly string[] Scenes =
        {
            "Assets/_Project/World14B/ForsakenRegion.unity",
            "Assets/_Project/World14C/DrownedThroughRegion.unity",
            "Assets/_Project/World14D/ArchiveThroughRegion.unity",
            "Assets/_Project/World14E/SanctumThroughRegion.unity",
            "Assets/_Project/World14E/HeartRegion.unity",
        };
        // Lower number = older, more authoritative pass.
        private static readonly (string key, int priority)[] Groups =
        {
            ("Details", 0), ("Phase12PuzzleClues", 0), ("LivingDungeon12C4", 1), ("ConnectedWorld12C6", 2),
        };
        private static readonly string[] Protected = { "torch", "rune", "echo", "shrine", "gate", "lever", "key", "reward", "pedestal", "memory", "glyph", "door", "trigger", "checkpoint", "keeper", "fragment", "sigil", "inlay", "label", "clue", "inscription", "seal", "chest", "light", "boundary" };
        private static readonly string[] Surfaces = { "table", "desk", "shelf", "bookcase", "case", "altar", "crate", "barrel", "bench", "chest", "counter" };
        private static readonly string[] SmallItems = { "book", "scroll", "candle", "chalice", "cup", "bottle", "skull", "coin", "plate", "mug", "potion", "jar", "inkwell", "goblet", "bowl" };
        private static readonly string[] WallWords = { "wall", "pillar", "column", "masonry", "cladding" };
        // Landmarks set on the arena perimeter on purpose (VisualPolish19 ArenaClearance) and wall-hugging pilasters.
        private static readonly string[] Landmarks = { "statue", "obelisk" };
        private static readonly string[] Pilasters = { "column", "pillar", "arch", "obelisk" };

        private sealed class Prop { public Transform t; public string group; public int priority; public Bounds b; public string name; public bool removed; }

        [MenuItem("Tools/The Hollow Below/Decor Tidy 25")]
        public static void Run()
        {
            var report = new StringBuilder();
            int total = 0;
            foreach (var path in Scenes)
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                int n = Tidy(scene, report);
                total += n;
                if (n > 0) { EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); }
                report.AppendLine(path + ": " + n + " changes");
            }
            Debug.Log("DECOR25 done, " + total + " changes\n" + report);
        }

        private static int Tidy(UnityEngine.SceneManagement.Scene scene, StringBuilder report)
        {
            // Regions are saved inactive (they activate on load); physics only sees active colliders.
            var roots = scene.GetRootGameObjects();
            var wasActive = roots.ToDictionary(r => r, r => r.activeSelf);
            foreach (var r in roots) r.SetActive(true);
            Physics.SyncTransforms();
            int changes = 0;
            try
            {
                var props = Collect(roots);
                changes += DoubleArches(props, roots, report);
                changes += NoGround(props, report);
                changes += InWalls(props, report);
                changes += Overlaps(props, report);
            }
            finally { foreach (var r in roots) if (r != null) r.SetActive(wasActive[r]); }
            return changes;
        }

        private static List<Prop> Collect(GameObject[] roots)
        {
            var list = new List<Prop>();
            foreach (var root in roots)
                foreach (var g in root.GetComponentsInChildren<Transform>(true))
                {
                    var match = Groups.FirstOrDefault(x => g.name.Contains(x.key));
                    // Decoration groups are direct children of a region root.
                    if (match.key == null || g.parent == null || g.parent.parent != null) continue;
                    // Living/Connected groups hold vignettes; their children are the props.
                    IEnumerable<Transform> items = g.Cast<Transform>();
                    if (match.priority > 0) items = items.SelectMany(c => c.childCount > 0 && c.GetComponent<Renderer>() == null ? c.Cast<Transform>() : new[] { c });
                    foreach (var t in items)
                    {
                        if (!Removable(t)) continue;
                        if (!TryBounds(t, out var b)) continue;
                        list.Add(new Prop { t = t, group = g.name, priority = match.priority, b = b, name = t.name.ToLowerInvariant() });
                    }
                }
            return list;
        }

        private static bool Removable(Transform t)
        {
            string n = t.name.ToLowerInvariant();
            if (Protected.Any(n.Contains)) return false;
            foreach (var mb in t.GetComponentsInChildren<MonoBehaviour>(true))
                if (mb != null && mb.GetType().Namespace != null && mb.GetType().Namespace.StartsWith("TheHollowBelow")) return false;
            // A child inside a prefab instance cannot be deleted without unpacking; leave those alone.
            if (PrefabUtility.IsPartOfPrefabInstance(t) && PrefabUtility.GetOutermostPrefabInstanceRoot(t) != t.gameObject) return false;
            return true;
        }

        private static bool TryBounds(Transform t, out Bounds b)
        {
            b = default;
            var rs = t.GetComponentsInChildren<Renderer>(true).Where(r => r.enabled && !(r is ParticleSystemRenderer) && !(r is LineRenderer) && !(r is TrailRenderer)).ToArray();
            if (rs.Length == 0) return false;
            b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            return true;
        }

        private static float Volume(Bounds b) => b.size.x * b.size.y * b.size.z;
        private static float Shared(Bounds a, Bounds c)
        {
            var d = Vector3.Min(a.max, c.max) - Vector3.Max(a.min, c.min);
            return d.x <= 0 || d.y <= 0 || d.z <= 0 ? 0 : d.x * d.y * d.z;
        }

        private static void Remove(Prop p, string why, StringBuilder report)
        {
            if (p.removed || p.t == null) return;
            report.AppendLine("  - " + p.group + "/" + p.t.name + " @" + p.b.center.ToString("F1") + " : " + why);
            p.removed = true;
            Object.DestroyImmediate(p.t.gameObject);
        }

        private static int DoubleArches(List<Prop> props, GameObject[] roots, StringBuilder report)
        {
            var arches = roots.SelectMany(r => r.GetComponentsInChildren<Transform>(true))
                .Where(t => t.name.StartsWith("StoneArchway") || t.name.StartsWith("Doorway"))
                .Select(t => TryBounds(t, out var b) ? (ok: true, b) : (ok: false, b)).Where(x => x.ok).Select(x => x.b).ToList();
            int n = 0;
            foreach (var p in props.Where(p => !p.removed && p.name.Contains("arch") && p.priority > 0))
                if (arches.Any(a => Shared(a, p.b) > Volume(p.b) * .5f)) { Remove(p, "duplicate archway", report); n++; }
            return n;
        }

        private static HashSet<Collider> Own(Prop p) => new HashSet<Collider>(p.t.GetComponentsInChildren<Collider>(true));

        private static int NoGround(List<Prop> props, StringBuilder report)
        {
            int n = 0;
            foreach (var p in props.Where(p => !p.removed && !Landmarks.Any(p.name.Contains)))
            {
                var own = Own(p);
                var origin = new Vector3(p.b.center.x, p.b.min.y + .3f, p.b.center.z);
                bool ground = Physics.RaycastAll(origin, Vector3.down, 3f, ~0, QueryTriggerInteraction.Ignore).Any(h => !own.Contains(h.collider));
                if (!ground) { Remove(p, "no floor (outside walls)", report); n++; }
            }
            return n;
        }

        private static bool IsWall(Collider c)
        {
            string n = (c.name + "/" + (c.transform.parent != null ? c.transform.parent.name : "")).ToLowerInvariant();
            return WallWords.Any(n.Contains);
        }

        private static int InWalls(List<Prop> props, StringBuilder report)
        {
            int n = 0;
            // Only the later passes: the older Stage details own the room architecture itself.
            foreach (var p in props.Where(p => !p.removed && p.priority > 0))
            {
                var own = Own(p);
                var probe = new GameObject("DecorTidyProbe").AddComponent<BoxCollider>();
                try
                {
                    var ext = new Vector3(p.b.extents.x * .85f, Mathf.Max(.05f, p.b.extents.y * .85f - .1f), p.b.extents.z * .85f);
                    probe.transform.position = p.b.center + Vector3.up * .1f; probe.size = ext * 2;
                    Physics.SyncTransforms();
                    Vector3 push = Vector3.zero; bool hit = false;
                    foreach (var w in Physics.OverlapBox(probe.transform.position, ext, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore))
                    {
                        if (own.Contains(w) || w == probe || !IsWall(w) || props.Any(o => o != p && !o.removed && o.t != null && w.transform.IsChildOf(o.t))) continue;
                        if (!Physics.ComputePenetration(probe, probe.transform.position + push, Quaternion.identity, w, w.transform.position, w.transform.rotation, out var dir, out var dist)) continue;
                        dir.y = 0; if (dir.sqrMagnitude < .0001f) continue;
                        hit = true; push += dir.normalized * (dist + .02f);
                    }
                    if (!hit) continue;
                    float depth = push.magnitude;
                    if (depth <= .3f) { p.t.position += push; p.b.center += push; report.AppendLine("  ~ " + p.group + "/" + p.t.name + " pushed out of wall " + depth.ToString("F2") + " m"); n++; }
                    else if (Pilasters.Any(p.name.Contains)) continue; // reads as a pilaster set into the wall
                    else if (depth > .6f) { Remove(p, "buried in wall (" + depth.ToString("F2") + " m)", report); n++; }
                    else { p.t.position += push; p.b.center += push; report.AppendLine("  ~ " + p.group + "/" + p.t.name + " pushed out of wall " + depth.ToString("F2") + " m"); n++; }
                }
                finally { Object.DestroyImmediate(probe.gameObject); }
            }
            return n;
        }

        // Small items on or inside furniture (a book on a desk, a stack on a bookcase shelf) are dressing, not clutter.
        private static bool Resting(Prop small, Prop big)
        {
            if (!SmallItems.Any(small.name.Contains) || !Surfaces.Any(big.name.Contains)) return false;
            var c = small.b.center;
            bool insideFootprint = c.x >= big.b.min.x && c.x <= big.b.max.x && c.z >= big.b.min.z && c.z <= big.b.max.z;
            return insideFootprint || small.b.min.y >= big.b.max.y - .2f;
        }

        private static int Overlaps(List<Prop> props, StringBuilder report)
        {
            int n = 0;
            var live = props.Where(p => !p.removed).ToList();
            for (int i = 0; i < live.Count; i++)
                for (int j = i + 1; j < live.Count; j++)
                {
                    var a = live[i]; var c = live[j];
                    if (a.removed || c.removed || a.t == null || c.t == null) continue;
                    if (a.t.IsChildOf(c.t) || c.t.IsChildOf(a.t)) continue;
                    float va = Volume(a.b), vc = Volume(c.b), small = Mathf.Min(va, vc);
                    if (small < .03f || Shared(a.b, c.b) < small * .35f) continue;
                    var smaller = va <= vc ? a : c; var larger = smaller == a ? c : a;
                    if (Resting(smaller, larger)) continue;
                    // Older pass wins; inside one pass the smaller prop goes.
                    var loser = a.priority != c.priority ? (a.priority > c.priority ? a : c) : smaller;
                    var winner = loser == a ? c : a;
                    Remove(loser, "overlaps " + winner.t.name, report); n++;
                }
            return n;
        }
    }
}

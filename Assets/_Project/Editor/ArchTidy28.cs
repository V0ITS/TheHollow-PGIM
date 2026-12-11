using System.Collections.Generic;
using System.Linq;
using TheHollowBelow.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    // Doorway arches only read as gates when they are set into a full-height wall. Remodel26 and the stage
    // details left some standing in low (camera-side) parapet lines or in open floor, where they look detached.
    // Pass: keep arches flanked by full walls; in parapet lines replace the arch with short end posts that cap
    // the low wall; remove arches that stand in open floor. Re-bakes the region navigation afterwards. Idempotent.
    public static class ArchTidy28
    {
        static readonly string[] Scenes =
        {
            "Assets/_Project/World14B/ForsakenRegion.unity", "Assets/_Project/World14C/DrownedThroughRegion.unity",
            "Assets/_Project/World14D/ArchiveThroughRegion.unity", "Assets/_Project/World14E/SanctumThroughRegion.unity",
            "Assets/_Project/World14E/HeartRegion.unity"
        };
        const string PostPrefab = "Assets/_Project/Prefabs/Dungeon/LivingDungeon/Ruins_Column_Round_Short.prefab";
        const float FullWall = 3f, LowWall = 1.5f, PostHeight = 1.15f;

        [MenuItem("Tools/The Hollow Below/Arch Tidy 28")]
        static void Menu() => Debug.Log(Run());

        static bool Kit(Transform t, string kit) => t.name == kit || t.name.StartsWith(kit + " ");
        static Bounds MeshBounds(Transform t)
        {
            var rs = t.GetComponentsInChildren<MeshRenderer>(true);
            if (rs.Length == 0) return new Bounds(t.position, Vector3.zero);
            var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b;
        }

        public static string Run()
        {
            var log = new List<string>();
            var post = AssetDatabase.LoadAssetAtPath<GameObject>(PostPrefab);
            if (post == null) return "Missing " + PostPrefab;
            foreach (var path in Scenes)
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                var root = scene.GetRootGameObjects().Single(r => r.GetComponent<WorldRegion>() != null).transform;
                var all = root.GetComponentsInChildren<Transform>(true);
                var walls = all.Where(t => Kit(t, "StoneWall") || Kit(t, "StoneWallLow") || Kit(t, "StonePillar"))
                    .Select(t => MeshBounds(t)).Where(b => b.size.sqrMagnitude > 0).ToList();
                int kept = 0, posted = 0, removed = 0; var detail = new List<string>();
                // Kit doorways plus the decorative ruin arches of the region identity sets (boundary arches mark transitions and stay).
                foreach (var arch in all.Where(t => Kit(t, "StoneArchway") || t.name == "Ruins_Arch_Gothic" && t.parent != null && t.parent.name.StartsWith("Identity_")).ToList())
                {
                    var ab = MeshBounds(arch); var axis = ab.size.x >= ab.size.z ? Vector3.right : Vector3.forward;
                    float half = Mathf.Abs(Vector3.Dot(ab.extents, new Vector3(Mathf.Abs(axis.x), 0, Mathf.Abs(axis.z))));
                    // Height of the wall continuing the arch's line on one side (0 when there is none).
                    float Side(int s)
                    {
                        var p = ab.center + axis * s * (half + 1.2f); p.y = ab.min.y + .4f;
                        return walls.Where(w => { var e = w; e.Expand(.4f); return e.Contains(p); }).Select(w => w.max.y - ab.min.y).DefaultIfEmpty(0).Max();
                    }
                    float left = Side(-1), right = Side(1);
                    if (left >= FullWall && right >= FullWall) { kept++; continue; }
                    string where = arch.parent.name + " " + arch.position.ToString("0.0");
                    foreach (int s in new[] { -1, 1 })
                    {
                        float h = s < 0 ? left : right;
                        if (h <= 0 || h > LowWall) continue;
                        var go = (GameObject)PrefabUtility.InstantiatePrefab(post, scene); go.name = "ArchPost28";
                        go.transform.SetParent(arch.parent, true);
                        go.transform.position = new Vector3(arch.position.x, ab.min.y, arch.position.z) + axis * s * (half - .25f);
                        go.transform.rotation = Quaternion.LookRotation(Vector3.Cross(axis, Vector3.up));
                        var pb = MeshBounds(go.transform);
                        if (pb.size.y > .01f) go.transform.localScale *= PostHeight / pb.size.y;
                        pb = MeshBounds(go.transform);
                        go.transform.position += Vector3.up * (ab.min.y - pb.min.y);
                        if (go.GetComponentInChildren<Collider>(true) == null)
                        {
                            pb = MeshBounds(go.transform); var box = go.AddComponent<BoxCollider>();
                            box.center = go.transform.InverseTransformPoint(pb.center);
                            var ls = go.transform.lossyScale; box.size = new Vector3(pb.size.x / ls.x, pb.size.y / ls.y, pb.size.z / ls.z);
                        }
                        posted++;
                    }
                    detail.Add("  " + (left > 0 || right > 0 ? "parapet" : "open floor") + " arch removed: " + where + " (walls " + left.ToString("0.0") + " / " + right.ToString("0.0") + ")");
                    Object.DestroyImmediate(arch.gameObject); removed++;
                }
                if (removed > 0)
                {
                    detail.Add(DungeonRemodel26.RebakeRegion(root));
                    EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
                }
                log.Add(path.Split('/').Last() + ": kept " + kept + ", removed " + removed + ", posts " + posted); log.AddRange(detail);
            }
            return string.Join("\n", log);
        }
    }
}

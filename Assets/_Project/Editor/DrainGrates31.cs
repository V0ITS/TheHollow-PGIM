using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TheHollowBelow.EditorTools
{
    // Drain grates (KayKit floor_tile_big_grate) sat a few centimetres above the floor in a pale stone frame, so they read
    // as plates hovering over the ground. Each grate is sunk until its top is just proud of the floor, retinted to dark
    // iron, and given a black well beneath its bars so it reads as a drain cut into the stone.
    public static class DrainGrates31
    {
        static readonly string[] Scenes = { "Assets/_Project/World14B/ForsakenRegion.unity", "Assets/_Project/World14C/DrownedThroughRegion.unity", "Assets/_Project/World14D/ArchiveThroughRegion.unity" };
        const string IronPath = "Assets/_Project/Art/Enemies22/Grate31_Iron.mat", WellPath = "Assets/_Project/Art/Enemies22/Grate31_Well.mat";
        public const float Proud = .012f;

        public static string Run()
        {
            var log = new StringBuilder();
            foreach (var path in Scenes)
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                try
                {
                    var roots = scene.GetRootGameObjects();
                    var inactive = roots.SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Select(t => t.gameObject).Where(g => !g.activeSelf).ToArray();
                    foreach (var g in inactive) g.SetActive(true);
                    Physics.SyncTransforms();
                    try
                    {
                        foreach (var r in roots.SelectMany(x => x.GetComponentsInChildren<MeshRenderer>(true)).Where(r => r.name.StartsWith("floor_tile_big_grate")).ToArray())
                            log.AppendLine(scene.name + ": " + Fix(r));
                    }
                    finally { foreach (var g in inactive) if (g != null) g.SetActive(false); }
                    EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
                }
                finally { EditorSceneManager.CloseScene(scene, true); }
            }
            AssetDatabase.SaveAssets();
            return log.ToString();
        }

        static string Fix(MeshRenderer r)
        {
            var t = r.transform;
            foreach (var old in t.Cast<Transform>().Where(c => c.name == "Grate31_Well").ToArray()) Object.DestroyImmediate(old.gameObject);
            var b = r.bounds;
            // Only flat-laid grates (a tilted one is a wall feature, left alone).
            if (Vector3.Angle(t.up, Vector3.up) > 5f) return r.name + " tilted, skipped";
            var probe = new Vector3(b.center.x, b.max.y + 1f, b.center.z);
            var hits = Physics.RaycastAll(probe, Vector3.down, 3f, ~0, QueryTriggerInteraction.Ignore).Where(h => !h.collider.transform.IsChildOf(t)).OrderBy(h => h.distance).ToArray();
            if (hits.Length == 0) return r.name + " no floor";
            float floor = hits[0].point.y;
            float before = b.max.y - floor;
            // Move the topmost transform that holds only this grate (its KayKit wrapper) so prefab offsets stay intact.
            var mover = t.parent != null && t.parent.childCount == 1 ? t.parent : t;
            Undo.RecordObject(mover, "Sink grate");
            mover.position += Vector3.up * (floor + Proud - b.max.y);
            r.sharedMaterials = r.sharedMaterials.Select(_ => Iron(r.sharedMaterial)).ToArray();
            // Black well just above the floor surface, inside the frame, under the bars.
            var well = GameObject.CreatePrimitive(PrimitiveType.Quad); well.name = "Grate31_Well"; Object.DestroyImmediate(well.GetComponent<Collider>());
            well.transform.SetParent(t, true);
            var nb = r.bounds;
            well.transform.position = new Vector3(nb.center.x, floor + .004f, nb.center.z);
            well.transform.rotation = Quaternion.LookRotation(Vector3.down, t.forward);
            var lossy = t.lossyScale;
            well.transform.localScale = new Vector3(nb.size.x * .82f / Mathf.Max(.001f, lossy.x), nb.size.z * .82f / Mathf.Max(.001f, lossy.z), 1);
            // Quad faces -Z; LookRotation(down) points its normal down, so flip it to face up.
            well.transform.rotation = Quaternion.LookRotation(Vector3.down, t.forward) * Quaternion.Euler(0, 180, 0);
            var wr = well.GetComponent<MeshRenderer>(); wr.sharedMaterial = Well(r.sharedMaterial); wr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return r.name + " at " + nb.center.ToString("F1") + " gap " + before.ToString("F3") + " -> " + (nb.max.y - floor).ToString("F3");
        }

        static Material Iron(Material source)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(IronPath);
            if (m == null) { m = new Material(source); AssetDatabase.CreateAsset(m, IronPath); }
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", new Color(.3f, .3f, .32f));
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", .55f);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", .35f);
            EditorUtility.SetDirty(m); return m;
        }
        static Material Well(Material source)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(WellPath);
            if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); AssetDatabase.CreateAsset(m, WellPath); }
            m.SetColor("_BaseColor", new Color(.015f, .018f, .02f)); EditorUtility.SetDirty(m); return m;
        }
    }
}

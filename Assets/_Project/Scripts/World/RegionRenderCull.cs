using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheHollowBelow.World
{
    // Performance: all five region scenes stay loaded so travel between them never waits on a load, which meant every
    // wall, floor and prop of the whole Hollow (about 5,300 meshes) was culled and drawn - and cast shadows - wherever
    // Ethan stood. A region whose bounds are farther than the cut-off from the camera now simply is not drawn; at that distance the
    // exponential fog already hides about 94% of it, so nothing visibly pops.
    // Only plain architecture and props are touched: meshes owned directly by a region root, never anything under a
    // gameplay script (gates, seals, shrines, enemies, pickups). Renderer.forceRenderingOff is used, not enabled, so
    // scripts that read or toggle renderer.enabled are unaffected; colliders, NavMesh and logic keep running.
    public sealed class RegionRenderCull : MonoBehaviour
    {
        private const float ShowWithin = 50f, HideBeyond = 56f;
        private sealed class Group { public readonly List<Renderer> renderers = new List<Renderer>(); public Bounds bounds; public bool shown = true; }
        private readonly List<Group> groups = new List<Group>();
        private float rebuildAt = -1; private bool followUp;

        public static RegionRenderCull Ensure(GameObject host) => host.GetComponent<RegionRenderCull>() ?? host.AddComponent<RegionRenderCull>();
        public int CulledCount { get { int n = 0; foreach (var g in groups) if (!g.shown) n += g.renderers.Count; return n; } }
        public int ManagedCount { get { int n = 0; foreach (var g in groups) n += g.renderers.Count; return n; } }

        private void OnEnable() { SceneManager.sceneLoaded += Loaded; SceneManager.sceneUnloaded += Unloaded; Schedule(); }
        private void OnDisable() { SceneManager.sceneLoaded -= Loaded; SceneManager.sceneUnloaded -= Unloaded; ShowAll(); groups.Clear(); }
        // Region geometry is completed a moment after a load (enclosures, shrines), so the scan waits briefly.
        // A second scan a few seconds later picks up geometry a region builds once it is live.
        private void Schedule() { rebuildAt = Time.unscaledTime + 1.5f; followUp = true; }
        private void Loaded(Scene scene, LoadSceneMode mode) => Schedule();
        private void Unloaded(Scene scene) { ShowAll(); groups.Clear(); Schedule(); }

        private void Rebuild()
        {
            ShowAll(); groups.Clear(); rebuildAt = followUp ? Time.unscaledTime + 6f : -1; followUp = false;
            // Renderers another script cuts away on its own are left to it.
            var foreign = new HashSet<Renderer>();
            foreach (var occlusion in FindObjectsByType<TheHollowBelow.Stage.AtmosphereOcclusion>(FindObjectsInactive.Include))
                if (occlusion.candidates != null) foreach (var r in occlusion.candidates) if (r != null) foreign.Add(r);
            foreach (var region in FindObjectsByType<WorldRegion>(FindObjectsInactive.Exclude))
            {
                var group = new Group(); bool any = false;
                foreach (var r in region.GetComponentsInChildren<MeshRenderer>(false))
                {
                    if (foreign.Contains(r) || OwningScript(r.transform) != region.gameObject) continue;
                    group.renderers.Add(r);
                    if (any) group.bounds.Encapsulate(r.bounds); else { group.bounds = r.bounds; any = true; }
                }
                if (any) groups.Add(group);
            }
        }

        // The nearest object at or above the renderer that carries any script.
        private static readonly List<MonoBehaviour> scratch = new List<MonoBehaviour>();
        private static GameObject OwningScript(Transform t)
        {
            for (; t != null; t = t.parent) { t.GetComponents(scratch); if (scratch.Count > 0) return t.gameObject; }
            return null;
        }

        private void LateUpdate()
        {
            if (rebuildAt >= 0 && Time.unscaledTime >= rebuildAt) Rebuild();
            var view = Camera.main; if (view == null) { ShowAll(); return; }
            Vector3 eye = view.transform.position;
            foreach (var g in groups)
            {
                float d = Mathf.Sqrt(g.bounds.SqrDistance(eye));
                bool show = g.shown ? d < HideBeyond : d < ShowWithin;
                if (show != g.shown) Apply(g, show);
            }
        }

        private static void Apply(Group g, bool show)
        {
            g.shown = show;
            foreach (var r in g.renderers) if (r != null) r.forceRenderingOff = !show;
        }
        private void ShowAll() { foreach (var g in groups) if (!g.shown) Apply(g, true); }
    }
}

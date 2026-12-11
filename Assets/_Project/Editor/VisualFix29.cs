using System.Collections.Generic;
using System.Linq;
using TheHollowBelow.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    // Playtest pass (screenshots 2026-12-11): placeholder primitives that read as unfinished, bookcases showing their
    // backs or standing away from the wall, torches mounted on furniture or on low parapets, and props hovering above
    // the floor. Works on mesh bounds of the kit pieces (region roots are inactive in their scenes). Idempotent.
    public static class VisualFix29
    {
        static readonly string[] Scenes =
        {
            "Assets/_Project/World14B/ForsakenRegion.unity", "Assets/_Project/World14C/DrownedThroughRegion.unity",
            "Assets/_Project/World14D/ArchiveThroughRegion.unity", "Assets/_Project/World14E/SanctumThroughRegion.unity",
            "Assets/_Project/World14E/HeartRegion.unity"
        };
        const string Stone = "Assets/_Project/Art/LivingDungeon/WeatheredLimestone.mat";
        const string Water = "Assets/_Project/Materials/Dungeon/ShallowWater.mat";
        const string Steel = "Assets/_Project/Art/LivingDungeon/Materials27/Crypt_Steel.mat";
        const string Pedestal = "Assets/_Project/Prefabs/Dungeon/LivingDungeon/Keep_Pedestal.prefab";
        const string SwordMesh = "Assets/_Project/Art/Weapons/ProceduralPolish/Sword.asset";
        const string EthanPrefab = "Assets/_Project/Prefabs/Player/Ethan.prefab";
        static readonly string[] FurnitureNames = { "Bookcase", "Bookshelf", "Shelf", "Cabinet", "Wardrobe" };
        static readonly string[] MountNames = { "WallTorch", "Banner", "Flag_Wall", "Flag" };
        static readonly string[] Hanging = { "Torch", "Sconce", "Banner", "Flag", "Cobweb", "Chain", "Lantern", "Mount", "Candle", "Label", "Halo", "Glyph", "Echo", "Sigil", "Rune", "Spark", "Light", "Stalact", "Shield" };

        [MenuItem("Tools/The Hollow Below/Visual Fix 29")]
        static void Menu() => Debug.Log(Run());

        static bool Kit(Transform t, string kit) => t.name == kit || t.name.StartsWith(kit + " ");
        static Bounds MeshBounds(Transform t)
        {
            var rs = t.GetComponentsInChildren<MeshRenderer>(true);
            if (rs.Length == 0) return new Bounds(t.position, Vector3.zero);
            var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b;
        }
        static bool Overlap2D(Bounds a, Bounds b, float pad = 0) =>
            a.min.x < b.max.x + pad && a.max.x > b.min.x - pad && a.min.z < b.max.z + pad && a.max.z > b.min.z - pad;

        public static string Run()
        {
            var log = new List<string>();
            log.Add(Materials());
            foreach (var path in Scenes)
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                var root = scene.GetRootGameObjects().Single(r => r.GetComponent<WorldRegion>() != null).transform;
                var entry = new List<string>();
                Placeholders(root, entry);
                var all = root.GetComponentsInChildren<Transform>(true);
                var walls = all.Where(t => Kit(t, "StoneWall") || Kit(t, "StonePillar")).Select(MeshBounds).Where(b => b.size.y > 2.5f).ToList();
                var lows = all.Where(t => Kit(t, "StoneWallLow")).Select(MeshBounds).ToList();
                var floors = all.Where(t => Kit(t, "StoneFloor")).Select(MeshBounds).ToList();
                Furniture(all, walls, lows, entry);
                Mounts(root, walls, lows, entry);
                Floating(root, floors, entry);
                EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
                log.Add(scene.name + ": " + string.Join("; ", entry));
            }
            return string.Join(System.Environment.NewLine, log);
        }

        // Shared materials: glowing runes instead of flat plastic cyan; dark iron bars instead of near-white steel.
        static string Materials()
        {
            var notes = new List<string>();
            var cyan = AssetDatabase.FindAssets("ArchiveCyan t:Material").Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<Material>).FirstOrDefault();
            if (cyan != null)
            {
                cyan.SetColor("_BaseColor", new Color(.05f, .22f, .27f)); cyan.EnableKeyword("_EMISSION");
                cyan.SetColor("_EmissionColor", new Color(.25f, .85f, 1f) * 1.4f); cyan.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                EditorUtility.SetDirty(cyan); notes.Add("ArchiveCyan emissive");
            }
            var steel = AssetDatabase.LoadAssetAtPath<Material>(Steel);
            if (steel != null) { steel.SetColor("_BaseColor", new Color(.11f, .12f, .14f)); EditorUtility.SetDirty(steel); notes.Add("Crypt_Steel darkened"); }
            AssetDatabase.SaveAssets();
            return string.Join(", ", notes);
        }

        static void Placeholders(Transform root, List<string> entry)
        {
            var stone = AssetDatabase.LoadAssetAtPath<Material>(Stone);
            int n = 0;
            // Archive seal pedestals and Drowned lever housings: dungeon stone instead of flat violet/black cubes.
            foreach (var mb in root.GetComponentsInChildren<MonoBehaviour>(true).Where(m => m != null && (m.GetType().Name == "Stage03Symbol" || m.GetType().Name == "Stage02Lever")))
                foreach (var r in mb.GetComponentsInChildren<MeshRenderer>(true).Where(r => r.name == "StoneBase" || r.name == "Base"))
                    if (r.sharedMaterial != stone) { r.sharedMaterial = stone; n++; }
            if (n > 0) entry.Add(n + " pedestal/lever bases to stone");

            // Sluice conduits: water channels instead of bright blue lines.
            var water = AssetDatabase.LoadAssetAtPath<Material>(Water); int c = 0;
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true).Where(r => r.name == "Sluice conduit"))
            {
                r.sharedMaterial = water; var s = r.transform.localScale;
                var b = r.bounds; float thin = Mathf.Min(b.size.x, b.size.z);
                // First pass only: widen to a channel and lift clear of the floor to avoid z-fighting.
                if (thin < .3f && thin > 0)
                {
                    if (b.size.x < b.size.z) s.x *= .45f / thin; else s.z *= .45f / thin; r.transform.localScale = s;
                    r.transform.position += Vector3.up * .015f; c++;
                }
            }
            if (c > 0) entry.Add(c + " conduits to water");

            // Iron Sword reward: the real sword model on a stone pedestal instead of a black box.
            foreach (var mb in root.GetComponentsInChildren<MonoBehaviour>(true).Where(m => m != null && m.GetType().Name == "Stage02Sword"))
            {
                var blade = mb.GetComponentsInChildren<MeshFilter>(true).FirstOrDefault(f => f.name == "IronBlade");
                if (blade == null) continue;
                var visual = blade.transform.parent;
                if (visual.Find("RewardPedestal29") == null)
                {
                    var floorY = blade.GetComponent<Renderer>().bounds.min.y;
                    var ped = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Pedestal), visual.gameObject.scene);
                    ped.name = "RewardPedestal29"; ped.transform.SetParent(visual, true);
                    ped.transform.position = new Vector3(blade.transform.position.x, floorY, blade.transform.position.z);
                    ped.transform.localScale = Vector3.one * .8f;
                    var pb = MeshBounds(ped.transform); ped.transform.position += Vector3.up * (floorY - pb.min.y);
                }
                var top = MeshBounds(visual.Find("RewardPedestal29")).max.y;
                var ethan = AssetDatabase.LoadAssetAtPath<GameObject>(EthanPrefab);
                var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(SwordMesh);
                var src = ethan.GetComponentsInChildren<MeshFilter>(true).FirstOrDefault(f => f.sharedMesh == mesh);
                blade.sharedMesh = mesh; var br = blade.GetComponent<MeshRenderer>();
                if (src != null) br.sharedMaterials = src.GetComponent<MeshRenderer>().sharedMaterials;
                // Lay the blade across the pedestal top, longest axis horizontal.
                blade.transform.localScale = Vector3.one; blade.transform.rotation = Quaternion.identity;
                var ext = mesh.bounds.size; int axis = ext.x >= ext.y && ext.x >= ext.z ? 0 : ext.y >= ext.z ? 1 : 2;
                blade.transform.rotation = axis == 1 ? Quaternion.Euler(0, 45, 90) : axis == 2 ? Quaternion.Euler(0, 45, 0) : Quaternion.Euler(0, 45, 0);
                float len = Mathf.Max(ext.x, ext.y, ext.z); if (len > 1.4f) blade.transform.localScale = Vector3.one * (1.1f / len);
                var bb = br.bounds; blade.transform.position += new Vector3(0, top + .02f - bb.min.y, 0);
                entry.Add("Iron Sword model on pedestal");
            }
        }

        // LivingDungeon props face their root's +Z (Dressing27 convention); the back is the opposite axis, snapped to X/Z.
        static Vector3 BackDirection(Transform t)
        {
            var f = Vector3.ProjectOnPlane(t.forward, Vector3.up); if (f.sqrMagnitude < .01f) return Vector3.zero;
            f = Mathf.Abs(f.x) > Mathf.Abs(f.z) ? new Vector3(Mathf.Sign(f.x), 0, 0) : new Vector3(0, 0, Mathf.Sign(f.z));
            return -f;
        }

        // Distance from bounds face along dir to the nearest full wall within reach (infinity when none).
        static float WallGap(Bounds b, Vector3 dir, List<Bounds> walls, float reach)
        {
            float best = float.PositiveInfinity;
            foreach (var w in walls)
            {
                if (w.min.y > b.center.y || w.max.y < b.center.y) continue;
                if (Mathf.Abs(dir.x) > .5f)
                {
                    if (w.max.z < b.min.z + .2f || w.min.z > b.max.z - .2f) continue;
                    float gap = dir.x > 0 ? w.min.x - b.max.x : b.min.x - w.max.x;
                    if (gap > -.3f && gap < reach) best = Mathf.Min(best, Mathf.Max(0, gap));
                }
                else
                {
                    if (w.max.x < b.min.x + .2f || w.min.x > b.max.x - .2f) continue;
                    float gap = dir.z > 0 ? w.min.z - b.max.z : b.min.z - w.max.z;
                    if (gap > -.3f && gap < reach) best = Mathf.Min(best, Mathf.Max(0, gap));
                }
            }
            return best;
        }

        static void Furniture(Transform[] all, List<Bounds> walls, List<Bounds> lows, List<string> entry)
        {
            int turned = 0, flushed = 0, freed = 0;
            var pieces = all.Where(t => FurnitureNames.Any(n => t.name.Contains(n)) && t.GetComponent<MeshRenderer>() == null && t.GetComponentInChildren<MeshRenderer>(true) != null
                                        && (t.parent == null || !FurnitureNames.Any(n => t.parent.name.Contains(n)))).ToList();
            foreach (var t in pieces)
            {
                var back = BackDirection(t); if (back == Vector3.zero) continue;
                var b = MeshBounds(t); if (b.size.y < .9f) continue;
                float behind = WallGap(b, back, walls, 2.6f), front = WallGap(b, -back, walls, 2.6f);
                if (front < behind) { t.RotateAround(b.center, Vector3.up, 180); back = -back; behind = front; turned++; b = MeshBounds(t); }
                if (behind < 2.6f && behind > .12f) { t.position += back * (behind - .05f); flushed++; b = MeshBounds(t); }
                // Never standing on or through a low parapet.
                foreach (var l in lows)
                {
                    if (!b.Intersects(l)) continue;
                    var away = Mathf.Abs(back.x) > .5f ? new Vector3(-back.x, 0, 0) : new Vector3(0, 0, -back.z);
                    float push = Mathf.Abs(away.x) > .5f ? (away.x > 0 ? l.max.x - b.min.x : b.max.x - l.min.x) : (away.z > 0 ? l.max.z - b.min.z : b.max.z - l.min.z);
                    if (push > 0 && push < 1.2f) { t.position += away * (push + .05f); freed++; b = MeshBounds(t); }
                }
            }
            if (turned + flushed + freed > 0) entry.Add($"furniture: {turned} turned to face the room, {flushed} set against the wall, {freed} moved off parapets");
        }

        static void Mounts(Transform root, List<Bounds> walls, List<Bounds> lows, List<string> entry)
        {
            var furniture = root.GetComponentsInChildren<Transform>(true).Where(t => FurnitureNames.Any(n => t.name.Contains(n)) && t.GetComponentInChildren<MeshRenderer>(true) != null).Select(MeshBounds).ToList();
            int moved = 0, removed = 0;
            var mounts = root.GetComponentsInChildren<Transform>(true).Where(t => MountNames.Any(n => t.name.StartsWith(n) || t.name.Contains("_" + n)) && (t.parent == null || !MountNames.Any(n => t.parent.name.Contains(n)))).ToList();
            foreach (var t in mounts)
            {
                if (t == null) continue;
                var b = MeshBounds(t); if (b.size == Vector3.zero) continue;
                var probe = b; probe.Expand(new Vector3(.9f, 0, .9f));
                bool onWall = walls.Any(w => w.Intersects(probe) && w.max.y > b.center.y && w.min.y < b.center.y);
                bool onLow = !onWall && lows.Any(l => l.Intersects(probe));
                if (!onWall) { Object.DestroyImmediate(t.gameObject); removed++; continue; }
                // A torch on a bookcase front: slide it along the wall clear of the case.
                if (!t.name.StartsWith("WallTorch")) continue;
                var hit = furniture.FirstOrDefault(f => { var e = f; e.Expand(.3f); return e.Contains(b.center); });
                if (hit.size == Vector3.zero) continue;
                bool alongX = hit.size.x >= hit.size.z;
                float left = alongX ? b.center.x - hit.min.x : b.center.z - hit.min.z, right = alongX ? hit.max.x - b.center.x : hit.max.z - b.center.z;
                float shift = (left < right ? -(left + .45f) : right + .45f);
                var target = t.position + (alongX ? Vector3.right : Vector3.forward) * shift;
                var nb = b; nb.center += target - t.position; var np = nb; np.Expand(new Vector3(.9f, 0, .9f));
                if (walls.Any(w => w.Intersects(np)) && !furniture.Any(f => f.Intersects(nb))) { t.position = target; moved++; }
                else { Object.DestroyImmediate(t.gameObject); removed++; }
            }
            if (moved + removed > 0) entry.Add($"mounts: {moved} torches moved off furniture, {removed} without a wall removed");
        }

        // Loose props whose base hovers above the floor beneath them settle onto it.
        static void Floating(Transform root, List<Bounds> floors, List<string> entry)
        {
            var groups = root.GetComponentsInChildren<Transform>(true).Where(t => t.name == "Dressing27" || t.name.EndsWith("Details") || t.name.StartsWith("Identity_") || t.name.StartsWith("Corridor_") || t.name.StartsWith("Approach_")).ToList();
            var tops = root.GetComponentsInChildren<Transform>(true).Where(t => FurnitureNames.Any(n => t.name.Contains(n)) || t.name.Contains("Table") || t.name.Contains("Desk") || t.name.Contains("Pedestal") || t.name.Contains("Altar") || t.name.Contains("Crate") || t.name.Contains("Barrel") || t.name.Contains("Chest") || t.name.Contains("Bed")).Select(MeshBounds).ToList();
            int settled = 0;
            foreach (var g in groups)
                foreach (Transform p in g)
                {
                    if (Hanging.Any(h => p.name.Contains(h))) continue;
                    var b = MeshBounds(p); if (b.size == Vector3.zero || b.size.y > 3f) continue;
                    var under = floors.Where(f => Overlap2D(f, b, -.05f) && f.max.y <= b.min.y + .3f).Select(f => f.max.y)
                        .Concat(tops.Where(f => Overlap2D(f, b, -.05f) && f.max.y <= b.min.y + .05f && f.max.y > b.min.y - .6f && !f.Contains(b.center)).Select(f => f.max.y))
                        .DefaultIfEmpty(float.NegativeInfinity).Max();
                    if (float.IsNegativeInfinity(under)) continue;
                    float gap = b.min.y - under;
                    if (gap > .08f && gap < 2.5f) { p.position -= Vector3.up * gap; settled++; }
                }
            if (settled > 0) entry.Add(settled + " floating props settled");
        }
    }
}

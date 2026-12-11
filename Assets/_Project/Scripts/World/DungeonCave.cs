using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

namespace TheHollowBelow.World
{
    // Turns a region into dungeon corridors cut into a cave: a rough natural-rock tunnel (walls rounding into a low
    // ceiling) wraps the region, the tops of the authored masonry walls are sealed to the rock ceiling so rooms read as
    // enclosed corridors instead of roofless buildings, columns flare into the rock, stalactites hang from the ceiling,
    // ends close in rock with ragged tunnel mouths where a walkway continues, and boulders pile up where nobody walks.
    // Presentation only: no colliders, no NavMesh change. Geometry is merged per ~7 m bay and split into left wall,
    // ceiling and right wall so each chunk still receives the nearby torch lights (URP per-object light limit).
    internal static class DungeonCave
    {
        private const float BayLength = 7f, Step = .6f, CeilingClearance = 5f, CornerRadius = 2.4f;

        public sealed class Shell
        {
            public float xW, xE, spring, rise, z0, z1, bayLength, floorTop;
            public readonly List<Vector3> Holes = new List<Vector3>();
            public readonly List<float> HoleRadii = new List<float>();
            // Solid rock volumes the third-person camera must stay in front of (the cave has no colliders).
            public readonly List<Bounds> CameraBlockers = new List<Bounds>();
            // Inner faces of the corridor walls (point at sconce height, normal into the corridor).
            public readonly List<(Vector3 p, Vector3 n)> WallFaces = new List<(Vector3 p, Vector3 n)>();
            public Material rock, dark;
            // Undisplaced underside of the ceiling at x (the real surface varies by up to ~0.75 m below this).
            public float CeilingY(float x)
            {
                float a = xW + CornerRadius, b = xE - CornerRadius;
                if (x <= a || x >= b) return spring;
                float u = (x - a) / (b - a) * 2 - 1; return spring + rise * (1 - u * u);
            }
        }

        public static Shell Build(Transform root, Bounds b, float floorTop, float floorLow, float pit, Renderer[] authored, Renderer[] floors, List<Bounds> neighbourWalk, List<Bounds> keepOpen, System.Random rng)
        {
            float margin = 2.6f;
            var s = new Shell { xW = b.min.x - margin, xE = b.max.x + margin, spring = floorTop + CeilingClearance, floorTop = floorTop };
            s.rise = Mathf.Clamp((s.xE - s.xW) * .05f, .6f, 1.8f);
            bool Open(float edge) => keepOpen.Any(z => Mathf.Abs((edge < b.center.z ? z.min.z : z.max.z) - edge) < 7f);
            s.z0 = b.min.z - (Walkway(b, b.min.z, -1, floorTop, floorLow) || Open(b.min.z) ? 1f : 4.5f);
            s.z1 = b.max.z + (Walkway(b, b.max.z, 1, floorTop, floorLow) || Open(b.max.z) ? 1f : 4.5f);
            int bays = Mathf.Max(1, Mathf.CeilToInt((s.z1 - s.z0) / BayLength)); s.bayLength = (s.z1 - s.z0) / bays;
            s.rock = RockMaterial(root.parent != null ? root.parent.name : "", 1f);
            s.dark = RockMaterial(root.parent != null ? root.parent.name : "", .45f);
            var holder = new GameObject("Cave").transform; holder.SetParent(root, false);
            float wallBase = floorLow - 2.5f;

            PickHoles(s, floors, rng);
            var profile = Profile(s, wallBase);
            // Split the profile into left wall / ceiling / right wall at a third of the span from each side.
            int iL = profile.FindIndex(p => p.x > s.xW + (s.xE - s.xW) * .3f && p.y > s.spring - .5f);
            int iR = profile.FindLastIndex(p => p.x < s.xE - (s.xE - s.xW) * .3f && p.y > s.spring - .5f);
            if (iL < 1 || iR <= iL) { iL = profile.Count / 3; iR = profile.Count * 2 / 3; }
            var parts = new[] { (0, iL, "L"), (iL, iR, "C"), (iR, profile.Count - 3, "R") };
            float crown = s.spring + s.rise + 1.5f;

            for (int k = 0; k < bays; k++)
            {
                float za = s.z0 + k * s.bayLength;
                int rows = Mathf.Max(2, Mathf.CeilToInt(s.bayLength / Step));
                foreach (var (i0, i1, tag) in parts)
                {
                    var mb = new MeshBuilder(2);
                    Surface(mb, 0, i1 - i0, rows,
                        (i, j) => Tube(profile, i0 + i, za + j * s.bayLength / rows),
                        (i, j) => TubeNormal(profile, i0 + i),
                        p => Mathf.Lerp(WallDisplacement(p.p), CeilingDisplacement(p.p), Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.3f, .85f, Mathf.Abs(p.n.y)))),
                        (i, j) => tag == "C" && InHole(s, (Tube(profile, i0 + i, za + j * s.bayLength / rows).p + Tube(profile, i0 + i + 1, za + (j + 1) * s.bayLength / rows).p) / 2));
                    if (tag != "C")
                    {
                        // Plain dark footing from the chasm floor to where the rock face begins.
                        float x = tag == "L" ? s.xW - .4f : s.xE + .4f;
                        mb.Box(new Vector3(x, (pit + wallBase) / 2 + .3f, za + s.bayLength / 2), new Vector3(1.6f, wallBase - pit + .6f, s.bayLength + .02f), Quaternion.identity, 1);
                    }
                    else mb.Box(new Vector3((s.xW + s.xE) / 2, pit, za + s.bayLength / 2), new Vector3(s.xE - s.xW + 2, .5f, s.bayLength + .02f), Quaternion.identity, 1);
                    Emit(holder, mb, new[] { s.rock, s.dark }, $"Cave {k}{tag}");
                }
            }
            // Side rock faces block the camera from orbiting out of the cave.
            s.CameraBlockers.Add(new Bounds(new Vector3(s.xW - .8f, (pit + crown) / 2, (s.z0 + s.z1) / 2), new Vector3(2.6f, crown - pit, s.z1 - s.z0)));
            s.CameraBlockers.Add(new Bounds(new Vector3(s.xE + .8f, (pit + crown) / 2, (s.z0 + s.z1) / 2), new Vector3(2.6f, crown - pit, s.z1 - s.z0)));
            EndCap(holder, s, s.z0, -1, wallBase, pit, floorTop, floorLow, keepOpen);
            EndCap(holder, s, s.z1, 1, wallBase, pit, floorTop, floorLow, keepOpen);
            SealWalls(holder, s, authored, rng);
            CorridorWalls(holder, s, authored, floors, neighbourWalk, keepOpen);
            Stalactites(holder, s, floors, rng);
            return s;
        }

        // ---- Corridor walls: every floor edge that borders the void is closed by rock right at the edge ----------
        // The playable world is only the corridors themselves: nothing is visible past a walkway edge but its wall.
        // Edges with walkable ground beyond them (at any height: doorways, stairs, balconies) and edges already
        // closed by a full-height authored wall stay as they are; a low parapet gets the rock directly behind it.
        private static void CorridorWalls(Transform holder, Shell s, Renderer[] authored, Renderer[] floors, List<Bounds> neighbourWalk, List<Bounds> keepOpen)
        {
            const float Cell = .5f, Thick = .8f, Piece = 6f;
            bool WallPart(string n) => n == "WallBody" || n == "Base" || n == "Coping";
            bool Geometry(Transform t) { for (; t != null; t = t.parent) if (t.name.EndsWith("Geometry") || t.name.StartsWith("ConnectedWorld") || t.name.StartsWith("Boundary")) return true; return false; }
            var walk = authored.Where(r => r is MeshRenderer && r.bounds.size.y < 1.3f && !WallPart(r.name) && (floors.Contains(r) || Geometry(r.transform)))
                               .Select(r => r.bounds).Concat(floors.Select(f => f.bounds)).Concat(neighbourWalk).ToList();
            var tall = authored.Where(r => r is MeshRenderer && r.bounds.size.y >= 2.4f && Mathf.Min(r.bounds.size.x, r.bounds.size.z) <= 1.6f
                                           && (r.name == "WallBody" || r.name.StartsWith("Arch") || r.name.Contains("Gate"))).Select(r => r.bounds).ToList();
            var low = authored.Where(r => r is MeshRenderer && WallPart(r.name) && r.bounds.size.y < 2.4f).Select(r => r.bounds).ToList();
            bool Inside(Bounds b, Vector3 p, float pad) => p.x >= b.min.x - pad && p.x <= b.max.x + pad && p.z >= b.min.z - pad && p.z <= b.max.z + pad;
            int pieces = 0, inside = 0;
            foreach (var f in floors)
            {
                var fb = f.bounds; float top = fb.max.y;
                foreach (var (n, along) in new[] { (Vector3.right, Vector3.forward), (Vector3.left, Vector3.forward), (Vector3.forward, Vector3.right), (Vector3.back, Vector3.right) })
                {
                    float edgeStart = Vector3.Dot(fb.min, along), length = Vector3.Dot(fb.size, along);
                    var edgeOrigin = fb.center + Vector3.Scale(n, fb.extents) - along * (length / 2); edgeOrigin.y = top;
                    int count = Mathf.Max(1, Mathf.RoundToInt(length / Cell)); float cell = length / count;
                    var offsets = new float[count];
                    for (int i = 0; i < count; i++)
                    {
                        var e = edgeOrigin + along * ((i + .5f) * cell);
                        var probe = e + n * .35f;
                        if (walk.Any(w => Inside(w, probe, 0) && w.max.y > top - 12f && w.max.y < top + 6f)) { offsets[i] = float.NaN; continue; }
                        // Gates, exits and region boundaries always stay open, and so does anything solid to walk on
                        // (stairs, ramps, the next region) found by a downward ray past the edge.
                        if (keepOpen.Any(z => Inside(z, e, 0) && z.min.y < top + 2f && z.max.y > top - 6f)) { offsets[i] = float.NaN; continue; }
                        if (!low.Any(w => Inside(w, probe, .05f)) && Ground(probe, top)) { offsets[i] = float.NaN; continue; }
                        if (tall.Any(w => Inside(w, e, .3f) && w.min.y < top + .5f && w.max.y > top + 2f)) { offsets[i] = float.NaN; continue; }
                        float off = .1f;
                        foreach (var w in low) if (Inside(w, e, .45f) && w.max.y > top + .2f && w.min.y < top + .3f)
                                off = Mathf.Max(off, Vector3.Dot(n, new Vector3(n.x > 0 ? w.max.x : w.min.x, 0, n.z > 0 ? w.max.z : w.min.z) - new Vector3(e.x, 0, e.z)) + .05f);
                        offsets[i] = off;
                    }
                    for (int i0 = 0; i0 < count;)
                    {
                        if (float.IsNaN(offsets[i0])) { i0++; continue; }
                        int i1 = i0; float off = offsets[i0];
                        while (i1 + 1 < count && !float.IsNaN(offsets[i1 + 1]) && Mathf.Abs(offsets[i1 + 1] - off) < .05f && (i1 + 2 - i0) * cell <= Piece) i1++;
                        // Runs that reach a corner of the floor wrap past it so neighbouring edges' walls meet.
                        float a = i0 * cell - (i0 == 0 ? off + Thick : 0), b = (i1 + 1) * cell + (i1 == count - 1 ? off + Thick : 0);
                        var mid = edgeOrigin + along * ((a + b) / 2) + n * (off + Thick / 2);
                        float bottom = top - 1.2f, ceil = s.CeilingY(mid.x) + .6f;
                        // Never stand rock on walkable floor: when the far side of this piece is still floor at this height
                        // (rooms meeting at a parapet or partition), the edge is interior and stays open.
                        var beyond = mid + n * (Thick / 2 + .45f); beyond.y = top;
                        if (floors.Any(w => Inside(w.bounds, beyond, 0) && Mathf.Abs(w.bounds.max.y - top) < .6f)) { inside++; i0 = i1 + 1; continue; }
                        if (ceil - bottom > .5f)
                        {
                            var size = along * (b - a) + new Vector3(Mathf.Abs(n.x), 0, Mathf.Abs(n.z)) * Thick + Vector3.up * (ceil - bottom);
                            size = new Vector3(Mathf.Abs(size.x), size.y, Mathf.Abs(size.z));
                            var centre = new Vector3(mid.x, (bottom + ceil) / 2, mid.z);
                            var mb = new MeshBuilder(1);
                            RockFace(mb, edgeOrigin + along * a + n * off, along, n, b - a, bottom, ceil);
                            RockSlab(mb, centre + n * .35f, size - new Vector3(Mathf.Abs(n.x), 0, Mathf.Abs(n.z)) * .35f, 0);
                            Emit(holder, mb, new[] { s.rock }, "Corridor wall");
                            s.CameraBlockers.Add(new Bounds(centre, size));
                            if (b - a >= 2f) s.WallFaces.Add((new Vector3(mid.x, top + 2.3f, mid.z) - n * (Thick / 2 + .02f), -n));
                            pieces++;
                        }
                        i0 = i1 + 1;
                    }
                }
            }
            Debug.Log($"DungeonCave {holder.parent.parent.name}: {pieces} corridor wall pieces close the walkway edges ({inside} interior edges left open)");
        }

        // Visible, solid ground (floor, stair, ramp, the next region) just past an edge, within a fall's reach.
        private static bool Ground(Vector3 probe, float top)
        {
            if (!Physics.Raycast(new Vector3(probe.x, top + 2.5f, probe.z), Vector3.down, out var hit, 15f, ~0, QueryTriggerInteraction.Ignore)) return false;
            if (hit.normal.y < .5f || hit.point.y > top + 2.2f || hit.point.y < top - 12f) return false;
            var c = hit.collider; // invisible blockers do not count as somewhere to walk
            return c.GetComponent<Renderer>() != null || c.GetComponentInParent<Renderer>() != null || c.GetComponentInChildren<Renderer>() != null;
        }

        // Inner face of a corridor wall: an irregular carved rock surface that only ever recedes into the rock
        // (0–0.5 m), so it never narrows the walkway. World-space noise keeps neighbouring pieces continuous.
        private static void RockFace(MeshBuilder mb, Vector3 start, Vector3 along, Vector3 n, float length, float bottom, float ceil)
        {
            int nu = Mathf.Max(1, Mathf.CeilToInt(length / .4f)), nv = Mathf.Max(1, Mathf.CeilToInt((ceil - bottom) / .4f));
            var inward = -n;
            Surface(mb, 0, nu, nv,
                (i, j) => new Sample { p = new Vector3(start.x, bottom, start.z) + along * (Mathf.Clamp(i, 0, nu) * length / nu) + Vector3.up * (Mathf.Clamp(j, 0, nv) * (ceil - bottom) / nv) },
                (i, j) => inward,
                p => -Mathf.Clamp01(N(p.p * .35f) * .8f + .45f + N(p.p * 1.3f) * .25f + Mathf.Sin(p.p.y * 2.1f + N(p.p * .3f) * 4f) * .08f) * .5f,
                (i, j) => false);
        }

        // ---- Tunnel profile -----------------------------------------------------------------------------------
        private struct Sample { public Vector3 p, n; }

        // Cross-section (x,y) of the tunnel, resampled at even arc length: left wall up, rounded corner, a gently
        // arched low ceiling, right corner, right wall down. One extra point at each end lets normals extend past it.
        private static List<Vector2> Profile(Shell s, float wallBase)
        {
            var pts = new List<Vector2>();
            float R = CornerRadius;
            for (float y = wallBase; y < s.spring - R; y += .25f) pts.Add(new Vector2(s.xW, y));
            for (int a = 0; a <= 12; a++) { float t = Mathf.PI - a * Mathf.PI / 24; pts.Add(new Vector2(s.xW + R + R * Mathf.Cos(t), s.spring - R + R * Mathf.Sin(t))); }
            for (float x = s.xW + R + .25f; x < s.xE - R; x += .25f) pts.Add(new Vector2(x, s.CeilingY(x)));
            for (int a = 0; a <= 12; a++) { float t = Mathf.PI / 2 - a * Mathf.PI / 24; pts.Add(new Vector2(s.xE - R + R * Mathf.Cos(t), s.spring - R + R * Mathf.Sin(t))); }
            for (float y = s.spring - R - .25f; y >= wallBase; y -= .25f) pts.Add(new Vector2(s.xE, y));
            // Even arc-length resample.
            var outPts = new List<Vector2> { pts[0] }; float carry = 0;
            for (int i = 1; i < pts.Count; i++)
            {
                Vector2 a = pts[i - 1], b = pts[i]; float len = (b - a).magnitude, t = Step - carry;
                while (t <= len) { outPts.Add(Vector2.Lerp(a, b, t / len)); t += Step; }
                carry = len - (t - Step);
            }
            outPts.Add(pts[pts.Count - 1]);
            outPts.Insert(0, outPts[0] * 2 - outPts[1]); outPts.Add(outPts[outPts.Count - 1] * 2 - outPts[outPts.Count - 2]);
            return outPts;
        }
        // Index 0 of the usable profile is outPts[1]; i may run from -1 to Count-2.
        private static Sample Tube(List<Vector2> profile, int i, float z)
        {
            var p = profile[Mathf.Clamp(i + 1, 0, profile.Count - 1)];
            return new Sample { p = new Vector3(p.x, p.y, z), n = TubeNormal(profile, i) };
        }
        private static Vector3 TubeNormal(List<Vector2> profile, int i)
        {
            int a = Mathf.Clamp(i, 0, profile.Count - 1), b = Mathf.Clamp(i + 2, 0, profile.Count - 1);
            var t = (profile[b] - profile[a]).normalized;
            // Profile runs clockwise seen from -z (up the left wall, across, down the right): inward is the left normal.
            return new Vector3(t.y, -t.x, 0);
        }

        // ---- Rock displacement ---------------------------------------------------------------------------------
        private static float N(Vector3 p) =>
            (Mathf.PerlinNoise(p.x + 13.1f, p.y + 7.7f) + Mathf.PerlinNoise(p.y + 31.7f, p.z + 3.3f) + Mathf.PerlinNoise(p.z + 57.3f, p.x + 11.1f)) / 1.5f - 1f;
        private static float WallDisplacement(Vector3 p)
        {
            float d = N(p * .17f) * 1.25f + N(p * .5f + new Vector3(5, 9, 2)) * .4f + N(p * 1.5f) * .12f;
            d += Mathf.Sin(p.y * 2.3f + N(p * .22f) * 5f) * .1f;              // rough bedding strata
            return Mathf.Clamp(d, -.9f, 1.2f);
        }
        private static float CeilingDisplacement(Vector3 p)
        {
            float d = N(p * .2f) * .6f + Mathf.Max(0, N(p * .33f + new Vector3(3, 1, 7)) - .1f) * 1.2f + N(p * .9f) * .2f + N(p * 2.2f) * .06f;
            return Mathf.Clamp(d, -.6f, .75f);
        }

        // Displaced grid over parameter indices 0..nu × 0..nv. Normals come from central differences of the displaced
        // positions (including one ring outside the grid), so chunks built separately meet without shading seams.
        private static void Surface(MeshBuilder mb, int sub, int nu, int nv, Func<int, int, Sample> basePoint, Func<int, int, Vector3> baseNormal,
            Func<Sample, float> displacement, Func<int, int, bool> skipQuad)
        {
            var pos = new Vector3[nu + 3, nv + 3];
            for (int i = -1; i <= nu + 1; i++)
                for (int j = -1; j <= nv + 1; j++)
                {
                    var sm = basePoint(i, j); sm.n = baseNormal(i, j);
                    pos[i + 1, j + 1] = sm.p + sm.n * displacement(sm);
                }
            var grid = new int[nu + 1, nv + 1];
            for (int i = 0; i <= nu; i++)
                for (int j = 0; j <= nv; j++)
                {
                    var du = pos[i + 2, j + 1] - pos[i, j + 1]; var dv = pos[i + 1, j + 2] - pos[i + 1, j];
                    var n = Vector3.Cross(du, dv).normalized; if (Vector3.Dot(n, baseNormal(i, j)) < 0) n = -n;
                    grid[i, j] = mb.Vertex(pos[i + 1, j + 1], n);
                }
            for (int i = 0; i < nu; i++)
                for (int j = 0; j < nv; j++)
                {
                    if (skipQuad(i, j)) continue;
                    mb.QuadIndices(sub, grid[i, j], grid[i + 1, j], grid[i + 1, j + 1], grid[i, j + 1], baseNormal(i, j));
                }
        }

        // ---- Ceiling holes (light shafts through cracks) --------------------------------------------------------
        private static void PickHoles(Shell s, Renderer[] floors, System.Random rng)
        {
            var candidates = floors.Where(f => f.bounds.size.x * f.bounds.size.z > 20f).OrderBy(_ => rng.Next()).ToList();
            foreach (var f in candidates)
            {
                if (s.Holes.Count >= 2) break;
                var fb = f.bounds;
                var c = new Vector3(Mathf.Lerp(fb.min.x + 1.5f, fb.max.x - 1.5f, R(rng)), 0, Mathf.Lerp(fb.min.z + 1.5f, fb.max.z - 1.5f, R(rng)));
                if (c.z < s.z0 + 8 || c.z > s.z1 - 8 || c.x < s.xW + CornerRadius + 2 || c.x > s.xE - CornerRadius - 2) continue;
                if (s.Holes.Any(h => (new Vector2(h.x, h.z) - new Vector2(c.x, c.z)).sqrMagnitude < 225f)) continue;
                c.y = s.CeilingY(c.x);
                s.Holes.Add(c); s.HoleRadii.Add(Mathf.Lerp(.9f, 1.4f, R(rng)));
            }
        }
        private static bool InHole(Shell s, Vector3 p)
        {
            for (int h = 0; h < s.Holes.Count; h++)
            {
                var d = new Vector2(p.x - s.Holes[h].x, p.z - s.Holes[h].z);
                float r = s.HoleRadii[h] * (1 + .35f * N(p * .9f));
                if (d.sqrMagnitude < r * r) return true;
            }
            return false;
        }

        // ---- Ends -----------------------------------------------------------------------------------------------
        // Is there anything to walk on just past this end of the floors?
        private static bool Walkway(Bounds b, float edge, int outward, float floorTop, float floorLow)
        {
            for (float x = b.min.x; x <= b.max.x; x += .5f)
                foreach (float reach in new[] { 1.2f, 2.5f, 4f, 5.5f })
                {
                    var probe = new Vector3(x, floorTop + 4f, edge + outward * reach);
                    if (Physics.Raycast(probe, Vector3.down, out var hit, 16f, ~0, QueryTriggerInteraction.Ignore) && hit.normal.y >= .6f &&
                        hit.point.y >= floorLow - 6f && hit.point.y <= floorTop + 3f) return true;
                }
            return false;
        }

        // Rock face closing the tunnel. Where a walkway continues (next region, bridge, stairs) it opens in a ragged
        // tunnel mouth with a short rock throat; with nothing beyond it is solid.
        private static void EndCap(Transform holder, Shell s, float zEdge, int outward, float wallBase, float pit, float floorTop, float floorLow, List<Bounds> keepOpen)
        {
            float o0 = float.MaxValue, o1 = float.MinValue, sillLow = float.MaxValue, sillHigh = float.MinValue;
            for (float x = s.xW + .5f; x <= s.xE - .5f; x += .5f)
                foreach (float reach in new[] { 0f, 1.2f, 2.6f, 4.2f })
                {
                    var probe = new Vector3(x, floorTop + 4f, zEdge + outward * reach);
                    if (!Physics.Raycast(probe, Vector3.down, out var hit, 16f, ~0, QueryTriggerInteraction.Ignore) || hit.normal.y < .6f) continue;
                    if (hit.point.y < floorLow - 6f || hit.point.y > floorTop + 3f) continue;
                    o0 = Mathf.Min(o0, x); o1 = Mathf.Max(o1, x); sillLow = Mathf.Min(sillLow, hit.point.y); sillHigh = Mathf.Max(sillHigh, hit.point.y);
                    break;
                }
            // A gate or exit near this end always gets a mouth, even before the next region has loaded.
            foreach (var z in keepOpen)
            {
                if (Mathf.Min(Mathf.Abs(z.min.z - zEdge), Mathf.Abs(z.max.z - zEdge)) > 7f && !(z.min.z < zEdge && z.max.z > zEdge)) continue;
                if (z.min.y > floorTop + 2f || z.min.y < floorLow - 7f) continue;
                o0 = Mathf.Min(o0, z.min.x); o1 = Mathf.Max(o1, z.max.x);
                sillLow = Mathf.Min(sillLow, z.min.y); sillHigh = Mathf.Max(sillHigh, Mathf.Min(z.min.y + 2.5f, floorTop));
            }
            bool mouth = o1 >= o0;
            if (mouth) { o0 = Mathf.Max(s.xW + 1f, o0 - 1f); o1 = Mathf.Min(s.xE - 1f, o1 + 1f); }
            float oc = (o0 + o1) / 2, half = Mathf.Max(.8f, (o1 - o0) / 2);
            float bottom = sillLow - .4f, jamb = sillHigh + 2.9f, head = Mathf.Min(1.4f, half * .6f);
            float Top(float x) { float u = (x - oc) / half; return jamb + head * Mathf.Sqrt(Mathf.Max(0, 1 - u * u)); }
            bool Inside(Vector3 p)
            {
                if (!mouth) return false;
                float wobble = N(p * .8f) * .35f;
                return p.x > o0 - wobble && p.x < o1 + wobble && p.y > bottom && p.y < Top(p.x) + wobble;
            }
            float x0 = s.xW - 1.5f, x1 = s.xE + 1.5f, y0 = wallBase, y1 = s.spring + s.rise + 1.6f;
            int nu = Mathf.CeilToInt((x1 - x0) / Step), nv = Mathf.CeilToInt((y1 - y0) / Step);
            var face = new Vector3(0, 0, -outward);
            var mb = new MeshBuilder(2);
            Surface(mb, 0, nu, nv,
                (i, j) => new Sample { p = new Vector3(x0 + i * (x1 - x0) / nu, y0 + j * (y1 - y0) / nv, zEdge), n = face },
                (i, j) => face,
                p => Mathf.Clamp(N(p.p * .2f) * 1f + N(p.p * .6f) * .35f + N(p.p * 1.6f) * .1f, -.2f, .9f) + .2f,
                (i, j) => Inside(new Vector3(x0 + (i + .5f) * (x1 - x0) / nu, y0 + (j + .5f) * (y1 - y0) / nv, zEdge)));
            mb.Box(new Vector3((s.xW + s.xE) / 2, (pit + wallBase) / 2 + .3f, zEdge + outward * .5f), new Vector3(s.xE - s.xW + 3, wallBase - pit + .6f, 1.5f), Quaternion.identity, 1);
            float crown = y1;
            void Block(float a, float b, float c, float d) { if (b - a > .1f && d - c > .1f) s.CameraBlockers.Add(new Bounds(new Vector3((a + b) / 2, (c + d) / 2, zEdge + outward * .6f), new Vector3(b - a, d - c, 1.6f))); }
            if (!mouth) Block(s.xW, s.xE, pit, crown);
            else
            {
                Block(s.xW, o0 - .3f, pit, crown); Block(o1 + .3f, s.xE, pit, crown); Block(o0, o1, jamb + head + .2f, crown); Block(o0, o1, pit, bottom);
                // Rock throat: the mouth outline extruded 2 m outward, faced inward.
                var outline = new List<Vector3>();
                for (float y = bottom; y < jamb; y += Step) outline.Add(new Vector3(o0, y, 0));
                int arcSteps = Mathf.Max(6, Mathf.CeilToInt(Mathf.PI * half / Step));
                for (int a = 0; a <= arcSteps; a++) { float x = Mathf.Lerp(o0, o1, a / (float)arcSteps); outline.Add(new Vector3(x, Top(x), 0)); }
                for (float y = jamb - Step; y >= bottom; y -= Step) outline.Add(new Vector3(o1, y, 0));
                var centre = new Vector3(oc, (bottom + jamb) / 2, 0);
                Surface(mb, 0, outline.Count - 1, 4,
                    (i, j) => { var q = outline[Mathf.Clamp(i, 0, outline.Count - 1)]; return new Sample { p = new Vector3(q.x, q.y, zEdge + outward * (j * .5f - .2f)) }; },
                    (i, j) => { var q = outline[Mathf.Clamp(i, 0, outline.Count - 1)]; var n = centre - q; n.z = 0; if (q.y > jamb - .01f) n = new Vector3(n.x * .3f, n.y, 0); return n.normalized; },
                    p => Mathf.Clamp(N(p.p * .7f) * .3f, -.15f, .25f) - .12f,
                    (i, j) => false);
            }
            Emit(holder, mb, new[] { s.rock, s.dark }, outward < 0 ? "Cave end (start)" : "Cave end (far)");
        }

        // ---- Corridors: authored masonry walls sealed into the rock ceiling ---------------------------------------
        private static void SealWalls(Transform holder, Shell s, Renderer[] authored, System.Random rng)
        {
            var mb = new MeshBuilder(1); int sealedCount = 0, flared = 0;
            var walls = new List<Bounds>();
            foreach (var r in authored)
            {
                string n = r.name;
                var b = r.bounds;
                if (n == "WallBody" || n.StartsWith("Arch_Gothic"))
                {
                    float thin = Mathf.Min(b.size.x, b.size.z);
                    if (b.size.y < 2.5f || thin > 1.6f) continue;
                    walls.Add(b);
                }
                else if (n.StartsWith("Column_Round") && !n.Contains("Short"))
                {
                    float radius = Mathf.Max(b.extents.x, b.extents.z);
                    float ceil = s.CeilingY(b.center.x) + .5f;
                    if (ceil - b.max.y < .2f) continue;
                    RockCone(mb, new Vector3(b.center.x, b.max.y - .1f, b.center.z), radius * 1.05f, radius * 2.2f, ceil - b.max.y + .1f, 0, rng);
                    s.CameraBlockers.Add(new Bounds(new Vector3(b.center.x, (b.max.y + ceil) / 2, b.center.z), new Vector3(radius * 3, ceil - b.max.y, radius * 3)));
                    flared++;
                }
            }
            // Free-standing decorative arches stay as they are; only arches set into a wall run are sealed above.
            var bodies = authored.Where(r => r.name == "WallBody").Select(r => r.bounds).ToList();
            walls = walls.Where(w => bodies.Contains(w) || bodies.Any(o => { var e = o; e.Expand(new Vector3(.6f, 0, .6f)); return e.Intersects(w); })).ToList();
            // Gaps between collinear wall segments (doorways without an arch) get a rock lintel at door height.
            var lintels = new List<Bounds>();
            for (int a = 0; a < walls.Count; a++)
                for (int c = 0; c < walls.Count; c++)
                {
                    if (a == c) continue; var A = walls[a]; var C = walls[c];
                    bool alongX = A.size.x > A.size.z;
                    if (alongX != (C.size.x > C.size.z)) continue;
                    if (alongX ? Mathf.Abs(A.center.z - C.center.z) > .3f : Mathf.Abs(A.center.x - C.center.x) > .3f) continue;
                    float gapStart = alongX ? A.max.x : A.max.z, gapEnd = alongX ? C.min.x : C.min.z, gap = gapEnd - gapStart;
                    // Only doorway-wide gaps get a lintel: over a narrow slit the slab read as a dark block hanging in the air.
                    if (gap < 1.6f || gap > 4.6f) continue;
                    if (walls.Any(w => w != A && w != C && (alongX ? (w.center.x > gapStart && w.center.x < gapEnd && Mathf.Abs(w.center.z - A.center.z) < .6f)
                                                                  : (w.center.z > gapStart && w.center.z < gapEnd && Mathf.Abs(w.center.x - A.center.x) < .6f)))) continue;
                    float floor = Mathf.Max(A.min.y, C.min.y), y = floor + 3.1f;
                    var size = alongX ? new Vector3(gap + .2f, 0, Mathf.Max(A.size.z, C.size.z)) : new Vector3(Mathf.Max(A.size.x, C.size.x), 0, gap + .2f);
                    var centre = alongX ? new Vector3((gapStart + gapEnd) / 2, 0, A.center.z) : new Vector3(A.center.x, 0, (gapStart + gapEnd) / 2);
                    lintels.Add(new Bounds(new Vector3(centre.x, y + .06f, centre.z), new Vector3(size.x, .12f, size.z)));
                }
            foreach (var w in walls.Concat(lintels))
            {
                float ceil = s.CeilingY(w.center.x) + .6f, bottom = w.max.y - .12f;
                if (ceil - bottom < .3f) continue;
                bool alongX = w.size.x > w.size.z;
                var size = new Vector3(w.size.x + (alongX ? .1f : .35f), ceil - bottom, w.size.z + (alongX ? .35f : .1f));
                RockSlab(mb, new Vector3(w.center.x, bottom + size.y / 2, w.center.z), size, 0);
                s.CameraBlockers.Add(new Bounds(new Vector3(w.center.x, (bottom + ceil) / 2, w.center.z), size));
                sealedCount++;
            }
            if (!mb.Empty) Emit(holder, mb, new[] { s.rock }, "Sealed wall tops");
            Debug.Log($"DungeonCave {holder.parent.parent.name}: {sealedCount} wall tops sealed ({lintels.Count} lintels), {flared} columns flared into rock");
        }

        // Rough box of rock: each side is a small displaced grid bulging outward, bottom left flat.
        private static void RockSlab(MeshBuilder mb, Vector3 centre, Vector3 size, int sub)
        {
            var h = size / 2;
            foreach (var (n, u, v) in new[] { (Vector3.right, Vector3.forward, Vector3.up), (Vector3.left, Vector3.forward, Vector3.up), (Vector3.forward, Vector3.right, Vector3.up), (Vector3.back, Vector3.right, Vector3.up), (Vector3.down, Vector3.right, Vector3.forward) })
            {
                float lu = Mathf.Abs(Vector3.Dot(size, u)), lv = Mathf.Abs(Vector3.Dot(size, v));
                int nu = Mathf.Max(1, Mathf.CeilToInt(lu / .5f)), nv = Mathf.Max(1, Mathf.CeilToInt(lv / .5f));
                var origin = centre + Vector3.Scale(n, h) - u * lu / 2 - v * lv / 2;
                bool bottom = n == Vector3.down;
                Surface(mb, sub, nu, nv,
                    (i, j) => new Sample { p = origin + u * (Mathf.Clamp(i, 0, nu) * lu / nu) + v * (Mathf.Clamp(j, 0, nv) * lv / nv) },
                    (i, j) => n,
                    p =>
                    {
                        // Edges stay put so faces meet; bulges grow toward the middle of each face and fade at the bottom.
                        var local = p.p - origin; float a = Vector3.Dot(local, u) / lu, c = Vector3.Dot(local, v) / lv;
                        float edge = Mathf.Clamp01(Mathf.Min(Mathf.Min(a, 1 - a), Mathf.Min(c, 1 - c)) * 6f);
                        return bottom ? 0 : (N(p.p * 1.1f) * .14f + .06f) * edge;
                    },
                    (i, j) => false);
            }
        }

        // Rock flare from a column capital up into the ceiling (and the stalactite shape, upside down).
        private static void RockCone(MeshBuilder mb, Vector3 bottomCentre, float r0, float r1, float height, int sub, System.Random rng, bool hanging = false)
        {
            const int sides = 9; int rings = Mathf.Max(2, Mathf.CeilToInt(height / .45f));
            var verts = new Vector3[sides, rings + 1];
            float seed = R(rng) * 50;
            for (int j = 0; j <= rings; j++)
                for (int i = 0; i < sides; i++)
                {
                    float t = j / (float)rings, a = i * Mathf.PI * 2 / sides;
                    float r = Mathf.Lerp(r0, r1, hanging ? t : t * t) * (1 + .22f * (Mathf.PerlinNoise(seed + i * .7f, j * .5f) - .5f) * 2);
                    verts[i, j] = bottomCentre + new Vector3(Mathf.Cos(a) * r, (hanging ? -1 : 1) * t * height, Mathf.Sin(a) * r);
                }
            for (int j = 0; j < rings; j++)
                for (int i = 0; i < sides; i++)
                {
                    int i2 = (i + 1) % sides;
                    var out1 = ((verts[i, j] + verts[i2, j + 1]) / 2 - (bottomCentre + Vector3.up * ((hanging ? -1 : 1) * height * (j + .5f) / rings))).normalized;
                    mb.FlatQuad(sub, verts[i, j], verts[i2, j], verts[i2, j + 1], verts[i, j + 1], out1);
                }
            if (hanging)
                for (int i = 0; i < sides; i++) mb.FlatTri(sub, verts[i, rings], verts[(i + 1) % sides, rings], bottomCentre + Vector3.down * height * 1.12f, Vector3.down);
            else
                for (int i = 0; i < sides; i++) mb.FlatTri(sub, verts[i, 0], verts[(i + 1) % sides, 0], bottomCentre, Vector3.down);
        }

        // Clusters of stalactites, kept high enough above the highest walkway to never reach a head or blade.
        private static void Stalactites(Transform holder, Shell s, Renderer[] floors, System.Random rng)
        {
            var chunks = new Dictionary<int, MeshBuilder>(); int made = 0;
            float area = (s.xE - s.xW) * (s.z1 - s.z0);
            int clusters = Mathf.Clamp(Mathf.RoundToInt(area / 70f), 8, 40);
            for (int c = 0; c < clusters; c++)
            {
                var centre = new Vector3(Mathf.Lerp(s.xW + CornerRadius + 1.7f, s.xE - CornerRadius - 1.7f, R(rng)), 0, Mathf.Lerp(s.z0 + 2, s.z1 - 2, R(rng)));
                if (InHole(s, centre)) continue;
                int count = 2 + rng.Next(5);
                for (int n = 0; n < count; n++)
                {
                    var p = centre + new Vector3((R(rng) - .5f) * 2.4f, 0, (R(rng) - .5f) * 2.4f);
                    float roof = s.CeilingY(p.x) - CeilingDisplacement(new Vector3(p.x, s.CeilingY(p.x), p.z)) + .15f;
                    float floorBelow = Physics.Raycast(new Vector3(p.x, roof - .3f, p.z), Vector3.down, out var hit, 20f, ~0, QueryTriggerInteraction.Ignore) ? hit.point.y : s.floorTop - 10;
                    float maxLen = roof - Mathf.Max(floorBelow, s.floorTop - 1f) - 3.3f;
                    if (maxLen < .3f) continue;
                    float len = Mathf.Min(maxLen, Mathf.Lerp(.35f, 1.5f, R(rng) * R(rng) + .1f));
                    int chunk = Mathf.FloorToInt((p.z - s.z0) / s.bayLength) * 3 + Mathf.Clamp(Mathf.FloorToInt((p.x - s.xW) / (s.xE - s.xW) * 3), 0, 2);
                    if (!chunks.TryGetValue(chunk, out var mb)) chunks[chunk] = mb = new MeshBuilder(1);
                    RockCone(mb, new Vector3(p.x, roof, p.z), Mathf.Lerp(.12f, .3f, R(rng)) * Mathf.Sqrt(len), .02f, len, 0, rng, true);
                    made++;
                }
            }
            foreach (var pair in chunks) Emit(holder, pair.Value, new[] { s.rock }, "Stalactites " + pair.Key);
        }

        // ---- Light through the cracks ---------------------------------------------------------------------------
        public static void Shafts(Transform root, Shell s)
        {
            var glow = Resources.Load<Material>("HollowVFX/VfxAdditive");
            var holder = new GameObject("Light Shafts").transform; holder.SetParent(root, false);
            for (int h = 0; h < s.Holes.Count; h++)
            {
                var hole = s.Holes[h];
                float floorY = Physics.Raycast(hole + Vector3.down * .8f, Vector3.down, out var hit, 40f, ~0, QueryTriggerInteraction.Ignore) ? hit.point.y : hole.y - 10f;
                float d = hole.y - floorY; if (d < 3f) continue;
                var go = new GameObject("Shaft"); go.transform.SetParent(holder, true); go.transform.position = hole + Vector3.up * 1.2f;
                go.transform.rotation = Quaternion.LookRotation(Vector3.down, Vector3.forward);
                var light = go.AddComponent<Light>(); light.type = LightType.Spot; light.color = new Color(.62f, .72f, .95f);
                light.range = d + 5; light.spotAngle = 40; light.innerSpotAngle = 14; light.intensity = Mathf.Min(40f, .55f * d * d); light.shadows = LightShadows.None;
                if (glow == null) { LightDistanceCull.Attach(go, light, 45f); continue; }
                var mat = new Material(glow) { name = "ShaftGlow" }; mat.SetColor("_BaseColor", new Color(.55f, .66f, .92f, .08f));
                var beam = new GameObject("Beam"); beam.transform.SetParent(go.transform, false);
                beam.transform.SetPositionAndRotation(hole + Vector3.up * .4f, Quaternion.identity);
                float w = s.HoleRadii[h] * 1.7f;
                beam.AddComponent<MeshFilter>().sharedMesh = BeamMesh(d + .7f, w, w * 1.6f);
                var r = beam.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
                Dust(go.transform, glow, hole, d);
                LightDistanceCull.Attach(go, light, 45f);
            }
        }

        private static Mesh BeamMesh(float height, float topWidth, float bottomWidth)
        {
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
            for (int k = 0; k < 3; k++)
            {
                var r = Quaternion.Euler(0, k * 60, 0); int i = v.Count;
                v.Add(r * new Vector3(-topWidth / 2, 0, 0)); v.Add(r * new Vector3(topWidth / 2, 0, 0));
                v.Add(r * new Vector3(bottomWidth / 2, -height, 0)); v.Add(r * new Vector3(-bottomWidth / 2, -height, 0));
                uv.Add(new Vector2(0, .5f)); uv.Add(new Vector2(1, .5f)); uv.Add(new Vector2(1, .94f)); uv.Add(new Vector2(0, .94f));
                tri.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 });
            }
            var m = new Mesh { name = "LightShaft" }; m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(tri, 0); m.RecalculateNormals(); m.RecalculateBounds(); return m;
        }

        private static void Dust(Transform parent, Material mat, Vector3 hole, float height)
        {
            var go = new GameObject("Dust"); go.transform.SetParent(parent, false); go.transform.SetPositionAndRotation(hole + Vector3.down * height * .5f, Quaternion.identity);
            var ps = go.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.startLifetime = new ParticleSystem.MinMaxCurve(4f, 7f); main.startSpeed = new ParticleSystem.MinMaxCurve(.02f, .07f);
            main.startSize = new ParticleSystem.MinMaxCurve(.018f, .045f); main.startColor = new Color(.75f, .82f, .98f, .55f);
            main.gravityModifier = .004f; main.maxParticles = 40; main.simulationSpace = ParticleSystemSimulationSpace.World; main.prewarm = true;
            var em = ps.emission; em.rateOverTime = 6;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(1.6f, height * .85f, 1.6f);
            var r = go.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off;
            ps.Play();
        }

        // ---- Boulders and stalagmites ------------------------------------------------------------------------------
        // Only where the floor is solid but off the NavMesh (wall feet, corners, behind props), so nothing ever sits in
        // the player's or a monster's way.
        public static void Boulders(Transform root, Shell s, Renderer[] floors, List<Vector3> keepClear, System.Random rng, List<Bounds> occupied = null)
        {
            bool navmesh = false;
            foreach (var f in floors) if (NavMesh.SamplePosition(f.bounds.center + Vector3.up * f.bounds.extents.y, out _, 1.5f, NavMesh.AllAreas)) { navmesh = true; break; }
            if (!navmesh) { Debug.Log($"DungeonCave {root.parent.name}: no NavMesh, boulders skipped"); return; }
            var chunks = new Dictionary<int, MeshBuilder>();
            int piles = 0, budget = Mathf.Clamp(floors.Length * 3, 10, 30);
            for (int attempt = 0; attempt < budget * 14 && piles < budget; attempt++)
            {
                var f = floors[rng.Next(floors.Length)].bounds;
                var probe = new Vector3(Mathf.Lerp(f.min.x, f.max.x, R(rng)), f.max.y + 2.5f, Mathf.Lerp(f.min.z, f.max.z, R(rng)));
                if (!Physics.Raycast(probe, Vector3.down, out var ground, 4f, ~0, QueryTriggerInteraction.Ignore) || ground.normal.y < .85f) continue;
                var p = ground.point;
                if (NavMesh.SamplePosition(p, out _, .32f, NavMesh.AllAreas)) continue;
                if (Physics.CheckSphere(p + Vector3.up * .6f, .18f, ~0, QueryTriggerInteraction.Ignore)) continue;
                bool clear = true; foreach (var k in keepClear) if ((k - p).sqrMagnitude < 9f) { clear = false; break; }
                if (!clear) continue;
                // A pile spreads ~.7 m from its centre; keep it off authored props and residents.
                var pile = new Bounds(p + Vector3.up * .45f, new Vector3(1.5f, .9f, 1.5f));
                if (DungeonEnclosure.Blocked(occupied, pile)) continue;
                occupied?.Add(pile);
                int chunk = Mathf.FloorToInt((p.z - s.z0) / s.bayLength);
                if (!chunks.TryGetValue(chunk, out var mb)) chunks[chunk] = mb = new MeshBuilder(1);
                if (R(rng) < .3f)
                {
                    // Stalagmite group.
                    for (int n = 1 + rng.Next(3); n > 0; n--)
                    {
                        var q = p + new Vector3((R(rng) - .5f) * .6f, -.05f, (R(rng) - .5f) * .6f);
                        float len = Mathf.Lerp(.4f, 1.3f, R(rng));
                        RockCone(mb, q + Vector3.up * len * 1.12f, .03f, Mathf.Lerp(.14f, .26f, R(rng)), len, 0, rng, true);
                    }
                }
                else
                    for (int n = 3 + rng.Next(4); n > 0; n--)
                    {
                        float size = Mathf.Lerp(.18f, .55f, R(rng) * R(rng));
                        var offset = Quaternion.Euler(0, R(rng) * 360, 0) * Vector3.forward * Mathf.Lerp(0, .45f, R(rng));
                        mb.Boulder(p + offset + Vector3.up * size * .25f, new Vector3(size, size * Mathf.Lerp(.55f, .85f, R(rng)), size * Mathf.Lerp(.8f, 1.2f, R(rng))), Quaternion.Euler(0, R(rng) * 360, 0), 0, rng);
                    }
                piles++;
            }
            var holder = new GameObject("Boulders").transform; holder.SetParent(root, false);
            foreach (var pair in chunks) Emit(holder, pair.Value, new[] { s.rock }, "Boulders " + pair.Key);
            Debug.Log($"DungeonCave {root.parent.name}: {piles}/{budget} boulder piles");
        }

        // ---- Helpers ----------------------------------------------------------------------------------------------
        private static float R(System.Random rng) => (float)rng.NextDouble();

        private static void Emit(Transform parent, MeshBuilder mb, Material[] materials, string name)
        {
            if (mb.Empty) return;
            var go = new GameObject(name);                 // built at the world origin, then parented keeping world pose
            go.AddComponent<MeshFilter>().sharedMesh = mb.ToMesh(name);
            var r = go.AddComponent<MeshRenderer>(); r.sharedMaterials = materials;
            r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = true;
            go.transform.SetParent(parent, true);
        }

        private static readonly Dictionary<string, Material> rockCache = new Dictionary<string, Material>();
        private static Material RockMaterial(string region, float brightness)
        {
            string key = region + brightness;
            if (rockCache.TryGetValue(key, out var cached) && cached != null) return cached;
            var source = Resources.Load<Material>("HollowCave/CaveRock");
            var m = source != null ? new Material(source) : new Material(Shader.Find("Universal Render Pipeline/Lit"));
            m.name = "CaveRock " + region;
            // Per-region hue: dry brown-grey up top, wet blue-green in the flooded halls, colder below.
            Color tint = region.Contains("Drowned") ? new Color(.19f, .24f, .24f) : region.Contains("Archive") ? new Color(.24f, .22f, .21f)
                : region.Contains("Sanctum") ? new Color(.21f, .21f, .24f) : region.Contains("Heart") ? new Color(.2f, .18f, .23f) : new Color(.26f, .23f, .2f);
            m.SetColor("_BaseColor", tint * brightness);
            if (m.HasProperty("_TileSize")) m.SetVector("_TileSize", new Vector4(3.2f, 3.2f, 0, 0));
            if (m.HasProperty("_MossAmount")) m.SetFloat("_MossAmount", region.Contains("Drowned") || region.Contains("Forsaken") ? .3f : .15f);
            if (m.HasProperty("_Wetness")) m.SetFloat("_Wetness", region.Contains("Drowned") ? .6f : .25f);
            if (m.HasProperty("_Variation")) m.SetFloat("_Variation", .55f);
            rockCache[key] = m; return m;
        }
    }

    // Accumulates geometry into one mesh with several submeshes (one per material).
    internal sealed class MeshBuilder
    {
        private readonly List<Vector3> vertices = new List<Vector3>(), normals = new List<Vector3>();
        private readonly List<Vector2> uvs = new List<Vector2>();
        private readonly List<int>[] triangles;
        private static readonly Vector3[] Faces = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
        private static readonly Vector3[] Tangents = { Vector3.forward, Vector3.forward, Vector3.right, Vector3.right, Vector3.right, Vector3.right };
        public MeshBuilder(int submeshes) { triangles = new List<int>[submeshes]; for (int i = 0; i < submeshes; i++) triangles[i] = new List<int>(); }
        public bool Empty => vertices.Count == 0;

        public int Vertex(Vector3 p, Vector3 n) { vertices.Add(p); normals.Add(n); uvs.Add(new Vector2(p.x + p.z, p.y) * .5f); return vertices.Count - 1; }

        // Two triangles over shared vertices a-b-c-d, wound so the front faces along `facing`.
        public void QuadIndices(int submesh, int a, int b, int c, int d, Vector3 facing)
        {
            var t = triangles[submesh];
            bool front = Vector3.Dot(Vector3.Cross(vertices[b] - vertices[a], vertices[c] - vertices[a]), facing) >= 0;
            if (front) { t.Add(a); t.Add(b); t.Add(c); t.Add(a); t.Add(c); t.Add(d); }
            else { t.Add(a); t.Add(c); t.Add(b); t.Add(a); t.Add(d); t.Add(c); }
        }

        public void FlatQuad(int submesh, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 facing)
        {
            var n = Vector3.Cross(b - a, c - a).normalized; if (Vector3.Dot(n, facing) < 0) n = -n;
            int i0 = Vertex(a, n), i1 = Vertex(b, n), i2 = Vertex(c, n), i3 = Vertex(d, n);
            QuadIndices(submesh, i0, i1, i2, i3, n);
        }
        public void FlatTri(int submesh, Vector3 a, Vector3 b, Vector3 c, Vector3 facing)
        {
            var n = Vector3.Cross(b - a, c - a).normalized; bool front = Vector3.Dot(n, facing) >= 0; if (!front) n = -n;
            int i0 = Vertex(a, n), i1 = Vertex(b, n), i2 = Vertex(c, n);
            var t = triangles[submesh]; if (front) { t.Add(i0); t.Add(i1); t.Add(i2); } else { t.Add(i0); t.Add(i2); t.Add(i1); }
        }

        public void Box(Vector3 centre, Vector3 size, Quaternion rotation, int submesh)
        {
            var h = size * .5f;
            for (int f = 0; f < 6; f++)
            {
                Vector3 n = rotation * Faces[f], u = Tangents[f], v = Vector3.Cross(Faces[f], u);
                Vector3 P(Vector3 k) => centre + rotation * Vector3.Scale(k, h);
                FlatQuad(submesh, P(Faces[f] - u - v), P(Faces[f] - u + v), P(Faces[f] + u + v), P(Faces[f] + u - v), n);
            }
        }

        // Faceted low-poly rock: a squashed sphere with jittered radius and flat-shaded faces.
        public void Boulder(Vector3 centre, Vector3 size, Quaternion rotation, int submesh, System.Random rng)
        {
            const int lat = 4, lon = 7;
            var pts = new Vector3[lat + 1, lon];
            for (int i = 0; i <= lat; i++)
                for (int j = 0; j < lon; j++)
                {
                    float th = i * Mathf.PI / lat, ph = j * Mathf.PI * 2 / lon + (i % 2) * Mathf.PI / lon;
                    float r = .5f * (.78f + .4f * (float)rng.NextDouble());
                    var dir = new Vector3(Mathf.Sin(th) * Mathf.Cos(ph), Mathf.Cos(th), Mathf.Sin(th) * Mathf.Sin(ph));
                    if (i == 0 || i == lat) dir = new Vector3(0, i == 0 ? 1 : -1, 0);
                    pts[i, j] = centre + rotation * Vector3.Scale(dir * r, size);
                }
            for (int i = 0; i < lat; i++)
                for (int j = 0; j < lon; j++)
                {
                    int j2 = (j + 1) % lon;
                    var a = pts[i, j]; var b = pts[i, j2]; var c = pts[i + 1, j2]; var d = pts[i + 1, j];
                    var mid = (a + b + c + d) / 4;
                    if (i > 0) FlatTri(submesh, a, b, c, mid - centre);
                    if (i < lat - 1) FlatTri(submesh, a, c, d, mid - centre);
                }
        }

        public Mesh ToMesh(string name)
        {
            var m = new Mesh { name = name };
            if (vertices.Count > 65000) m.indexFormat = IndexFormat.UInt32;
            m.SetVertices(vertices); m.SetNormals(normals); m.SetUVs(0, uvs);
            m.subMeshCount = triangles.Length;
            for (int i = 0; i < triangles.Length; i++) m.SetTriangles(triangles[i], i, false);
            m.RecalculateBounds(); m.RecalculateTangents();
            return m;
        }
    }
}

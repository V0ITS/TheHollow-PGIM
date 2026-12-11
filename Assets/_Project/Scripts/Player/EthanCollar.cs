using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TheHollowBelow.Player
{
    // High stand-up coat collar around Ethan's neck. The Ranger outfit's hood is hidden, which left only a thin filler
    // between the jacket and the head: from the third-person camera that read as a long, bare, oddly thin neck.
    // The collar is skinned: its base follows spine_03 with the jacket, its rim follows neck_01, so it bends with the
    // neck instead of clipping or floating. Dimensions are Ethan's prefab space (root at origin, facing +Z).
    public static class EthanCollar
    {
        public const string Name = "EthanHighCollar";
        private const int Around = 32;
        private const float Thickness = .012f;
        // Rings bottom→top: height at the back, height at the front, half-width (x), depth radius (z), centre z.
        private static readonly (float back, float front, float rx, float rz, float cz)[] Rings =
        {
            (1.495f, 1.495f, .160f, .101f, -.046f), // tucked under the jacket shoulders
            (1.550f, 1.540f, .137f, .091f, -.041f), // flares over the jacket neckline so no lining/skin shows
            (1.600f, 1.553f, .100f, .079f, -.033f),
            (1.648f, 1.560f, .085f, .073f, -.027f), // rim: up to the hairline at the back, low under the chin
        };
        private static readonly Color Cloth = new Color(.13f, .14f, .17f);

        public static void Attach(Transform root, Transform model)
        {
            if (root == null || model == null || model.Find(Name) != null) return;
            var bones = model.GetComponentsInChildren<Transform>(true);
            var chest = bones.FirstOrDefault(t => t.name == "spine_03"); var neck = bones.FirstOrDefault(t => t.name == "neck_01");
            if (chest == null || neck == null) return;
            // The earlier front-only collar plate is replaced; reuse its material (URP Lit) so no shader lookup is needed.
            Material material = null;
            foreach (var old in model.GetComponentsInChildren<MeshRenderer>(true))
                if (old.name == "EthanCollar") { if (material == null && old.sharedMaterial != null) material = old.sharedMaterial; old.enabled = false; }
            material = material != null ? new Material(material) : new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.name = "EthanHighCollar";
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", Cloth);
            if (material.HasProperty("_Color")) material.SetColor("_Color", Cloth);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", .16f);

            var go = new GameObject(Name); go.transform.SetParent(model, false);
            var smr = go.AddComponent<SkinnedMeshRenderer>();
            var mesh = Build(root, go.transform);
            smr.bones = new[] { chest, neck };
            mesh.bindposes = new[] { chest.worldToLocalMatrix * go.transform.localToWorldMatrix, neck.worldToLocalMatrix * go.transform.localToWorldMatrix };
            smr.sharedMesh = mesh; smr.sharedMaterial = material; smr.quality = SkinQuality.Bone2;
            smr.localBounds = new Bounds(mesh.bounds.center, mesh.bounds.size + Vector3.one * .3f);
        }

        private static Mesh Build(Transform root, Transform space)
        {
            // Strip of rings: outer surface upward, a rolled lip, then the inner surface back down.
            var strip = new List<(float back, float front, float rx, float rz, float cz)>();
            strip.AddRange(Rings);
            var top = Rings[Rings.Length - 1];
            strip.Add((top.back + .005f, top.front + .005f, top.rx + .004f, top.rz + .004f, top.cz));
            for (int i = Rings.Length - 1; i >= 0; i--)
            {
                var r = Rings[i]; float drop = i == Rings.Length - 1 ? .004f : 0;
                strip.Add((r.back - drop, r.front - drop, r.rx - Thickness, r.rz - Thickness, r.cz));
            }
            var vertices = new List<Vector3>(); var uvs = new List<Vector2>(); var weights = new List<BoneWeight>();
            for (int s = 0; s < strip.Count; s++)
                for (int a = 0; a < Around; a++)
                {
                    var r = strip[s]; float phi = a * Mathf.PI * 2 / Around;
                    // 0 at the front, 1 at the back; rises quickly so the sides already cover the neck.
                    float t = Mathf.Pow((1 - Mathf.Cos(phi)) * .5f, .65f);
                    var p = new Vector3(r.rx * Mathf.Sin(phi), Mathf.Lerp(r.front, r.back, t), r.cz + r.rz * Mathf.Cos(phi));
                    vertices.Add(space.InverseTransformPoint(root.TransformPoint(p)));
                    uvs.Add(new Vector2((float)a / Around, (float)s / (strip.Count - 1)));
                    float w = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(1.545f, 1.605f, p.y));
                    weights.Add(new BoneWeight { boneIndex0 = 0, weight0 = 1 - w, boneIndex1 = 1, weight1 = w });
                }
            var triangles = new List<int>();
            for (int s = 0; s < strip.Count - 1; s++)
                for (int a = 0; a < Around; a++)
                {
                    int b = (a + 1) % Around;
                    int l0 = s * Around + a, l1 = s * Around + b, u0 = (s + 1) * Around + a, u1 = (s + 1) * Around + b;
                    triangles.Add(l1); triangles.Add(u0); triangles.Add(l0);
                    triangles.Add(l1); triangles.Add(u1); triangles.Add(u0);
                }
            var mesh = new Mesh { name = Name };
            mesh.SetVertices(vertices); mesh.SetUVs(0, uvs); mesh.SetTriangles(triangles, 0);
            mesh.boneWeights = weights.ToArray();
            mesh.RecalculateNormals(); mesh.RecalculateTangents(); mesh.RecalculateBounds();
            return mesh;
        }
    }
}

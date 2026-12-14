using System.Collections.Generic;
using TheHollowBelow.RPG;
using UnityEngine;

namespace TheHollowBelow.Player
{
    // What Ethan carries is visible on him, not only in his numbers. The equipped weapon gets its own finish
    // (the rusty sword is pitted brown, the iron sword bright steel, the Guardian Blade a longer pale blade with a
    // burning blue edge); the healing potions he carries hang from his belt as flasks, one less each time he drinks.
    // Presentation only: runs after WeaponVisualPolish has picked the weapon model for the current style.
    [DefaultExecutionOrder(160), DisallowMultipleComponent]
    public sealed class EquipmentVisuals : MonoBehaviour
    {
        public GameObject flaskModel;
        [Range(0, 6)] public int maxFlasks = 3;

        struct Finish
        {
            public Color tint; public float metallic, smoothness, length; public Color emission;
            public Finish(Color tint, float metallic, float smoothness, float length, Color emission) { this.tint = tint; this.metallic = metallic; this.smoothness = smoothness; this.length = length; this.emission = emission; }
        }
        static readonly Dictionary<string, Finish> Finishes = new Dictionary<string, Finish>
        {
            { "weapon.rusty-sword", new Finish(new Color(.62f, .42f, .3f), .35f, .14f, 1f, Color.black) },
            { "weapon.iron-sword", new Finish(new Color(1.15f, 1.17f, 1.2f), .92f, .72f, 1.04f, Color.black) },
            { "weapon.guardian-blade", new Finish(new Color(1.05f, 1.1f, 1.25f), .88f, .82f, 1.13f, new Color(.16f, .45f, 1f) * .55f) },
        };

        private PlayerRpg rpg;
        private WeaponVisualPolish polish;
        private ItemDefinition shownItem;
        private Transform shownWeapon;
        private readonly Dictionary<Renderer, Material> originals = new Dictionary<Renderer, Material>();
        private readonly Dictionary<(Material, string), Material> variants = new Dictionary<(Material, string), Material>();
        private readonly Dictionary<Transform, Vector3> baseScale = new Dictionary<Transform, Vector3>();
        private Light edge;
        private float flashUntil;
        private readonly List<GameObject> flasks = new List<GameObject>();
        private int shownFlasks = -1;

        public string ShownItemId => shownItem != null ? shownItem.Id : "";
        public int VisibleFlasks { get { int n = 0; foreach (var f in flasks) if (f != null && f.activeSelf) n++; return n; } }

        private void Awake()
        {
            rpg = GetComponent<PlayerRpg>();
            polish = GetComponent<WeaponVisualPolish>();
        }

        private void Start() => BuildFlasks();

        private void LateUpdate()
        {
            if (rpg == null || polish == null) return;
            var item = rpg.EquippedWeapon; var weapon = polish.ActiveWeapon;
            if (item != shownItem || weapon != shownWeapon)
            {
                bool swapped = shownItem != null && item != shownItem;
                ApplyFinish(item, weapon); shownItem = item; shownWeapon = weapon;
                if (swapped) flashUntil = Time.time + .45f; // a short glint as the new weapon is drawn
            }
            if (edge != null)
            {
                bool guardian = shownItem != null && shownItem.Id == "weapon.guardian-blade" && shownWeapon != null && shownWeapon.gameObject.activeInHierarchy;
                edge.enabled = guardian || Time.time < flashUntil;
                float flash = Mathf.Clamp01((flashUntil - Time.time) / .45f);
                edge.color = guardian ? new Color(.35f, .62f, 1f) : new Color(1f, .92f, .78f);
                edge.intensity = (guardian ? .55f + .12f * Mathf.Sin(Time.time * 3.1f) : 0) + flash * 2.2f;
            }
            int potions = Mathf.Min(rpg.PotionQuantity, flasks.Count);
            if (potions != shownFlasks)
            {
                for (int i = 0; i < flasks.Count; i++) if (flasks[i] != null) flasks[i].SetActive(i < potions);
                shownFlasks = potions;
            }
        }

        private void ApplyFinish(ItemDefinition item, Transform weapon)
        {
            // Restore whatever the previous weapon model was wearing.
            foreach (var kv in originals) if (kv.Key != null) kv.Key.sharedMaterial = kv.Value;
            originals.Clear();
            foreach (var kv in baseScale) if (kv.Key != null) kv.Key.localScale = kv.Value;
            baseScale.Clear();
            if (weapon == null) return;
            if (edge == null)
            {
                var go = new GameObject("EquippedWeaponGlint"); edge = go.AddComponent<Light>();
                edge.type = LightType.Point; edge.range = 2.2f; edge.shadows = LightShadows.None; edge.enabled = false;
            }
            // Light sits along the blade, so the edge glow and the swap glint read from the camera.
            var rs = weapon.GetComponentsInChildren<Renderer>(true);
            Renderer blade = null; foreach (var r in rs) if (!(r is ParticleSystemRenderer) && !(r is TrailRenderer) && !r.name.Contains("trail")) { blade = r; break; }
            edge.transform.SetParent(weapon, false);
            edge.transform.localPosition = blade != null ? weapon.InverseTransformPoint(blade.bounds.center) : Vector3.zero;
            if (item == null || !Finishes.TryGetValue(item.Id, out var f)) return;
            baseScale[weapon] = weapon.localScale;
            // Lengthen along the blade's long local axis only.
            var mesh = blade != null ? blade.GetComponent<MeshFilter>() : null;
            if (mesh != null && mesh.sharedMesh != null && f.length != 1)
            {
                var s = mesh.sharedMesh.bounds.size; var k = Vector3.one;
                if (s.y >= s.x && s.y >= s.z) k.y = f.length; else if (s.z >= s.x) k.z = f.length; else k.x = f.length;
                if (blade.transform != weapon) { baseScale[blade.transform] = blade.transform.localScale; blade.transform.localScale = Vector3.Scale(blade.transform.localScale, k); }
                else weapon.localScale = Vector3.Scale(weapon.localScale, k);
            }
            foreach (var r in rs)
            {
                if (r is ParticleSystemRenderer || r is TrailRenderer || r.name.Contains("trail") || r.sharedMaterial == null) continue;
                originals[r] = r.sharedMaterial;
                r.sharedMaterial = Variant(r.sharedMaterial, item.Id, f);
            }
        }

        private Material Variant(Material source, string id, Finish f)
        {
            if (variants.TryGetValue((source, id), out var m) && m != null) return m;
            m = new Material(source) { name = source.name + " (" + id + ")" };
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", source.GetColor("_BaseColor") * f.tint);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", f.metallic);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", f.smoothness);
            if (f.emission.maxColorComponent > 0)
            {
                m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", f.emission);
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
            variants[(source, id)] = m; return m;
        }

        private void BuildFlasks()
        {
            if (flaskModel == null || maxFlasks <= 0) return;
            Transform hip = null;
            foreach (var t in GetComponentsInChildren<Transform>(true)) if (t.name == "pelvis" && t.gameObject.activeInHierarchy) { hip = t; break; }
            if (hip == null) return;
            // Left hip (the sword is in the right hand), slightly behind the belt line, tilted like hung flasks.
            for (int i = 0; i < maxFlasks; i++)
            {
                var root = new GameObject("BeltFlask" + i).transform;
                root.SetPositionAndRotation(transform.position + transform.rotation * new Vector3(-.17f - .015f * i, hip.position.y - transform.position.y + .03f - .01f * i, .05f - .075f * i),
                    transform.rotation * Quaternion.Euler(0, 0, 8 + 4 * i));
                var g = Instantiate(flaskModel, root); g.name = "Flask";
                foreach (var c in g.GetComponentsInChildren<Collider>(true)) Destroy(c);
                var rs = g.GetComponentsInChildren<Renderer>();
                if (rs.Length == 0) { Destroy(root.gameObject); continue; }
                var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
                g.transform.localScale *= .15f / Mathf.Max(.01f, b.size.y);
                b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
                g.transform.position += root.position - new Vector3(b.center.x, b.max.y, b.center.z); // hangs from the belt
                foreach (var r in rs) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                root.SetParent(hip, true);
                flasks.Add(root.gameObject);
            }
        }
    }
}

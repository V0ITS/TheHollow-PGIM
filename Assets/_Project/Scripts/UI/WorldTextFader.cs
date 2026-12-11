using System.Collections.Generic;
using UnityEngine;

namespace TheHollowBelow.UI
{
    // Baked world labels (TextMesh, drawn without depth test) become diegetic: readable only nearby,
    // faded with distance, hidden when a wall stands between camera and label, re-rasterised crisply.
    public sealed class WorldTextFader : MonoBehaviour
    {
        private const float Near = 3.2f, Far = 5.6f;
        private sealed class Entry { public TextMesh text; public Color baseColor; public float alpha, target; public bool visible; }
        private readonly List<Entry> entries = new List<Entry>();
        private readonly HashSet<TextMesh> known = new HashSet<TextMesh>();
        private float nextScan, nextOcclusion;
        private int occlusionCursor;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            var go = new GameObject("World Text Fader"); DontDestroyOnLoad(go); go.AddComponent<WorldTextFader>();
        }

        // Performance: the scan is a whole-world search (inactive objects included) and with five resident regions
        // it caused a periodic hitch every 1.5 s. Scenes are rescanned as soon as they load; the timed fallback
        // only catches labels created later.
        private void OnEnable() => UnityEngine.SceneManagement.SceneManager.sceneLoaded += Rescan;
        private void OnDisable() => UnityEngine.SceneManagement.SceneManager.sceneLoaded -= Rescan;
        private void Rescan(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode) => nextScan = 0;

        private void Scan()
        {
            entries.RemoveAll(e => e.text == null);
            foreach (var text in FindObjectsByType<TextMesh>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!known.Add(text)) continue;
                Sharpen(text);
                entries.Add(new Entry { text = text, baseColor = text.color, alpha = 0 });
                text.color = new Color(text.color.r, text.color.g, text.color.b, 0);
            }
        }

        private static void Sharpen(TextMesh text)
        {
            int size = text.fontSize > 0 ? text.fontSize : 13;
            if (size < 64) { text.characterSize *= size / 64f; text.fontSize = 64; }
            var font = HollowUIKit.TextBold;
            var renderer = text.GetComponent<MeshRenderer>();
            if (font != null && renderer != null) { text.font = font; renderer.sharedMaterial = font.material; }
        }

        private void Update()
        {
            var camera = Camera.main;
            if (camera == null) return;
            if (Time.unscaledTime >= nextScan) { nextScan = Time.unscaledTime + 5f; Scan(); }
            Vector3 eye = camera.transform.position, forward = camera.transform.forward;
            // Spread occlusion raycasts across frames.
            if (entries.Count > 0 && Time.unscaledTime >= nextOcclusion)
            {
                nextOcclusion = Time.unscaledTime + .05f;
                for (int n = 0; n < Mathf.Min(8, entries.Count); n++)
                {
                    occlusionCursor = (occlusionCursor + 1) % entries.Count; var e = entries[occlusionCursor];
                    if (e.text == null) continue;
                    Vector3 p = e.text.transform.position; float d = Vector3.Distance(eye, p);
                    e.visible = d < Far + 3 && Vector3.Dot(forward, p - eye) > 0 &&
                        !Occluded(eye, Vector3.MoveTowards(p, eye, .35f));
                }
            }
            var anchor = FindFocus(camera);
            foreach (var e in entries)
            {
                if (e.text == null || !e.text.gameObject.activeInHierarchy) continue;
                float d = Vector3.Distance(anchor, e.text.transform.position);
                e.target = e.visible ? Mathf.SmoothStep(1, 0, Mathf.InverseLerp(Near, Far, d)) : 0;
                e.alpha = Mathf.MoveTowards(e.alpha, e.target, Time.unscaledDeltaTime * 2.5f);
                var c = e.baseColor; c.a *= e.alpha; e.text.color = c;
            }
        }

        // Characters (Ethan, foes) never hide labels; only level geometry does.
        private static bool Occluded(Vector3 from, Vector3 to)
            => Physics.Linecast(from, to, out var hit, ~0, QueryTriggerInteraction.Ignore) && hit.collider.GetComponentInParent<TheHollowBelow.Combat.Health>() == null;

        private Transform player;
        private Vector3 FindFocus(Camera camera)
        {
            if (player == null)
            {
                var combat = FindAnyObjectByType<TheHollowBelow.Player.PlayerCombat>();
                if (combat != null) player = combat.transform;
            }
            return player != null ? player.position + Vector3.up * 1.2f : camera.transform.position;
        }
    }
}

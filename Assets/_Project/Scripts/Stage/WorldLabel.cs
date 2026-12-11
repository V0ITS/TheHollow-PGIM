using UnityEngine;

namespace TheHollowBelow.Stage
{
    // World-space hint text: turns to face the camera (never reads mirrored or sideways) and only shows when the
    // player is close, fading in and out instead of hanging in the air across the room.
    [RequireComponent(typeof(TextMesh))]
    public sealed class WorldLabel : MonoBehaviour
    {
        [SerializeField] private float showDistance = 5f;
        [Tooltip("Off for a label mounted on a surface (a sign on a gate): it keeps its own facing instead of turning to the camera.")]
        [SerializeField] private bool faceCamera = true;
        private TextMesh text;
        private MeshRenderer meshRenderer;
        private Color baseColor;
        private float alpha;
        private void Awake() { text = GetComponent<TextMesh>(); meshRenderer = GetComponent<MeshRenderer>(); baseColor = text.color; alpha = 0; Apply(); }
        private void LateUpdate()
        {
            var cam = Camera.main; if (cam == null) return;
            float d = Vector3.Distance(cam.transform.position, transform.position) - 3.5f; // camera sits ~4 m behind Ethan
            float target = Mathf.Clamp01((showDistance - d) / 1.5f);
            // A mounted label is read from its front only; from behind it would show mirrored through the bars.
            if (!faceCamera && Vector3.Dot(transform.forward, transform.position - cam.transform.position) <= 0) target = 0;
            alpha = Mathf.MoveTowards(alpha, target, Time.deltaTime * 3f);
            if (faceCamera && alpha > 0) transform.rotation = Quaternion.LookRotation(transform.position - cam.transform.position, Vector3.up);
            Apply();
        }
        private void Apply() { var c = baseColor; c.a *= alpha; text.color = c; meshRenderer.enabled = alpha > .01f; }
    }
}

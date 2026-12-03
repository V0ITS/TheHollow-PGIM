using UnityEngine;

namespace TheHollowBelow.Player
{
    [RequireComponent(typeof(Camera))]
    public sealed class IsometricCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(-10, 12, -10);
        [SerializeField] private Vector3 fixedEulerAngles = new Vector3(40, 45, 0);
        [SerializeField, Min(0)] private float smoothTime = 0.15f;
        private Vector3 velocity;

        private void OnEnable()
        {
            if (target == null)
            {
                Debug.LogError("IsometricCameraFollow requires a target.", this);
                enabled = false;
                return;
            }
            SnapToTarget();
        }

        public void SnapToTarget()
        {
            if (target == null) return;
            velocity = Vector3.zero;
            transform.SetPositionAndRotation(target.position + offset, Quaternion.Euler(fixedEulerAngles));
        }

        private void LateUpdate()
        {
            if (target == null) return;
            transform.position = Vector3.SmoothDamp(transform.position, target.position + offset, ref velocity, smoothTime);
            transform.rotation = Quaternion.Euler(fixedEulerAngles);
        }
    }
}

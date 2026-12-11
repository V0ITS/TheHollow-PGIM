using UnityEngine;
using UnityEngine.AI;

namespace TheHollowBelow.Stage
{
    public sealed class StageGate : MonoBehaviour
    {
        [SerializeField] private Transform visual;
        [SerializeField] private Collider barrier;
        [SerializeField] private NavMeshObstacle obstacle;
        [SerializeField] private float openingDuration = 1.5f;
        [SerializeField] private Transform leftLeaf, rightLeaf;
        private Vector3 closedPosition;
        private float elapsed;
        private bool opening;
        public bool IsOpen { get; private set; }
        private void Awake() { if(visual!=null)closedPosition = visual.localPosition; }
        private void Pose(float fraction)
        {
            if(leftLeaf!=null&&rightLeaf!=null)
            {
                leftLeaf.localRotation=Quaternion.Euler(0,-100*fraction,0);
                rightLeaf.localRotation=Quaternion.Euler(0,100*fraction,0);
            }
            else if(visual!=null)visual.localPosition=closedPosition+Vector3.up*(3.2f*fraction);
        }
        // Presentation hook (audio): fires when a closed gate starts opening, never on save restore.
        public static event System.Action<StageGate> OnAnyOpening;
        public void Open() { if (!IsOpen && !opening) { opening = true; elapsed = 0; OnAnyOpening?.Invoke(this); } }
        private void Update()
        {
            if (!opening || Time.timeScale <= 0) return;
            elapsed += Time.deltaTime;
            float fraction = Mathf.Clamp01(elapsed / openingDuration);
            Pose(Mathf.SmoothStep(0,1,fraction));
            if (fraction < 1) return;
            barrier.enabled = false; obstacle.enabled = false; opening = false; IsOpen = true;
        }
        public void ResetGate()
        {
            opening = IsOpen = false; elapsed = 0; Pose(0);
            barrier.enabled = true; obstacle.enabled = true;
        }
        public bool CaptureWorldState() => IsOpen || opening;
        public void RestoreWorldState(bool open)
        {
            opening = false; elapsed = 0; IsOpen = open;
            Pose(open?1:0);
            barrier.enabled = obstacle.enabled = !open;
        }
        public void Configure(Transform gateVisual, Collider gateBarrier, NavMeshObstacle gateObstacle)
        { visual = gateVisual; barrier = gateBarrier; obstacle = gateObstacle; }
    }
}

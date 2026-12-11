using UnityEngine;

namespace TheHollowBelow.Player
{
    // Bind-pose-aware presentation adapter. EthanVisualAnimator remains the only state/timing owner.
    [DisallowMultipleComponent]
    public sealed class QuaterniusPresentation : MonoBehaviour
    {
        public Transform model;
        public Transform[] bones;
        public Quaternion[] rest;
        public Transform sword;
        private EthanVisualAnimator source;
        private Transform body, leftArm, rightArm, leftLeg, rightLeg;
        private Renderer[] fallback;
        private HumanoidPolish polish;
        private HumanoidAnimation animation;
        public bool IsReady => isActiveAndEnabled && model != null && sword != null && bones != null && bones.Length == 4 &&
            bones[0] != null && bones[1] != null && bones[2] != null && bones[3] != null;
        private void Awake()
        {
            source=GetComponent<EthanVisualAnimator>(); body=transform.Find("VisualRoot/Body");
            polish=GetComponent<HumanoidPolish>();
            animation=GetComponent<HumanoidAnimation>();
            leftArm=body.Find("LeftArm"); rightArm=body.Find("RightArm"); leftLeg=body.Find("LeftLeg"); rightLeg=body.Find("RightLeg");
            fallback=body.GetComponentsInChildren<Renderer>(true);
            // Built before the first pose is applied, while the skeleton is still in its bind pose.
            EthanCollar.Attach(transform,model);
        }
        private void OnDisable() { if(animation!=null)animation.Release();Show(false); }
        private void Show(bool value)
        {
            if(model!=null)model.gameObject.SetActive(value);
            if(fallback!=null)foreach(var r in fallback)if(r!=null)r.enabled=!value;
        }
        public void Apply()
        {
            if(source==null || body==null)return;
            bool ready=IsReady && source.enabled && !source.UsingFallback;
            Show(ready); if(!ready){if(animation!=null)animation.Release();return;}
            if(animation!=null && animation.Apply())return;
            // Clear additive chest/joint deltas before resolving world-space upper limbs.
            if(polish!=null)polish.Restore();
            model.localPosition=body.localPosition;
            model.localRotation=body.localRotation*Quaternion.Euler(0,180,0);
            // Rest rotations are calibrated in Ethan coordinates after lowering the imported T-pose arms.
            Set(0,leftArm.localRotation); Set(1,rightArm.localRotation);
            Set(2,leftLeg.localRotation); Set(3,rightLeg.localRotation);
            if(polish!=null)polish.Apply();
        }
        private void Set(int index,Quaternion delta)
        { bones[index].rotation=transform.rotation*body.localRotation*delta*rest[index]; }
    }
}

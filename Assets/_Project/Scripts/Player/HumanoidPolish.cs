using TheHollowBelow.Combat;
using UnityEngine;

namespace TheHollowBelow.Player
{
    // Additive bind-relative articulation; called synchronously by the existing presentation adapter.
    [DisallowMultipleComponent]
    public sealed class HumanoidPolish : MonoBehaviour
    {
        public Transform leftElbow,rightElbow,leftKnee,rightKnee,leftHand,rightHand,chest;
        private Transform[] joints;
        private Quaternion[] rest;
        private PlayerCombat combat;
        private EthanVisualAnimator source;
        private QuaterniusPresentation rig;
        private float gait;
        private Vector3 previous;
        private int lastFrame=-1;
        private Transform[] fingers;
        private Quaternion[] fingerRest;
        private Transform indexBase,pinkyBase;
        private Vector3 anchorPosition;
        public bool Ready => joints!=null && leftElbow!=null && rightElbow!=null && leftKnee!=null && rightKnee!=null && leftHand!=null && rightHand!=null && chest!=null;
        private void Awake()
        {
            combat=GetComponent<PlayerCombat>();source=GetComponent<EthanVisualAnimator>();rig=GetComponent<QuaterniusPresentation>();
            joints=new[]{leftElbow,rightElbow,leftKnee,rightKnee,leftHand,rightHand,chest};rest=new Quaternion[joints.Length];
            for(int i=0;i<joints.Length;i++)if(joints[i]!=null)rest[i]=joints[i].localRotation;
            previous=transform.position;
            var list=new System.Collections.Generic.List<Transform>();
            foreach(var t in rightHand.GetComponentsInChildren<Transform>())
                if((t.name.StartsWith("index_") || t.name.StartsWith("middle_") || t.name.StartsWith("ring_") || t.name.StartsWith("pinky_")) && !t.name.Contains("leaf"))list.Add(t);
            fingers=list.ToArray();fingerRest=new Quaternion[fingers.Length];
            for(int i=0;i<fingers.Length;i++){fingerRest[i]=fingers[i].localRotation;if(fingers[i].name=="index_01_r")indexBase=fingers[i];if(fingers[i].name=="pinky_01_r")pinkyBase=fingers[i];}
            anchorPosition=rig.sword.localPosition;
        }
        public void Restore()
        {
            if(joints==null)return;for(int i=0;i<joints.Length;i++)if(joints[i]!=null)joints[i].localRotation=rest[i];
            if(fingers!=null)for(int i=0;i<fingers.Length;i++)if(fingers[i]!=null)fingers[i].localRotation=fingerRest[i];
            if(rig!=null && rig.sword!=null)rig.sword.localPosition=anchorPosition;
        }
        private void OnDisable()=>Restore();
        public void Apply()
        {
            if(!isActiveAndEnabled || !Ready || !rig.IsReady)return;
            Restore();
            if(lastFrame!=Time.frameCount)
            {
                float distance=Vector3.ProjectOnPlane(transform.position-previous,Vector3.up).magnitude;
                if(source.Pose==EthanPose.Walk && distance<.3f)gait+=distance*7;
                previous=transform.position;lastFrame=Time.frameCount;
            }
            bool attack=combat!=null && combat.State==CombatState.Attacking;
            float recovery=attack?Mathf.SmoothStep(0,1,Mathf.Clamp01(1-combat.ActionRemaining/combat.AttackDuration)):1;
            float right=attack?(combat.IsWindingUp?38:Mathf.Lerp(24,10,recovery)):12;
            float left=attack && combat.Style==WeaponStyle.Greatsword?45:18;
            if(source.Pose==EthanPose.Walk){right+=Mathf.Sin(gait)*7;left-=Mathf.Sin(gait)*7;}
            // World-axis bends avoid depending on the imported FBX local Euler convention.
            rightElbow.rotation=Quaternion.AngleAxis(-right,transform.right)*rightElbow.rotation;
            leftElbow.rotation=Quaternion.AngleAxis(-left,transform.right)*leftElbow.rotation;
            if(source.Pose==EthanPose.Walk)
            {
                leftKnee.rotation=Quaternion.AngleAxis(Mathf.Max(0,-Mathf.Sin(gait))*24,transform.right)*leftKnee.rotation;
                rightKnee.rotation=Quaternion.AngleAxis(Mathf.Max(0,Mathf.Sin(gait))*24,transform.right)*rightKnee.rotation;
            }
            // Small distributed torso motion; no root translation or foot locking illusion.
            float breath=source.Pose==EthanPose.Idle?Mathf.Sin(Time.time*1.8f)*1.1f:0;
            chest.localRotation=rest[6]*Quaternion.Euler(breath,0,source.Pose==EthanPose.Walk?Mathf.Sin(gait)*1.8f:0);
            rightHand.rotation=Quaternion.AngleAxis(attack?-6:4,transform.forward)*rightHand.rotation;
            if(indexBase!=null && pinkyBase!=null && rig.sword!=null)
            {
                Vector3 knuckles=(indexBase.position+pinkyBase.position)*.5f;
                rig.sword.position=Vector3.Lerp(rightHand.position,knuckles,.65f);
                // Curl each phalanx toward the grip, bounded to avoid a folded/inverted finger.
                Vector3 grip=rig.sword.position;
                for(int i=0;i<fingers.Length;i++)
                {
                    var finger=fingers[i];if(finger.childCount==0)continue;
                    Vector3 from=finger.GetChild(0).position-finger.position,to=grip-finger.position;
                    if(from.sqrMagnitude<.000001f || to.sqrMagnitude<.000001f)continue;
                    Quaternion bend=Quaternion.FromToRotation(from,to);
                    finger.rotation=Quaternion.RotateTowards(Quaternion.identity,bend,55)*finger.rotation;
                }
            }
        }
    }
}

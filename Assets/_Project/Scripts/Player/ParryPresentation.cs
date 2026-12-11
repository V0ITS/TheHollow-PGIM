using TheHollowBelow.Combat;
using UnityEngine;

namespace TheHollowBelow.Player
{
    // Synchronous post-sample visual correction, invoked only by HumanoidAnimation.
    // No Update, gameplay clock, root writes or hit events.
    public sealed class ParryPresentation
    {
        private readonly Transform root;
        private readonly Animator animator;
        private readonly QuaterniusPresentation rig;
        private readonly PlayerCombat combat;
        private readonly Transform[] lower;
        private readonly Vector3[] positions;
        private readonly Quaternion[] rotations;
        private readonly Transform[] upper;
        private readonly Quaternion[] sampled;
        private float started, outcome=-1;
        private bool success;
        private readonly ParrySystem parry;
        private readonly Transform[] rightFingers,leftFingers;
        public float SourceTime=>Mathf.Lerp(.12f,.49f,Mathf.Clamp01((Time.time-started)/.45f));
        public float Weight=>parry!=null&&parry.IsGuarding?1:outcome<0?1:1-Mathf.SmoothStep(0,1,(Time.time-outcome)/.25f);
        public ParryPresentation(Transform root,Animator animator,QuaterniusPresentation rig,PlayerCombat combat)
        {
            this.root=root;this.animator=animator;this.rig=rig;this.combat=combat;
            parry=combat.GetComponent<ParrySystem>();
            rightFingers=animator.GetBoneTransform(HumanBodyBones.RightHand).GetComponentsInChildren<Transform>();
            leftFingers=animator.GetBoneTransform(HumanBodyBones.LeftHand).GetComponentsInChildren<Transform>();
            lower=new[]{animator.GetBoneTransform(HumanBodyBones.Hips),animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg),animator.GetBoneTransform(HumanBodyBones.RightUpperLeg),animator.GetBoneTransform(HumanBodyBones.LeftLowerLeg),animator.GetBoneTransform(HumanBodyBones.RightLowerLeg),animator.GetBoneTransform(HumanBodyBones.LeftFoot),animator.GetBoneTransform(HumanBodyBones.RightFoot),animator.GetBoneTransform(HumanBodyBones.LeftToes),animator.GetBoneTransform(HumanBodyBones.RightToes)};
            positions=new Vector3[lower.Length];rotations=new Quaternion[lower.Length];
            upper=new[]{animator.GetBoneTransform(HumanBodyBones.Chest),animator.GetBoneTransform(HumanBodyBones.RightUpperArm),animator.GetBoneTransform(HumanBodyBones.RightLowerArm),animator.GetBoneTransform(HumanBodyBones.RightHand),animator.GetBoneTransform(HumanBodyBones.LeftUpperArm),animator.GetBoneTransform(HumanBodyBones.LeftLowerArm),animator.GetBoneTransform(HumanBodyBones.LeftHand)};
            sampled=new Quaternion[upper.Length];
        }
        /// <summary>True until the owner supplies the neutral stance this parry plants its legs on.</summary>
        public bool NeedsStance{get;private set;}
        public void Begin()
        {
            started=Time.time;outcome=-1;success=false;NeedsStance=true;
        }
        // Called by the owner right after sampling the idle stance. The live pose is not used:
        // a parry that cancels a swing would otherwise freeze the attack's lunge under a raised guard.
        public void CaptureStance()
        {
            for(int i=0;i<lower.Length;i++)if(lower[i]!=null){positions[i]=lower[i].localPosition;rotations[i]=lower[i].localRotation;}
            NeedsStance=false;
        }
        public void Succeeded(){outcome=Time.time;success=true;}
        public void Failed(){outcome=Time.time;success=false;}
        public void Apply()
        {
            // Planted idle support, rather than the source's squat/step, the entry pose or a bind-pose reset.
            if(NeedsStance)CaptureStance();
            for(int i=0;i<lower.Length;i++)if(lower[i]!=null){lower[i].localPosition=positions[i];lower[i].localRotation=rotations[i];}
            for(int i=0;i<upper.Length;i++)if(upper[i]!=null)sampled[i]=upper[i].localRotation;
            float impact=success&&outcome>=0?Mathf.Sin(Mathf.Clamp01((Time.time-outcome)/.14f)*Mathf.PI):0;
            var chest=animator.GetBoneTransform(HumanBodyBones.Chest);
            if(chest!=null)chest.rotation=Quaternion.AngleAxis(-3*impact,root.right)*chest.rotation;
            bool heavy=combat.Style==WeaponStyle.Greatsword,axe=combat.Style==WeaponStyle.BattleAxe;
            Vector3 grip=heavy?new Vector3(.19f,1.28f,.42f):axe?new Vector3(.26f,1.22f,.44f):new Vector3(.21f,1.30f,.39f);
            grip+=new Vector3(impact*.025f,impact*.015f,-impact*.035f);
            Vector3 blade=(heavy?new Vector3(-.46f,.83f,.22f):axe?new Vector3(-.25f,.89f,.37f):new Vector3(-.62f,.74f,.25f)).normalized;
            var hand=animator.GetBoneTransform(HumanBodyBones.RightHand);
            Solve(HumanBodyBones.RightUpperArm,HumanBodyBones.RightLowerArm,HumanBodyBones.RightHand,root.TransformPoint(grip),root.TransformPoint(new Vector3(.65f,.85f,.12f)));
            // Rotate the wrist and attached weapon together, never detach/reorient just the mesh.
            hand.rotation=Quaternion.FromToRotation(rig.sword.forward,root.TransformDirection(blade))*hand.rotation;
            // Place the actual palm center against the handle, not the wrist pivot.
            // Sword fingers recover with the same outcome envelope as the arm/wrist.
            // Heavy style corrections retain their established full-weight behavior.
            PalmGrip(hand,rig.sword.position,heavy||axe?1:Weight);
            Vector3 left=heavy?root.InverseTransformPoint(rig.sword.position)-blade*.15f:axe?root.InverseTransformPoint(rig.sword.position)-blade*.10f:new Vector3(-.24f,1.19f,.23f);
            Solve(HumanBodyBones.LeftUpperArm,HumanBodyBones.LeftLowerArm,HumanBodyBones.LeftHand,root.TransformPoint(left),root.TransformPoint(new Vector3(-.62f,.90f,.13f)));
            if(heavy||axe)
            {
                var lh=animator.GetBoneTransform(HumanBodyBones.LeftHand);
                var index=animator.GetBoneTransform(HumanBodyBones.LeftIndexProximal);
                if(index!=null)lh.rotation=Quaternion.FromToRotation(index.position-lh.position,root.TransformDirection(blade))*lh.rotation;
                Vector3 contact=root.TransformPoint(left);
                var pinky=animator.GetBoneTransform(HumanBodyBones.LeftLittleProximal);
                if(index!=null&&pinky!=null)
                {
                    Vector3 palm=Vector3.Lerp(lh.position,(index.position+pinky.position)*.5f,.65f);
                    Solve(HumanBodyBones.LeftUpperArm,HumanBodyBones.LeftLowerArm,HumanBodyBones.LeftHand,lh.position+contact-palm,root.TransformPoint(new Vector3(-.62f,.90f,.13f)));
                }
                PalmGrip(lh,contact);
            }
            for(int i=0;i<upper.Length;i++)if(upper[i]!=null)upper[i].localRotation=Quaternion.Slerp(sampled[i],upper[i].localRotation,Weight);
        }
        private void PalmGrip(Transform hand,Vector3 contact,float weight=1)
        {
            foreach(var finger in hand==animator.GetBoneTransform(HumanBodyBones.RightHand)?rightFingers:leftFingers)
            {
                if(finger==hand||finger.childCount==0||finger.name.Contains("leaf"))continue;
                if(!finger.name.StartsWith("index_")&&!finger.name.StartsWith("middle_")&&!finger.name.StartsWith("ring_")&&!finger.name.StartsWith("pinky_"))continue;
                Vector3 from=finger.GetChild(0).position-finger.position,to=contact-finger.position;
                if(from.sqrMagnitude>.000001f&&to.sqrMagnitude>.000001f)finger.rotation=Quaternion.RotateTowards(Quaternion.identity,Quaternion.FromToRotation(from,to),55*weight)*finger.rotation;
            }
        }
        private void Solve(HumanBodyBones a,HumanBodyBones b,HumanBodyBones c,Vector3 target,Vector3 pole)
        {
            var upper=animator.GetBoneTransform(a);var elbow=animator.GetBoneTransform(b);var hand=animator.GetBoneTransform(c);
            float l1=Vector3.Distance(upper.position,elbow.position),l2=Vector3.Distance(elbow.position,hand.position);
            Vector3 d=target-upper.position;float length=Mathf.Clamp(d.magnitude,Mathf.Abs(l1-l2)+.005f,l1+l2-.005f);d.Normalize();
            float along=(l1*l1-l2*l2+length*length)/(2*length);
            Vector3 bend=Vector3.ProjectOnPlane(pole-upper.position,d).normalized;
            Vector3 joint=upper.position+d*along+bend*Mathf.Sqrt(Mathf.Max(0,l1*l1-along*along));
            upper.rotation=Quaternion.FromToRotation(elbow.position-upper.position,joint-upper.position)*upper.rotation;
            elbow.rotation=Quaternion.FromToRotation(hand.position-elbow.position,upper.position+d*length-elbow.position)*elbow.rotation;
        }
    }
}

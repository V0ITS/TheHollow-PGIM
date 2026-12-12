using System.Collections.Generic;
using TheHollowBelow.Combat;
using TheHollowBelow.Stage;
using UnityEngine;

namespace TheHollowBelow.Player
{
    public enum EthanPose { Idle, Walk, BasicAttack, WideSlash, Dodge, Parry, Hit, Death, Interaction }

    // Cosmetic only. No Animator, root motion, hit events, materials or gameplay transform writes.
    [DefaultExecutionOrder(-50), DisallowMultipleComponent]
    public sealed class EthanVisualAnimator : MonoBehaviour
    {
        private Transform visual, body, leftArm, rightArm, leftLeg, rightLeg;
        private PlayerCombat combat;
        private Health health;
        private ParrySystem parry;
        private StageInteraction interaction;
        private Renderer[] legacy;
        private bool[] legacyEnabled;
        private Vector3 lastPosition;
        private float gait, hitUntil, interactUntil;
        private bool wide;
        private QuaterniusPresentation skinned;
        private HumanoidAnimation humanoid;
        private Quaternion comboBody,comboRight,comboLeft,comboLeftLeg,comboRightLeg;
        private int visualSequence=-1;
        private bool comboVisual;
        private void BeginCombo()
        {
            if(body==null)return;
            comboBody=body.localRotation;comboRight=rightArm.localRotation;comboLeft=leftArm.localRotation;
            comboLeftLeg=leftLeg.localRotation;comboRightLeg=rightLeg.localRotation;
            visualSequence=combat.AttackSequence;comboVisual=true;wide=false;Pose=EthanPose.BasicAttack;
        }
        public EthanPose Pose { get; private set; }
        public bool UsingFallback { get; private set; }
        public int ImpactFrame { get; private set; } = -1;
        public Transform WeaponAnchor { get; private set; }
        public Transform VisualRoot => visual;

        private void Awake()
        {
            combat = GetComponent<PlayerCombat>(); health = GetComponent<Health>();
            skinned = GetComponent<QuaterniusPresentation>(); humanoid = GetComponent<HumanoidAnimation>();
            parry = GetComponent<ParrySystem>(); interaction = GetComponent<StageInteraction>();
            visual = transform.Find("VisualRoot"); body = visual != null ? visual.Find("Body") : null;
            if (body != null)
            {
                leftArm = body.Find("LeftArm"); rightArm = body.Find("RightArm");
                leftLeg = body.Find("LeftLeg"); rightLeg = body.Find("RightLeg");
                WeaponAnchor = rightArm != null ? rightArm.Find("WeaponAnchor") : null;
            }
            var old = new List<Renderer>();
            foreach (Transform child in transform)
                if (child.name == "Torso" || child.name == "Head" || child.name == "Arm" || child.name == "Leg" ||
                    child.name == "ForwardMarker" || child.name == "PracticeSword" || child.name.StartsWith("RustySword"))
                    old.AddRange(child.GetComponentsInChildren<Renderer>(true));
            legacy = old.ToArray(); legacyEnabled = new bool[legacy.Length];
            for (int i = 0; i < legacy.Length; i++) legacyEnabled[i] = legacy[i].enabled;
        }
        private void OnEnable()
        {
            if (combat != null) { combat.OnAttackStarted += Attack; combat.OnCombatReset += ResetPose; combat.OnComboStepStarted+=BeginCombo; }
            if (health != null) health.OnDamaged += Hit;
            if (interaction != null) interaction.OnInteracted += Interact;
            ResetPose(); RefreshAvailability();
        }
        private void OnDisable()
        {
            GetComponent<HumanoidAnimation>()?.Release();
            if (combat != null) { combat.OnAttackStarted -= Attack; combat.OnCombatReset -= ResetPose; combat.OnComboStepStarted-=BeginCombo; }
            if (health != null) health.OnDamaged -= Hit;
            if (interaction != null) interaction.OnInteracted -= Interact;
            if (visual != null) visual.gameObject.SetActive(false);
            RestoreLegacy(true);
        }
        private void RestoreLegacy(bool restore)
        { for (int i = 0; i < legacy.Length; i++) if (legacy[i] != null) legacy[i].enabled = restore && legacyEnabled[i]; }
        private void RefreshAvailability()
        {
            UsingFallback = visual == null || body == null || leftArm == null || rightArm == null || leftLeg == null || rightLeg == null || WeaponAnchor == null;
            if (visual != null) visual.gameObject.SetActive(!UsingFallback);
            RestoreLegacy(UsingFallback);
        }
        private void ResetPose() { GetComponent<HumanoidAnimation>()?.ResetMotion();comboVisual=false;visualSequence=-1;hitUntil = interactUntil = gait = 0; ImpactFrame = -1; lastPosition = transform.position; Pose = EthanPose.Idle; Apply(0); }
        private void Attack(bool special, float range, float arc)
        {
            if (health != null && health.IsDead) return;
            wide = special; ImpactFrame = Time.frameCount;
            Pose = special ? EthanPose.WideSlash : EthanPose.BasicAttack;
            Apply(0); // Damage has just resolved synchronously: impact immediately, never a delayed windup.
        }
        private void Hit(int damage) { hitUntil = Time.time + .18f; }
        private void Interact() { interactUntil = Time.time + .22f; }
        private void LateUpdate()
        {
            RefreshAvailability();
            Vector3 displacement = Vector3.ProjectOnPlane(transform.position - lastPosition, Vector3.up);
            lastPosition = transform.position;
            if (UsingFallback || (Time.timeScale <= 0 && (humanoid == null || !humanoid.EvaluateWhilePaused))) return;
            float speed = displacement.magnitude / Mathf.Max(.0001f, Time.deltaTime);
            if (health != null && health.IsDead) Pose = EthanPose.Death;
            else if (combat != null && combat.State == CombatState.Attacking) Pose = wide ? EthanPose.WideSlash : EthanPose.BasicAttack;
            else if (combat != null && combat.State == CombatState.Dodging) Pose = EthanPose.Dodge;
            else if (combat != null && combat.State == CombatState.Parrying) Pose = EthanPose.Parry;
            else if (Time.time < hitUntil) Pose = EthanPose.Hit;
            else if (Time.time < interactUntil) Pose = EthanPose.Interaction;
            else Pose = speed > .15f && speed < 10 ? EthanPose.Walk : EthanPose.Idle;
            if (Pose == EthanPose.Walk) gait += displacement.magnitude * 7;
            Apply(combat != null ? 1 - combat.ActionRemaining / combat.AttackDuration : 0);
        }
        private void Apply(float recovery)
        {
            if (body == null || leftArm == null || rightArm == null || leftLeg == null || rightLeg == null) return;
            if(combat!=null && combat.IsComboStrike && combat.State==CombatState.Attacking)
            {
                if(visualSequence!=combat.AttackSequence)BeginCombo();
                ApplyCombo();if(skinned!=null)skinned.Apply();return;
            }
            // Blend the last follow-through back to locomotion only when the chain actually stops.
            Quaternion previousBody=body.localRotation,previousRight=rightArm.localRotation,previousLeft=leftArm.localRotation;
            body.localPosition = Vector3.zero; body.localRotation = Quaternion.identity;
            leftArm.localRotation = Quaternion.Euler(0, 0, -6); rightArm.localRotation = Quaternion.Euler(-12, 0, 6);
            leftLeg.localRotation = rightLeg.localRotation = Quaternion.identity;
            switch (Pose)
            {
                case EthanPose.Idle: body.localPosition = Vector3.up * (Mathf.Sin(Time.time * 2) * .003f); break;
                case EthanPose.Walk:
                    float step = Mathf.Sin(gait) * 28;
                    leftLeg.localRotation = Quaternion.Euler(step, 0, 0); rightLeg.localRotation = Quaternion.Euler(-step, 0, 0);
                    leftArm.localRotation = Quaternion.Euler(-step * .7f, 0, -6); rightArm.localRotation = Quaternion.Euler(step * .4f - 12, 0, 6);
                    body.localPosition = Vector3.up * (Mathf.Abs(Mathf.Cos(gait)) * .009f); break;
                case EthanPose.BasicAttack:
                case EthanPose.WideSlash:
                    float sweep = Mathf.Sin(Mathf.Clamp01(recovery) * Mathf.PI);
                    body.localRotation = Quaternion.Euler(0, (wide ? -38 : -18) * sweep, 0);
                    rightArm.localRotation = Quaternion.Euler(-85 + recovery * 65, (wide ? -100 : -55) * sweep, 15);
                    leftArm.localRotation = Quaternion.Euler(-25, 0, -25); break;
                case EthanPose.Dodge: body.localPosition = Vector3.down * .18f; body.localRotation = Quaternion.Euler(28, 0, 0); leftLeg.localRotation = Quaternion.Euler(-35, 0, 0); rightLeg.localRotation = Quaternion.Euler(30, 0, 0); break;
                case EthanPose.Parry:
                    rightArm.localRotation = Quaternion.Euler(parry != null && parry.IsActive ? -100 : -45, -35, -35);
                    leftArm.localRotation = Quaternion.Euler(-85, 20, 20); break;
                case EthanPose.Hit:
                    float recoil=Mathf.SmoothStep(0,1,Mathf.Clamp01((hitUntil-Time.time)/.18f));
                    body.localRotation = Quaternion.Euler(-14*recoil, 0, -8*recoil); break;
                case EthanPose.Death: body.localPosition = new Vector3(0, .16f, 0); body.localRotation = Quaternion.Euler(-82, 0, 12); break;
                case EthanPose.Interaction: leftArm.localRotation = Quaternion.Euler(-65, 0, 0); break;
            }
            if (combat != null && combat.State == CombatState.Attacking && combat.Style != WeaponStyle.Sword)
            {
                float progress = Mathf.SmoothStep(0,1,Mathf.Clamp01(recovery));
                if(combat.Style == WeaponStyle.Greatsword)
                {
                    rightArm.localRotation=Quaternion.Euler(combat.IsWindingUp ? -100-55*combat.WindupProgress : -90+progress*75,0,8);
                    leftArm.localRotation=Quaternion.Euler(combat.IsWindingUp ? -110 : -70+progress*45,0,-15);
                    body.localRotation=Quaternion.Euler(combat.IsWindingUp ? -10 : 18*(1-progress),0,0);
                }
                else
                {
                    rightArm.localRotation=Quaternion.Euler(combat.IsWindingUp ? -115 : -90+progress*70,combat.IsWindingUp ? 40 : -65*(1-progress),combat.IsWindingUp ? 40 : -35*(1-progress));
                    body.localRotation=Quaternion.Euler(0,combat.IsWindingUp ? 30*combat.WindupProgress : combat.HeavyAttack && !combat.EchoAttack ? -360*progress : -45*Mathf.Sin(progress*Mathf.PI),0);
                }
            }
            if(comboVisual && (Pose==EthanPose.Idle || Pose==EthanPose.Walk))
            {
                float blend=1-Mathf.Exp(-Time.deltaTime*18);
                body.localRotation=Quaternion.Slerp(previousBody,body.localRotation,blend);
                rightArm.localRotation=Quaternion.Slerp(previousRight,rightArm.localRotation,blend);
                leftArm.localRotation=Quaternion.Slerp(previousLeft,leftArm.localRotation,blend);
                if(Quaternion.Angle(rightArm.localRotation,Quaternion.Euler(-12,0,6))<.5f)comboVisual=false;
            }
            else if(Pose!=EthanPose.BasicAttack)comboVisual=false;
            if (skinned != null) skinned.Apply();
        }
        private void ApplyCombo()
        {
            var step=combat.ComboStep;var timing=combat.CurrentStrike;float elapsed=combat.StrikeElapsed;
            bool reverse=step.animation==ComboAnimation.ReverseSlash || step.animation==ComboAnimation.CrossSlash || step.animation==ComboAnimation.ReverseChop;
            float sign=reverse?-1:1;
            bool overhead=step.animation==ComboAnimation.OverheadSlam || step.animation==ComboAnimation.SwordFinisher;
            float weight=combat.Style==WeaponStyle.Greatsword?1.15f:1;
            Vector3 windArm=overhead?new Vector3(-140,0,8):new Vector3(-65,sign*55,sign*28);
            Vector3 impactArm=overhead?new Vector3(-75,0,8):new Vector3(-70,-sign*45,-sign*18);
            Vector3 endArm=overhead?new Vector3(-35,0,8):new Vector3(-42,-sign*65,-sign*12);
            float twist=step.animation==ComboAnimation.SweepingFinisher?55:28;
            Quaternion anticipation=Quaternion.Euler(windArm),impact=Quaternion.Euler(impactArm),follow=Quaternion.Euler(endArm);
            Quaternion torsoWind=Quaternion.Euler(overhead?-8:0,overhead?0:sign*twist,0);
            Quaternion torsoImpact=Quaternion.Euler(overhead?12:3,overhead?0:-sign*twist,0);
            Quaternion torsoEnd=Quaternion.Euler(overhead?6:0,overhead?0:-sign*twist*.7f,0);
            Quaternion arm,torso;
            if(elapsed<timing.windup)
            {
                float preparation=Mathf.SmoothStep(0,1,elapsed/Mathf.Max(.001f,timing.windup));
                arm=Quaternion.Slerp(anticipation,impact,preparation);
                torso=Quaternion.Slerp(torsoWind,torsoImpact,preparation);
            }
            else
            {
                float travel=Mathf.SmoothStep(0,1,(elapsed-timing.windup)/Mathf.Max(.08f,(timing.active+timing.recovery)*.7f));
                arm=Quaternion.Slerp(impact,follow,travel);torso=Quaternion.Slerp(torsoImpact,torsoEnd,travel);
            }
            float entry=timing.windup<=0?1:Mathf.SmoothStep(0,1,elapsed/Mathf.Max(.01f,step.blendDuration));
            body.localPosition=Vector3.zero;body.localRotation=Quaternion.Slerp(comboBody,torso,entry);
            rightArm.localRotation=Quaternion.Slerp(comboRight,arm,entry);
            leftArm.localRotation=Quaternion.Slerp(comboLeft,Quaternion.Euler(-25*weight,sign*12,-15),entry);
            // Counter-rotate the thighs against body twist: feet stay near their existing support positions.
            leftLeg.localRotation=Quaternion.Slerp(comboLeftLeg,Quaternion.Inverse(torso),entry);
            rightLeg.localRotation=Quaternion.Slerp(comboRightLeg,Quaternion.Inverse(torso),entry);
        }
    }
}

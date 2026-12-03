using UnityEngine;
using TheHollowBelow.Combat;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace TheHollowBelow.Player
{
    // Cosmetic manual Animator; PlayerCombat remains the only action and damage clock.
    [DefaultExecutionOrder(-100), DisallowMultipleComponent]
    public sealed class HumanoidAnimation : MonoBehaviour
    {
        public AnimationClip[] clips;
        public bool swordEnabled;
        // Clockwise from forward: F, FR, R, BR, B, BL, L, FL. Optional upgrade; six-clip fallback remains usable.
        public AnimationClip[] directionalClips;
        public AnimationClip parryClip;
        private ParrySystem parry;
        private ParryPresentation defense;
        private AnimationClipPlayable guardPlayer;
        private QuaterniusPresentation rig;
        private EthanVisualAnimator pose;
        private PlayerCombat combat;
        private Animator animator;
        private PlayableGraph graph;
        private AnimationMixerPlayable mixer;
        private AnimationClipPlayable[] players;
        private bool directionalGraph;
        private float visualSpeed, directionAngle;
        private Vector3 localVelocity;
        private Transform swordMesh, swordHand;
        private Vector3[] swordVertices;
        public Vector3 LocalVelocity => localVelocity;
        public bool DirectionalReady => directionalClips!=null && directionalClips.Length==8 &&
            System.Array.TrueForAll(directionalClips,c=>c!=null && c.humanMotion);
        private Transform[] joints;
        private Vector3[] restPosition, fromPosition;
        private Quaternion[] restRotation, fromRotation;
        private Vector3 modelPosition, anchorPosition, previous;
        private Quaternion modelRotation;
        private float speed, forward, phase, gait, blendStart, blendDuration;
        private int frame=-1, sequence=-1, state=-1;
        public bool OwnsSkeleton { get; private set; }
        public string Motion { get; private set; }="Procedural";
        public float SampleTime { get; private set; }
        public bool Ready => isActiveAndEnabled && animator!=null && animator.avatar!=null && animator.avatar.isValid && animator.avatar.isHuman &&
            clips!=null && clips.Length==6 && System.Array.TrueForAll(clips,c=>c!=null && c.humanMotion);
        private void Awake()
        {
            rig=GetComponent<QuaterniusPresentation>();pose=GetComponent<EthanVisualAnimator>();combat=GetComponent<PlayerCombat>();
            if(rig==null || rig.model==null)return;
            animator=rig.model.GetComponent<Animator>();
            parry=GetComponent<ParrySystem>();
            defense=new ParryPresentation(transform,animator,rig,combat);
            if(parry!=null){parry.OnStarted+=BeginParry;parry.OnSucceeded+=ParrySucceeded;parry.OnFailed+=ParryFailed;}
            var root=System.Array.Find(rig.model.GetComponentsInChildren<Transform>(true),t=>t.name=="root");if(root==null)return;
            var all=root.GetComponentsInChildren<Transform>(true);
            joints=System.Array.FindAll(all,t=>t!=rig.sword && !t.IsChildOf(rig.sword));
            restPosition=new Vector3[joints.Length];restRotation=new Quaternion[joints.Length];
            fromPosition=new Vector3[joints.Length];fromRotation=new Quaternion[joints.Length];
            for(int i=0;i<joints.Length;i++){restPosition[i]=joints[i].localPosition;restRotation[i]=joints[i].localRotation;}
            modelPosition=rig.model.localPosition;modelRotation=rig.model.localRotation;anchorPosition=rig.sword.localPosition;
            swordMesh=rig.sword.Find("PolishedSword");swordHand=animator.GetBoneTransform(HumanBodyBones.RightHand);
            var mesh=swordMesh!=null?swordMesh.GetComponent<MeshFilter>():null;
            if(mesh!=null && mesh.sharedMesh!=null)swordVertices=mesh.sharedMesh.vertices;
            previous=transform.position;
        }
        private void Build()
        {
            graph=PlayableGraph.Create("EthanHumanoid");graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            directionalGraph=DirectionalReady;
            int count=directionalGraph?14:6;
            mixer=AnimationMixerPlayable.Create(graph,count+1);players=new AnimationClipPlayable[count];
            for(int i=0;i<count;i++)
            {
                players[i]=AnimationClipPlayable.Create(graph,i<6?clips[i]:directionalClips[i-6]);players[i].SetApplyFootIK(false);players[i].SetSpeed(0);
                graph.Connect(players[i],0,mixer,i);
            }
            if(parryClip!=null){guardPlayer=AnimationClipPlayable.Create(graph,parryClip);guardPlayer.SetApplyFootIK(false);guardPlayer.SetSpeed(0);graph.Connect(guardPlayer,0,mixer,count);}
            var output=AnimationPlayableOutput.Create(graph,"Ethan",animator);output.SetSourcePlayable(mixer);graph.Play();
        }
        private void Snapshot()
        {for(int i=0;i<joints.Length;i++){fromPosition[i]=joints[i].localPosition;fromRotation[i]=joints[i].localRotation;}}
        public void Release()
        {
            if(!OwnsSkeleton)return;
            OwnsSkeleton=false;Motion="Procedural";state=-1;sequence=-1;
            if(graph.IsValid())graph.Stop();
            if(animator!=null)animator.enabled=false;
            for(int i=0;i<joints.Length;i++)if(joints[i]!=null){joints[i].localPosition=restPosition[i];joints[i].localRotation=restRotation[i];}
            if(rig.model!=null){rig.model.localPosition=modelPosition;rig.model.localRotation=modelRotation;}
            if(rig.sword!=null)rig.sword.localPosition=anchorPosition;
        }
        private void OnDisable(){Release();if(graph.IsValid())graph.Destroy();}
        private void OnDestroy(){if(parry!=null){parry.OnStarted-=BeginParry;parry.OnSucceeded-=ParrySucceeded;parry.OnFailed-=ParryFailed;}if(graph.IsValid())graph.Destroy();}
        private void BeginParry(){if(defense!=null)defense.Begin();}
        private void ParrySucceeded()=>defense?.Succeeded();
        private void ParryFailed()=>defense?.Failed();
        public void ResetMotion()
        {Release();phase=gait=0;previous=transform.position;frame=-1;speed=visualSpeed=directionAngle=0;localVelocity=Vector3.zero;}
        public bool Apply()
        {
            if(!Ready || joints==null || !rig.IsReady || pose==null || !pose.enabled || pose.UsingFallback || combat==null)
            {Release();return false;}
            if(Time.timeScale<=0 && OwnsSkeleton)return true;
            if(frame!=Time.frameCount)
            {
                Vector3 delta=Vector3.ProjectOnPlane(transform.position-previous,Vector3.up);previous=transform.position;frame=Time.frameCount;
                speed=delta.magnitude/Mathf.Max(.0001f,Time.deltaTime);
                forward=delta.sqrMagnitude>.000001f?Vector3.Dot(delta.normalized,transform.forward):1;
                if(speed>10){speed=0;delta=Vector3.zero;}
                localVelocity=transform.InverseTransformDirection(delta)/Mathf.Max(.0001f,Time.deltaTime);
                if(Time.timeScale>0)
                {
                    float smoothing=1-Mathf.Exp(-Time.deltaTime/ .08f);
                    visualSpeed=Mathf.Lerp(visualSpeed,speed,smoothing);
                    if(speed>.15f)directionAngle=Mathf.LerpAngle(directionAngle,Mathf.Atan2(localVelocity.x,localVelocity.z)*Mathf.Rad2Deg,smoothing);
                    phase+=Time.deltaTime;
                    // Sword gait follows actual displacement: weight smoothing must not keep stepping
                    // after movement stops. Keep the established heavy-weapon presentation unchanged.
                    float cadenceSpeed=combat!=null && combat.Style==WeaponStyle.Sword?speed:visualSpeed;
                    // One cycle per travelled stride, instead of a minimum cadence that
                    // overruns slow analog displacement. Full-speed cadence stays unchanged.
                    gait+=Time.deltaTime*(combat.Style==WeaponStyle.Sword?cadenceSpeed/2.7f:
                        Mathf.Lerp(.75f,1.666667f,Mathf.Clamp01(cadenceSpeed/4.5f))*Mathf.Clamp01(cadenceSpeed/.8f));
                }
            }
            bool strike=swordEnabled && combat.Style==WeaponStyle.Sword && combat.IsComboStrike && combat.State==CombatState.Attacking;
            bool guarding=combat.State==CombatState.Parrying && parryClip!=null && parryClip.humanMotion;
            bool locomotion=combat.State==CombatState.Normal && (pose.Pose==EthanPose.Idle || pose.Pose==EthanPose.Walk);
            // Missing directional data restores the original forward-only/procedural coverage.
            if(!guarding && !strike && (!locomotion || !DirectionalReady && speed>.15f && forward<.75f)){Release();return false;}
            bool hold=!guarding && !strike && swordEnabled && OwnsSkeleton && state>=3 && state<6 && combat.ComboCanContinue && speed<.15f;
            int next=guarding?20:strike?3+Mathf.Clamp(combat.ComboStepIndex,0,2):hold?state:0;
            bool entering=!OwnsSkeleton;
            if(entering || next!=state || strike && sequence!=combat.AttackSequence)
            {
                Snapshot();blendStart=Time.time;
                // Finish Sword anticipation blending before its authoritative impact; opener stays instant.
                blendDuration=guarding?.075f:strike?(combat.CurrentStrike.windup<=0?0:combat.CurrentStrike.windup):
                    combat.Style==WeaponStyle.Sword && state>=3 && state<6?.16f:.12f;
                state=next;sequence=combat.AttackSequence;
            }
            if(graph.IsValid() && directionalGraph!=DirectionalReady){graph.Destroy();Build();}
            if(!graph.IsValid())Build();
            animator.enabled=true;animator.applyRootMotion=false;animator.fireEvents=false;animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            if(entering)graph.Play();OwnsSkeleton=true;
            rig.model.localPosition=modelPosition;rig.model.localRotation=Quaternion.identity;
            for(int i=0;i<players.Length;i++)mixer.SetInputWeight(i,0);
            mixer.SetInputWeight(players.Length,0);
            if(guarding)
            {
                SampleTime=defense.SourceTime;guardPlayer.SetTime(SampleTime);mixer.SetInputWeight(players.Length,defense.Weight);
                players[0].SetTime(phase%clips[0].length);mixer.SetInputWeight(0,1-defense.Weight);Motion="Sword_Block";
            }
            else if(next>=3)
            {
                int index=next-3;var timing=combat.CurrentStrike;
                // Source seconds from previews. Instant opener skips anticipation rather than delaying damage.
                // B/C use the final anticipation portion: compressing the entire source
                // windup into .12/.20s caused excessive pre-impact angular velocity.
                // Blend from the outgoing pose across the unchanged gameplay windup.
                float start=index==2?.45f:index==1?.12f:0,impact=index==0?.23f:index==1?.25f:.65f;
                // Preserve the verified authored recovery tail; the shorter crop regressed recovery.
                float end=index==2?1.65f:clips[next].length;
                float elapsed=combat.StrikeElapsed;
                SampleTime=hold?end:elapsed<timing.windup?Mathf.Lerp(start,impact,elapsed/Mathf.Max(.001f,timing.windup)):
                    Mathf.Lerp(impact,end,Mathf.Clamp01((elapsed-timing.windup)/Mathf.Max(.001f,timing.active+timing.recovery)));
                players[next].SetTime(SampleTime);mixer.SetInputWeight(next,1);Motion=clips[next].name;
            }
            else
            {
                float moving=Mathf.Clamp01(visualSpeed/.8f),jog=Mathf.InverseLerp(1.8f,4.5f,visualSpeed);
                mixer.SetInputWeight(0,1-moving);
                players[0].SetTime(phase%clips[0].length);
                players[1].SetTime((gait%1)*clips[1].length);players[2].SetTime((gait%1)*clips[2].length);
                if(directionalGraph)
                {
                    float sector=Mathf.Repeat(directionAngle,360)/45;
                    int sectorIndex=Mathf.FloorToInt(sector);
                    int first=sectorIndex%8,second=(first+1)%8;
                    float fraction=sector-sectorIndex;
                    // There is no sideways/backwards walk asset: slow the real directional gait, never rotate a forward walk.
                    float forwardWalk=(1-jog)*(1-Mathf.Clamp01(Mathf.Abs(Mathf.DeltaAngle(0,directionAngle))/45));
                    mixer.SetInputWeight(1,moving*forwardWalk);
                    mixer.SetInputWeight(6+first,moving*(1-forwardWalk)*(1-fraction));
                    mixer.SetInputWeight(6+second,moving*(1-forwardWalk)*fraction);
                    for(int i=0;i<8;i++)players[6+i].SetTime((gait%1)*directionalClips[i].length);
                    Motion=visualSpeed<.15f?"Idle_Loop":forwardWalk>.5f?"Walk_Loop":directionalClips[Mathf.RoundToInt(sector)%8].name;
                }
                else
                {
                    mixer.SetInputWeight(1,moving*(1-jog));mixer.SetInputWeight(2,moving*jog);
                    Motion=visualSpeed<.15f?"Idle_Loop":jog>.5f?"Jog_Fwd_Loop":"Walk_Loop";
                }
                SampleTime=phase;
            }
            graph.Evaluate(0);
            if(guarding)defense.Apply();
            float blend=blendDuration<=0?1:Mathf.SmoothStep(0,1,(Time.time-blendStart)/blendDuration);
            if(blend<1)for(int i=0;i<joints.Length;i++)
            {
                joints[i].localPosition=Vector3.Lerp(fromPosition[i],joints[i].localPosition,blend);
                joints[i].localRotation=Quaternion.Slerp(fromRotation[i],joints[i].localRotation,blend);
            }
            if(combat.Style==WeaponStyle.Sword)ClearSwordSupportPlane();
            return true;
        }
        private void ClearSwordSupportPlane()
        {
            if(swordHand==null || swordMesh==null || swordVertices==null)return;
            // Presentation-only wrist correction against the player's local support plane.
            // The hand and attached mesh rotate together; never translate the anchor or root.
            float plane=transform.position.y+.02f;
            float lowest=float.PositiveInfinity;
            foreach(var v in swordVertices)lowest=Mathf.Min(lowest,swordMesh.TransformPoint(v).y);
            if(lowest>=plane)return;
            Vector3 axis=Vector3.Cross(rig.sword.forward,Vector3.up);
            if(axis.sqrMagnitude<.0001f)return;
            axis.Normalize();Quaternion sampled=swordHand.rotation;
            float low=0,high=45;
            for(int step=0;step<9;step++)
            {
                float angle=(low+high)*.5f;swordHand.rotation=Quaternion.AngleAxis(angle,axis)*sampled;
                lowest=float.PositiveInfinity;
                foreach(var v in swordVertices)lowest=Mathf.Min(lowest,swordMesh.TransformPoint(v).y);
                if(lowest<plane)low=angle;else high=angle;
            }
            swordHand.rotation=Quaternion.AngleAxis(high,axis)*sampled;
        }
    }
}

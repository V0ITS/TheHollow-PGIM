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
        // Low quickstep dash for the dodge and an authored fall for death (replacing the procedural limb poses).
        public AnimationClip dodgeClip, deathClip;
        // Authored actions that used to fall back to procedural limb poses. Times are normalized clip positions:
        // the anticipation runs start→impact across the gameplay windup, impact lands on the authoritative hit,
        // and impact→end plays through active + recovery. Gameplay timing is never read back from these.
        [System.Serializable] public struct ActionClip
        {
            public AnimationClip clip; [Range(0, 1)] public float start, impact, end;
            public bool Valid => clip != null && clip.humanMotion && end > start;
        }
        public ActionClip swordHeavy, greatswordHeavy, axeHeavy, echoStrike, emberCast;
        public ActionClip[] greatswordCombo, axeCombo;
        public AnimationClip[] hitClips;
        // Cosmetic gestures (waking up, reaching for a lever, opening a chest, picking up, drinking). They never lock
        // gameplay: a gesture yields at once to movement or any combat action.
        public AnimationClip wakeClip, interactClip, pickupClip, chestClip, consumeClip;
        private AnimationClip gestureClip; private float gestureStart, gestureHold, gestureLength, gestureFrom, gestureTo; private bool gestureLocked;
        private StageInteractionTarget pendingTarget;
        private struct StageInteractionTarget { public TheHollowBelow.Stage.StageInteractable target; public bool available, on; }
        private TheHollowBelow.Stage.StageInteraction interaction; private TheHollowBelow.RPG.PlayerRpg rpg; private PlayerController controller;
        public bool GestureActive => gestureClip != null && Time.time - gestureStart < gestureHold + gestureLength;
        public string GestureName => GestureActive ? gestureClip.name : "";
        // hold: seconds the first frame is held (lying still before getting up); locked: movement does not cancel it.
        public void PlayGesture(AnimationClip clip, float from, float to, float seconds, float hold = 0, bool locked = false)
        {
            if (clip == null || !clip.humanMotion || combat == null || combat.State != CombatState.Normal || (!locked && speed > .6f)) return;
            gestureClip = clip; gestureFrom = from; gestureTo = to; gestureLength = Mathf.Max(.1f, seconds); gestureHold = hold; gestureLocked = locked; gestureStart = Time.time;
        }
        public void CancelGesture() => gestureClip = null;
        // The prologue freezes time but shows Ethan lying where he fell: the pose keeps being evaluated while paused.
        public bool EvaluateWhilePaused { get; set; }
        private void BeforeInteract(TheHollowBelow.Stage.StageInteractable target)
        { pendingTarget = new StageInteractionTarget { target = target, available = target != null && target.IsAvailable, on = target is TheHollowBelow.Stage.PuzzleSwitch s && s.On }; }
        private void AfterInteract()
        {
            var p = pendingTarget; pendingTarget = default; var t = p.target; if (t == null) return;
            // Only an interaction that did something is acted out (a refused one, e.g. the bar from the wrong side, is not).
            bool acted = t is TheHollowBelow.Stage.Stage02Lever || t is TheHollowBelow.Stage.Stage03Symbol ||
                (t is TheHollowBelow.Stage.PuzzleSwitch s ? s.On && !p.on : p.available && !t.IsAvailable);
            if (!acted) return;
            if (t is TheHollowBelow.Stage.StageKey) PlayGesture(chestClip, .05f, .95f, 1.25f);
            else if (t is TheHollowBelow.Stage.Stage02Sword || t is TheHollowBelow.Stage.Stage04Sword || t is LostEchoStain) PlayGesture(pickupClip, 0, 1, .95f);
            else if (t is TheHollowBelow.Memory.MemoryEchoPickup || t is TheHollowBelow.Stage.PuzzleSwitch || t is TheHollowBelow.Stage.Stage02Lever ||
                t is TheHollowBelow.Stage.Stage03Symbol || t is TheHollowBelow.Stage.StageGateInteraction) PlayGesture(interactClip, .1f, .75f, 1.1f);
            else return;
            if (GestureActive && controller != null) { var d = t.transform.position - transform.position; d.y = 0; if (d.sqrMagnitude > .01f) controller.FaceTowards(d); }
        }
        private void PotionUsed() => PlayGesture(consumeClip, .05f, .95f, 1.05f);
        // Instant strikes (damage on the press) keep their follow-through this long while Ethan stands still.
        public const float InstantFollowThrough = .5f;
        // ...and their authored anticipation is compressed into this snap so the blow visibly lands right after the press.
        public const float InstantSnap = .08f;
        private AnimationClipPlayable actionPlayer, hitPlayer;
        private AnimationClip actionLoaded, hitLoaded;
        private EmberSkill ember;
        private Health health;
        private float hitStart = -10; private int hitIndex;
        private ActionClip tailAction; private int tailSequence = -1; private float tailStart;
        private AnimationClipPlayable dodgePlayer, deathPlayer;
        private float actionStart; private CombatState lastState;
        public static float DashFrom = .08f, DashTo = .55f;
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
        // Visual-only yaw lag: gameplay turns Ethan instantly (aim, dash direction); the body pivots after it in ~0.1 s.
        private float lastRootYaw=float.NaN, yawOffset;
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
            mixer=AnimationMixerPlayable.Create(graph,count+5);players=new AnimationClipPlayable[count];actionLoaded=hitLoaded=null;
            for(int i=0;i<count;i++)
            {
                players[i]=AnimationClipPlayable.Create(graph,i<6?clips[i]:directionalClips[i-6]);players[i].SetApplyFootIK(false);players[i].SetSpeed(0);
                graph.Connect(players[i],0,mixer,i);
            }
            if(parryClip!=null){guardPlayer=AnimationClipPlayable.Create(graph,parryClip);guardPlayer.SetApplyFootIK(false);guardPlayer.SetSpeed(0);graph.Connect(guardPlayer,0,mixer,count);}
            if(dodgeClip!=null){dodgePlayer=AnimationClipPlayable.Create(graph,dodgeClip);dodgePlayer.SetApplyFootIK(false);dodgePlayer.SetSpeed(0);graph.Connect(dodgePlayer,0,mixer,count+1);}
            if(deathClip!=null){deathPlayer=AnimationClipPlayable.Create(graph,deathClip);deathPlayer.SetApplyFootIK(false);deathPlayer.SetSpeed(0);graph.Connect(deathPlayer,0,mixer,count+2);}
            var output=AnimationPlayableOutput.Create(graph,"Ethan",animator);output.SetSourcePlayable(mixer);graph.Play();
            actionPlayer=default;hitPlayer=default;
        }
        // One reusable mixer input per role; the clip is swapped in place when a different action starts.
        private void Load(ref AnimationClipPlayable player,ref AnimationClip loaded,int input,AnimationClip clip)
        {
            if(loaded==clip && player.IsValid())return;
            if(player.IsValid()){mixer.DisconnectInput(input);player.Destroy();}
            player=AnimationClipPlayable.Create(graph,clip);player.SetApplyFootIK(false);player.SetSpeed(0);
            graph.Connect(player,0,mixer,input);loaded=clip;
        }
        private void OnEnable()
        {
            health=GetComponent<Health>();if(health!=null)health.OnDamaged+=Damaged;
            interaction=GetComponent<TheHollowBelow.Stage.StageInteraction>();rpg=GetComponent<TheHollowBelow.RPG.PlayerRpg>();controller=GetComponent<PlayerController>();
            TheHollowBelow.Stage.StageInteraction.OnAnyInteracting+=BeforeInteract;
            if(interaction!=null)interaction.OnInteracted+=AfterInteract;
            if(rpg!=null)rpg.OnPotionUsed+=PotionUsed;
        }
        private void Damaged(int amount)
        {
            if(hitClips==null || hitClips.Length==0)return;
            hitStart=Time.time;hitIndex=(hitIndex+1)%hitClips.Length;
        }
        private static float Sample(ActionClip a,float elapsed,float windup,float rest)
        {
            float u=elapsed<windup?Mathf.Lerp(a.start,a.impact,Mathf.SmoothStep(0,1,elapsed/Mathf.Max(.001f,windup))):
                Mathf.Lerp(a.impact,a.end,1-Mathf.Pow(1-Mathf.Clamp01((elapsed-windup)/Mathf.Max(.001f,rest)),1.6f));
            return u*a.clip.length;
        }
        private ActionClip StyleHeavy=>combat.Style==WeaponStyle.Greatsword?greatswordHeavy:combat.Style==WeaponStyle.BattleAxe?axeHeavy:swordHeavy;
        private ActionClip StyleCombo(int i)
        {
            var set=combat.Style==WeaponStyle.Greatsword?greatswordCombo:combat.Style==WeaponStyle.BattleAxe?axeCombo:null;
            return set!=null && set.Length>0?set[Mathf.Clamp(i,0,set.Length-1)]:default;
        }
        // The authored action Ethan is performing right now (if any) and its clip time.
        private bool ResolveAction(bool swordCombo,out ActionClip action,out float time,out float windup)
        {
            action=default;time=0;windup=0;
            if(ember==null)ember=GetComponent<EmberSkill>();
            if(combat.State==CombatState.Attacking && !swordCombo)
            {
                var t=combat.CurrentStrike;
                action=combat.EchoAttack?echoStrike:combat.HeavyAttack?StyleHeavy:combat.IsComboStrike?StyleCombo(combat.ComboStepIndex):default;
                if(!action.Valid)return false;
                bool instant=combat.EchoAttack || t.windup+t.active+t.recovery<=0;
                if(instant)
                {
                    tailAction=action;tailSequence=combat.AttackSequence;tailStart=Time.time-combat.StrikeElapsed;
                    time=Sample(action,combat.StrikeElapsed,InstantSnap,InstantFollowThrough-InstantSnap);return true;
                }
                windup=t.windup;time=Sample(action,combat.StrikeElapsed,t.windup,t.active+t.recovery);return true;
            }
            if(ember!=null && ember.Casting && emberCast.Valid)
            {
                action=emberCast;windup=EmberSkill.ReleaseDelay;time=Sample(action,ember.CastElapsed,EmberSkill.ReleaseDelay,EmberSkill.CastDuration-EmberSkill.ReleaseDelay);return true;
            }
            if(gestureClip!=null)
            {
                float e=Time.time-gestureStart;
                bool over=combat.State!=CombatState.Normal || e>=gestureHold+gestureLength || (!gestureLocked && e>.2f && speed>.6f);
                if(!over)
                {
                    float u=Mathf.Lerp(gestureFrom,gestureTo,Mathf.Clamp01((e-gestureHold)/gestureLength));
                    action=new ActionClip{clip=gestureClip,start=gestureFrom,impact=gestureFrom,end=gestureTo};time=u*gestureClip.length;windup=.25f;return true;
                }
                gestureClip=null;
            }
            // Follow-through of an instant strike after the short gameplay lock, until Ethan moves or acts.
            if(combat.State==CombatState.Normal && tailSequence==combat.AttackSequence && tailAction.Valid && speed<.6f)
            {
                float e=Time.time-tailStart;
                if(e<InstantFollowThrough){action=tailAction;time=Sample(action,e,InstantSnap,InstantFollowThrough-InstantSnap);return true;}
            }
            tailSequence=-1;return false;
        }
        private void Snapshot()
        {for(int i=0;i<joints.Length;i++){fromPosition[i]=joints[i].localPosition;fromRotation[i]=joints[i].localRotation;}}
        public void Release()
        {
            if(!OwnsSkeleton)return;
            OwnsSkeleton=false;Motion="Procedural";state=-1;sequence=-1;yawOffset=0;lastRootYaw=float.NaN;
            if(graph.IsValid())graph.Stop();
            if(animator!=null)animator.enabled=false;
            for(int i=0;i<joints.Length;i++)if(joints[i]!=null){joints[i].localPosition=restPosition[i];joints[i].localRotation=restRotation[i];}
            if(rig.model!=null){rig.model.localPosition=modelPosition;rig.model.localRotation=modelRotation;}
            if(rig.sword!=null)rig.sword.localPosition=anchorPosition;
        }
        private void OnDisable()
        {
            if(health!=null)health.OnDamaged-=Damaged;
            TheHollowBelow.Stage.StageInteraction.OnAnyInteracting-=BeforeInteract;
            if(interaction!=null)interaction.OnInteracted-=AfterInteract;
            if(rpg!=null)rpg.OnPotionUsed-=PotionUsed;
            gestureClip=null;Release();if(graph.IsValid())graph.Destroy();
        }
        private void OnDestroy(){if(parry!=null){parry.OnStarted-=BeginParry;parry.OnSucceeded-=ParrySucceeded;parry.OnFailed-=ParryFailed;}if(graph.IsValid())graph.Destroy();}
        private void BeginParry(){if(defense!=null)defense.Begin();}
        private void ParrySucceeded()=>defense?.Succeeded();
        private void ParryFailed()=>defense?.Failed();
        public void ResetMotion()
        {gestureClip=null;Release();phase=gait=0;previous=transform.position;frame=-1;speed=visualSpeed=directionAngle=0;localVelocity=Vector3.zero;}
        public bool Apply()
        {
            if(!Ready || joints==null || !rig.IsReady || pose==null || !pose.enabled || pose.UsingFallback || combat==null)
            {Release();return false;}
            if(Time.timeScale<=0 && OwnsSkeleton && !EvaluateWhilePaused)return true;
            if(frame!=Time.frameCount)
            {
                Vector3 delta=Vector3.ProjectOnPlane(transform.position-previous,Vector3.up);previous=transform.position;frame=Time.frameCount;
                speed=delta.magnitude/Mathf.Max(.0001f,Time.deltaTime);
                forward=delta.sqrMagnitude>.000001f?Vector3.Dot(delta.normalized,transform.forward):1;
                if(speed>10){speed=0;delta=Vector3.zero;}
                localVelocity=transform.InverseTransformDirection(delta)/Mathf.Max(.0001f,Time.deltaTime);
                if(Time.timeScale>0)
                {
                    float yaw=transform.eulerAngles.y;
                    if(float.IsNaN(lastRootYaw))lastRootYaw=yaw;
                    float jump=Mathf.DeltaAngle(yaw,lastRootYaw);lastRootYaw=yaw;
                    if(Mathf.Abs(jump)>12f || Mathf.Abs(yawOffset)>.5f)yawOffset=Mathf.Clamp(yawOffset+jump,-170f,170f);
                    yawOffset*=Mathf.Exp(-Time.deltaTime*20f);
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
            if(combat.State!=lastState){lastState=combat.State;actionStart=Time.time;}
            bool rolling=combat.State==CombatState.Dodging && dodgeClip!=null && dodgeClip.humanMotion;
            bool dying=combat.State==CombatState.Dead && deathClip!=null && deathClip.humanMotion;
            bool strike=swordEnabled && combat.Style==WeaponStyle.Sword && combat.IsComboStrike && combat.State==CombatState.Attacking;
            bool guarding=combat.State==CombatState.Parrying && parryClip!=null && parryClip.humanMotion;
            ActionClip action=default;float actionTime=0,actionWindup=0;
            bool acting=!rolling && !dying && !guarding && !strike && ResolveAction(strike,out action,out actionTime,out actionWindup);
            bool locomotion=combat.State==CombatState.Normal && (pose.Pose==EthanPose.Idle || pose.Pose==EthanPose.Walk || pose.Pose==EthanPose.Hit && hitClips!=null && hitClips.Length>0);
            // Missing directional data restores the original forward-only/procedural coverage.
            if(!rolling && !dying && !guarding && !strike && !acting && (!locomotion || !DirectionalReady && speed>.15f && forward<.75f)){Release();return false;}
            bool hold=!guarding && !strike && !acting && swordEnabled && OwnsSkeleton && state>=3 && state<6 && combat.ComboCanContinue && speed<.15f;
            int next=rolling?21:dying?22:guarding?20:strike?3+Mathf.Clamp(combat.ComboStepIndex,0,2):acting?23:hold?state:0;
            bool entering=!OwnsSkeleton;
            if(entering || next!=state || (strike || acting && combat.State==CombatState.Attacking) && sequence!=combat.AttackSequence || acting && action.clip!=actionLoaded)
            {
                Snapshot();blendStart=Time.time;
                // Finish Sword anticipation blending before its authoritative impact; opener stays instant.
                // Every cancel cross-fades from the live pose (action-game style): a dash or parry out of a swing never pops.
                blendDuration=rolling?.09f:dying?.1f:guarding?.085f:acting?Mathf.Clamp(actionWindup*.6f,.06f,.14f):strike?(combat.CurrentStrike.windup<=0?.06f:combat.CurrentStrike.windup):
                    combat.Style==WeaponStyle.Sword && state>=3 && state<6?.16f:.12f;
                state=next;sequence=combat.AttackSequence;
            }
            if(graph.IsValid() && directionalGraph!=DirectionalReady){graph.Destroy();Build();}
            if(!graph.IsValid())Build();
            animator.enabled=true;animator.applyRootMotion=false;animator.fireEvents=false;animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            if(entering)graph.Play();OwnsSkeleton=true;
            rig.model.localPosition=modelPosition;rig.model.localRotation=Quaternion.identity;
            for(int i=0;i<players.Length;i++)mixer.SetInputWeight(i,0);
            for(int i=0;i<5;i++)mixer.SetInputWeight(players.Length+i,0);
            if(rolling)
            {
                // Burst portion of the authored dash fits the gameplay window; the settle is skipped so control returns on time.
                float t01=Mathf.Clamp01((Time.time-actionStart)/Mathf.Max(.05f,combat.DodgeDuration));
                // dodgeClip is Ethan's 180°-corrected copy of the UAL dash (Polish23Setup.EthanClip), so the model needs no turn.
                SampleTime=Mathf.Lerp(DashFrom*dodgeClip.length,DashTo*dodgeClip.length,t01);dodgePlayer.SetTime(SampleTime);mixer.SetInputWeight(players.Length+1,1);Motion=dodgeClip.name;
            }
            else if(dying)
            {
                SampleTime=Mathf.Min(Time.time-actionStart,deathClip.length-.01f);deathPlayer.SetTime(SampleTime);mixer.SetInputWeight(players.Length+2,1);Motion=deathClip.name;
            }
            else if(guarding)
            {
                players[0].SetTime(phase%clips[0].length);
                // First guarded frame: sample the idle stance alone so the parry's legs plant on it, whatever was playing before.
                if(defense.NeedsStance){mixer.SetInputWeight(0,1);graph.Evaluate(0);defense.CaptureStance();}
                SampleTime=defense.SourceTime;guardPlayer.SetTime(SampleTime);mixer.SetInputWeight(players.Length,defense.Weight);
                mixer.SetInputWeight(0,1-defense.Weight);Motion="Sword_Block";
            }
            else if(acting)
            {
                Load(ref actionPlayer,ref actionLoaded,players.Length+3,action.clip);
                SampleTime=Mathf.Clamp(actionTime,0,action.clip.length-.001f);actionPlayer.SetTime(SampleTime);
                mixer.SetInputWeight(players.Length+3,1);Motion=action.clip.name.Split('|')[^1];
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
                // Flinch on a hit layered over idle/walk: full weight standing, lighter while moving so the feet keep stepping.
                var hitClip=hitClips!=null && hitClips.Length>0?hitClips[hitIndex%hitClips.Length]:null;
                float since=Time.time-hitStart;
                if(hitClip!=null && hitClip.humanMotion && since<hitClip.length)
                {
                    Load(ref hitPlayer,ref hitLoaded,players.Length+4,hitClip);hitPlayer.SetTime(since);
                    float envelope=Mathf.Clamp01(since/.05f)*Mathf.Clamp01((hitClip.length-since)/.12f)*Mathf.Lerp(1,.55f,moving);
                    for(int i=0;i<players.Length;i++)mixer.SetInputWeight(i,mixer.GetInputWeight(i)*(1-envelope));
                    mixer.SetInputWeight(players.Length+4,envelope);if(envelope>.5f)Motion=hitClip.name.Split('|')[^1];
                }
            }
            // Snapped turns (aim assist, dash direction) are absorbed by the model and ease out.
            rig.model.localRotation=Quaternion.Euler(0,yawOffset,0)*rig.model.localRotation;
            graph.Evaluate(0);
            if(rolling || acting)
            {
                // The authored dash carries its own travel inside the pose; gameplay already moves Ethan, so keep the hips over the root.
                var hips=animator.GetBoneTransform(HumanBodyBones.Hips);
                if(hips!=null){var local=rig.model.InverseTransformPoint(hips.position);local.x=0;local.z=0;hips.position=rig.model.TransformPoint(local);}
            }
            if(guarding)defense.Apply();
            // Frozen time (a pose evaluated while paused) cannot advance a cross-fade: show the target pose directly.
            float blend=blendDuration<=0 || Time.timeScale<=0?1:Mathf.SmoothStep(0,1,(Time.time-blendStart)/blendDuration);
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

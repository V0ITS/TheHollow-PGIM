using System.Linq;
using TheHollowBelow.Combat;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace TheHollowBelow.Enemies
{
    // Presentation reads the encounter clock; it never advances gameplay or emits animation events.
    [DefaultExecutionOrder(100)]
    [DisallowMultipleComponent]
    public sealed class EnemyVisualAdapter : MonoBehaviour
    {
        public enum Presentation { Skeleton, Leech, Ghost, Knight, Demon }
        public Presentation presentation;
        public Transform pivot;
        public Animator animator;
        public AnimationClip idle, locomotion, hit, death, attackClip;
        public Transform attackBone;
        // Normalized point in attackClip where the blow lands; the windup plays up to it and the strike passes through it,
        // so the authored swing connects exactly when the gameplay hit resolves.
        [Range(.1f, .8f)] public float attackContact = .38f;
        // Optional per-strike clips for bosses (indexed by LastWarden.StrikeIndex); swapped in at each windup.
        public AnimationClip[] strikeClips;
        // Optional variety for regular foes: each fresh hit, death and wind-up picks one of these.
        // attackVariantContacts holds the authored contact fraction of each attack variant.
        public AnimationClip[] hitVariants, deathVariants, attackVariants;
        public float[] attackVariantContacts;
        private int strikeLoaded = -1;
        private EnemyBrain enemy;
        private LastWarden boss;
        private Health health;
        private NavMeshAgent agent;
        private PlayableGraph graph;
        private AnimationMixerPlayable mixer;
        private readonly AnimationClipPlayable[] players = new AnimationClipPlayable[5];
        private readonly float[] weights = new float[5];
        private AnimationClip[] clips;
        private EnemyState previous = (EnemyState)(-1);
        private float stateBegan, stateTotal = 1, hitBegan = -100, clock, attackTime, tilt, lean, bank, lastYaw;
        private Vector3 restPosition, modelPosition;
        private Quaternion restRotation, modelRotation;
        private float locomotionClock;
        private int previousSelected;
        public bool GraphReady => graph.IsValid();
        public string ActiveClip { get; private set; }
        public float AttackSample => attackTime;

        private void Awake()
        {
            enemy = GetComponent<EnemyBrain>(); boss = GetComponent<LastWarden>();
            health = GetComponent<Health>(); agent = GetComponent<NavMeshAgent>();
            restPosition = pivot.localPosition; restRotation = pivot.localRotation;
            modelPosition = animator.transform.localPosition; modelRotation = animator.transform.localRotation;
            // Humanoid (UAL-retargeted) poses come out facing -Z, so these foes walked and struck with their backs to
            // Ethan. Turn the visual model half round about its own centre; the actor root (AI, hit tests) is unchanged.
            if (animator.isHuman && FacesBackward())
            {
                modelRotation = Quaternion.Euler(0, 180, 0) * modelRotation;
                modelPosition = new Vector3(-modelPosition.x, modelPosition.y, -modelPosition.z);
                animator.transform.localPosition = modelPosition; animator.transform.localRotation = modelRotation;
            }
            bodyRenderers = animator.GetComponentsInChildren<Renderer>(true);
        }

        // Performance: the graph is evaluated manually, which ignores Animator culling, so every resident foe of all
        // five regions used to compute a full skinned pose each frame. The pose is now only sampled when the foe is
        // drawn (any camera, shadows included) or close to the camera; the clocks and weights keep running, so the
        // pose is correct again on the first frame it is seen.
        // Measured from the idle pose: hips line left→right crossed with up gives the body's forward in actor space.
        private bool FacesBackward()
        {
            var clip = idle != null ? idle : locomotion; if (clip == null) return false;
            var l = animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg); var r = animator.GetBoneTransform(HumanBodyBones.RightUpperLeg);
            if (l == null || r == null) return false;
            var probe = PlayableGraph.Create("facing probe");
            try
            {
                var p = AnimationClipPlayable.Create(probe, clip); p.SetTime(clip.length * .3f);
                AnimationPlayableOutput.Create(probe, "probe", animator).SetSourcePlayable(p);
                probe.Evaluate(0);
                var right = Vector3.ProjectOnPlane(r.position - l.position, transform.up);
                var forward = transform.InverseTransformDirection(Vector3.Cross(right, transform.up));
                return forward.z < -.3f * forward.magnitude;
            }
            finally { probe.Destroy(); }
        }
        private Renderer[] bodyRenderers;
        private const float AlwaysPoseDistance = 14f;
        private bool PoseNeeded()
        {
            for (int i = 0; i < bodyRenderers.Length; i++) { var r = bodyRenderers[i]; if (r != null && r.isVisible) return true; }
            var view = Camera.main;
            return view == null || (view.transform.position - transform.position).sqrMagnitude < AlwaysPoseDistance * AlwaysPoseDistance;
        }
        private void OnEnable()
        {
            health.OnDamaged += Damaged;
            previous = (EnemyState)(-1); clock = attackTime = tilt = lean = bank = 0; hitBegan = -100; strikeLoaded = -1; lastYaw = transform.eulerAngles.y;
            animator.applyRootMotion = false; animator.fireEvents = false;
            animator.runtimeAnimatorController = null; animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            clips = new[] { idle, locomotion, hit != null ? hit : idle, death, attackClip != null ? attackClip : idle };
            // A missing clip must never break the pose graph: fall back to any authored clip.
            var fallback = clips.FirstOrDefault(c => c != null);
            if (fallback == null) { Debug.LogWarning("EnemyVisualAdapter: no clips on " + name); enabled = false; return; }
            for (int i = 0; i < clips.Length; i++) if (clips[i] == null) { Debug.LogWarning($"EnemyVisualAdapter: clip slot {i} missing on {name}"); clips[i] = fallback; }
            graph = PlayableGraph.Create(name + " EnemyVisual"); graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            mixer = AnimationMixerPlayable.Create(graph, clips.Length);
            for (int i = 0; i < clips.Length; i++)
            {
                players[i] = AnimationClipPlayable.Create(graph, clips[i]);
                players[i].SetApplyFootIK(false); players[i].SetApplyPlayableIK(false); players[i].SetSpeed(0);
                graph.Connect(players[i], 0, mixer, i); weights[i] = i == 0 ? 1 : 0;
                mixer.SetInputWeight(i, weights[i]);
            }
            AnimationPlayableOutput.Create(graph, "Enemy pose only", animator).SetSourcePlayable(mixer);
            graph.Play(); graph.Evaluate(0);
        }
        private void OnDisable()
        {
            health.OnDamaged -= Damaged;
            if (graph.IsValid()) graph.Destroy();
            pivot.localPosition = restPosition; pivot.localRotation = restRotation;
        }
        private void Damaged(int amount)
        {
            if (Time.time - hitBegan > .3f) Swap(2, Pick(hitVariants));
            hitBegan = Time.time;
        }
        private static AnimationClip Pick(AnimationClip[] set) => set != null && set.Length > 0 ? set[Random.Range(0, set.Length)] : null;
        private void Swap(int slot, AnimationClip clip)
        {
            if (clip == null || !graph.IsValid() || clips[slot] == clip) return;
            float w = mixer.GetInputWeight(slot);
            mixer.DisconnectInput(slot); players[slot].Destroy();
            players[slot] = AnimationClipPlayable.Create(graph, clip); players[slot].SetApplyFootIK(false); players[slot].SetApplyPlayableIK(false); players[slot].SetSpeed(0);
            graph.Connect(players[slot], 0, mixer, slot); mixer.SetInputWeight(slot, w); clips[slot] = clip;
        }
        private void PickAttack()
        {
            if (enemy == null || attackVariants == null || attackVariants.Length == 0) return;
            int i = Random.Range(0, attackVariants.Length); if (attackVariants[i] == null) return;
            Swap(4, attackVariants[i]);
            if (attackVariantContacts != null && i < attackVariantContacts.Length) attackContact = attackVariantContacts[i];
        }
        private void LoadStrike()
        {
            if (boss == null || strikeClips == null || strikeClips.Length == 0) return;
            int i = Mathf.Clamp(boss.StrikeIndex, 0, strikeClips.Length - 1);
            if (i == strikeLoaded || strikeClips[i] == null) return;
            strikeLoaded = i; float w = mixer.GetInputWeight(4);
            mixer.DisconnectInput(4); players[4].Destroy();
            players[4] = AnimationClipPlayable.Create(graph, strikeClips[i]); players[4].SetApplyFootIK(false); players[4].SetApplyPlayableIK(false); players[4].SetSpeed(0);
            graph.Connect(players[4], 0, mixer, 4); mixer.SetInputWeight(4, w); clips[4] = strikeClips[i];
        }
        private void LateUpdate()
        {
            if (!graph.IsValid() || Time.deltaTime <= 0) return;
            var state = enemy != null ? enemy.State : boss.State;
            float remaining = enemy != null ? enemy.StateRemaining : boss.StateRemaining;
            if (state != previous)
            {
                stateBegan = Time.time;
                // Full length of the state just entered (the brain set it this frame), so phases map to real time.
                stateTotal = Mathf.Max(.05f, remaining);
                if (state == EnemyState.Windup) { attackTime = 0; LoadStrike(); PickAttack(); }
                if (state == EnemyState.Dead) Swap(3, Pick(deathVariants));
                if (previous == EnemyState.Dead) { clock = 0; hitBegan = -100; tilt = 0; lean = bank = 0; }
                previous = state;
            }
            clock += Time.deltaTime;
            float planarSpeed = agent.enabled ? Vector3.ProjectOnPlane(agent.velocity, Vector3.up).magnitude : 0;
            float nominal = Mathf.Max(.5f, agent.speed);
            // Stride follows real ground speed so feet stop skating; slow drift plays a slow walk.
            locomotionClock += Time.deltaTime * Mathf.Clamp(planarSpeed / nominal, .35f, 1.6f);
            float elapsed = Time.time - stateBegan;
            float phase = Mathf.Clamp01(elapsed / stateTotal);
            // Recovery motion plays over at most ~1 s; once it has settled the foe eases back into idle/locomotion
            // instead of freezing on the last attack frame for the rest of a long recovery.
            float recoveryPhase = Mathf.Clamp01(elapsed / Mathf.Min(stateTotal, 1.1f));
            bool striking = state == EnemyState.Windup || state == EnemyState.Attack || (state == EnemyState.Recovery && recoveryPhase < 1);
            bool pulse = presentation == Presentation.Demon && boss != null && boss.StrikeIndex == 2;
            int selected = state == EnemyState.Dead ? 3 :
                state == EnemyState.Staggered || (!striking && Time.time - hitBegan < .3f) ? 2 :
                striking && attackClip != null && !pulse ? 4 :
                agent.enabled && agent.velocity.sqrMagnitude > .04f && !striking ? 1 : 0;
            // Anticipation rises then holds (ease-out), the swing accelerates through contact (smoothstep),
            // and the follow-through decelerates (ease-out): weighted motion instead of a linear scrub.
            float contact = attackContact, through = contact + (1 - contact) * .45f;
            if (state == EnemyState.Windup) attackTime = contact * (1 - (1 - phase) * (1 - phase));
            else if (state == EnemyState.Attack) attackTime = contact + (through - contact) * Mathf.SmoothStep(0, 1, phase);
            else if (state == EnemyState.Recovery) attackTime = through + (1 - through) * (1 - (1 - recoveryPhase) * (1 - recoveryPhase));
            bool locomotion = selected <= 1 && previousSelected <= 1;
            float blend = 1 - Mathf.Exp(-Time.deltaTime * (locomotion ? 6 : selected == 2 ? 16 : 9));
            previousSelected = selected;
            for (int i = 0; i < clips.Length; i++)
            {
                weights[i] = Mathf.Lerp(weights[i], i == selected ? 1 : 0, blend);
                mixer.SetInputWeight(i, weights[i]);
                float t = i == 3 ? Mathf.Min(elapsed, clips[i].length - .001f) :
                    i == 4 ? attackTime * (clips[i].length - .001f) :
                    i == 2 ? Mathf.Min(Mathf.Max(0, Time.time - hitBegan), clips[i].length - .001f) :
                    i == 1 ? Mathf.Repeat(locomotionClock, clips[i].length) : Mathf.Repeat(clock, clips[i].length);
                players[i].SetTime(t);
            }
            if (PoseNeeded()) graph.Evaluate(0);
            // FBX animation can contain model-root channels; the visual anchor is always in-place.
            animator.transform.localPosition = modelPosition; animator.transform.localRotation = modelRotation;
            ActiveClip = clips[selected].name;
            float targetTilt = 0;
            if (striking && (attackClip == null || pulse))
                targetTilt = state == EnemyState.Windup ? -18 * (1 - (1 - phase) * (1 - phase)) :
                    state == EnemyState.Attack ? Mathf.Lerp(-18, 24, Mathf.SmoothStep(0, 1, phase)) : Mathf.Lerp(24, 0, 1 - (1 - recoveryPhase) * (1 - recoveryPhase));
            if (selected == 2 && hit == null) targetTilt = -12;
            tilt = Mathf.Lerp(tilt, targetTilt, 1 - Mathf.Exp(-Time.deltaTime * 12));
            // Body language while moving: lean into speed, bank into turns (regular foes only; bosses keep their stance).
            float targetLean = 0, targetBank = 0;
            if (enemy != null && state != EnemyState.Dead && !striking)
            {
                float yaw = transform.eulerAngles.y, turn = Mathf.DeltaAngle(lastYaw, yaw) / Time.deltaTime;
                float run = Mathf.Clamp01(planarSpeed / Mathf.Max(.5f, nominal));
                targetLean = 4.5f * run;
                targetBank = Mathf.Clamp(-turn * .035f, -7, 7) * Mathf.Max(.35f, run);
            }
            lastYaw = transform.eulerAngles.y;
            float settle = 1 - Mathf.Exp(-Time.deltaTime * 6);
            lean = Mathf.Lerp(lean, targetLean, settle); bank = Mathf.Lerp(bank, targetBank, settle);
            pivot.localRotation = restRotation * Quaternion.Euler(tilt + lean, 0, bank);
            pivot.localPosition = restPosition + (presentation == Presentation.Ghost && state != EnemyState.Dead ? Vector3.up * (.035f * Mathf.Sin(clock * 2)) : Vector3.zero);
            // Visual anchor only: a restrained single lift during the existing phase pause.
            if(boss!=null&&boss.IsTransitioning&&!health.IsDead)
                pivot.localPosition+=Vector3.up*(.06f*Mathf.Sin(Mathf.PI*Mathf.Clamp01(elapsed/(elapsed+remaining+.0001f))));
            // A single additive owner operates on the freshly evaluated arm pose, never the actor root.
            if (attackBone != null && striking && attackClip == null)
            {
                float angle = state == EnemyState.Windup ? -65 * (1 - (1 - phase) * (1 - phase)) :
                    state == EnemyState.Attack ? Mathf.Lerp(-65, 65, Mathf.SmoothStep(0, 1, phase)) : Mathf.Lerp(65, 0, 1 - (1 - recoveryPhase) * (1 - recoveryPhase));
                bool sweep = boss != null && boss.StrikeIndex == 1;
                attackBone.localRotation *= Quaternion.Euler(sweep ? 0 : angle, sweep ? angle : 0, 0);
            }
        }
    }
}

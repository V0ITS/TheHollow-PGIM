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
        private float stateBegan, hitBegan = -100, clock, attackTime, tilt;
        private Vector3 restPosition, modelPosition;
        private Quaternion restRotation, modelRotation;
        public bool GraphReady => graph.IsValid();
        public string ActiveClip { get; private set; }
        public float AttackSample => attackTime;

        private void Awake()
        {
            enemy = GetComponent<EnemyBrain>(); boss = GetComponent<LastWarden>();
            health = GetComponent<Health>(); agent = GetComponent<NavMeshAgent>();
            restPosition = pivot.localPosition; restRotation = pivot.localRotation;
            modelPosition = animator.transform.localPosition; modelRotation = animator.transform.localRotation;
        }
        private void OnEnable()
        {
            health.OnDamaged += Damaged;
            previous = (EnemyState)(-1); clock = attackTime = tilt = 0; hitBegan = -100;
            animator.applyRootMotion = false; animator.fireEvents = false;
            animator.runtimeAnimatorController = null; animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            clips = new[] { idle, locomotion, hit != null ? hit : idle, death, attackClip != null ? attackClip : idle };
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
        private void Damaged(int amount) { hitBegan = Time.time; }
        private void LateUpdate()
        {
            if (!graph.IsValid() || Time.deltaTime <= 0) return;
            var state = enemy != null ? enemy.State : boss.State;
            float remaining = enemy != null ? enemy.StateRemaining : boss.StateRemaining;
            float windup = enemy != null ? enemy.WindupDuration : boss.CurrentStrike.windup;
            if (state != previous)
            {
                stateBegan = Time.time;
                if (state == EnemyState.Windup) attackTime = 0;
                if (previous == EnemyState.Dead) { clock = 0; hitBegan = -100; tilt = 0; }
                previous = state;
            }
            clock += Time.deltaTime;
            bool striking = state == EnemyState.Windup || state == EnemyState.Attack || state == EnemyState.Recovery;
            bool pulse = presentation == Presentation.Demon && boss != null && boss.StrikeIndex == 2;
            int selected = state == EnemyState.Dead ? 3 :
                state == EnemyState.Staggered || (!striking && Time.time - hitBegan < .3f) ? 2 :
                striking && attackClip != null && !pulse ? 4 :
                agent.enabled && agent.velocity.sqrMagnitude > .04f && !striking ? 1 : 0;
            float elapsed = Time.time - stateBegan;
            if (state == EnemyState.Windup) attackTime = Mathf.Clamp01(1 - remaining / windup) * .4f;
            else if (state == EnemyState.Attack) attackTime = .4f + .25f * Mathf.Clamp01(elapsed / (presentation == Presentation.Leech ? .25f : .12f));
            else if (state == EnemyState.Recovery) attackTime = Mathf.Min(1, .65f + elapsed * .7f);
            float blend = Mathf.Min(1, Time.deltaTime * 12);
            for (int i = 0; i < clips.Length; i++)
            {
                weights[i] = Mathf.Lerp(weights[i], i == selected ? 1 : 0, blend);
                mixer.SetInputWeight(i, weights[i]);
                float t = i == 3 ? Mathf.Min(elapsed, clips[i].length - .001f) :
                    i == 4 ? attackTime * (clips[i].length - .001f) :
                    i == 2 ? Mathf.Min(Mathf.Max(0, Time.time - hitBegan), clips[i].length - .001f) :
                    Mathf.Repeat(clock, clips[i].length);
                players[i].SetTime(t);
            }
            graph.Evaluate(0);
            // FBX animation can contain model-root channels; the visual anchor is always in-place.
            animator.transform.localPosition = modelPosition; animator.transform.localRotation = modelRotation;
            ActiveClip = clips[selected].name;
            float targetTilt = 0;
            if (striking && (attackClip == null || pulse))
                targetTilt = state == EnemyState.Windup ? -18 * Mathf.Clamp01(1 - remaining / windup) :
                    state == EnemyState.Attack ? 24 : Mathf.Lerp(24, 0, Mathf.Clamp01(elapsed * 4));
            if (selected == 2 && hit == null) targetTilt = -12;
            tilt = Mathf.Lerp(tilt, targetTilt, Mathf.Min(1, Time.deltaTime * 20));
            pivot.localRotation = restRotation * Quaternion.Euler(tilt, 0, 0);
            pivot.localPosition = restPosition + (presentation == Presentation.Ghost && state != EnemyState.Dead ? Vector3.up * (.035f * Mathf.Sin(clock * 2)) : Vector3.zero);
            // Visual anchor only: a restrained single lift during the existing phase pause.
            if(boss!=null&&boss.IsTransitioning&&!health.IsDead)
                pivot.localPosition+=Vector3.up*(.06f*Mathf.Sin(Mathf.PI*Mathf.Clamp01(elapsed/(elapsed+remaining+.0001f))));
            // A single additive owner operates on the freshly evaluated arm pose, never the actor root.
            if (attackBone != null && striking && attackClip == null)
            {
                float angle = state == EnemyState.Windup ? -65 * Mathf.Clamp01(1 - remaining / windup) :
                    state == EnemyState.Attack ? 65 : Mathf.Lerp(65, 0, Mathf.Clamp01(elapsed * 4));
                bool sweep = boss != null && boss.StrikeIndex == 1;
                attackBone.localRotation *= Quaternion.Euler(sweep ? 0 : angle, sweep ? angle : 0, 0);
            }
        }
    }
}

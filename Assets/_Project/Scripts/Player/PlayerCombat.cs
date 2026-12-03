using System;
using System.Collections.Generic;
using TheHollowBelow.Combat;
using UnityEngine;

namespace TheHollowBelow.Player
{
    public enum CombatState { Normal, Attacking, Dodging, Dead, Parrying }

    [DefaultExecutionOrder(-100)]
    [RequireComponent(typeof(PlayerController), typeof(PlayerStats), typeof(PlayerInputHandler))]
    public sealed class PlayerCombat : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float basicRange = 2.3f;
        [SerializeField, Range(1, 360)] private float basicArc = 85;
        [SerializeField, Min(0)] private float basicCooldown = 0.5f;
        [SerializeField, Min(0.1f)] private float specialRange = 3f;
        [SerializeField, Range(1, 360)] private float specialArc = 160;
        [SerializeField, Min(0)] private float specialCooldown = 4;
        [SerializeField, Min(0)] private float specialMultiplier = 1.8f;
        [SerializeField, Min(0.01f)] private float attackDuration = 0.25f;
        [SerializeField, Min(0)] private float dodgeDistance = 3;
        [SerializeField, Min(0.01f)] private float dodgeDuration = 0.25f;
        [SerializeField, Min(0)] private float dodgeCooldown = 1.2f;
        [SerializeField, Min(0)] private float invulnerabilityDuration = 0.2f;
        [SerializeField] private LayerMask hitMask = ~0;
        [SerializeField] private LayerMask obstacleMask = ~0;
        private PlayerController movement;
        private PlayerInputHandler input;
        private PlayerStats stats;
        private Health health;
        private float basicReady, specialReady, dodgeReady, actionEnds;
        private RPG.PlayerRpg rpg;
        private WeaponStrike strike;
        private float strikeStart, activeEnds;
        private bool scheduled, impacted;
        private bool resolvingStrike;
        private RPG.ItemDefinition strikeWeapon;
        private int strikePower, generation;
        private WeaponStyleDefinition comboStyle;
        private RPG.ItemDefinition comboWeapon;
        private StaggerSystem stagger;
        private bool comboChain, queuedBasic;
        private float nextComboAt, comboExpires;
        private int comboIndex=-1, basicInputFrame=-1;
        public int ComboStepIndex => comboIndex;
        public bool ComboBuffered => queuedBasic;
        public bool ComboCanContinue => comboChain && Time.time<=comboExpires;
        public bool IsComboStrike => comboIndex>=0 && !HeavyAttack && !EchoAttack;
        public WeaponComboStep ComboStep => comboStyle!=null && comboIndex>=0 ? comboStyle.combo[comboIndex] : default;
        public float StrikeElapsed => Mathf.Max(0,Time.time-strikeStart);
        public WeaponStrike CurrentStrike => strike;
        public int AttackSequence { get; private set; }
        public bool CounterSlash { get; private set; }
        public event Action OnComboStepStarted;
        public WeaponStyleDefinition StyleDefinition => rpg != null && rpg.EquippedWeapon != null ? rpg.EquippedWeapon.WeaponStyle : null;
        public WeaponStyle Style => StyleDefinition != null ? StyleDefinition.presentation : WeaponStyle.Sword;
        public string HeavyName => StyleDefinition != null ? StyleDefinition.heavyName : "Wide Slash";
        public bool HeavyAttack { get; private set; }
        public bool EchoAttack { get; private set; }
        public bool IsWindingUp => scheduled && !impacted;
        public float WindupProgress => strike.windup > 0 ? Mathf.Clamp01((Time.time-strikeStart)/strike.windup) : 1;
        private int suppressedFrame = -1;
        public void SuppressActionsThisFrame() { suppressedFrame = Time.frameCount; InvalidateCombo(); GetComponent<ParrySystem>()?.InterruptDefense(); }
        public bool ActionsSuppressedThisFrame => suppressedFrame == Time.frameCount;
        private readonly HashSet<Health> hitTargets = new HashSet<Health>();
        public CombatState State { get; private set; }
        public float SpecialRemaining => Mathf.Max(0, specialReady - Time.time);
        public float DodgeRemaining => Mathf.Max(0, dodgeReady - Time.time);
        public float ActionRemaining => Mathf.Max(0, actionEnds - Time.time);
        public float AttackDuration => IsComboStrike || (!EchoAttack && Style != WeaponStyle.Sword) ? Mathf.Max(.01f,strike.active+strike.recovery) : attackDuration;
        public event Action<bool, float, float> OnAttackStarted;
        public event Action OnDodgeStarted;
        public event Action OnCombatReset;
        // Cosmetic notification only, emitted after a successful authoritative damage application.
        public event Action<Vector3> OnHitConfirmed;

        public bool TryBeginParry()
        {
            if (!CanAct && ParryRecoveryDelay != 0) return false;
            // Invalidate all future sweep/continuation work, never refund committed cooldowns.
            CancelStrike(); actionEnds = 0;
            State = CombatState.Parrying; movement.SetMovementLocked(true); return true;
        }
        // Shared authoritative phase query, not a second action state machine. Infinity means non-bufferable.
        internal int StrikeGeneration => generation;
        internal float ParryRecoveryDelay => ActionAllowed && input.isActiveAndEnabled && State == CombatState.Attacking &&
            !EchoAttack && !resolvingStrike && strikeWeapon == (rpg != null ? rpg.EquippedWeapon : null) &&
            (impacted || (scheduled && Time.time < activeEnds)) ? Mathf.Max(0, activeEnds - Time.time) : float.PositiveInfinity;
        public void EndParry()
        {
            if (State != CombatState.Parrying) return;
            State = health.IsDead ? CombatState.Dead : CombatState.Normal;
            movement.SetMovementLocked(health.IsDead);
        }

        private void Awake()
        {
            rpg = GetComponent<RPG.PlayerRpg>();
            movement = GetComponent<PlayerController>(); input = GetComponent<PlayerInputHandler>();
            stats = GetComponent<PlayerStats>(); health = GetComponent<Health>();
            stagger=GetComponent<StaggerSystem>();
        }
        private void OnEnable()
        {
            stagger=GetComponent<StaggerSystem>();
            health.OnDied += Die;
            ResetCombat();
        }
        private void OnDisable()
        {
            GetComponent<ParrySystem>()?.InterruptDefense();
            CancelStrike();
            health.OnDied -= Die;
            movement.ResetMotion(); health.ClearInvulnerability();
            movement.SetMovementLocked(health.IsDead);
        }
        private void Update()
        {
            if (Time.timeScale <= 0) { InvalidateCombo(); return; }
            if (health.IsDead) return;
            if(State==CombatState.Attacking && !movement.isActiveAndEnabled){ResetCombat();return;}
            if(stagger!=null && stagger.IsStaggered)
            {
                if(State==CombatState.Attacking){CancelStrike();actionEnds=0;State=CombatState.Normal;movement.SetMovementLocked(false);OnCombatReset?.Invoke();}
                return;
            }
            if(comboIndex>=0 && (comboWeapon!=(rpg!=null?rpg.EquippedWeapon:null) || comboStyle!=StyleDefinition))InvalidateCombo();
            if(ActionsSuppressedThisFrame || !input.isActiveAndEnabled)InvalidateCombo();
            if(comboChain && Time.time>comboExpires)InvalidateCombo();
            if (scheduled)
            {
                if (!movement.isActiveAndEnabled || State != CombatState.Attacking) { ResetCombat(); return; }
                if (Time.time >= strikeStart + strike.windup && (!impacted || Time.time < activeEnds))
                {
                    bool first = !impacted; impacted = true;
                    int token = generation;
                    DamageSweep(strike.range, strike.arc, strike.multiplier, strikePower, token);
                    if (token != generation || health.IsDead || !isActiveAndEnabled) return;
                    if (first) OnAttackStarted?.Invoke(HeavyAttack, strike.range, strike.arc);
                }
                if (Time.time >= activeEnds) scheduled = false;
            }
            // Consume at most once, before releasing the action lock. No idle gameplay frame between queued steps.
            if(queuedBasic && comboChain && Time.time>=nextComboAt && !ActionsSuppressedThisFrame)
            {
                StartCombo(comboIndex+1);return;
            }
            if ((State == CombatState.Attacking && Time.time >= actionEnds && !queuedBasic) ||
                (State == CombatState.Dodging && !movement.IsDodging))
            {
                State = CombatState.Normal; movement.SetMovementLocked(false);
                if(!comboChain)comboIndex=-1;
            }
            if (input.Pressed("Gameplay/Dodge")) TryDodge();
            else if (input.Pressed("Gameplay/SpecialAttack")) TryAttack(true);
            else if (input.Pressed("Gameplay/BasicAttack")) TryAttack(false);
        }
        private bool ActionAllowed => isActiveAndEnabled && movement.isActiveAndEnabled &&
            Time.timeScale > 0 && suppressedFrame != Time.frameCount && !health.IsDead && (stagger==null || !stagger.IsStaggered);
        private bool CanAct => ActionAllowed && State == CombatState.Normal;
        internal bool DefenseAllowed => ActionAllowed && input.isActiveAndEnabled;

        public bool TryAttack(bool special)
        {
            if(!special && (State==CombatState.Attacking || (State==CombatState.Normal && ComboCanContinue && Time.time<nextComboAt)))
            {
                if(!isActiveAndEnabled || !movement.isActiveAndEnabled || !input.isActiveAndEnabled || Time.timeScale<=0 || health.IsDead || ActionsSuppressedThisFrame ||
                    !ComboCanContinue || queuedBasic || ComboStep.finisher || basicInputFrame==Time.frameCount ||
                    StrikeElapsed<ComboStep.bufferOpen || Time.time>comboExpires || (stagger!=null && stagger.IsStaggered))return false;
                queuedBasic=true;basicInputFrame=Time.frameCount;State=CombatState.Attacking;movement.SetMovementLocked(true);return true;
            }
            if (!CanAct || Time.time < (special ? specialReady : basicReady)) return false;
            if(!special && StyleDefinition!=null && StyleDefinition.combo!=null && StyleDefinition.combo.Length==3)
            {
                if(basicInputFrame==Time.frameCount)return false;
                bool next=ComboCanContinue && comboStyle==StyleDefinition && comboWeapon==(rpg!=null?rpg.EquippedWeapon:null) && !ComboStep.finisher;
                basicInputFrame=Time.frameCount;StartCombo(next?comboIndex+1:0);return true;
            }
            InvalidateCombo();comboIndex=-1;
            GetComponent<ParrySystem>()?.DiscardCounterOpportunity();
            if (StyleDefinition != null && Style != WeaponStyle.Sword)
            {
                strike = special ? StyleDefinition.heavy : StyleDefinition.basic;
                if (special) specialReady = Time.time + strike.cooldown; else basicReady = Time.time + strike.cooldown;
                HeavyAttack = special; EchoAttack = false; strikeStart = Time.time;
                AttackSequence++;CounterSlash=false;
                strikeWeapon = rpg != null ? rpg.EquippedWeapon : null;
                activeEnds = strikeStart + strike.windup + strike.active;
                actionEnds = strikeStart + strike.Duration; strikePower = stats.Attack;
                State = CombatState.Attacking; movement.SetMovementLocked(true);
                hitTargets.Clear(); generation++; impacted = false; scheduled = true;
                return true;
            }
            HeavyAttack = special; EchoAttack = false;
            if (special) specialReady = Time.time + specialCooldown; else basicReady = Time.time + basicCooldown;
            ExecuteAttack(special ? specialRange : basicRange, special ? specialArc : basicArc, special ? specialMultiplier : 1, special);
            return true;
        }
        // Resource is committed only after shared action validation, before damage callbacks.
        internal bool TryEchoAttack(float range, float arc, float multiplier, Action commit)
        {
            if (!CanAct) return false;
            InvalidateCombo();comboIndex=-1;
            GetComponent<ParrySystem>()?.DiscardCounterOpportunity();
            HeavyAttack = true; EchoAttack = true;
            commit(); ExecuteAttack(range, arc, multiplier, true); return true;
        }
        private void ExecuteAttack(float range, float arc, float multiplier, bool special)
        {
            AttackSequence++;CounterSlash=false;
            strikeStart = activeEnds = Time.time; scheduled = impacted = false;
            strikeWeapon = rpg != null ? rpg.EquippedWeapon : null;
            State = CombatState.Attacking; movement.SetMovementLocked(true);
            actionEnds = Time.time + attackDuration;
            hitTargets.Clear();
            int token = ++generation;
            DamageSweep(range, arc, multiplier, stats.Attack, token);
            if (token == generation) impacted = true;
            if (token == generation && !health.IsDead && isActiveAndEnabled) OnAttackStarted?.Invoke(special, range, arc);
        }
        private void DamageSweep(float range, float arc, float multiplier, int power, int token)
        {
            // Damage callbacks may re-enter action APIs. A synchronous sweep is still active work.
            resolvingStrike = true;
            try
            {
            Vector3 origin = transform.position + Vector3.up * 0.9f;
            // Allocating overlap is intentional: no silently truncated target buffer in crowded encounters.
            foreach (var collider in Physics.OverlapSphere(origin, range, hitMask, QueryTriggerInteraction.Ignore))
            {
                if (token != generation || health.IsDead || !isActiveAndEnabled) break;
                var target = collider.GetComponentInParent<Health>();
                if (target == null || target == health || target.IsDead || hitTargets.Contains(target)) continue;
                Vector3 point = collider.ClosestPoint(origin);
                Vector3 delta = point - origin;
                Vector3 planar = Vector3.ProjectOnPlane(delta, Vector3.up);
                if (Mathf.Abs(delta.y) > 1.2f || (planar.sqrMagnitude > 0.001f && Vector3.Angle(transform.forward, planar) > arc * 0.5f)) continue;
                bool blocked = false;
                foreach (var hit in Physics.RaycastAll(origin, delta.normalized, delta.magnitude, obstacleMask, QueryTriggerInteraction.Ignore))
                {
                    if (hit.collider.GetComponentInParent<Health>() != null) continue;
                    blocked = true; break;
                }
                if (blocked) continue;
                hitTargets.Add(target);
                int applied = target.TakeDamage(DamageCalculator.Calculate(power, target.Defense, multiplier));
                if (applied > 0 && token == generation && !health.IsDead && isActiveAndEnabled) OnHitConfirmed?.Invoke(point);
            }
            }
            finally { resolvingStrike = false; }
        }
        // Discard continuation without refunding cooldown or bypassing the current strike's recovery.
        public void InvalidateCombo()
        { comboChain=queuedBasic=false;if(State!=CombatState.Attacking)comboIndex=-1; }
        private void StartCombo(int index)
        {
            comboStyle=StyleDefinition;comboWeapon=rpg!=null?rpg.EquippedWeapon:null;comboIndex=index;
            strikeWeapon=comboWeapon;
            var step=ComboStep;strike=step.strike;
            // Sword opening remains governed by the original serialized baseline, including scene overrides.
            if(index==0 && Style==WeaponStyle.Sword)strike=new WeaponStrike{multiplier=1,windup=0,active=0,recovery=attackDuration,cooldown=basicCooldown,range=basicRange,arc=basicArc};
            HeavyAttack=EchoAttack=false;strikeStart=Time.time;activeEnds=strikeStart+strike.windup+strike.active;
            actionEnds=strikeStart+strike.Duration;basicReady=strikeStart+strike.cooldown;
            nextComboAt=Mathf.Max(actionEnds,basicReady);comboExpires=nextComboAt+step.followupWindow;
            comboChain=!step.finisher && index<2;queuedBasic=false;strikePower=stats.Attack;
            State=CombatState.Attacking;movement.SetMovementLocked(true);hitTargets.Clear();generation++;
            impacted=false;scheduled=true;AttackSequence++;basicInputFrame=Time.frameCount;
            CounterSlash=index==0 && GetComponent<ParrySystem>()!=null && GetComponent<ParrySystem>().ConsumeCounterOpportunity();
            OnComboStepStarted?.Invoke();
            if(strike.windup<=0)
            {
                int token=generation;impacted=true;DamageSweep(strike.range,strike.arc,strike.multiplier,strikePower,token);
                if(token==generation && !health.IsDead && isActiveAndEnabled)OnAttackStarted?.Invoke(false,strike.range,strike.arc);
                if(strike.active<=0)scheduled=false;
            }
        }
        private void CancelStrike() { scheduled = impacted = false; generation++; hitTargets.Clear();comboChain=queuedBasic=false;comboIndex=-1;CounterSlash=false; }

        public bool TryDodge()
        {
            if (!CanAct || Time.time < dodgeReady) return false;
            CounterSlash=false;GetComponent<ParrySystem>()?.DiscardCounterOpportunity();
            InvalidateCombo();
            Vector3 direction = movement.MovementDirection;
            if (direction.sqrMagnitude < 0.001f) direction = movement.FacingDirection;
            State = CombatState.Dodging; movement.SetMovementLocked(true);
            movement.BeginDodge(direction, dodgeDistance, dodgeDuration);
            dodgeReady = Time.time + dodgeCooldown;
            health.GrantInvulnerability(Mathf.Min(invulnerabilityDuration, dodgeDuration));
            OnDodgeStarted?.Invoke();
            return true;
        }
        private void Die()
        {
            CancelStrike();
            movement.ResetMotion(); movement.SetMovementLocked(true); State = CombatState.Dead;
        }
        public void ResetCombat()
        {
            CancelStrike();
            basicInputFrame=-1;
            basicReady = specialReady = dodgeReady = actionEnds = 0;
            movement.ResetMotion(); health.ClearInvulnerability();
            State = health.IsDead ? CombatState.Dead : CombatState.Normal;
            movement.SetMovementLocked(health.IsDead);
            OnCombatReset?.Invoke();
        }
    }
}

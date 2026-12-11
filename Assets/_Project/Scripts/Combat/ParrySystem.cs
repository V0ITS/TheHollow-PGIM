using System;
using TheHollowBelow.Player;
using UnityEngine;

namespace TheHollowBelow.Combat
{
    [DefaultExecutionOrder(-110)]
    [RequireComponent(typeof(PlayerCombat))]
    public sealed class ParrySystem : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float activeWindow = 0.2f;
        [SerializeField, Min(0)] private float cooldown = 1;
        [SerializeField, Min(0)] private float recovery = 0.25f;
        [SerializeField, Range(1, 360)] private float arc = 120;
        [SerializeField, Min(0)] private float staggerDuration = 1;
        private PlayerCombat combat;
        private PlayerInputHandler input;
        private Health health;
        private float activeUntil, recoverUntil, ready;
        private bool pending;
        private const float InputBufferSeconds = .2f;
        private bool buffered;
        private float bufferUntil;
        private int bufferGeneration;
        private bool holding, requireRelease;
        private float counterUntil, lastWhiff = -10f;
        private TheHollowBelow.RPG.PlayerRpg rpg;
        private TheHollowBelow.RPG.ItemDefinition defenseWeapon;
        public bool IsGuarding => isActiveAndEnabled && holding && !requireRelease && combat.DefenseAllowed &&
            combat.State==CombatState.Parrying && input.Held("Gameplay/Parry");
        public bool IsRecovering => combat.State==CombatState.Parrying && Time.time<recoverUntil;
        public event Action OnGuarded;
        public bool IsActive => isActiveAndEnabled && combat.DefenseAllowed && !requireRelease &&
            combat.State == CombatState.Parrying && pending && Time.time < activeUntil;
        public float CooldownRemaining => Mathf.Max(0, ready - Time.time);
        public event Action OnStarted;
        public event Action OnSucceeded;
        public event Action OnFailed;
        internal void DiscardBufferedInput() => buffered = false;
        private void Awake()
        {
            combat = GetComponent<PlayerCombat>(); input = GetComponent<PlayerInputHandler>(); health = GetComponent<Health>();
            rpg=GetComponent<TheHollowBelow.RPG.PlayerRpg>();
            // Forgiving deflect: a longer active window, wider arc and shorter cooldown than the old serialized values,
            // so a slightly early press still catches the blow and a missed one can be retried quickly.
            activeWindow = Mathf.Max(activeWindow, .34f); arc = Mathf.Max(arc, 170f);
            cooldown = Mathf.Min(cooldown, .5f); recovery = Mathf.Min(recovery, .2f);
        }
        private void OnEnable() { combat.OnCombatReset += ResetParry; health.OnDied += Cancel; }
        private void OnDisable() { combat.OnCombatReset -= ResetParry; health.OnDied -= Cancel; InterruptDefense(); }
        private void Update()
        {
            if (!combat.DefenseAllowed || defenseWeapon!=(rpg!=null?rpg.EquippedWeapon:null) && (combat.State==CombatState.Parrying || counterUntil>0))
            { InterruptDefense();return; }
            bool held=input.Held("Gameplay/Parry");
            if(!held) { holding=false;requireRelease=false; }
            if (pending && Time.time >= activeUntil) { pending = false; lastWhiff = Time.time; OnFailed?.Invoke(); }
            if (combat.State == CombatState.Parrying && Time.time >= recoverUntil && !IsGuarding) combat.EndParry();
            if(requireRelease)return;
            if(input.Pressed("Gameplay/Parry") && holding && Time.time>=recoverUntil && Time.time>=ready)
            { holding=false;combat.EndParry(); }
            if (buffered)
            {
                if (Time.time > bufferUntil || bufferGeneration != combat.StrikeGeneration ||
                    float.IsPositiveInfinity(combat.ParryRecoveryDelay) || Time.time < ready) buffered = false;
                else if (combat.ParryRecoveryDelay == 0) { buffered = false; TryParry(); }
            }
            if (input.Pressed("Gameplay/Parry") && !TryParry() && !buffered && Time.time >= ready &&
                combat.ParryRecoveryDelay > 0 && combat.ParryRecoveryDelay <= InputBufferSeconds)
            { buffered = true; bufferUntil = Time.time + InputBufferSeconds; bufferGeneration = combat.StrikeGeneration; }
        }
        public bool TryParry()
        {
            if (!isActiveAndEnabled || !combat.DefenseAllowed || requireRelease || Time.time < ready || !combat.TryBeginParry()) return false;
            counterUntil=0;
            buffered = false;
            // Timing over mashing (as in deflect-focused action games): a press right after a whiffed deflect gets a shorter window.
            float window = Time.time - lastWhiff < .45f ? Mathf.Max(.16f, activeWindow * .55f) : activeWindow;
            activeUntil = Time.time + window; recoverUntil = activeUntil + recovery;
            holding=input.Held("Gameplay/Parry");defenseWeapon=rpg!=null?rpg.EquippedWeapon:null;
            ready = Time.time + cooldown; pending = true; OnStarted?.Invoke(); return true;
        }
        public bool TryIntercept(IncomingHit hit)
        {
            if (!IsActive || !hit.Parryable || hit.Owner == null) return false;
            Vector3 direction = Vector3.ProjectOnPlane(hit.Owner.transform.position - transform.position, Vector3.up);
            if (Vector3.Angle(transform.forward, direction) > arc * 0.5f) return false;
            if (!IncomingHitResolver.HasLineOfSight(transform.position + Vector3.up * 0.9f,
                hit.Owner.transform.position + Vector3.up * 0.9f, health, hit.Owner)) return false;
            pending = false; activeUntil = 0; recoverUntil = Time.time + recovery;
            ready=recoverUntil;counterUntil=recoverUntil+.65f;
            hit.Owner.GetComponent<StaggerSystem>()?.Apply(staggerDuration);
            hit.Owner.GetComponent<PostureSystem>()?.AddDeflect(hit.AttackPower);
            TheHollowBelow.Stage.ResolveLedger.Parries++;
            OnSucceeded?.Invoke(); return true;
        }
        public bool TryGuard(IncomingHit hit)
        {
            if(!IsGuarding || !hit.Parryable || hit.Owner==null)return false;
            var direction=Vector3.ProjectOnPlane(hit.Owner.transform.position-transform.position,Vector3.up);
            if(Vector3.Angle(transform.forward,direction)>arc*.5f)return false;
            OnGuarded?.Invoke();return true;
        }
        internal bool ConsumeCounterOpportunity()
        { bool valid=counterUntil>0&&Time.time<=counterUntil;counterUntil=0;return valid; }
        internal void DiscardCounterOpportunity()=>counterUntil=0;
        public void InterruptDefense(){Cancel();requireRelease=input!=null&&input.Held("Gameplay/Parry");}
        private void Cancel() { buffered = pending = holding = false;counterUntil=0; activeUntil = recoverUntil = 0; combat.EndParry(); }
        public void ResetParry() { InterruptDefense(); ready = 0; }
    }
}

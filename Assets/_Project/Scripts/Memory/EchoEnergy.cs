using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using TheHollowBelow.Stage;
using UnityEngine;

namespace TheHollowBelow.Memory
{
    [RequireComponent(typeof(PlayerMemory), typeof(ParrySystem))]
    public sealed class EchoEnergy : MonoBehaviour
    {
        public const string CounterAbility = "ability.echo-counter";
        [SerializeField] private MonoBehaviour stage;
        private IStageStatus Stage => stage as IStageStatus;
        [SerializeField, Min(1)] private int maximum = 100;
        [SerializeField, Min(0)] private int parryReward = 25;
        [SerializeField, Min(1)] private int counterCost = 50;
        [SerializeField, Min(0)] private float counterCooldown = 4;
        [SerializeField, Min(.1f)] private float counterRange = 2.3f;
        [SerializeField, Range(1, 360)] private float counterArc = 70;
        [SerializeField, Min(0)] private float counterMultiplier = 2;
        private PlayerMemory memory;
        private PlayerCombat combat;
        private ParrySystem parry;
        private PlayerInputHandler input;
        private Health health;
        private float ready;
        public int Current { get; private set; }
        public void BindWorld()
        { if(isActiveAndEnabled && Stage != null)Stage.OnRestarting -= ResetEnergy; stage = null; }
        public int Maximum => Mathf.Max(1, maximum);
        public int CounterCost => Mathf.Max(1, counterCost);
        public bool CounterUnlocked => memory.HasAbility(CounterAbility);
        public float CooldownRemaining => Mathf.Max(0, ready - Time.time);
        private void Awake()
        {
            memory = GetComponent<PlayerMemory>(); combat = GetComponent<PlayerCombat>(); parry = GetComponent<ParrySystem>();
            input = GetComponent<PlayerInputHandler>(); health = GetComponent<Health>();
        }
        private void OnEnable()
        {
            parry.OnSucceeded += Reward; health.OnDied += ResetEnergy;
            if (Stage != null) Stage.OnRestarting += ResetEnergy;
        }
        private void OnDisable()
        {
            parry.OnSucceeded -= Reward; health.OnDied -= ResetEnergy;
            if (Stage != null) Stage.OnRestarting -= ResetEnergy;
        }
        private void Update() { if (input.Pressed("Gameplay/EchoCounter")) TryCounter(); }
        private void Reward()
        {
            if (!health.IsDead && Time.timeScale > 0) Current = (int)System.Math.Min(Maximum, (long)Current + Mathf.Max(0, parryReward));
        }
        public bool TryCounter()
        {
            if (!isActiveAndEnabled || !CounterUnlocked || Current < CounterCost || Time.time < ready) return false;
            return combat.TryEchoAttack(counterRange, counterArc, counterMultiplier, () =>
            { Current -= CounterCost; ready = Time.time + Mathf.Max(0, counterCooldown); });
        }
        public void ResetEnergy() { Current = 0; ready = 0; }
        public bool TrySpend(int amount) { if (!isActiveAndEnabled || health.IsDead || amount <= 0 || Current < amount) return false; Current -= amount; return true; }
        public void Gain(int amount) { if (!health.IsDead && amount > 0) Current = (int)System.Math.Min(Maximum, (long)Current + amount); }
        public void RestoreWorldState(int amount, float cooldown)
        { Current = Mathf.Clamp(amount, 0, Maximum); ready = Time.time + Mathf.Max(0, cooldown); }
    }
}

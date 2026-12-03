using TheHollowBelow.Combat;
using UnityEngine;

namespace TheHollowBelow.Player
{
    [RequireComponent(typeof(Health))]
    public sealed class PlayerStats : MonoBehaviour
    {
        [SerializeField, Min(1)] private int level = 1;
        [SerializeField, Min(0)] private int attack = 10;
        public Health Health => GetComponent<Health>();
        public int Level { get => level; set => level = Mathf.Max(1, value); }
        public int Attack { get => attack; set => attack = Mathf.Max(0, value); }
        public int MaxHP { get => Health.MaxHP; set => Health.SetMaxHP(value); }
        public int Defense { get => Health.Defense; set => Health.Defense = value; }
    }
}

using UnityEngine;

namespace TheHollowBelow.RPG
{
    public enum ItemKind { Weapon, Consumable }

    [CreateAssetMenu(menuName = "The Hollow Below/Item Definition")]
    public sealed class ItemDefinition : ScriptableObject
    {
        [SerializeField] private string stableId;
        [SerializeField] private string displayName;
        [SerializeField, TextArea] private string description;
        [SerializeField] private ItemKind kind;
        [SerializeField, Min(1)] private int maxStack = 1;
        [SerializeField, Min(0)] private int attackBonus;
        [SerializeField, Min(0)] private int healing;
        [SerializeField] private Combat.WeaponStyleDefinition weaponStyle;
        public Combat.WeaponStyleDefinition WeaponStyle => weaponStyle;
        public string Id => stableId;
        public string DisplayName => displayName;
        public string Description => description;
        public ItemKind Kind => kind;
        public int MaxStack => kind == ItemKind.Weapon ? 1 : Mathf.Max(1, maxStack);
        public int AttackBonus => Mathf.Max(0, attackBonus);
        public int Healing => Mathf.Max(0, healing);
    }
}

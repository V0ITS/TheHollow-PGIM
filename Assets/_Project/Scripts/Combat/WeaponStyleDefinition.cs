using UnityEngine;

namespace TheHollowBelow.Combat
{
    public enum WeaponStyle { Sword, Greatsword, BattleAxe }
    public enum ComboAnimation { ForwardSlash, ReverseSlash, SwordFinisher, HeavySlash, CrossSlash, OverheadSlam, DiagonalChop, ReverseChop, SweepingFinisher }
    [System.Serializable]
    public struct WeaponComboStep
    {
        public string name;
        public WeaponStrike strike;
        public float bufferOpen, followupWindow, blendDuration;
        public ComboAnimation animation;
        public bool finisher;
        // No voluntary action cancels: full recovery/cooldown precede a follow-up.
    }
    [System.Serializable]
    public struct WeaponStrike
    {
        public float multiplier, windup, active, recovery, cooldown, range, arc;
        public float Duration => windup + active + recovery;
    }
    [CreateAssetMenu(menuName = "The Hollow Below/Weapon Style")]
    public sealed class WeaponStyleDefinition : ScriptableObject
    {
        public WeaponStyle presentation;
        public string heavyName;
        public WeaponStrike basic, heavy;
        public WeaponComboStep[] combo;
        public Vector3 bladeScale = Vector3.one;
        // All authored styles lock movement/facing. Counter uses existing timing/range/damage,
        // with this style's presentation only. No secondary damage authority.
    }
}

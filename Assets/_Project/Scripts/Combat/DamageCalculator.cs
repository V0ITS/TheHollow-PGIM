using UnityEngine;

namespace TheHollowBelow.Combat
{
    public static class DamageCalculator
    {
        // Round the final result to nearest integer, with .5 rounded upward.
        public static int Calculate(int attackPower, int defense, float multiplier = 1f) =>
            Mathf.Max(1, Mathf.FloorToInt(Mathf.Max(0, attackPower) * Mathf.Max(0, multiplier) - Mathf.Max(0, defense) + 0.5f));
    }
}

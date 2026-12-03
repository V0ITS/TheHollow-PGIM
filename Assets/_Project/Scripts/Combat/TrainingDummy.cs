using UnityEngine;

namespace TheHollowBelow.Combat
{
    [RequireComponent(typeof(Health))]
    public sealed class TrainingDummy : MonoBehaviour
    {
        public Health Health => GetComponent<Health>();
        public void ResetDummy() => Health.ResetHealth();
    }
}

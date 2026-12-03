using UnityEngine;
using UnityEngine.AI;

namespace TheHollowBelow.AI
{
    [DefaultExecutionOrder(-300)]
    public sealed class EncounterNavigation : MonoBehaviour
    {
        [SerializeField] private NavMeshData data;
        private NavMeshDataInstance instance;
        [SerializeField] private bool transformed;
        public bool Registered => instance.valid;
        public void ConfigureWorld(NavMeshData navigation) { data = navigation; transformed = true; }
        private void OnEnable()
        {
            if(data != null && !instance.valid)instance = transformed
                ? NavMesh.AddNavMeshData(data, transform.position, transform.rotation) : NavMesh.AddNavMeshData(data);
        }
        private void OnDisable() { if (instance.valid) instance.Remove(); }
    }
}

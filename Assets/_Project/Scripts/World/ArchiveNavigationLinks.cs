using UnityEngine;
using UnityEngine.AI;

namespace TheHollowBelow.World
{
    public sealed class ArchiveNavigationLinks : MonoBehaviour
    {
        private NavMeshLinkInstance first,second;
        private void OnEnable()
        {
            first=Link(new Vector3(12,-4,164),new Vector3(12,-4.18f,168));
            second=Link(new Vector3(12,-5.82f,186),new Vector3(12,-6,190));
        }
        private static NavMeshLinkInstance Link(Vector3 start,Vector3 end)=>NavMesh.AddLink(new NavMeshLinkData{startPosition=start,endPosition=end,width=3,bidirectional=true,costModifier=-1,agentTypeID=NavMesh.GetSettingsByIndex(0).agentTypeID});
        private void OnDisable(){if(first.valid)first.Remove();if(second.valid)second.Remove();}
    }
}

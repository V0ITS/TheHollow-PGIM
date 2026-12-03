using UnityEngine;
using UnityEngine.AI;

namespace TheHollowBelow.World
{
    public sealed class ConnectionNavigationLinks : MonoBehaviour
    {
        private NavMeshLinkInstance first,second;
        private void OnEnable()
        {
            first=NavMesh.AddLink(new NavMeshLinkData{startPosition=new Vector3(0,0,60),endPosition=new Vector3(0,-.4f,64),width=3,bidirectional=true,costModifier=-1,agentTypeID=NavMesh.GetSettingsByIndex(0).agentTypeID});
            second=NavMesh.AddLink(new NavMeshLinkData{startPosition=new Vector3(0,-3.6f,80),endPosition=new Vector3(0,-4,84),width=3,bidirectional=true,costModifier=-1,agentTypeID=NavMesh.GetSettingsByIndex(0).agentTypeID});
        }
        private void OnDisable(){if(first.valid)first.Remove();if(second.valid)second.Remove();}
    }
}

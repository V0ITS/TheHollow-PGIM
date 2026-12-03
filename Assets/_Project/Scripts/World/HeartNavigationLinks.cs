using UnityEngine;
using UnityEngine.AI;

namespace TheHollowBelow.World
{
    public sealed class HeartNavigationLinks : MonoBehaviour
    {
        public Vector3 sanctumStart,passageStart,passageEnd,heartEnd;
        private NavMeshLinkInstance first,second;
        public int RegisteredCount=>(NavMesh.IsLinkValid(first)?1:0)+(NavMesh.IsLinkValid(second)?1:0);
        private void OnEnable(){first=Link(sanctumStart,passageStart);second=Link(passageEnd,heartEnd);}
        private static NavMeshLinkInstance Link(Vector3 start,Vector3 end)=>NavMesh.AddLink(new NavMeshLinkData{startPosition=start,endPosition=end,width=3,bidirectional=true,costModifier=-1,agentTypeID=NavMesh.GetSettingsByIndex(0).agentTypeID});
        private void OnDisable(){if(NavMesh.IsLinkValid(first))NavMesh.RemoveLink(first);if(NavMesh.IsLinkValid(second))NavMesh.RemoveLink(second);}
    }
}

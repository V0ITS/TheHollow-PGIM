using UnityEngine;
using UnityEngine.AI;

namespace TheHollowBelow.World
{
    public sealed class SanctumNavigationLinks : MonoBehaviour
    {
        public Vector3 archiveStart=new Vector3(12,-6,286),archiveEnd=new Vector3(12,-6.2f,290);
        public Vector3 sanctumStart=new Vector3(12,-7.8f,306),sanctumEnd=new Vector3(12,-8,310);
        private NavMeshLinkInstance first,second;
        public int RegisteredCount=>(NavMesh.IsLinkValid(first)?1:0)+(NavMesh.IsLinkValid(second)?1:0);
        private void OnEnable(){first=Link(archiveStart,archiveEnd);second=Link(sanctumStart,sanctumEnd);}
        private static NavMeshLinkInstance Link(Vector3 start,Vector3 end)=>NavMesh.AddLink(new NavMeshLinkData{startPosition=start,endPosition=end,width=3,bidirectional=true,costModifier=-1,agentTypeID=NavMesh.GetSettingsByIndex(0).agentTypeID});
        private void OnDisable(){if(NavMesh.IsLinkValid(first))NavMesh.RemoveLink(first);if(NavMesh.IsLinkValid(second))NavMesh.RemoveLink(second);}
    }
}

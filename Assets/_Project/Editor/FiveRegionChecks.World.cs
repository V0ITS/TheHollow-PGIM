using System.Collections;
using System.Linq;
using TheHollowBelow.AI;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using TheHollowBelow.Stage;
using TheHollowBelow.World;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static partial class FiveRegionChecks
    {
        static IEnumerator Initialization()
        {
            Ownership();var fifth=(Stage05Progress)world.Fifth.Region.Status;
            Require(world.LoadCount==5&&!world.Fifth.Region.Visited&&!fifth.Boss.Engaged&&!fifth.IsComplete&&!fifth.ChoicePending&&world.Session.CheckpointRegion=="forsaken"&&Time.timeScale==1,"preload no checkpoint/arrival/ending/pause mutation");
            Require(Field<PlayerStageSnapshot>(fifth,"entry")==null&&!fifth.PreviewChoice(HollowEnding.Seal)&&!fifth.PreviewChoice(HollowEnding.Release),"world skips legacy snapshot and premature ending");
            Require(world.Fifth.transform.position==FiveRegionSetup.HeartOffset&&world.Fourth.transform.position==FourRegionSetup.SanctumOffset,"measured placement");
            foreach(var root in new[]{world.First.gameObject,world.Second.gameObject,world.Third.gameObject,world.Fourth.gameObject,world.Fifth.gameObject})
            {
                Require(root.GetComponentInChildren<EncounterNavigation>().Registered,"region navigation");
                foreach(var enemy in root.GetComponentsInChildren<EnemyBrain>())Require(enemy.GetComponent<NavMeshAgent>().isOnNavMesh,"enemy nav alignment");
                foreach(var cp in root.GetComponentsInChildren<Checkpoint>())Require(Physics.Raycast(cp.SpawnPoint.position+Vector3.up,Vector3.down,2,~0,QueryTriggerInteraction.Ignore),"checkpoint support "+cp.name);
            }
            Require(fifth.Boss.GetComponent<NavMeshAgent>().isOnNavMesh&&Object.FindObjectsByType<LastWarden>().Count(b=>b.BossName=="The Unremembered")==1,"single translated final boss");
            Pass("initialization-single-authority-preload");
            for(float z=368;z<=390;z+=.25f)
            {
                foreach(float x in new[]{10.8f,12,13.2f})Require(Physics.Raycast(new Vector3(x,-6,z),Vector3.down,out var hit,6,~0,QueryTriggerInteraction.Ignore)&&hit.normal.y>.8f,"corridor floor clearance "+x+","+z);
                Require(!Physics.CheckCapsule(new Vector3(12,-8-Mathf.Clamp(z-368,0,20)*.1f+.4f,z),new Vector3(12,-8-Mathf.Clamp(z-368,0,20)*.1f+1.5f,z),.3f,~0,QueryTriggerInteraction.Ignore),"corridor capsule clearance "+z);
            }
            var path=new NavMeshPath();foreach(bool reverse in new[]{false,true})Require(NavMesh.CalculatePath(reverse?Local(0,1):new Vector3(12,-8,365),reverse?new Vector3(12,-8,365):Local(0,1),NavMesh.AllAreas,path)&&path.status==NavMeshPathStatus.PathComplete,"Heart bidirectional nav");
            var links=Object.FindAnyObjectByType<HeartNavigationLinks>();Require(links.RegisteredCount==2,"seam links registered");links.enabled=false;Require(links.RegisteredCount==0,"seam teardown");links.enabled=true;Require(links.RegisteredCount==2,"seam reactivation");
            Pass("geometry-floor-clearance-navigation");yield return null;
        }
        static IEnumerator Walk(Vector3 destination)
        {
            var player=world.player;int count=0;var previous=player.transform.position;var camera=world.gameplayCamera;var previousCamera=camera.transform.position;
            while(Vector3.ProjectOnPlane(destination-player.transform.position,Vector3.up).magnitude>.25f)
            {
                Require(count++<1800,"walk timeout "+player.transform.position+" -> "+destination);
                var delta=Vector3.ProjectOnPlane(destination-player.transform.position,Vector3.up).normalized;var forward=Vector3.ProjectOnPlane(camera.transform.forward,Vector3.up).normalized;var right=Vector3.Cross(Vector3.up,forward);
                InputSystem.QueueStateEvent(pad,new GamepadState{leftStick=new Vector2(Vector3.Dot(delta,right),Vector3.Dot(delta,forward))});yield return null;
                Require(Vector3.Distance(previous,player.transform.position)<.35f,"continuous player");previous=player.transform.position;Require(player.transform.position.y>-10.5f,"ground support");
                Require(Vector3.Distance(previousCamera,camera.transform.position)<.4f,"continuous camera");previousCamera=camera.transform.position;
                var view=camera.WorldToViewportPoint(player.transform.position+Vector3.up);Require(view.z>0&&view.x>.1f&&view.x<.9f&&view.y>.1f&&view.y<.9f,"camera framing");
                if(tracing)trace.Add(Time.frameCount+"\t"+player.transform.position.x+"\t"+player.transform.position.y+"\t"+player.transform.position.z+"\t"+world.Session.Current.Id+"\t"+player.GetComponent<PlayerController>().IsGrounded);
                Require(Field<MonoBehaviour>(world.hud,"stage")==world.Session.Current.Status as MonoBehaviour,"route HUD");
            }
            InputSystem.QueueStateEvent(pad,new GamepadState());yield return Wait(8);
        }
        static IEnumerator Route(params Vector3[] points){foreach(var p in points)yield return Walk(p);}
        static IEnumerator Navigate(Vector3 destination)
        {
            Require(NavMesh.SamplePosition(world.player.transform.position,out var start,1,NavMesh.AllAreas)&&NavMesh.SamplePosition(destination,out _,1,NavMesh.AllAreas),"nav endpoints "+destination);
            var path=new NavMeshPath();Require(NavMesh.CalculatePath(start.position,destination,NavMesh.AllAreas,path)&&path.status==NavMeshPathStatus.PathComplete,"nav path "+start.position+" -> "+destination);
            foreach(var corner in path.corners.Skip(1))yield return Walk(corner);
        }
        static IEnumerator WorldTests()
        {
            var p=world.player;var identity=p.GetEntityId();var first=(Stage01Progress)world.First.Region.Status;var second=(Stage02Progress)world.Second.Region.Status;var third=(Stage03Progress)world.Third.Region.Status;var fourth=(Stage04Progress)world.Fourth.Region.Status;var fifth=(Stage05Progress)world.Fifth.Region.Status;
            p.GetComponent<Health>().GrantInvulnerability(2000);tracing=true;trace.Clear();trace.Add("frame\tx\ty\tz\tregion\tgrounded");
            yield return Route(new Vector3(0,0,8),new Vector3(1,0,16),new Vector3(1,0,28),new Vector3(0,0,43));first.InspectGate();
            yield return Route(new Vector3(2,0,36),new Vector3(18,0,36),new Vector3(28,0,38),new Vector3(28,0,41));Require(first.CollectKey(),"key");
            yield return Route(new Vector3(28,0,36),new Vector3(18,0,36),new Vector3(2,0,36),new Vector3(0,0,44));Require(first.UnlockGate(),"first gate");yield return Wait(110);
            yield return Route(new Vector3(0,0,54),new Vector3(0,0,59),new Vector3(0,-1,67),new Vector3(0,-2.4f,74),new Vector3(0,-4,85));Require(world.Session.Current==world.Second.Region,"Drowned arrival");
            yield return Navigate(new Vector3(12,-4,142));Require(second.ActivateLever(2),"lever II");yield return null;Require(second.ActivateLever(1),"lever I");yield return null;Require(second.ActivateLever(3),"lever III");yield return Wait(110);Require(second.TryCollectSword(),"Iron Sword");
            yield return Route(new Vector3(12,-4,154),new Vector3(12,-4,163),new Vector3(12,-4.4f,171),new Vector3(12,-5.2f,179),new Vector3(12,-6,191));Require(world.Session.Current==world.Third.Region,"Archive arrival");
            foreach(var echo in world.Third.GetComponentsInChildren<MemoryEchoPickup>().OrderBy(e=>e.transform.position.z)){yield return Navigate(echo.transform.position+Vector3.back*1.2f);echo.Interact();Require(p.GetComponent<PlayerMemory>().IsCollected(echo.Definition.Id),"Archive memory");}
            yield return Navigate(new Vector3(12,-6,263));Require(third.ActivateSymbol(ArchiveSymbol.Shield),"Shield");yield return null;Require(third.ActivateSymbol(ArchiveSymbol.Eye),"Eye");yield return null;Require(third.ActivateSymbol(ArchiveSymbol.Flame),"Flame");yield return Wait(110);
            yield return Navigate(new Vector3(12,-6,284));yield return Route(new Vector3(12,-6,287),new Vector3(12,-6.5f,293),new Vector3(12,-7.3f,301),new Vector3(12,-8,311));Require(world.Session.Current==world.Fourth.Region,"Sanctum arrival");
            Require(world.heartLock.enabled&&!fourth.IsComplete,"Heart progression sealed");
            Require(Physics.Linecast(new Vector3(12,-7,366),new Vector3(12,-7,368),out var seal,~0,QueryTriggerInteraction.Ignore)&&seal.collider==world.heartLock,"physical fourth progression seal");
            yield return Navigate(new Vector3(12,-8,334));yield return Wait(5);
            // Traversal fixture defeats Warden in place; actual Warden combat remains separately regressed.
            fourth.Boss.Health.ClearInvulnerability();fourth.Boss.Health.TakeDamage(10000);yield return Wait(110);
            yield return Navigate(new Vector3(12,-8,354.5f));Require(fourth.TryCollectSword(),"Guardian pickup in route");yield return Navigate(new Vector3(12,-8,365));Require(fourth.IsComplete,"Sanctum completion by travel");yield return Wait(4);
            yield return Route(new Vector3(12,-8,368),new Vector3(12,-8.6f,374),new Vector3(12,-9.4f,382),Local(0,1));Require(world.Session.Current==world.Fifth.Region,"Heart physical arrival");
            Require(p.GetComponent<PlayerRpg>().Inventory.Count("weapon.guardian-blade")==1&&fourth.BossDefeated&&fourth.SwordCollected,"Warden/reward preserved entering Heart");
            yield return Navigate(Local(0,20));Require(world.Session.CheckpointRegion=="heart"&&world.Session.CheckpointId=="HollowApproachCheckpoint"&&!fifth.Boss.Engaged,"Heart approach checkpoint");Pass("five-region-forward-traversal");
            yield return Navigate(Local(0,1));yield return Route(new Vector3(12,-9.4f,382),new Vector3(12,-8.6f,374),new Vector3(12,-8,365));Require(world.Session.Current==world.Fourth.Region,"Heart reverse");
            yield return Navigate(new Vector3(12,-8,311));yield return Route(new Vector3(12,-7.3f,301),new Vector3(12,-6.5f,293),new Vector3(12,-6,284));Require(world.Session.Current==world.Third.Region,"Sanctum reverse");
            yield return Navigate(new Vector3(12,-6,191));yield return Route(new Vector3(12,-5.2f,179),new Vector3(12,-4.4f,171),new Vector3(12,-4,163));Require(world.Session.Current==world.Second.Region,"Archive reverse");
            yield return Navigate(new Vector3(0,-4,85));yield return Route(new Vector3(0,-2.4f,74),new Vector3(0,-1,67),new Vector3(0,0,59));Require(world.Session.Current==world.First.Region&&p.GetEntityId()==identity&&world.LoadCount==5,"five-region reverse identity/no loads");
            Require(p.GetComponent<PlayerRpg>().Inventory.Count("weapon.guardian-blade")==1&&third.PuzzleSolved&&second.SwordCollected,"backtrack reward/content stable");tracing=false;Ownership();Pass("five-region-reverse-no-teleport-no-duplicate-reward");
        }
    }
}

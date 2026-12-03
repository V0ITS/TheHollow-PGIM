using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TheHollowBelow.AI;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
using TheHollowBelow.Stage;
using TheHollowBelow.UI;
using TheHollowBelow.World;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static partial class FourRegionChecks
    {
        static readonly List<string> trace=new List<string>();static bool tracing;
        static void Ownership()
        {
            Require(Field<MonoBehaviour>(world.hud,"stage")==world.Session.Current.Status as MonoBehaviour,"HUD follows current region status");
            Require(Field<StageInteractable[]>(world.player.GetComponent<StageInteraction>(),"targets").SequenceEqual(world.Session.Current.GetComponentsInChildren<StageInteractable>(true)),"interaction targets follow current region");
            Require(Object.FindObjectsByType<PlayerCombat>(FindObjectsInactive.Include).Length==1&&Object.FindObjectsByType<Camera>().Length==1&&Object.FindObjectsByType<PlayerInput>().Length==1&&Object.FindObjectsByType<AudioListener>().Length==1&&Object.FindObjectsByType<Stage01HUD>().Length==1&&Object.FindObjectsByType<WorldSession>().Length==1,"single shared ownership");
            Require(SceneManager.sceneCount==5&&!SceneManager.GetSceneByPath(StageTravel.Stage05Path).isLoaded,"bootstrap plus exactly four regions");
        }
        static IEnumerator Walk(Vector3 destination)
        {
            var player=world.player;var body=player.GetComponent<PlayerController>();int count=0;var previous=player.transform.position;var camera=world.gameplayCamera;var previousCamera=camera.transform.position;
            while(Vector3.ProjectOnPlane(destination-player.transform.position,Vector3.up).magnitude>.25f)
            {
                Require(count++<1800,"walk timeout at "+player.transform.position+" toward "+destination);
                var delta=Vector3.ProjectOnPlane(destination-player.transform.position,Vector3.up).normalized;
                var forward=Vector3.ProjectOnPlane(camera.transform.forward,Vector3.up).normalized;var right=Vector3.Cross(Vector3.up,forward);
                InputSystem.QueueStateEvent(pad,new GamepadState{leftStick=new Vector2(Vector3.Dot(delta,right),Vector3.Dot(delta,forward))});yield return null;
                Require(Vector3.Distance(previous,player.transform.position)<.35f,"movement continuous, no teleport");previous=player.transform.position;
                Require(player.transform.position.y>-8.5f,"ground support");
                Require(Vector3.Distance(previousCamera,camera.transform.position)<.4f,"continuous camera");previousCamera=camera.transform.position;
                var viewport=camera.WorldToViewportPoint(player.transform.position+Vector3.up);Require(viewport.z>0&&viewport.x>.1f&&viewport.x<.9f&&viewport.y>.1f&&viewport.y<.9f,"player readable");
                if(tracing)trace.Add(Time.frameCount+"\t"+player.transform.position.x+"\t"+player.transform.position.y+"\t"+player.transform.position.z+"\t"+world.Session.Current.Id+"\t"+body.IsGrounded);
                Require(Field<MonoBehaviour>(world.hud,"stage")==world.Session.Current.Status as MonoBehaviour,"route HUD current status");
            }
            InputSystem.QueueStateEvent(pad,new GamepadState());yield return Wait(8);
        }
        static IEnumerator Route(params Vector3[] points){foreach(var point in points)yield return Walk(point);}
        static IEnumerator Navigate(Vector3 destination)
        {
            Require(NavMesh.SamplePosition(world.player.transform.position,out var start,1,NavMesh.AllAreas)&&NavMesh.SamplePosition(destination,out _,1,NavMesh.AllAreas),"nav endpoints "+destination);
            var path=new NavMeshPath();bool found=NavMesh.CalculatePath(start.position,destination,NavMesh.AllAreas,path);
            Require(found&&path.status==NavMeshPathStatus.PathComplete,"complete interior path "+destination+" from "+start.position+" status="+path.status+" corners="+string.Join(";",path.corners.Select(p=>p.ToString()))+" gates="+string.Join(";",world.Third.GetComponentsInChildren<StageGate>().Select(g=>g.name+":"+g.IsOpen)));
            foreach(var corner in path.corners.Skip(1))yield return Walk(corner);
        }
        static IEnumerator WorldTests()
        {
            var player=world.player;Ownership();var identity=player.GetEntityId();
            var first=(Stage01Progress)world.First.Region.Status;var second=(Stage02Progress)world.Second.Region.Status;var third=(Stage03Progress)world.Third.Region.Status;var fourth=(Stage04Progress)world.Fourth.Region.Status;
            Require(world.LoadCount==4&&!world.Fourth.Region.Visited&&!fourth.CanProgress&&!fourth.Boss.Engaged&&world.Session.CheckpointRegion=="forsaken","preload no entry or checkpoint mutation");
            Require(world.First.transform.position==Vector3.zero&&world.Second.transform.position==new Vector3(0,-4,84)&&world.Third.transform.position==new Vector3(12,-6,190)&&world.Fourth.transform.position==FourRegionSetup.SanctumOffset,"root placements");
            foreach(var region in new[]{world.First.gameObject,world.Second.gameObject,world.Third.gameObject,world.Fourth.gameObject})
            {
                Require(region.GetComponentInChildren<EncounterNavigation>().Registered,"region navigation registered");
                foreach(var enemy in region.GetComponentsInChildren<EnemyBrain>())Require(enemy.GetComponent<NavMeshAgent>().isOnNavMesh,"agent alignment "+enemy.name);
                foreach(var cp in region.GetComponentsInChildren<Checkpoint>())Require(Physics.Raycast(cp.SpawnPoint.position+Vector3.up,Vector3.down,2,~0,QueryTriggerInteraction.Ignore),"checkpoint grounded "+cp.name);
            }
            Require(fourth.Boss.GetComponent<NavMeshAgent>().isOnNavMesh,"Warden translated navigation");
            for(float z=288;z<=310;z+=.5f)Require(Physics.Raycast(new Vector3(12,0,z),Vector3.down,out var hit,10,~0,QueryTriggerInteraction.Ignore)&&hit.normal.y>.8f,"third corridor support "+z);
            var path=new NavMeshPath();foreach(bool reverse in new[]{false,true})Require(NavMesh.CalculatePath(new Vector3(12,reverse?-8:-6,reverse?311:285),new Vector3(12,reverse?-6:-8,reverse?285:311),NavMesh.AllAreas,path)&&path.status==NavMeshPathStatus.PathComplete,"third corridor bidirectional nav");
            var links=Object.FindAnyObjectByType<SanctumNavigationLinks>();Require(links.RegisteredCount==2,"two seam links");links.enabled=false;Require(links.RegisteredCount==0,"links removed");links.enabled=true;Require(links.RegisteredCount==2,"links restored once");
            Debug.Log("HOLLOW_14D_INITIALIZATION_GEOMETRY_OK");
            player.GetComponent<Health>().GrantInvulnerability(2000);tracing=true;trace.Clear();trace.Add("frame\tx\ty\tz\tregion\tgrounded");
            yield return Route(new Vector3(0,0,8),new Vector3(1,0,16),new Vector3(1,0,28),new Vector3(0,0,43));
            first.InspectGate();yield return Route(new Vector3(2,0,36),new Vector3(18,0,36),new Vector3(28,0,38),new Vector3(28,0,41));Require(first.CollectKey(),"key");
            yield return Route(new Vector3(28,0,36),new Vector3(18,0,36),new Vector3(2,0,36),new Vector3(0,0,44));Require(first.UnlockGate(),"gate");yield return Wait(110);
            yield return Route(new Vector3(0,0,54),new Vector3(0,0,59),new Vector3(0,-1,67),new Vector3(0,-2.4f,74),new Vector3(0,-4,85));Require(world.Session.Current==world.Second.Region&&first.IsComplete,"first crossing");
            yield return Navigate(new Vector3(12,-4,134));Require(world.archiveLock.enabled&&!second.IsComplete,"Archive locked");yield return Navigate(new Vector3(12,-4,142));
            Require(second.ActivateLever(2),"II");yield return null;Require(second.ActivateLever(1),"I");yield return null;Require(second.ActivateLever(3),"III");yield return Wait(110);Require(second.TryCollectSword(),"Iron Sword");
            yield return Route(new Vector3(12,-4,154),new Vector3(12,-4,163),new Vector3(12,-4.4f,171),new Vector3(12,-5.2f,179),new Vector3(12,-6,191));Require(world.Session.Current==world.Third.Region&&second.IsComplete,"second crossing");
            Require(world.sanctumLock.enabled&&!third.IsComplete,"Sanctum locked before Archive completion");
            Require(Physics.Linecast(new Vector3(12,-5,286),new Vector3(12,-5,288),out var sealHit,~0,QueryTriggerInteraction.Ignore)&&sealHit.collider==world.sanctumLock,"physical Sanctum seal");
            foreach(var echo in world.Third.GetComponentsInChildren<MemoryEchoPickup>().OrderBy(e=>e.transform.position.z))
            {yield return Navigate(echo.transform.position+Vector3.back*1.2f);echo.Interact();Require(player.GetComponent<PlayerMemory>().IsCollected(echo.Definition.Id),"Archive fragment");}
            yield return Navigate(new Vector3(12,-6,263));Require(third.FragmentCount==3,"three memories");
            Require(third.ActivateSymbol(ArchiveSymbol.Flame),"wrong attempt");yield return null;Require(third.PuzzleProgress==0&&third.FailedAttempts==1,"wrong sequence reset");
            Require(third.ActivateSymbol(ArchiveSymbol.Shield),"Shield");yield return null;Require(third.ActivateSymbol(ArchiveSymbol.Eye),"Eye");yield return null;Require(third.ActivateSymbol(ArchiveSymbol.Flame),"Flame");yield return Wait(110);
            yield return Navigate(new Vector3(12,-6,284));Require(third.IsComplete&&Time.timeScale==1,"Archive completion");
            yield return Route(new Vector3(12,-6,287),new Vector3(12,-6.5f,293),new Vector3(12,-7.3f,301),new Vector3(12,-8,311));
            Require(world.Session.Current==world.Fourth.Region&&world.Fourth.Region.FirstEntries==1&&!world.sanctumLock.enabled&&fourth.CanProgress,"physical fourth arrival");
            yield return Navigate(new Vector3(12,-8,330));Require(world.Session.CheckpointRegion=="sanctum"&&world.Session.CheckpointId=="WardenApproachCheckpoint","physical approach checkpoint");
            Require(!fourth.Boss.Engaged,"approach outside arena");
            yield return Navigate(new Vector3(12,-8,311));yield return Route(new Vector3(12,-7.3f,301),new Vector3(12,-6.5f,293),new Vector3(12,-6,284));Require(world.Session.Current==world.Third.Region,"fourth reverse crossing");
            yield return Navigate(new Vector3(12,-6,191));yield return Route(new Vector3(12,-5.2f,179),new Vector3(12,-4.4f,171),new Vector3(12,-4,163));Require(world.Session.Current==world.Second.Region,"third reverse crossing");
            yield return Navigate(new Vector3(0,-4,85));yield return Route(new Vector3(0,-2.4f,74),new Vector3(0,-1,67),new Vector3(0,0,59));
            Require(world.Session.Current==world.First.Region&&player.GetEntityId()==identity&&third.PuzzleSolved&&second.SwordCollected&&world.LoadCount==4,"complete four-region backtrack unchanged owner/content");
            tracing=false;Ownership();Debug.Log("HOLLOW_14D_CONTINUOUS_ROUTE_OK: actual Gamepad input Forsaken-Drowned-Archive-Sanctum-Archive-Drowned-Forsaken; no fixture placement");
        }
    }
}

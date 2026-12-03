#if DEVELOPMENT_BUILD && !UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using TheHollowBelow.Stage;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace TheHollowBelow.World
{
    public sealed partial class DevelopmentBuildProbe
    {
        // Runtime adapter of existing14F route. Explicit survival/damage/snapshot fixtures,
        // normal wall-clock player simulation, virtual Gamepad; never human acceptance.
        FiveRegionWorld qaWorld;Gamepad qaPad;
        bool journeyDone,journeyPassed;string journeySegment="startup";
        readonly List<string> journeyAssertions=new List<string>();
        void Check(bool ok,string message){if(!ok)throw new InvalidOperationException("PHASE17 "+message);}
        void Passed(string message){journeyAssertions.Add(message);Debug.Log("HOLLOW_17_JOURNEY_CHECK "+message);}
        void Send(GamepadState state)=>InputSystem.QueueStateEvent(qaPad,state);
        IEnumerator Delay(float seconds){yield return new WaitForSecondsRealtime(seconds);}
        IEnumerator Tap(GamepadButton button)
        {Send(new GamepadState().WithButton(button));yield return Delay(.06f);Send(new GamepadState());yield return Delay(.08f);}
        Vector2 Aim(Vector3 delta)
        {
            delta=Vector3.ProjectOnPlane(delta,Vector3.up).normalized;
            var forward=Vector3.ProjectOnPlane(qaWorld.gameplayCamera.transform.forward,Vector3.up).normalized;
            return new Vector2(Vector3.Dot(delta,Vector3.Cross(Vector3.up,forward)),Vector3.Dot(delta,forward));
        }
        IEnumerator WalkTo(Vector3 destination)
        {
            double until=Time.realtimeSinceStartupAsDouble+45;
            while(Vector3.ProjectOnPlane(destination-qaWorld.player.transform.position,Vector3.up).magnitude>.3f)
            {
                Check(Time.realtimeSinceStartupAsDouble<until,"walk timeout "+qaWorld.player.transform.position+" -> "+destination);
                Check(qaWorld.player.transform.position.y>-10.5f,"floor support");
                Send(new GamepadState{leftStick=Aim(destination-qaWorld.player.transform.position)});yield return null;
            }
            Send(new GamepadState());yield return Delay(.08f);
        }
        IEnumerator Route(params Vector3[] points){foreach(var p in points)yield return WalkTo(p);}
        IEnumerator Navigate(Vector3 destination)
        {
            Check(NavMesh.SamplePosition(qaWorld.player.transform.position,out var start,1,NavMesh.AllAreas),"nav start");
            var path=new NavMeshPath();Check(NavMesh.CalculatePath(start.position,destination,NavMesh.AllAreas,path)&&path.status==NavMeshPathStatus.PathComplete,"nav route "+destination);
            foreach(var corner in path.corners.Skip(1))yield return WalkTo(corner);
        }
        IEnumerator Interact(StageInteractable target)
        {
            yield return Delay(.08f);var interaction=qaWorld.player.GetComponent<StageInteraction>();interaction.RefreshTarget();
            Check(interaction.Current==target,"interaction target "+target.name+" actual="+interaction.Current?.name);yield return Tap(GamepadButton.West);
        }
        IEnumerator Approach(StageInteractable target)
        {
            foreach(var offset in new[]{Vector3.back,Vector3.left,Vector3.right,Vector3.forward})
            {
                if(!NavMesh.SamplePosition(target.transform.position+offset*1.3f,out var hit,1.5f,NavMesh.AllAreas))continue;
                yield return Navigate(hit.position);qaWorld.player.GetComponent<StageInteraction>().RefreshTarget();
                if(qaWorld.player.GetComponent<StageInteraction>().Current==target){yield return Interact(target);yield break;}
            }
            Check(false,"unreachable interaction "+target.name);
        }
        void Owners()
        {
            Check(UnityEngine.SceneManagement.SceneManager.sceneCount==6,"six loaded scenes");
            Check(UnityEngine.Object.FindObjectsByType<PlayerCombat>(FindObjectsInactive.Include).Length==1&&UnityEngine.Object.FindObjectsByType<Camera>().Length==1&&UnityEngine.Object.FindObjectsByType<AudioListener>().Length==1&&UnityEngine.Object.FindObjectsByType<PlayerInput>().Length==1&&UnityEngine.Object.FindObjectsByType<TheHollowBelow.UI.Stage01HUD>().Length==1&&UnityEngine.Object.FindObjectsByType<WorldSession>().Length==1,"single authorities");
        }
        IEnumerator Fight(LastWarden boss,string name)
        {
            journeySegment=name;var player=qaWorld.player;player.GetComponent<Health>().GrantInvulnerability(2000);
            double until=Time.realtimeSinceStartupAsDouble+200;int phase=1,sequence=player.AttackSequence;bool hud=false;
            while(!boss.Health.IsDead)
            {
                Check(Time.realtimeSinceStartupAsDouble<until,"boss timeout "+name);
                var delta=Vector3.ProjectOnPlane(boss.transform.position-player.transform.position,Vector3.up);var aim=Aim(delta);
                bool attack=player.State==CombatState.Normal&&delta.magnitude<2&&Vector3.Angle(player.transform.forward,delta)<12&&Time.frameCount%3==0;
                Send(new GamepadState{leftStick=delta.magnitude>1.65f?aim:Vector2.zero,rightStick=aim,rightTrigger=attack?1:0});
                phase=Mathf.Max(phase,boss.Phase);hud|=qaWorld.hud.BossVisible&&qaWorld.hud.PresentedBoss==boss;yield return null;
            }
            Send(new GamepadState());yield return Delay(2);
            Check(phase==2&&boss.TransitionCount==1&&hud&&player.AttackSequence>sequence&&!boss.GetComponent<NavMeshAgent>().enabled,"boss phase/HUD/defeat cleanup");
            Owners();Passed(name+" virtual-input two-phase defeat; survival fixture");
        }
        IEnumerator Ending(HollowEnding ending)
        {
            journeySegment="ending-"+ending;var stage=(Stage05Progress)qaWorld.Fifth.Region.Status;
            var choice=qaWorld.Fifth.GetComponentsInChildren<Stage05Choice>().Single(c=>c.Choice==ending);
            yield return Approach(choice);Check(stage.PendingEnding==ending&&Time.timeScale==0,"ending preview");
            Check(!qaWorld.player.TryAttack(true)&&!qaWorld.player.TryDodge(),"modal rejects actions");
            yield return Tap(GamepadButton.East);Check(!stage.ChoicePending&&Time.timeScale==1,"cancel ending");
            yield return Interact(choice);yield return Tap(GamepadButton.South);
            Check(stage.Ending==ending&&stage.CompletionCount==1&&Time.timeScale==0&&!stage.ConfirmChoice(),"ending confirm/dedup");
            Passed(ending+" preview/cancel/confirm through virtual input");yield return Delay(1);
        }
        IEnumerator DriveJourney(FiveRegionWorld world)
        {
            qaWorld=world;qaPad=InputSystem.AddDevice<Gamepad>();world.player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad",qaPad);
            var stack=new Stack<IEnumerator>();stack.Push(JourneyRoute());
            while(stack.Count>0)
            {
                object next=null;
                try
                {
                    if(!stack.Peek().MoveNext()){stack.Pop();continue;}
                    next=stack.Peek().Current;
                    if(next is IEnumerator nested){stack.Push(nested);continue;}
                }
                catch(Exception ex){Debug.LogException(ex);break;}
                yield return next;
            }
            journeyPassed=stack.Count==0;Send(new GamepadState());InputSystem.RemoveDevice(qaPad);journeyDone=true;
        }
        IEnumerator JourneyRoute()
        {
            var w=qaWorld;var hp=w.player.GetComponent<Health>();var session=w.Session;
            var first=(Stage01Progress)w.First.Region.Status;var second=(Stage02Progress)w.Second.Region.Status;var third=(Stage03Progress)w.Third.Region.Status;var fourth=(Stage04Progress)w.Fourth.Region.Status;var fifth=(Stage05Progress)w.Fifth.Region.Status;
            hp.GrantInvulnerability(2000);yield return Delay(.2f);Owners();Passed("startup ownership/input/audio observer active");
            journeySegment="forsaken-route";
            yield return Route(new Vector3(0,0,8),new Vector3(1,0,16),new Vector3(1,0,28),new Vector3(0,0,43));yield return Approach(w.First.GetComponentInChildren<StageGateInteraction>());
            yield return Route(new Vector3(2,0,36),new Vector3(18,0,36),new Vector3(28,0,38),new Vector3(28,0,41));yield return Approach(w.First.GetComponentInChildren<StageKey>());
            yield return Route(new Vector3(28,0,36),new Vector3(18,0,36),new Vector3(2,0,36),new Vector3(0,0,44));yield return Approach(w.First.GetComponentInChildren<StageGateInteraction>());yield return Delay(2);
            journeySegment="transition-forsaken-drowned";yield return Route(new Vector3(0,0,54),new Vector3(0,0,59),new Vector3(0,-1,67),new Vector3(0,-2.4f,74),new Vector3(0,-4,85));Check(first.IsComplete&&session.Current==w.Second.Region,"Drowned arrival");Passed("Forsaken key/gate physical traversal");
            journeySegment="drowned-puzzle";foreach(int id in new[]{2,1,3})yield return Approach(w.Second.GetComponentsInChildren<Stage02Lever>().Single(l=>l.Id==id));yield return Delay(2);yield return Approach(w.Second.GetComponentInChildren<Stage02Sword>());Check(second.PuzzleSolved&&second.SwordCollected,"Drowned puzzle/reward");
            yield return Navigate(new Vector3(12,-4,154));journeySegment="transition-drowned-archive";yield return Route(new Vector3(12,-4,163),new Vector3(12,-4.4f,171),new Vector3(12,-5.2f,179),new Vector3(12,-6,191));Check(second.IsComplete&&session.Current==w.Third.Region,"Archive arrival");Passed("Drowned input puzzle/reward/traversal");
            journeySegment="archive-puzzle";foreach(var echo in w.Third.GetComponentsInChildren<MemoryEchoPickup>().OrderBy(e=>e.transform.position.z))yield return Approach(echo);
            foreach(var symbol in new[]{ArchiveSymbol.Shield,ArchiveSymbol.Eye,ArchiveSymbol.Flame})yield return Approach(w.Third.GetComponentsInChildren<Stage03Symbol>().Single(s=>s.Symbol==symbol));yield return Delay(2);
            yield return Navigate(new Vector3(12,-6,284));journeySegment="transition-archive-sanctum";yield return Route(new Vector3(12,-6,287),new Vector3(12,-6.5f,293),new Vector3(12,-7.3f,301),new Vector3(12,-8,311));Check(third.PuzzleSolved&&third.IsComplete&&session.Current==w.Fourth.Region,"Sanctum arrival");Passed("Archive memory/puzzle physical traversal");
            yield return Navigate(new Vector3(12,-8,334));yield return Fight(fourth.Boss,"warden-combat");yield return Approach(w.Fourth.GetComponentInChildren<Stage04Sword>());Check(fourth.SwordCollected&&w.player.GetComponent<PlayerRpg>().Inventory.Count("weapon.guardian-blade")==1&&!fourth.TryCollectSword(),"Guardian reward dedup");Passed("Guardian reward once");
            yield return Navigate(new Vector3(12,-8,365));journeySegment="transition-sanctum-heart";yield return Route(new Vector3(12,-8,368),new Vector3(12,-8.6f,374),new Vector3(12,-9.4f,382),new Vector3(12,-9.95f,391));Check(session.Current==w.Fifth.Region,"Heart arrival");
            journeySegment="heart-approach";foreach(var echo in w.Fifth.GetComponentsInChildren<MemoryEchoPickup>())yield return Approach(echo);
            yield return Navigate(new Vector3(12,-9.95f,410));Check(session.CheckpointId=="HollowApproachCheckpoint","Heart checkpoint");
            yield return Navigate(new Vector3(12,-9.95f,414));yield return Fight(fifth.Boss,"unremembered-combat");yield return Ending(HollowEnding.Seal);
            yield return Tap(GamepadButton.South);yield return Delay(.2f);Check(!fifth.IsComplete&&!fifth.BossDefeated&&Time.timeScale==1,"Seal restart rollback");Passed("Seal restart rolls back uncommitted victory");hp.GrantInvulnerability(2000);
            yield return Navigate(new Vector3(12,-9.95f,414));yield return Fight(fifth.Boss,"unremembered-refight");Check(session.Commit(w.Fifth.Region.Resolve("DescentCheckpoint")),"explicit pre-ending checkpoint fixture");
            yield return Ending(HollowEnding.Release);yield return Tap(GamepadButton.South);yield return Delay(.2f);Check(!fifth.IsComplete&&fifth.BossDefeated&&Time.timeScale==1,"Release snapshot restore");Passed("Release restart committed snapshot fixture");hp.GrantInvulnerability(2000);
            journeySegment="backtracking";yield return Navigate(new Vector3(12,-9.95f,391));yield return Route(new Vector3(12,-9.4f,382),new Vector3(12,-8.6f,374),new Vector3(12,-8,365));
            yield return Navigate(new Vector3(12,-8,311));yield return Route(new Vector3(12,-7.3f,301),new Vector3(12,-6.5f,293),new Vector3(12,-6,284));
            yield return Navigate(new Vector3(12,-6,191));yield return Route(new Vector3(12,-5.2f,179),new Vector3(12,-4.4f,171),new Vector3(12,-4,163));
            yield return Navigate(new Vector3(0,-4,85));yield return Route(new Vector3(0,-2.4f,74),new Vector3(0,-1,67),new Vector3(0,0,59));Check(session.Current==w.First.Region&&w.LoadCount==5,"five-region backtracking");Owners();Passed("five-region physical forward/back; no seam reload");
            journeySegment="lifecycle";Check(session.Commit(w.First.Region.Resolve("AwakeningCheckpoint")),"Forsaken checkpoint commit");
            hp.ClearInvulnerability();hp.TakeDamage(10000);Check(hp.IsDead,"lethal damage fixture");Check(w.player.GetComponent<PlayerRespawn>().Respawn(),"respawn");yield return Delay(.2f);Check(!hp.IsDead&&w.player.State==CombatState.Normal,"respawn control recovery");
            w.hud.SetPaused(true);yield return Delay(.3f);Check(Time.timeScale==0&&!w.player.TryAttack(false),"pause locks actions");w.hud.SetPaused(false);w.hud.Restart();yield return Delay(.2f);Owners();Passed("lethal damage fixture respawn/pause/restart");
            int loads=w.LoadCount;yield return w.ReloadHeart();Check(w.Ready&&w.LoadCount==loads+1,"Heart actual unload/reload");Owners();Passed("additive Heart reload preserves single authorities");
            journeySegment="extended-idle";yield return Delay(120);Owners();Passed("120s post-journey observation");
        }
    }
}
#endif

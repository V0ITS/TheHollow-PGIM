using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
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
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;

namespace TheHollowBelow.Editor
{
    public static partial class FiveRegionChecks
    {
        static readonly List<string> journeyTrace=new List<string>();
        static string segment="initialization";
        static bool sampleJourney;
        static Vector3 lastJourneyPosition,lastJourneyCamera;
        static int continuityEpoch;
        public static void RunJourney()=>Begin("journey");
        static void SaveJourney(){File.WriteAllLines(Evidence+"/journey.tsv",journeyTrace);}
        static void JourneySample()
        {
            if(!sampleJourney||world==null||!world.Ready)return;
            var p=world.player.transform.position;var c=world.gameplayCamera.transform.position;
            Require(Vector3.Distance(p,lastJourneyPosition)<.35f,"journey discontinuity "+segment);
            Require(Vector3.Distance(c,lastJourneyCamera)<.4f,"camera discontinuity "+segment);
            Require(p.y>-10.5f,"journey floor "+segment);lastJourneyPosition=p;lastJourneyCamera=c;
            var view=world.gameplayCamera.WorldToViewportPoint(p+Vector3.up);
            Require(view.z>0&&view.x>.1f&&view.x<.9f&&view.y>.1f&&view.y<.9f,"journey camera framing");
            // Census every sample: traces record measured authorities, never assumed constants.
            int players=UnityEngine.Object.FindObjectsByType<PlayerCombat>(FindObjectsInactive.Include).Length;
            int cameras=UnityEngine.Object.FindObjectsByType<Camera>().Length,listeners=UnityEngine.Object.FindObjectsByType<AudioListener>().Length;
            int inputs=UnityEngine.Object.FindObjectsByType<PlayerInput>().Length,huds=UnityEngine.Object.FindObjectsByType<TheHollowBelow.UI.Stage01HUD>().Length,sessions=UnityEngine.Object.FindObjectsByType<TheHollowBelow.World.WorldSession>().Length;
            Require(players==1&&cameras==1&&listeners==1&&inputs==1&&huds==1&&sessions==1,"journey owners");
            journeyTrace.Add(string.Join("\t",new object[]{Time.frameCount,continuityEpoch,segment,world.Session.Current.Id,p.x.ToString("R",CultureInfo.InvariantCulture),p.y.ToString("R",CultureInfo.InvariantCulture),p.z.ToString("R",CultureInfo.InvariantCulture),c.x.ToString("R",CultureInfo.InvariantCulture),c.y.ToString("R",CultureInfo.InvariantCulture),c.z.ToString("R",CultureInfo.InvariantCulture),world.player.GetComponent<PlayerController>().IsGrounded,players,cameras,listeners,inputs,huds,sessions,world.Session.CheckpointRegion+"/"+world.Session.CheckpointId,world.player.GetComponent<Health>().CurrentHP}));
        }
        static void ResumeSamples(string name)
        {
            segment=name;continuityEpoch++;lastJourneyPosition=world.player.transform.position;lastJourneyCamera=world.gameplayCamera.transform.position;sampleJourney=true;
        }
        static IEnumerator Tap(ButtonControl key){Button(key,true);yield return Wait(2);Button(key,false);yield return Wait(3);}
        static void GamepadMode()=>world.player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad",pad);
        static Vector2 Stick(Vector3 delta)
        {
            delta=Vector3.ProjectOnPlane(delta,Vector3.up).normalized;
            var forward=Vector3.ProjectOnPlane(world.gameplayCamera.transform.forward,Vector3.up).normalized;
            return new Vector2(Vector3.Dot(delta,Vector3.Cross(Vector3.up,forward)),Vector3.Dot(delta,forward));
        }
        static IEnumerator InteractHere(StageInteractable target)
        {
            GamepadMode();yield return Wait(3);var interaction=world.player.GetComponent<StageInteraction>();interaction.RefreshTarget();
            Require(interaction.Current==target,"input target "+target.name+" current="+interaction.Current?.name+" at="+world.player.transform.position+" target="+target.transform.position);
            yield return Tap(pad.buttonWest);
        }
        static IEnumerator Approach(StageInteractable target)
        {
            // Find a reachable interaction stance on the target's existing NavMesh.
            var interaction=world.player.GetComponent<StageInteraction>();
            foreach(var offset in new[]{Vector3.back,Vector3.left,Vector3.right,Vector3.forward})
            {
                if(!NavMesh.SamplePosition(target.transform.position+offset*1.3f,out var hit,1.5f,NavMesh.AllAreas))continue;
                yield return Navigate(hit.position);interaction.RefreshTarget();if(interaction.Current==target){yield return InteractHere(target);yield break;}
            }
            Require(false,"unreachable interaction "+target.name);
        }
        static IEnumerator FightJourney(LastWarden boss,string name)
        {
            segment=name;GamepadMode();var p=world.player;var hp=p.GetComponent<Health>();var rpg=p.GetComponent<PlayerRpg>();int exp=TotalExperience(rpg),seen=1,sequence=p.AttackSequence;bool hudSeen=false;
            // Explicit survival fixture; attacks, movement, collisions, FSM and rewards stay production.
            hp.GrantInvulnerability(2000);
            for(int i=0;i<18000&&!boss.Health.IsDead;i++)
            {
                var delta=Vector3.ProjectOnPlane(boss.transform.position-p.transform.position,Vector3.up);var aim=Stick(delta);
                bool attack=p.State==CombatState.Normal&&delta.magnitude<2.0f&&Vector3.Angle(p.transform.forward,delta)<12&&i%3==0;
                var state=new GamepadState{leftStick=delta.magnitude>1.65f?aim:Vector2.zero,rightStick=aim,rightTrigger=attack?1:0};
                InputSystem.QueueStateEvent(pad,state);seen=Mathf.Max(seen,boss.Phase);hudSeen|=world.hud.BossVisible&&world.hud.PresentedBoss==boss;
                Require(!hp.IsDead,"survival fixture failed");yield return null;
            }
            InputSystem.QueueStateEvent(pad,new GamepadState());yield return Wait(110);
            Require(boss.Health.IsDead&&seen==2&&boss.TransitionCount==1&&hudSeen&&p.AttackSequence>sequence,"real-input two-phase defeat "+name+" hp="+boss.Health.CurrentHP);
            Require(TotalExperience(rpg)==exp+25&&!world.hud.BossVisible&&!boss.GetComponent<NavMeshAgent>().enabled,"boss EXP/HUD/cleanup "+name);
            Pass(name+"-input-two-phase-defeat");Ownership();
        }
        static IEnumerator JournalJourney()
        {
            segment="journal";Devices();var p=world.player;var memory=p.GetComponent<PlayerMemory>();var rpg=p.GetComponent<PlayerRpg>();
            Require(memory.IsCollected("memory.heart.witness"),"HeartWitness collected");int count=memory.Count;
            var witness=memory.CaptureSession().Single(e=>e.Id=="memory.heart.witness");Require(witness.DisplayName=="Names Beneath the Stone"&&!memory.TryCollect(witness)&&memory.Count==count,"witness canon/dedup");
            p.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse",keyboard,mouse);yield return Tap(keyboard.tabKey);
            Require(world.hud.InventoryOpen&&Time.timeScale==0,"inventory focus");
            while(world.hud.SelectedSlot!=rpg.Inventory.Capacity)yield return Tap(keyboard.downArrowKey);
            yield return Tap(keyboard.enterKey);Require(world.hud.JournalOpen,"journal opens through input");
            for(int i=0;i<count&&!world.hud.JournalText.Contains("Names Beneath the Stone");i++)yield return Tap(keyboard.downArrowKey);
            Require(world.hud.JournalText.Contains(witness.Lore)&&world.hud.JournalText.Contains(witness.DisplayName),"journal witness accessible");
            var pos=p.transform.position;int attacks=p.AttackSequence;yield return Tap(mouse.leftButton);yield return Tap(keyboard.fKey);
            Require(p.AttackSequence==attacks&&p.transform.position==pos&&Time.timeScale==0,"journal blocks combat");
            yield return Tap(keyboard.escapeKey);Require(!world.hud.InventoryOpen&&Time.timeScale==1,"journal close");GamepadMode();Pass("HeartWitness-journal-input-dedup-modal");
        }
        static IEnumerator EndingJourney(HollowEnding ending)
        {
            segment="ending-"+ending;var stage=(Stage05Progress)world.Fifth.Region.Status;var choice=world.Fifth.GetComponentsInChildren<Stage05Choice>().Single(c=>c.Choice==ending);
            yield return Approach(choice);Require(stage.PendingEnding==ending&&Time.timeScale==0,"preview "+ending);
            var p=world.player;var position=p.transform.position;int attack=p.AttackSequence;int exp=TotalExperience(p.GetComponent<PlayerRpg>());
            InputSystem.QueueStateEvent(pad,new GamepadState{leftStick=Vector2.up,rightTrigger=1});yield return Wait(12);InputSystem.QueueStateEvent(pad,new GamepadState());yield return Wait(3);
            Require(p.transform.position==position&&p.AttackSequence==attack&&!p.TryAttack(true)&&!p.TryDodge(),"preview blocks hidden input");
            yield return Tap(pad.buttonEast);Require(!stage.ChoicePending&&!stage.IsComplete&&Time.timeScale==1,"cancel "+ending);
            yield return InteractHere(choice);yield return Wait(3);yield return Tap(pad.buttonSouth);
            Require(stage.Ending==ending&&stage.CompletionCount==1&&Time.timeScale==0&&!stage.ChoicePending,"confirm "+ending);
            Require(!stage.ConfirmChoice()&&!stage.PreviewChoice(ending)&&TotalExperience(p.GetComponent<PlayerRpg>())==exp,"repeat no mutation "+ending);
            Require(Field<GameObject>(stage,"releasedCore").activeSelf==(ending==HollowEnding.Release)&&Field<GameObject>(stage,"sealedCore").activeSelf==(ending==HollowEnding.Seal),"core "+ending);
            world.hud.SetPaused(false);Require(Time.timeScale==0,"ending owns pause");Pass(ending+"-input-preview-cancel-confirm-focus-repeat");
        }
        static IEnumerator Journey()
        {
            Devices();GamepadMode();var p=world.player;var hp=p.GetComponent<Health>();var rpg=p.GetComponent<PlayerRpg>();var memory=p.GetComponent<PlayerMemory>();var energy=p.GetComponent<EchoEnergy>();var session=world.Session;
            var first=(Stage01Progress)world.First.Region.Status;var second=(Stage02Progress)world.Second.Region.Status;var third=(Stage03Progress)world.Third.Region.Status;var fourth=(Stage04Progress)world.Fourth.Region.Status;var fifth=(Stage05Progress)world.Fifth.Region.Status;
            journeyTrace.Clear();journeyTrace.Add("frame\tepoch\tsegment\tregion\tx\ty\tz\tcameraX\tcameraY\tcameraZ\tgrounded\tplayers\tcameras\tlisteners\tinputs\thuds\tsessions\tcheckpoint\thp");ResumeSamples("forsaken");hp.GrantInvulnerability(2000);
            yield return Route(new Vector3(0,0,8),new Vector3(1,0,16),new Vector3(1,0,28),new Vector3(0,0,43));yield return InteractHere(world.First.GetComponentInChildren<StageGateInteraction>());
            yield return Route(new Vector3(2,0,36),new Vector3(18,0,36),new Vector3(28,0,38),new Vector3(28,0,41));yield return InteractHere(world.First.GetComponentInChildren<StageKey>());Require(first.HasKey,"key via input");
            yield return Route(new Vector3(28,0,36),new Vector3(18,0,36),new Vector3(2,0,36),new Vector3(0,0,44));yield return InteractHere(world.First.GetComponentInChildren<StageGateInteraction>());yield return Wait(110);Require(first.GateUnlocked,"gate via input");
            yield return Route(new Vector3(0,0,54),new Vector3(0,0,59),new Vector3(0,-1,67),new Vector3(0,-2.4f,74),new Vector3(0,-4,85));Require(first.IsComplete&&session.Current==world.Second.Region,"Stage1 physical completion");Pass("Stage1-input-key-gate-completion");segment="drowned";
            foreach(int id in new[]{2,1,3})yield return Approach(world.Second.GetComponentsInChildren<Stage02Lever>().Single(l=>l.Id==id));yield return Wait(110);yield return Approach(world.Second.GetComponentInChildren<Stage02Sword>());Require(second.PuzzleSolved&&second.SwordCollected,"Stage2 lever/sword input");
            yield return Navigate(new Vector3(12,-4,154));yield return Route(new Vector3(12,-4,163),new Vector3(12,-4.4f,171),new Vector3(12,-5.2f,179),new Vector3(12,-6,191));Require(second.IsComplete&&session.Current==world.Third.Region,"Stage2 completion");Pass("Stage2-input-levers-sword-completion");segment="archive";
            foreach(var echo in world.Third.GetComponentsInChildren<MemoryEchoPickup>().OrderBy(e=>e.transform.position.z)){yield return Approach(echo);Require(memory.IsCollected(echo.Definition.Id),"Archive pickup input");}
            foreach(var symbol in new[]{ArchiveSymbol.Shield,ArchiveSymbol.Eye,ArchiveSymbol.Flame})yield return Approach(world.Third.GetComponentsInChildren<Stage03Symbol>().Single(s=>s.Symbol==symbol));yield return Wait(110);
            yield return Navigate(new Vector3(12,-6,284));yield return Route(new Vector3(12,-6,287),new Vector3(12,-6.5f,293),new Vector3(12,-7.3f,301),new Vector3(12,-8,311));Require(third.IsComplete&&third.PuzzleSolved&&session.Current==world.Fourth.Region,"Stage3 completion");Pass("Stage3-input-memories-symbols-completion");
            yield return Navigate(new Vector3(12,-8,334));yield return FightJourney(fourth.Boss,"Warden");yield return Approach(world.Fourth.GetComponentInChildren<Stage04Sword>());
            Require(fourth.SwordCollected&&rpg.Inventory.Count("weapon.guardian-blade")==1&&!fourth.TryCollectSword(),"Guardian reward dedup");Pass("Guardian-route-acquisition-dedup");
            yield return Navigate(new Vector3(12,-8,365));yield return Route(new Vector3(12,-8,368),new Vector3(12,-8.6f,374),new Vector3(12,-9.4f,382),Local(0,1));Require(session.Current==world.Fifth.Region&&fourth.IsComplete,"Heart arrival");segment="heart";
            foreach(var echo in world.Fifth.GetComponentsInChildren<MemoryEchoPickup>().OrderBy(e=>e.transform.position.z)){yield return Approach(echo);Require(memory.IsCollected(echo.Definition.Id),"Heart pickup input");}
            yield return JournalJourney();yield return Navigate(Local(0,20));Require(session.CheckpointRegion=="heart"&&session.CheckpointId=="HollowApproachCheckpoint","approach checkpoint");
            string committed=InventoryState(rpg);var committedMemories=memory.CaptureSession();int committedEnergy=energy.Current;int preExp=TotalExperience(rpg);
            yield return Navigate(Local(0,24));Require(fifth.Boss.Health.MaxHP==280&&fifth.Boss.Health.Defense==2,"Unremembered balance");yield return FightJourney(fifth.Boss,"Unremembered");Require(fifth.BossDefeated&&fifth.ChoicePending==false,"ending unlock");
            // Supported snapshot fixture for the second ending: real victory is committed by a distinct existing checkpoint.
            // No normal post-boss autosave is claimed; same checkpoint must remain a no-op.
            Require(!session.Commit(world.Fifth.Region.Resolve("HollowApproachCheckpoint")),"same checkpoint not autosave");
            yield return EndingJourney(HollowEnding.Seal);sampleJourney=false;yield return Tap(pad.buttonSouth);yield return Wait(5);
            Require(!fifth.IsComplete&&!fifth.BossDefeated&&Time.timeScale==1&&InventoryState(rpg)==committed&&memory.CaptureSession().SequenceEqual(committedMemories)&&energy.Current==committedEnergy&&TotalExperience(rpg)==preExp,"Seal restart rolls back entire snapshot");ResumeSamples("heart-refight");Pass("Seal-input-restart-uncommitted-rollback");
            hp.GrantInvulnerability(2000);yield return Navigate(Local(0,24));yield return FightJourney(fifth.Boss,"Unremembered-refight");
            Require(session.Commit(world.Fifth.Region.Resolve("DescentCheckpoint")),"distinct pre-ending snapshot fixture");string victory=InventoryState(rpg);
            yield return EndingJourney(HollowEnding.Release);sampleJourney=false;yield return Tap(pad.buttonSouth);yield return Wait(5);
            Require(!fifth.IsComplete&&fifth.BossDefeated&&InventoryState(rpg)==victory&&Time.timeScale==1,"Release restart restores committed pre-ending victory");ResumeSamples("backtracking");Pass("Release-input-restart-pre-ending-snapshot");hp.GrantInvulnerability(2000);
            yield return Navigate(Local(0,1));yield return Route(new Vector3(12,-9.4f,382),new Vector3(12,-8.6f,374),new Vector3(12,-8,365));
            yield return Navigate(new Vector3(12,-8,311));yield return Route(new Vector3(12,-7.3f,301),new Vector3(12,-6.5f,293),new Vector3(12,-6,284));
            yield return Navigate(new Vector3(12,-6,191));yield return Route(new Vector3(12,-5.2f,179),new Vector3(12,-4.4f,171),new Vector3(12,-4,163));
            yield return Navigate(new Vector3(0,-4,85));yield return Route(new Vector3(0,-2.4f,74),new Vector3(0,-1,67),new Vector3(0,0,59));
            Require(session.Current==world.First.Region&&rpg.Inventory.Count("weapon.guardian-blade")==1&&fourth.BossDefeated&&fifth.BossDefeated&&first.IsComplete&&second.IsComplete&&third.IsComplete&&world.LoadCount==5,"backtrack stable state");Ownership();Pass("journey-five-region-reverse-persistent-state");sampleJourney=false;
        }
    }
}

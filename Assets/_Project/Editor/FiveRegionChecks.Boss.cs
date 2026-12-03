using System;
using System.Collections;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using TheHollowBelow.Stage;
using TheHollowBelow.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;

namespace TheHollowBelow.Editor
{
    public static partial class FiveRegionChecks
    {
        static Keyboard keyboard;static Mouse mouse;
        static void Devices(){if(keyboard!=null)return;keyboard=InputSystem.AddDevice<Keyboard>();mouse=InputSystem.AddDevice<Mouse>();}
        static void Button(ButtonControl button,bool down){using(StateEvent.From(button.device,out var evt)){button.WriteValueIntoEvent(down?1f:0f,evt);InputSystem.QueueEvent(evt);}InputSystem.Update();}
        static IEnumerator Windup(LastWarden boss,int index){for(int i=0;i<1500&&(boss.State!=EnemyState.Windup||boss.StrikeIndex!=index);i++)yield return null;Require(boss.State==EnemyState.Windup&&boss.StrikeIndex==index,"Heart windup "+index);}
        static void ResetBossFixture()
        {
            Time.timeScale=1;world.Fifth.Region.Restore(new RegionState());Place(Local(0,20));world.Fifth.Region.Enter();
            var hp=world.player.GetComponent<Health>();hp.ResetHealth();hp.ClearInvulnerability();world.player.GetComponent<EchoEnergy>().ResetEnergy();
        }
        static int TotalExperience(PlayerRpg rpg){int total=rpg.Experience;var thresholds=Field<int[]>(rpg,"levelThresholds");for(int i=0;i<rpg.Level-1&&i<thresholds.Length;i++)total+=thresholds[i];return total;}
        static IEnumerator BossTests()
        {
            Devices();var p=world.player;var hp=p.GetComponent<Health>();var rpg=p.GetComponent<PlayerRpg>();var energy=p.GetComponent<EchoEnergy>();var parry=p.GetComponent<ParrySystem>();var stage=(Stage05Progress)world.Fifth.Region.Status;var boss=stage.Boss;
            var saved=rpg.CaptureSession();ResetBossFixture();yield return Wait(3);
            Require(boss.Health.MaxHP==280&&boss.Health.Defense==2&&boss.PhaseThreshold==.5f&&Field<float>(boss,"transitionPause")==1.5f,"final boss authored balance");
            Require(boss.ArenaMin==new Vector2(3,413)&&boss.ArenaMax==new Vector2(21,432),"absolute Heart arena");
            var strikes=Field<LastWarden.Strike[]>(boss,"strikes");var powers=new[]{18,21,25};var ranges=new[]{2.4f,3,3.6f};var arcs=new[]{90f,190,360};var windups=new[]{.85f,1.15f,1.5f};var recovery=new[]{1.3f,1.6f,1.9f};var phase2=new[]{1.1f,1.35f,1.7f};
            for(int i=0;i<3;i++)Require(strikes[i].power==powers[i]&&strikes[i].range==ranges[i]&&strikes[i].arc==arcs[i]&&strikes[i].windup==windups[i]&&strikes[i].recovery==recovery[i]&&strikes[i].lastStandRecovery==phase2[i]&&strikes[i].parryable==(i!=2),"strike unchanged "+i);
            Require(!boss.Engaged&&boss.Health.TakeDamage(20)==0&&!stage.PreviewChoice(HollowEnding.Seal)&&world.Fifth.GetComponentsInChildren<Stage05Choice>().All(c=>!c.IsAvailable),"approach protected/no ending");Pass("Unremembered-balance-gates-target");
            Place(Local(0,32));yield return Windup(boss,0);Require(world.hud.PresentedBoss==boss&&world.hud.BossVisible&&boss.BossName=="The Unremembered","final boss HUD");
            float remaining=boss.StateRemaining;world.hud.SetPaused(true);yield return Wait(15);Require(!world.hud.BossVisible&&Mathf.Abs(remaining-boss.StateRemaining)<.02f&&!p.TryAttack(false),"pause timing");world.hud.SetPaused(false);
            int before=hp.CurrentHP;yield return Wait(70);Require(hp.CurrentHP==before-DamageCalculator.Calculate(18,p.GetComponent<PlayerStats>().Defense),"actual Memory Strike damage");
            hp.ResetHealth();hp.GrantInvulnerability(60);foreach(int i in new[]{1,2,0}){yield return Windup(boss,i);yield return Wait(2);while(boss.State==EnemyState.Windup)yield return null;}Pass("Unremembered-pattern-damage-HUD-pause");
            ResetBossFixture();Place(Local(0,32));yield return null;
            p.GetComponent<PlayerMemory>().TryCollect(AssetDatabase.LoadAssetAtPath<MemoryEchoDefinition>("Assets/_Project/ScriptableObjects/Memories/GuardianLastStand.asset"));Require(energy.CounterUnlocked,"existing Echo unlock");
            for(int i=0;i<2;i++)
            {
                hp.GrantInvulnerability(30);yield return Windup(boss,i);while(boss.StateRemaining>.1f)yield return null;hp.ClearInvulnerability();p.ResetCombat();p.transform.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(boss.transform.position-p.transform.position,Vector3.up));
                p.GetComponent<PlayerInput>().SwitchCurrentControlScheme(i==0?"KeyboardMouse":"Gamepad",i==0?new InputDevice[]{keyboard,mouse}:new InputDevice[]{pad});
                var button=i==0?(ButtonControl)keyboard.fKey:pad.leftShoulder;Button(button,true);yield return Wait(10);Button(button,false);
                Require(energy.Current==(i+1)*25&&boss.State==EnemyState.Staggered,"real final boss parry F/L1");
            }
            p.ResetCombat();p.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse",keyboard,mouse);before=boss.Health.CurrentHP;int atk=p.GetComponent<PlayerStats>().Attack;Button(keyboard.rKey,true);yield return null;Button(keyboard.rKey,false);yield return null;
            Require(energy.Current==0&&energy.CooldownRemaining>3.9f&&boss.Health.CurrentHP==before-DamageCalculator.Calculate(atk,2,2),"Echo damage/cost/cooldown");
            hp.GrantInvulnerability(30);yield return Windup(boss,2);while(boss.StateRemaining>.1f)yield return null;hp.ClearInvulnerability();p.ResetCombat();before=hp.CurrentHP;Require(parry.TryParry(),"Pulse attempted parry");yield return Wait(12);Require(hp.CurrentHP==before-DamageCalculator.Calculate(25,p.GetComponent<PlayerStats>().Defense),"Pulse unparryable");
            ResetBossFixture();Place(Local(0,32));yield return Windup(boss,0);while(boss.StateRemaining>.03f)yield return null;before=hp.CurrentHP;Require(p.TryDodge()&&!parry.TryParry(),"dodge exclusive");yield return Wait(12);Require(hp.CurrentHP==before,"dodge actual iframe");Pass("Unremembered-parry-Pulse-dodge-Echo");
            foreach(string name in new[]{"RustySword","Greatsword","BattleAxe","GuardianBlade"})
            {
                p.ResetCombat();var item=AssetDatabase.LoadAssetAtPath<ItemDefinition>(RpgStageSetup.ItemsPath+"/"+name+".asset");if(rpg.Inventory.Count(item.Id)==0)Require(rpg.Inventory.TryAdd(item,1),"weapon fixture slot");Require(rpg.TryEquip(Enumerable.Range(0,rpg.Inventory.Capacity).First(i=>rpg.Inventory[i].Item==item)),"equip "+name);
                foreach(bool heavy in new[]{false,true})
                {
                    ResetBossFixture();Place(Local(0,32));yield return Wait(3);hp.GrantInvulnerability(30);p.ResetCombat();Require(p.TryAttack(heavy),"weapon attack");
                    if(p.Style!=WeaponStyle.Sword){Require(!parry.TryParry(),"startup protected");while(p.IsWindingUp)yield return null;Require(!parry.TryParry(),"active protected");while(Time.time<Field<float>(p,"activeEnds"))yield return null;}
                    int sequence=p.AttackSequence;Require(parry.TryParry()&&p.State==CombatState.Parrying,"cancel exclusive");
                    Require(Mathf.Abs(Field<float>(parry,"activeUntil")-Time.time-.2f)<.001f&&Mathf.Abs(Field<float>(parry,"recoverUntil")-Time.time-.45f)<.001f&&Mathf.Abs(Field<float>(parry,"ready")-Time.time-1)<.001f,".20/.25/1 timers");
                    int bossHp=boss.Health.CurrentHP;yield return Wait(65);Require(boss.Health.CurrentHP==bossHp&&p.AttackSequence==sequence&&!p.ComboBuffered,"cancel no late damage/replay");
                }
                Pass("Heart-weapon-cancel-"+name);
            }
            rpg.RestoreSession(saved);ResetBossFixture();Place(Local(0,32));yield return Wait(3);hp.GrantInvulnerability(30);boss.Health.TakeDamage(140);yield return null;
            Require(boss.Phase==2&&boss.TransitionCount==1&&boss.IsTransitioning&&stage.Feedback.Contains("UNRAVELING"),"phase2 threshold once");yield return Wait(70);Require(boss.IsTransitioning,"transition pause");yield return Wait(35);
            hp.ClearInvulnerability();hp.TakeDamage(10000);yield return Wait(90);Require(!boss.Engaged&&!stage.BossDefeated&&boss.Health.CurrentHP==280&&!world.hud.BossVisible,"death phase2 reset");Pass("Unremembered-phase2-death-reset");
            ResetBossFixture();Place(Local(0,32));yield return Wait(3);int exp=TotalExperience(rpg),seen=1;
            for(int i=0;i<12000&&!boss.Health.IsDead;i++)
            {
                seen=Mathf.Max(seen,boss.Phase);if(boss.State==EnemyState.Windup&&boss.StateRemaining<.04f&&p.State==CombatState.Normal)p.TryDodge();
                if((boss.State==EnemyState.Recovery||boss.State==EnemyState.Staggered||boss.IsTransitioning)&&p.State==CombatState.Normal){Place(boss.transform.position+Vector3.back*1.7f);p.TryAttack(false);}
                Require(!hp.IsDead,"basic-only final boss driver survival");yield return null;
            }
            Require(boss.Health.IsDead&&seen==2&&stage.BossDefeated&&boss.State==EnemyState.Dead&&!boss.GetComponent<UnityEngine.AI.NavMeshAgent>().enabled&&boss.GetComponentsInChildren<Collider>().All(c=>!c.enabled),"actual basic-only victory cleanup");
            Require(TotalExperience(rpg)==exp+25&&!world.hud.BossVisible,"one EXP reward/HUD cleanup");yield return Wait(120);Require(world.Fifth.GetComponentInChildren<StageGate>().IsOpen&&!boss.GetComponentInChildren<LineRenderer>(true).enabled,"final gate/telegraph cleanup");
            Require(world.Fifth.GetComponentsInChildren<Stage05Choice>().All(c=>c.IsAvailable),"both choices unlocked");Pass("Unremembered-basic-only-two-phase-defeat");Ownership();
        }
    }
}

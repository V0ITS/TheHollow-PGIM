using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using TheHollowBelow.Stage;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.LowLevel;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static partial class FourRegionChecks
    {
        static Keyboard keyboard;static Mouse mouse;static DualShockGamepad ds4;
        static T Field<T>(object obj,string name)=>(T)obj.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(obj);
        static void Button(ButtonControl button,bool down)
        {using(StateEvent.From(button.device,out var evt)){button.WriteValueIntoEvent(down?1f:0f,evt);InputSystem.QueueEvent(evt);}InputSystem.Update();}
        static void Devices(){if(keyboard!=null)return;keyboard=InputSystem.AddDevice<Keyboard>();mouse=InputSystem.AddDevice<Mouse>();ds4=InputSystem.AddDevice<DualShockGamepad>();}
        static void Place(Vector3 position)
        {
            Require(!tracing,"fixture placement forbidden during route");var p=world.player;var body=p.GetComponent<CharacterController>();body.enabled=false;
            p.transform.SetPositionAndRotation(position,Quaternion.identity);body.enabled=true;p.ResetCombat();Physics.SyncTransforms();world.gameplayCamera.GetComponent<IsometricCameraFollow>().SnapToTarget();
        }
        static Vector3 Local(float x,float z)=>world.Fourth.transform.position+new Vector3(x,.05f,z);
        static IEnumerator Windup(LastWarden boss,int index)
        {for(int i=0;i<1200&&(boss.State!=EnemyState.Windup||boss.StrikeIndex!=index);i++)yield return null;Require(boss.State==EnemyState.Windup&&boss.StrikeIndex==index,"Warden windup "+index);}
        static void ResetBossFixture()
        {
            world.Fourth.Region.Restore(new TheHollowBelow.World.RegionState());Place(Local(0,20));world.Fourth.Region.Enter();
            var hp=world.player.GetComponent<Health>();hp.ResetHealth();hp.ClearInvulnerability();world.player.GetComponent<EchoEnergy>().ResetEnergy();
        }
        static IEnumerator BossTests()
        {
            Debug.Log("HOLLOW_14D_B_FIXTURES_BEGIN: repositioning permitted only in isolated combat fixtures");Devices();
            var p=world.player;var hp=p.GetComponent<Health>();var rpg=p.GetComponent<PlayerRpg>();var energy=p.GetComponent<EchoEnergy>();var parry=p.GetComponent<ParrySystem>();
            var stage=(Stage04Progress)world.Fourth.Region.Status;var boss=stage.Boss;var gate=world.Fourth.GetComponentInChildren<StageGate>();
            var initialRpg=rpg.CaptureSession();ResetBossFixture();yield return Wait(3);
            Require(boss.Health.MaxHP==240&&boss.Health.Defense==2&&Field<float>(boss,"speed")==2.4f&&boss.PhaseThreshold==.5f&&Field<float>(boss,"transitionPause")==1.5f,"authored balance");
            Require(boss.ArenaMin==new Vector2(3,333)&&boss.ArenaMax==new Vector2(21,352),"absolute arena");
            var strikes=Field<LastWarden.Strike[]>(boss,"strikes");
            var powers=new[]{16,19,25};var ranges=new[]{2.4f,2.8f,3f};var arcs=new[]{90f,160,65};var windups=new[]{.8f,1.05f,1.25f};var recoveries=new[]{1.2f,1.5f,1.8f};var last=new[]{1f,1.25f,1.8f};
            for(int i=0;i<3;i++)Require(strikes[i].power==powers[i]&&strikes[i].range==ranges[i]&&strikes[i].arc==arcs[i]&&strikes[i].windup==windups[i]&&strikes[i].recovery==recoveries[i]&&strikes[i].lastStandRecovery==last[i]&&strikes[i].parryable==(i!=2),"strike baseline "+i);
            Require(!boss.Engaged&&boss.Health.TakeDamage(20)==0&&!stage.TryCollectSword()&&!stage.CompleteStage(),"approach no chip/reward/completion");
            Place(Local(0,32));yield return Windup(boss,0);Require(world.hud.PresentedBoss==boss&&world.hud.BossVisible&&boss.BossName=="The Last Warden","existing boss HUD bound");
            float remaining=boss.StateRemaining;world.hud.SetPaused(true);yield return Wait(15);Require(!world.hud.BossVisible&&Mathf.Abs(remaining-boss.StateRemaining)<.02f&&!p.TryAttack(false),"pause boss HUD/timing");world.hud.SetPaused(false);yield return null;
            p.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse",keyboard,mouse);Button(keyboard.tabKey,true);yield return null;Button(keyboard.tabKey,false);yield return null;
            Require(world.hud.InventoryOpen&&!world.hud.BossVisible,"inventory hides boss HUD");Button(keyboard.tabKey,true);yield return null;Button(keyboard.tabKey,false);yield return Wait(2);Require(!world.hud.InventoryOpen&&world.hud.BossVisible,"inventory close restores boss HUD");
            var extra=new GameObject("14D extra player collider",typeof(BoxCollider));extra.transform.SetParent(p.transform,false);extra.transform.localPosition=Vector3.up;
            int hpBefore=hp.CurrentHP;yield return Wait(70);Require(hp.CurrentHP==hpBefore-DamageCalculator.Calculate(16,p.GetComponent<PlayerStats>().Defense),"Slash one incoming damage despite extra collider");Object.Destroy(extra);
            hp.ResetHealth();hp.GrantInvulnerability(60);var pattern=new[]{1,2,0};foreach(int index in pattern){yield return Windup(boss,index);yield return Wait(2);while(boss.State==EnemyState.Windup)yield return null;}
            hp.ClearInvulnerability();ResetBossFixture();Place(Local(0,32));yield return null;
            // Obtain the existing unlock from the existing memory system; energy itself comes from real Warden parries.
            p.GetComponent<PlayerMemory>().TryCollect(AssetDatabase.LoadAssetAtPath<MemoryEchoDefinition>("Assets/_Project/ScriptableObjects/Memories/GuardianLastStand.asset"));
            Require(energy.CounterUnlocked,"existing Guardian memory unlock");
            for(int attempt=0;attempt<2;attempt++)
            {
                hp.GrantInvulnerability(30);yield return Windup(boss,attempt);while(boss.StateRemaining>.1f)yield return null;hp.ClearInvulnerability();p.ResetCombat();
                p.transform.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(boss.transform.position-p.transform.position,Vector3.up));
                p.GetComponent<PlayerInput>().SwitchCurrentControlScheme(attempt==0?"KeyboardMouse":"Gamepad",attempt==0?new InputDevice[]{keyboard,mouse}:new InputDevice[]{ds4});
                var button=attempt==0?(ButtonControl)keyboard.fKey:ds4.leftShoulder;Button(button,true);yield return Wait(10);Button(button,false);
                Require(energy.Current==(attempt+1)*25&&boss.State==EnemyState.Staggered,"real F/L1 parry energy/stagger");
            }
            p.ResetCombat();p.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse",keyboard,mouse);int before=boss.Health.CurrentHP;int atk=p.GetComponent<PlayerStats>().Attack;
            Button(keyboard.rKey,true);yield return null;Button(keyboard.rKey,false);yield return null;
            Require(energy.Current==0&&energy.CooldownRemaining>3.9f&&boss.Health.CurrentHP==before-DamageCalculator.Calculate(atk,2,2),"R Echo actual damage/cost50/cooldown4");Require(!parry.TryParry(),"Echo cannot cancel");
            hp.GrantInvulnerability(30);yield return Windup(boss,2);while(boss.StateRemaining>.1f)yield return null;hp.ClearInvulnerability();p.ResetCombat();before=hp.CurrentHP;Require(parry.TryParry(),"Judgment parry attempt");yield return Wait(12);
            Require(hp.CurrentHP==before-DamageCalculator.Calculate(25,p.GetComponent<PlayerStats>().Defense)&&energy.Current==0,"Judgment unparryable");
            ResetBossFixture();Place(Local(0,32));yield return Windup(boss,0);while(boss.StateRemaining>.03f)yield return null;before=hp.CurrentHP;Require(p.TryDodge(),"dodge");Require(!parry.TryParry(),"dodge cannot cancel");yield return Wait(12);Require(hp.CurrentHP==before,"real dodge iframe");
            ResetBossFixture();Place(Local(0,32));yield return Windup(boss,0);
            var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.name="14D LOS fixture";wall.transform.position=Local(0,33)+Vector3.up;wall.transform.localScale=new Vector3(5,2,.15f);Physics.SyncTransforms();before=hp.CurrentHP;
            yield return Wait(80);Require(hp.CurrentHP==before,"incoming LOS");before=boss.Health.CurrentHP;p.ResetCombat();Require(p.TryAttack(false),"outgoing LOS attack");yield return Wait(35);Require(boss.Health.CurrentHP==before,"outgoing LOS");Object.Destroy(wall);yield return null;
            ResetBossFixture();Place(Local(0,32));yield return Wait(3);hp.GrantInvulnerability(30);
            var extraBoss=new GameObject("14D extra boss collider",typeof(BoxCollider));extraBoss.transform.SetParent(boss.transform,false);extraBoss.transform.localPosition=Vector3.up;Physics.SyncTransforms();
            before=boss.Health.CurrentHP;p.ResetCombat();Require(p.TryAttack(false),"basic");yield return Wait(35);Require(boss.Health.CurrentHP==before-DamageCalculator.Calculate(atk,2),"basic duplicate collider resolution");
            before=boss.Health.CurrentHP;p.ResetCombat();Require(p.TryAttack(true),"heavy");yield return Wait(40);Require(boss.Health.CurrentHP==before-DamageCalculator.Calculate(atk,2,1.8f),"heavy formula");Object.Destroy(extraBoss);
            Debug.Log("HOLLOW_14D_B_COMBAT_OK: actual two-device parry/Echo/Judgment/dodge/LOS/dedup");
            // Explicit threshold fixture, separate from basic-only victory below.
            boss.Health.TakeDamage(boss.Health.CurrentHP-120);yield return null;Require(boss.Phase==2&&boss.TransitionCount==1&&boss.IsTransitioning&&stage.Feedback.Contains("LAST STAND"),"50 percent transition");
            before=hp.CurrentHP;yield return Wait(70);Require(boss.IsTransitioning&&hp.CurrentHP==before,"transition pause");yield return Wait(35);
            foreach(int index in new[]{0,1,0,2}){yield return Windup(boss,index);while(boss.State==EnemyState.Windup)yield return null;}
            Require(boss.TransitionCount==1,"phase transition once");
            Require(world.hud.PresentedBoss.Phase==2&&world.hud.PresentedBoss.Health.CurrentHP==boss.Health.CurrentHP,"HUD phase2/HP authoritative");
            hp.ClearInvulnerability();hp.TakeDamage(10000);yield return Wait(90);Require(!world.hud.BossVisible&&!boss.Engaged&&boss.Phase==1&&boss.Health.CurrentHP==240,"phase2 death clears encounter and HUD");
            ResetBossFixture();Place(Local(0,32));yield return Windup(boss,0);hp.ClearInvulnerability();hp.TakeDamage(10000);yield return Wait(90);Require(!boss.Engaged&&!stage.BossDefeated,"windup death no ghost attack");
            ResetBossFixture();Place(Local(0,32));yield return Wait(3);
            int comboStart=p.AttackSequence;hp.GrantInvulnerability(30);Require(p.TryAttack(false),"combo opener");
            for(int step=0;step<2;step++){while(p.StrikeElapsed<p.ComboStep.bufferOpen+.02f)yield return null;Require(p.TryAttack(false),"combo buffer");for(int i=0;i<120&&p.ComboStepIndex==step;i++)yield return null;Require(p.ComboStepIndex==step+1,"combo next step");}
            while(p.State==CombatState.Attacking)yield return null;Require(p.AttackSequence==comboStart+3&&boss.Health.CurrentHP<240,"real combo damage");
            yield return WeaponCancelTests(boss);
            yield return BufferSafetyTests();
            rpg.RestoreSession(initialRpg);ResetBossFixture();yield return Wait(3);Place(Local(0,32));int expBefore=TotalExperience(rpg),phaseSeen=1;
            for(int i=0;i<12000&&!boss.Health.IsDead;i++)
            {
                phaseSeen=Mathf.Max(phaseSeen,boss.Phase);
                if(boss.State==EnemyState.Windup&&boss.StateRemaining<.04f&&p.State==CombatState.Normal)p.TryDodge();
                if((boss.State==EnemyState.Recovery||boss.State==EnemyState.Staggered||boss.IsTransitioning)&&p.State==CombatState.Normal)
                {Place(boss.transform.position+Vector3.back*1.7f);p.TryAttack(false);}
                Require(!hp.IsDead,"basic-only driver survival");yield return null;
            }
            Require(boss.Health.IsDead&&phaseSeen==2&&stage.BossDefeated&&boss.State==EnemyState.Dead&&!boss.GetComponent<NavMeshAgent>().enabled&&boss.GetComponentsInChildren<Collider>().All(c=>!c.enabled),"basic-only two-phase victory cleanup");
            Require(TotalExperience(rpg)==expBefore+25&&stage.Feedback==Stage04Progress.Revelation&&!stage.CompleteStage()&&!world.hud.BossVisible,"EXP25/revelation/reward required/HUD hidden");before=hp.CurrentHP;yield return Wait(120);Require(hp.CurrentHP==before&&gate.IsOpen&&!boss.GetComponentInChildren<LineRenderer>(true).enabled,"postdeath cleanup");
            yield return PickupFixture(false,true);Require(stage.CompleteStage()&&Time.timeScale==1&&!stage.CompleteStage(),"world complete once without freeze");
            Ownership();Debug.Log("HOLLOW_14D_B_BASIC_ONLY_VICTORY_OK");
        }
        static int TotalExperience(PlayerRpg rpg){int total=rpg.Experience;var thresholds=Field<int[]>(rpg,"levelThresholds");for(int i=0;i<rpg.Level-1&&i<thresholds.Length;i++)total+=thresholds[i];return total;}
        static IEnumerator PickupFixture(bool keyboardInput,bool fullInventory)
        {
            Devices();var p=world.player;var rpg=p.GetComponent<PlayerRpg>();var stage=(Stage04Progress)world.Fourth.Region.Status;
            var sword=world.Fourth.GetComponentInChildren<Stage04Sword>();Place(Local(0,44.5f));yield return Wait(3);
            if(fullInventory)
            {
                var saved=rpg.CaptureSession();var rusty=AssetDatabase.LoadAssetAtPath<ItemDefinition>(RpgStageSetup.ItemsPath+"/RustySword.asset");while(rpg.Inventory.TryAdd(rusty,1)){}
                Require(!stage.TryCollectSword()&&!stage.SwordCollected&&sword.IsAvailable,"full inventory collectible retry");rpg.RestoreSession(saved);
            }
            p.GetComponent<PlayerInput>().SwitchCurrentControlScheme(keyboardInput?"KeyboardMouse":"Gamepad",keyboardInput?new InputDevice[]{keyboard,mouse}:new InputDevice[]{ds4});var button=keyboardInput?(ButtonControl)keyboard.eKey:ds4.buttonWest;
            Button(button,true);yield return null;Button(button,false);yield return Wait(2);
            Require(stage.SwordCollected&&rpg.Inventory.Count("weapon.guardian-blade")==1&&!stage.TryCollectSword()&&!sword.IsAvailable,"actual E/Square pickup once");
            int slot=Enumerable.Range(0,rpg.Inventory.Capacity).Single(i=>rpg.Inventory[i].Item?.Id=="weapon.guardian-blade");int baseline=10+rpg.Level-1;
            Require(rpg.TryEquip(slot)&&rpg.TryEquip(slot)&&p.GetComponent<PlayerStats>().Attack==baseline+4&&world.hud.InventorySlotText(slot).Contains("Guardian"),"Guardian exact +4/no stacking/UI slot");
            var dummy=new GameObject("14D Guardian damage fixture",typeof(Health),typeof(BoxCollider));dummy.transform.position=p.transform.position+Vector3.forward*1.3f;dummy.GetComponent<BoxCollider>().center=Vector3.up*.9f;dummy.GetComponent<Health>().Defense=2;Physics.SyncTransforms();
            Require(p.TryAttack(false),"Guardian basic");yield return Wait(35);Require(dummy.GetComponent<Health>().CurrentHP==100-DamageCalculator.Calculate(baseline+4,2),"Guardian actual damage");Object.Destroy(dummy);p.ResetCombat();yield return null;
        }
        static IEnumerator WeaponCancelTests(LastWarden boss)
        {
            var p=world.player;var rpg=p.GetComponent<PlayerRpg>();var hp=p.GetComponent<Health>();var parry=p.GetComponent<ParrySystem>();var saved=rpg.CaptureSession();
            foreach(string name in new[]{"RustySword","Greatsword","BattleAxe","GuardianBlade"})
            {
                p.ResetCombat();var item=AssetDatabase.LoadAssetAtPath<ItemDefinition>(RpgStageSetup.ItemsPath+"/"+name+".asset");if(rpg.Inventory.Count(item.Id)==0)Require(rpg.Inventory.TryAdd(item,1),"weapon fixture slot");
                int slot=Enumerable.Range(0,rpg.Inventory.Capacity).First(i=>rpg.Inventory[i].Item==item);Require(rpg.TryEquip(slot),"equip "+name);
                foreach(bool heavy in new[]{false,true})
                {
                    ResetBossFixture();Place(Local(0,32));yield return Wait(3);hp.GrantInvulnerability(30);p.ResetCombat();Require(p.TryAttack(heavy),"weapon attack "+name);
                    if(p.Style!=WeaponStyle.Sword){Require(!parry.TryParry(),"startup protected");while(p.IsWindingUp)yield return null;Require(!parry.TryParry(),"active protected");while(Time.time<Field<float>(p,"activeEnds"))yield return null;}
                    int serial=p.AttackSequence;Require(parry.TryParry()&&p.State==CombatState.Parrying,"recovery cancel "+name);
                    Require(Mathf.Abs(Field<float>(parry,"activeUntil")-Time.time-.2f)<.001f&&Mathf.Abs(Field<float>(parry,"recoverUntil")-Time.time-.45f)<.001f&&Mathf.Abs(Field<float>(parry,"ready")-Time.time-1)<.001f,"exact .20/.25/1 timers");
                    yield return Wait(65);Require(p.AttackSequence==serial&&!p.ComboBuffered,"no stale attack after cancel");
                }
                if(p.Style!=WeaponStyle.Sword)
                {
                    ResetBossFixture();Place(Local(0,32));yield return Wait(3);hp.GrantInvulnerability(30);p.ResetCombat();Require(p.TryAttack(true),"buffer attack");while(Time.time<Field<float>(p,"activeEnds")-.065f)yield return null;
                    p.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse",keyboard,mouse);int starts=0;Action started=()=>starts++;parry.OnStarted+=started;Button(keyboard.fKey,true);yield return null;Button(keyboard.fKey,false);
                    Require(Field<bool>(parry,"buffered")&&p.State==CombatState.Attacking,"100ms boundary buffered");yield return Wait(70);parry.OnStarted-=started;Require(starts==1&&!Field<bool>(parry,"buffered"),"buffer consumed once");
                }
                Debug.Log("HOLLOW_14D_WEAPON_CANCEL_OK "+name);
            }
            rpg.RestoreSession(saved);ResetBossFixture();yield return null;
        }
        static IEnumerator BufferSafetyTests()
        {
            var p=world.player;var hp=p.GetComponent<Health>();var rpg=p.GetComponent<PlayerRpg>();var parry=p.GetComponent<ParrySystem>();var saved=rpg.CaptureSession();
            var item=AssetDatabase.LoadAssetAtPath<ItemDefinition>(RpgStageSetup.ItemsPath+"/Greatsword.asset");if(rpg.Inventory.Count(item.Id)==0)Require(rpg.Inventory.TryAdd(item,1),"buffer style");
            p.ResetCombat();Require(rpg.TryEquip(Enumerable.Range(0,rpg.Inventory.Capacity).First(i=>rpg.Inventory[i].Item==item)),"buffer equip");
            var stun=p.gameObject.AddComponent<StaggerSystem>();p.enabled=false;p.enabled=true;
            p.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse",keyboard,mouse);
            foreach(string mode in new[]{"early-expired","stall-expired","pause","stun","death","reset","disable","input-disable","suppression","weapon-switch"})
            {
                ResetBossFixture();Place(Local(0,20));yield return Wait(3);p.ResetCombat();Require(p.TryAttack(true),"buffer safety attack "+mode);
                if(mode!="early-expired")while(Time.time<Field<float>(p,"activeEnds")-.065f)yield return null;
                int starts=0;Action started=()=>starts++;parry.OnStarted+=started;Button(keyboard.fKey,true);yield return null;Button(keyboard.fKey,false);
                Require(Field<bool>(parry,"buffered")== (mode!="early-expired"),"buffer eligibility "+mode);
                if(mode=="stall-expired")Time.captureDeltaTime=.15f;
                if(mode=="pause")Time.timeScale=0;
                if(mode=="stun"){stun.Apply();Require(!parry.TryParry(),"stun protected");}
                if(mode=="death"){hp.ClearInvulnerability();hp.TakeDamage(10000);Require(!parry.TryParry(),"dead protected");}
                if(mode=="reset")p.ResetCombat();if(mode=="disable")p.enabled=false;
                if(mode=="input-disable")p.GetComponent<PlayerInputHandler>().enabled=false;
                if(mode=="suppression")p.SuppressActionsThisFrame();
                int previous=-1;
                if(mode=="weapon-switch"){Require(!rpg.TryEquip(0),"normal equip prohibited midstrike");previous=rpg.Inventory.EquippedSlot;typeof(Inventory).GetProperty("EquippedSlot").SetValue(rpg.Inventory,0);}
                yield return Wait(3);Time.captureDeltaTime=1f/60;Time.timeScale=1;
                if(previous>=0)typeof(Inventory).GetProperty("EquippedSlot").SetValue(rpg.Inventory,previous);
                p.enabled=true;p.GetComponent<PlayerInputHandler>().enabled=true;hp.ResetHealth();stun.ResetStagger();yield return Wait(140);
                parry.OnStarted-=started;Require(starts==0&&!Field<bool>(parry,"buffered"),"no stale replay "+mode);Debug.Log("HOLLOW_14D_BUFFER_SAFETY_OK "+mode);
            }
            Object.Destroy(stun);p.ResetCombat();rpg.RestoreSession(saved);yield return null;
        }
    }
}

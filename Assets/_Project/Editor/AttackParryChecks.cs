using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TheHollowBelow.Player;
using TheHollowBelow.Combat;
using TheHollowBelow.RPG;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.LowLevel;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static class AttackParryChecks
    {
        const string Flag="Hollow.AttackParry15B";
        static readonly Stack<IEnumerator> routines=new Stack<IEnumerator>();
        static bool Baseline=>Environment.GetCommandLineArgs().Contains("-hollow15BBaseline");
        static string Evidence {get{var a=Environment.GetCommandLineArgs();int i=Array.IndexOf(a,"-hollowRun");return (a.Contains("-hollow15F")?"Docs/Evidence/Phase15F/":a.Contains("-hollow15E")?"Docs/Evidence/Phase15E/":a.Contains("-hollow15D2")?"Docs/Evidence/Phase15D2/":a.Contains("-hollow15D1")?"Docs/Evidence/Phase15D1/":a.Contains("-hollow15D")?"Docs/Evidence/Phase15D/":a.Contains("-hollow14E")?"Docs/Evidence/Phase14E/":a.Contains("-hollow14D")?"Docs/Evidence/Phase14D/":"Docs/Evidence/Phase15B/")+(i>=0?a[i+1]:"interactive");}}
        static PlayerCombat p;static ParrySystem parry;static PlayerRpg rpg;static Health hp;
        static Keyboard keyboard;static Mouse mouse;static DualShockGamepad pad;static ButtonControl button;
        static int frame,starts;static double deadline;static bool failed,measuring;static string label;
        static double received,stateAt,poseAt;static float receivedScaled,stateScaled,poseScaled;static Quaternion entryHand;static Vector3 entryPosition;
        static Transform hand;static HumanoidAnimation animation;
        static double bufferedAt;static float bufferedScaled;static bool extended;
        public static void Run(){Directory.CreateDirectory(Evidence);EditorSceneManager.OpenScene(Stage01Generator.ScenePath);SessionState.SetBool(Flag,true);Attach();EditorApplication.EnterPlaymode();}
        [InitializeOnLoadMethod]static void Attach()
        {
            if(!SessionState.GetBool(Flag,false))return;deadline=EditorApplication.timeSinceStartup+600;
            EditorApplication.playModeStateChanged-=State;EditorApplication.playModeStateChanged+=State;EditorApplication.update-=Watch;EditorApplication.update+=Watch;
            Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;
        }
        static void Log(string m,string s,LogType t){if(t==LogType.Exception||t==LogType.Error||t==LogType.Assert)failed=true;}
        static void Watch(){if(failed||EditorApplication.timeSinceStartup>deadline)Finish(false);}
        static void State(PlayModeStateChange c)
        {
            if(c!=PlayModeStateChange.EnteredPlayMode)return;frame=-1;Time.captureDeltaTime=1f/60;
            InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keyboard=InputSystem.AddDevice<Keyboard>();mouse=InputSystem.AddDevice<Mouse>();pad=InputSystem.AddDevice<DualShockGamepad>();
            routines.Clear();routines.Push(Tests());var loop=PlayerLoop.GetCurrentPlayerLoop();
            for(int i=0;i<loop.subSystemList.Length;i++)if(loop.subSystemList[i].type==typeof(UnityEngine.PlayerLoop.PostLateUpdate))
            {var list=loop.subSystemList[i].subSystemList.ToList();list.Add(new PlayerLoopSystem{type=typeof(AttackParryChecks),updateDelegate=Advance});loop.subSystemList[i].subSystemList=list.ToArray();}PlayerLoop.SetPlayerLoop(loop);
        }
        static void Advance()
        {
            if(!SessionState.GetBool(Flag,false)||frame==Time.frameCount)return;frame=Time.frameCount;
            try
            {
                if(extended&&measuring&&bufferedAt<0&&Field<bool>(parry,"buffered"))
                {bufferedAt=Time.realtimeSinceStartupAsDouble;bufferedScaled=Time.time;}
                if(measuring&&stateAt>=0&&poseAt<0&&p.State==CombatState.Parrying&&animation.Motion=="Sword_Block"&&
                    (Quaternion.Angle(entryHand,hand.localRotation)>.1f||Vector3.Distance(entryPosition,hand.localPosition)>.0001f))
                {poseAt=Time.realtimeSinceStartupAsDouble;poseScaled=Time.time;}
                InputSystem.Update();while(routines.Count>0){var current=routines.Peek();if(!current.MoveNext()){routines.Pop();continue;}if(current.Current is IEnumerator child){routines.Push(child);continue;}break;}if(routines.Count==0)Finish(!failed);
            }
            catch(Exception ex){Debug.LogException(ex);Finish(false);}
        }
        static void Finish(bool ok){if(!SessionState.GetBool(Flag,false))return;SessionState.SetBool(Flag,false);Time.timeScale=1;Debug.Log(ok?(Baseline?"HOLLOW_15B_BASELINE_OK":"HOLLOW_15B_FOCUSED_OK"):"HOLLOW_15B_FOCUSED_FAILED");EditorApplication.Exit(ok?0:1);}
        static void Require(bool ok,string why){if(!ok)throw new Exception("ATTACK_PARRY15B_FAILED: "+why);}
        static IEnumerator Wait(int n){for(int i=0;i<n;i++)yield return null;}
        static void Button(bool down){using(StateEvent.From(button.device,out var evt)){button.WriteValueIntoEvent(down?1f:0f,evt);InputSystem.QueueEvent(evt);}InputSystem.Update();}
        static void Move(int device,bool on){if(device==0){using(StateEvent.From(keyboard,out var evt)){keyboard.wKey.WriteValueIntoEvent(on?1f:0f,evt);InputSystem.QueueEvent(evt);}}else InputSystem.QueueDeltaStateEvent(pad.leftStick,on?new Vector2(0,.4f):Vector2.zero);InputSystem.Update();}
        static void Started(){starts++;if(!measuring)return;stateAt=Time.realtimeSinceStartupAsDouble;stateScaled=Time.time;entryHand=hand.localRotation;entryPosition=hand.localPosition;}
        static IEnumerator Probe(string name,bool expect)
        {
            label=name;received=stateAt=poseAt=-1;measuring=true;Button(true);yield return Wait(2);Button(false);yield return Wait(38);
            Require(received>=0,"actual action performed "+name);Require((stateAt>=0)==expect,"input acceptance "+name);
            if(expect)Require(poseAt>=stateAt&&poseScaled-stateScaled<.06f,"actual bone changed promptly "+name);
            string row=$"{name}\t{(stateAt<0?"discarded":"accepted")}\t{(stateAt<0?"NA":((stateAt-received)*1000).ToString("F3"))}\t{(poseAt<0?"NA":((poseAt-received)*1000).ToString("F3"))}\t{(stateAt<0?"NA":((stateScaled-receivedScaled)*1000).ToString("F3"))}\t{(poseAt<0?"NA":((poseScaled-receivedScaled)*1000).ToString("F3"))}";
            File.AppendAllText(Evidence+"/timings.tsv",row+"\n");Debug.Log("15B_TIMING "+row);measuring=false;
        }
        static IEnumerator Tests()
        {
            yield return Wait(20);p=Object.FindAnyObjectByType<PlayerCombat>();parry=p.GetComponent<ParrySystem>();rpg=p.GetComponent<PlayerRpg>();hp=p.GetComponent<Health>();
            foreach(var enemy in Object.FindObjectsByType<TheHollowBelow.Enemies.EnemyBrain>())enemy.Health.TakeDamage(999);
            WeaponStylesSetup.Grant();var guardian=AssetDatabase.LoadAssetAtPath<ItemDefinition>(RpgStageSetup.ItemsPath+"/GuardianBlade.asset");Require(rpg.Inventory.TryAdd(guardian,1),"guardian fixture");
            animation=p.GetComponent<HumanoidAnimation>();hand=p.GetComponent<QuaterniusPresentation>().model.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.RightHand);
            parry.OnStarted+=Started;p.GetComponent<PlayerInput>().actions.FindAction("Gameplay/Parry").performed+=ctx=>{if(measuring&&received<0){received=Time.realtimeSinceStartupAsDouble;receivedScaled=Time.time;}};
            File.WriteAllText(Evidence+"/timings.tsv","case\tresult\treceived_state_wall_ms\treceived_actual_pose_wall_ms\treceived_state_sim_ms\treceived_actual_pose_sim_ms\n");
            foreach(string weapon in new[]{"RustySword","Greatsword","BattleAxe","GuardianBlade"})
            {
                Stage04Checks.Position(p,new Vector3(0,.05f,5));yield return Wait(2);
                var item=AssetDatabase.LoadAssetAtPath<ItemDefinition>(RpgStageSetup.ItemsPath+"/"+weapon+".asset");int slot=Enumerable.Range(0,rpg.Inventory.Capacity).First(i=>rpg.Inventory[i].Item==item);Require(rpg.TryEquip(slot),"equip "+weapon);
                for(int device=0;device<2;device++)
                {
                    p.GetComponent<PlayerInput>().SwitchCurrentControlScheme(device==0?"KeyboardMouse":"Gamepad",device==0?new InputDevice[]{keyboard,mouse}:new InputDevice[]{pad});button=device==0?(ButtonControl)keyboard.fKey:pad.leftShoulder;
                    string prefix=weapon+"-"+(device==0?"F":"L1");p.ResetCombat();yield return Wait(12);yield return Probe(prefix+"-idle",true);
                    p.ResetCombat();Move(device,true);yield return Wait(8);yield return Probe(prefix+"-movement",true);
                    Move(device,false);
                    foreach(bool heavy in new[]{false,true})
                    {
                        p.ResetCombat();yield return Wait(2);Require(p.TryAttack(heavy),"attack fixture");
                        float boundary=p.Style==WeaponStyle.Sword?0:p.CurrentStrike.windup+p.CurrentStrike.active;
                        if(p.Style==WeaponStyle.Sword)yield return Wait(2);else while(p.StrikeElapsed<boundary+.033f)yield return null;
                        Require(p.State==CombatState.Attacking,"probe inside recovery");yield return Probe(prefix+(heavy?"-heavy":"-basic")+"-recovery",!Baseline);
                    }
                }
            }
            if(!Baseline){yield return ExtendedTimings();yield return Focused();}
        }
        static string Millis(double value)=>value.ToString("F3",System.Globalization.CultureInfo.InvariantCulture);
        static IEnumerator ExtendedTimings()
        {
            File.WriteAllText(Evidence+"/timings-extended.tsv","case\tresult\tinput_state_wall_ms\tstate_pose_wall_ms\ttotal_wall_ms\tbuffer_wait_wall_ms\tinput_state_sim_ms\tstate_pose_sim_ms\ttotal_sim_ms\tbuffer_wait_sim_ms\tinput_buffer_observed_sim_ms\tobservation_sim_ms\n");
            foreach(string weapon in new[]{"Greatsword","BattleAxe"})
            {
                p.ResetCombat();yield return Wait(2);Stage04Checks.Position(p,new Vector3(0,.05f,5));yield return Wait(2);
                var item=AssetDatabase.LoadAssetAtPath<ItemDefinition>(RpgStageSetup.ItemsPath+"/"+weapon+".asset");int slot=Enumerable.Range(0,rpg.Inventory.Capacity).First(i=>rpg.Inventory[i].Item==item);Require(rpg.TryEquip(slot),"extended equip");
                for(int device=0;device<2;device++)foreach(bool accept in new[]{true,false})
                {
                    p.GetComponent<PlayerInput>().SwitchCurrentControlScheme(device==0?"KeyboardMouse":"Gamepad",device==0?new InputDevice[]{keyboard,mouse}:new InputDevice[]{pad});button=device==0?(ButtonControl)keyboard.fKey:pad.leftShoulder;
                    p.ResetCombat();yield return Wait(3);Require(p.TryAttack(true),"extended heavy fixture");
                    float boundary=Field<float>(p,"activeEnds");
                    if(accept)while(Time.time<boundary-.065f)yield return null;
                    else Require(p.IsWindingUp&&boundary-Time.time>.1f,"rejected startup outside buffer");
                    int count=starts;received=stateAt=poseAt=bufferedAt=-1;extended=measuring=true;
                    label=weapon+"-"+(device==0?"F":"L1")+(accept?"-buffered-active":"-rejected-startup");
                    Button(true);yield return Wait(1);Button(false);
                    Require(received>=0,"extended actual InputAction performed");
                    Require(stateAt<0&&p.State==CombatState.Attacking,"noncancelable phase not interrupted");
                    Require(Field<bool>(parry,"buffered")==accept,"observed buffer policy");
                    if(accept)Require(bufferedAt>=received,"real buffer observed before state");
                    // Observe beyond attack completion and cooldown to catch any stale edge/replay.
                    yield return Wait(140);
                    Require(starts==count+(accept?1:0)&&!Field<bool>(parry,"buffered"),"single start or no delayed replay");
                    if(accept)Require(stateAt>=bufferedAt&&stateScaled>=boundary&&poseAt>=stateAt&&poseScaled-stateScaled<.06f&&stateScaled-bufferedScaled<=.1001f,"buffer wait bounded, actual skeleton prompt");
                    else Require(stateAt<0&&poseAt<0&&bufferedAt<0,"rejected has no parry state/pose latency");
                    string row=label+"\t"+(accept?"buffered":"rejected")+"\t"+(accept?
                        string.Join("\t",Millis((stateAt-received)*1000),Millis((poseAt-stateAt)*1000),Millis((poseAt-received)*1000),Millis((stateAt-bufferedAt)*1000),Millis((stateScaled-receivedScaled)*1000),Millis((poseScaled-stateScaled)*1000),Millis((poseScaled-receivedScaled)*1000),Millis((stateScaled-bufferedScaled)*1000),Millis((bufferedScaled-receivedScaled)*1000)):
                        "NA\tNA\tNA\tNA\tNA\tNA\tNA\tNA\tNA")+"\t"+Millis((Time.time-receivedScaled)*1000);
                    File.AppendAllText(Evidence+"/timings-extended.tsv",row+"\n");Debug.Log("15B_EXTENDED_TIMING "+row);measuring=extended=false;
                }
            }
            p.ResetCombat();yield return Wait(2);
            Debug.Log("15B_EXTENDED_PASS buffered=4 rejected=4 actual InputAction/OnStarted/post-LateUpdate changed bone; buffer entry observed post-LateUpdate, wall clocks sampled separately");
        }
        static T Field<T>(object obj,string name)=>(T)obj.GetType().GetField(name,System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(obj);
        static void Set(object obj,string name,object value)=>obj.GetType().GetField(name,System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(obj,value);
        static IEnumerator Focused()
        {
            p.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse",keyboard,mouse);button=keyboard.fKey;
            var target=new GameObject("15B dual collider target",typeof(Health),typeof(BoxCollider),typeof(SphereCollider));var victim=target.GetComponent<Health>();victim.SetMaxHP(10000);victim.ResetHealth();
            var late=new GameObject("15B late entrant",typeof(Health),typeof(BoxCollider));var lateHP=late.GetComponent<Health>();
            int hits=0,callbacks=0;bool reentrant=false;victim.OnDamaged+=v=>{hits++;reentrant|=parry.TryParry();};p.OnAttackStarted+=(a,b,c)=>callbacks++;
            foreach(string weapon in new[]{"RustySword","Greatsword","BattleAxe","GuardianBlade"})
            {
                Stage04Checks.Position(p,new Vector3(0,.05f,5));yield return Wait(2);var item=AssetDatabase.LoadAssetAtPath<ItemDefinition>(RpgStageSetup.ItemsPath+"/"+weapon+".asset");int slot=Enumerable.Range(0,rpg.Inventory.Capacity).First(i=>rpg.Inventory[i].Item==item);Require(rpg.TryEquip(slot),"focused equip");yield return Wait(2);
                foreach(bool heavy in new[]{false,true})
                {
                    p.ResetCombat();yield return Wait(2);hits=callbacks=0;reentrant=false;victim.ResetHealth();lateHP.ResetHealth();late.transform.position=new Vector3(40,1,40);target.transform.position=p.transform.position+p.transform.forward*1.5f+Vector3.up*.8f;Physics.SyncTransforms();
                    Require(p.TryAttack(heavy),"focused attack "+weapon);float basicReady=Field<float>(p,"basicReady"),specialReady=Field<float>(p,"specialReady");
                    if(p.Style!=WeaponStyle.Sword)
                    {
                        Require(!parry.TryParry()&&hits==0,"startup blocks parry/no damage");
                        while(p.IsWindingUp)yield return null;
                        Require(!parry.TryParry(),"active blocks parry");
                        while(Time.time<Field<float>(p,"activeEnds"))yield return null;
                    }
                    Require(hits==1&&!reentrant,"valid pre-cancel hit retained, dual colliders dedup, synchronous callback cannot cancel");
                    int serial=p.AttackSequence,generation=Field<int>(p,"generation");float before=p.ActionRemaining;
                    Require(before>0&&parry.TryParry()&&p.State==CombatState.Parrying,"recovery cancels before actionEnds "+weapon);
                    Require(Field<int>(p,"generation")==generation+1&&!Field<bool>(p,"scheduled")&&!p.ComboBuffered&&!p.ComboCanContinue&&p.ComboStepIndex==-1,"cancel generation/sweep/chain cleanup");
                    Require(Field<float>(p,"basicReady")==basicReady&&Field<float>(p,"specialReady")==specialReady,"attack cooldown not refunded");
                    Require(!p.TryAttack(false)&&!p.TryAttack(true)&&!p.TryDodge()&&!parry.TryParry()&&!rpg.TryEquip(slot),"no overlapping actions");
                    float began=Time.time;Require(Mathf.Abs(Field<float>(parry,"activeUntil")-began-.2f)<.0001f&&Mathf.Abs(Field<float>(parry,"recoverUntil")-began-.45f)<.0001f,"exact .20 active + .25 recovery");
                    Require(Mathf.Abs(Field<float>(parry,"ready")-began-1)<.0001f,"1 second cooldown unchanged");
                    int healthBefore=hp.CurrentHP;var incoming=new IncomingHit(victim,1,true);Require(IncomingHitResolver.Resolve(incoming,hp,target.transform.position)==HitResult.Parried,"incoming resolver after cancel");Require(IncomingHitResolver.Resolve(incoming,hp,target.transform.position)==HitResult.Duplicate&&hp.CurrentHP==healthBefore,"no duplicate incoming damage");
                    Require(Mathf.Abs(Field<float>(parry,"recoverUntil")-Time.time-.25f)<.0001f,"success recovery unchanged");
                    late.transform.position=target.transform.position+Vector3.right*.3f;Physics.SyncTransforms();
                    yield return Wait(65);Require(hits==1&&callbacks==1&&lateHP.CurrentHP==lateHP.MaxHP&&p.AttackSequence==serial&&!p.ComboBuffered&&p.State==CombatState.Normal,"no stale callbacks/hits/late entrant/follow-up after cancel");
                }
                // Queue a real follow-up then cancel recovery. The next attack must restart at step zero.
                p.ResetCombat();yield return Wait(2);Require(p.TryAttack(false),"queue fixture");while(p.StrikeElapsed<p.ComboStep.bufferOpen+.02f)yield return null;
                Require(p.TryAttack(false)&&p.ComboBuffered,"combo queued");while(Time.time<Field<float>(p,"activeEnds"))yield return null;
                int sequence=p.AttackSequence;Require(parry.TryParry(),"parry supersedes queued combo");yield return Wait(70);
                Require(p.AttackSequence==sequence&&p.TryAttack(false)&&p.ComboStepIndex==0,"chain invalidated single-use");p.ResetCombat();yield return Wait(2);
                // Sword later combo steps have real startup/active, unlike its instantaneous opener.
                if(p.Style==WeaponStyle.Sword)
                {
                    p.TryAttack(false);while(p.StrikeElapsed<p.ComboStep.bufferOpen+.02f)yield return null;Require(p.TryAttack(false),"sword step2 queue");while(p.ComboStepIndex==0)yield return null;
                    Require(p.IsWindingUp&&!parry.TryParry(),"sword step2 startup protected");while(p.IsWindingUp)yield return null;Require(!parry.TryParry(),"sword step2 active protected");while(Time.time<Field<float>(p,"activeEnds"))yield return null;Require(parry.TryParry(),"sword step2 recovery");p.ResetCombat();yield return Wait(2);
                }
                Debug.Log("15B_STYLE_PASS "+weapon+" basic/heavy/startup/active/recovery/retained hit/dedup/reentrant/cooldowns/combo cleanup");
            }
            // Scheduled attacks and the boundary buffer use Greatsword; all style transitions above remain real.
            p.ResetCombat();yield return Wait(2);int gs=Enumerable.Range(0,rpg.Inventory.Capacity).First(i=>rpg.Inventory[i].Item?.WeaponStyle?.presentation==WeaponStyle.Greatsword);Require(rpg.TryEquip(gs),"buffer equip");yield return Wait(2);
            var testStun=p.gameObject.AddComponent<StaggerSystem>();p.enabled=false;p.enabled=true;
            foreach(string mode in new[]{"consume","early-expired","stall-expired","pause","stun","death","reset","disable","input-disable","suppression","weapon-switch"})
            {
                p.ResetCombat();yield return Wait(2);Require(p.TryAttack(true),"buffer fixture "+mode);
                if(mode!="early-expired")while(Time.time<Field<float>(p,"activeEnds")-.065f)yield return null;
                int count=starts;Button(true);yield return Wait(1);Button(false);
                if(mode=="early-expired")Require(!Field<bool>(parry,"buffered"),"early startup not buffered");
                else Require(Field<bool>(parry,"buffered")&&p.State==CombatState.Attacking,"prewindow edge buffered but active cannot cancel "+mode);
                float expiry=Field<float>(parry,"bufferUntil");
                if(mode=="consume")
                {
                    Button(true);yield return Wait(1);Button(false);Require(Field<float>(parry,"bufferUntil")==expiry,"repeated edge cannot extend buffer");
                    while(p.State==CombatState.Attacking)yield return null;Require(starts==count+1&&p.State==CombatState.Parrying&&!Field<bool>(parry,"buffered"),"consumed once on recovery boundary");
                    Button(true);yield return Wait(70);Button(false);Require(starts==count+1,"hold/spam cannot retrigger after cooldown");
                }
                else
                {
                    ItemDefinition oldWeapon=null;
                    if(mode=="stall-expired") {Time.captureDeltaTime=.15f;}
                    if(mode=="pause")Time.timeScale=0;
                    if(mode=="stun"){testStun.Apply();Require(!parry.TryParry(),"stun blocks direct request");}
                    if(mode=="death"){hp.ClearInvulnerability();hp.TakeDamage(99999);}
                    if(mode=="reset")p.ResetCombat();
                    if(mode=="disable")p.enabled=false;
                    if(mode=="input-disable")p.GetComponent<PlayerInputHandler>().enabled=false;
                    if(mode=="suppression")p.SuppressActionsThisFrame();
                    if(mode=="weapon-switch")
                    {
                        Require(!rpg.TryEquip(0),"normal equip prohibited during strike");oldWeapon=rpg.EquippedWeapon;
                        // Exercise forced snapshot-style mutation without weakening the normal equip restriction.
                        typeof(Inventory).GetProperty("EquippedSlot").SetValue(rpg.Inventory,0);
                    }
                    yield return Wait(3);Time.captureDeltaTime=1f/60;Time.timeScale=1;p.enabled=true;p.GetComponent<PlayerInputHandler>().enabled=true;
                    testStun.ResetStagger();
                    if(hp.IsDead){p.GetComponent<PlayerRespawn>().Respawn();yield return Wait(2);Stage04Checks.Position(p,new Vector3(0,.05f,5));}
                    yield return Wait(70);Require(starts==count&&!Field<bool>(parry,"buffered"),"buffer cannot replay after "+mode);
                    if(oldWeapon!=null){p.ResetCombat();yield return Wait(2);Require(rpg.TryEquip(gs),"restore after switch");}
                }
                Debug.Log("15B_BUFFER_PASS "+mode);
            }
            Object.Destroy(testStun);yield return Wait(2);p.ResetCombat();yield return Wait(2);Require(parry.TryParry(),"window fixture");float start=Time.time;
            float activeEnd=Field<float>(parry,"activeUntil");Require(Mathf.Abs(activeEnd-start-.2f)<.0001f,".20 deadline");
            while(Time.time<activeEnd){Require(parry.IsActive,"active before .20 boundary");yield return null;}
            Require(!parry.IsActive&&p.State==CombatState.Parrying,"expired .20 remains recovery");Button(true);yield return Wait(2);Button(false);yield return Wait(65);Require(!Field<bool>(parry,"buffered"),"parry recovery/cooldown input cannot queue");
            p.ResetCombat();yield return Wait(2);Require(p.TryDodge()&&!parry.TryParry(),"dodge preserved");yield return Wait(20);
            var energy=p.GetComponent<TheHollowBelow.Memory.EchoEnergy>();var echo=AssetDatabase.FindAssets("t:MemoryEchoDefinition").Select(g=>AssetDatabase.LoadAssetAtPath<TheHollowBelow.Memory.MemoryEchoDefinition>(AssetDatabase.GUIDToAssetPath(g))).First(x=>x.AbilityUnlockId==TheHollowBelow.Memory.EchoEnergy.CounterAbility);
            p.GetComponent<TheHollowBelow.Memory.PlayerMemory>().TryCollect(echo);
            for(int i=0;i<2;i++){p.ResetCombat();yield return Wait(2);Require(parry.TryParry(),"energy fixture");Require(parry.TryIntercept(new IncomingHit(victim,1,true)),"energy award");yield return Wait(30);}
            p.ResetCombat();yield return Wait(2);Require(energy.TryCounter()&&p.EchoAttack&&!parry.TryParry(),"EchoCounter recovery remains noncancelable");Button(true);yield return Wait(2);Button(false);yield return Wait(30);Require(!Field<bool>(parry,"buffered"),"Echo cannot buffer");
            // Missing-style legacy instant attacks must not use stale timing from the previous heavy strike.
            var savedStyle=itemStyle(rpg.EquippedWeapon);Set(rpg.EquippedWeapon,"weaponStyle",null);
            foreach(bool heavy in new[]{false,true}){p.ResetCombat();yield return Wait(2);Require(p.TryAttack(heavy)&&!p.EchoAttack&&parry.TryParry(),"legacy instant recovery eligible");}
            Set(rpg.EquippedWeapon,"weaponStyle",savedStyle);Object.Destroy(target);Object.Destroy(late);p.ResetCombat();
            Debug.Log("15B_LIFECYCLE_PASS .20window/.25recovery/1cooldown/Echo/dodge/fallback/pause/stun/death/respawn/switch");
        }
        static WeaponStyleDefinition itemStyle(ItemDefinition item)=>item.WeaponStyle;
    }
}

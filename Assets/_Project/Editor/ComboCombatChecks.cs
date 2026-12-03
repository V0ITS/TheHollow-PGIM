using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using TheHollowBelow.Stage;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.SceneManagement;
using static TheHollowBelow.Editor.Stage04Checks;

namespace TheHollowBelow.Editor
{
    public static class ComboCombatChecks
    {
        public const string Flag="Hollow.ComboCombatChecks.Run";
        public static void RunSword()
        {ComboCombatSetup.RunSword();SessionState.SetBool("Hollow.Combo.SwordOnly",true);Start();}
        public static void Run(){ComboCombatSetup.Run();SessionState.SetBool("Hollow.Combo.SwordOnly",false);Start();}
        public static void RunWithGraphics(){SessionState.SetBool("Hollow.Combo.Capture",true);Run();}
        private static void Start()
        {
            var files=Directory.GetFiles("Assets/_Project","*",SearchOption.AllDirectories);var bytes=files.Select(File.ReadAllBytes).ToArray();
            if(SessionState.GetBool("Hollow.Combo.SwordOnly",false))ComboCombatSetup.RunSword();else ComboCombatSetup.Run();
            for(int i=0;i<files.Length;i++)Require(bytes[i].SequenceEqual(File.ReadAllBytes(files[i])),"Rerun modified "+files[i]);
            SessionState.SetBool(Flag,true);WeaponVisualPolishChecks.Run();
        }
        private static void Require(bool condition,string message){if(!condition)throw new InvalidOperationException("COMBO_COMBAT_FAILED: "+message);}
        private static IEnumerator Wait(float seconds){float end=Time.time+seconds;while(Time.time<end)yield return null;yield return null;}
        private static void Capture(PlayerCombat p,string phase)
        {
            if(ParryAnimationChecks.NoCapture||!SessionState.GetBool("Hollow.Combo.Capture",false))return;
            var camera=Camera.main;var old=camera.targetTexture;var active=RenderTexture.active;
            var rt=new RenderTexture(1280,960,24);var texture=new Texture2D(1280,960,TextureFormat.RGB24,false);
            string evidence=Environment.GetCommandLineArgs().Contains("-hollow14D")||Environment.GetCommandLineArgs().Contains("-hollow15B")||Environment.GetCommandLineArgs().Contains("-hollow15A")||Environment.GetCommandLineArgs().Contains("-hollow14C")||Environment.GetCommandLineArgs().Contains("-hollow14B")||Environment.GetCommandLineArgs().Contains("-hollowCleanup")||Environment.GetCommandLineArgs().Contains("-hollow14A")?ParryAnimationChecks.Evidence:"Docs/Evidence/Phase12B5A";
            try{camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;texture.ReadPixels(new Rect(0,0,1280,960),0,0);texture.Apply();Directory.CreateDirectory(evidence);File.WriteAllBytes(evidence+"/combo-"+p.Style+"-"+phase+".png",texture.EncodeToPNG());}
            finally{camera.targetTexture=old;RenderTexture.active=active;UnityEngine.Object.Destroy(rt);UnityEngine.Object.Destroy(texture);}
        }
        public static IEnumerator Gameplay(Keyboard keyboard,Mouse mouse,DualShockGamepad pad)
        {
            var load=SceneManager.LoadSceneAsync(Stage01Generator.ScenePath);while(!load.isDone)yield return null;for(int i=0;i<6;i++)yield return null;
            var p=UnityEngine.Object.FindAnyObjectByType<PlayerCombat>();var rpg=p.GetComponent<PlayerRpg>();var health=p.GetComponent<Health>();
            foreach(var enemy in UnityEngine.Object.FindObjectsByType<Enemies.EnemyBrain>())enemy.Health.TakeDamage(999);
            WeaponStylesSetup.Grant();
            var target=new GameObject("ComboTarget",typeof(Health),typeof(BoxCollider),typeof(SphereCollider));var victim=target.GetComponent<Health>();victim.SetMaxHP(1000);victim.ResetHealth();
            int hits=0,total=0;var order=new List<int>();var times=new List<float>();
            victim.OnDamaged+=amount=>{hits++;total+=amount;order.Add(p.ComboStepIndex);times.Add(Time.time);};
            foreach(var style in Enum.GetValues(typeof(WeaponStyle)).Cast<WeaponStyle>())
            {
                if(SessionState.GetBool("Hollow.Combo.SwordOnly",false) && style!=WeaponStyle.Sword)continue;
                Position(p,new Vector3(0,.05f,5));yield return null;
                int slot=Enumerable.Range(0,rpg.Inventory.Capacity).First(i=>rpg.Inventory[i].Item?.WeaponStyle?.presentation==style);
                Require(rpg.TryEquip(slot),"Equip "+style);yield return null;
                target.transform.position=new Vector3(0,.9f,6.5f);Physics.SyncTransforms();
                for(int device=0;device<2;device++)
                {
                    p.ResetCombat();hits=total=0;order.Clear();times.Clear();victim.ResetHealth();
                    p.GetComponent<PlayerInput>().SwitchCurrentControlScheme(device==0?"KeyboardMouse":"Gamepad",device==0?new InputDevice[]{keyboard,mouse}:new InputDevice[]{pad});
                    var button=device==0?(UnityEngine.InputSystem.Controls.ButtonControl)mouse.leftButton:pad.rightTrigger;
                    Button(button,true);yield return null;Button(button,false);yield return null;
                    Require(p.ComboStepIndex==0 && p.State==CombatState.Attacking,"Input starts step one "+style);
                    Require(!p.TryAttack(false) && !p.ComboBuffered,"Early mash rejected outside buffer window");
                    Vector3 root=p.transform.position;Quaternion facing=p.transform.rotation;
                    for(int step=0;step<3;step++)
                    {
                        var data=p.StyleDefinition.combo[step];float began=Time.time-p.StrikeElapsed;
                        Require(p.ComboStepIndex==step,"Strict order "+step);
                        if(data.strike.windup>0)Require(hits==step,"No damage before startup");
                        Require(!p.TryDodge() && !p.TryAttack(true) && !rpg.TryEquip(slot),"Non-parry actions remain locked");
                        // Phase15B replaces full-recovery parry lock: instant Sword opener is already recovery.
                        // Dedicated AttackParryChecks asserts that recovery cancels; this chain must remain intact.
                        if(p.CurrentStrike.windup+p.CurrentStrike.active>p.StrikeElapsed)
                            Require(!p.GetComponent<ParrySystem>().TryParry(),"Startup/active still block parry");
                        while(p.IsWindingUp)yield return null;
                        Require(hits==step+1 && order.Last()==step,"Exactly one hit at impact with two colliders");
                        Require(times.Last()>=began+data.strike.windup-.025f && times.Last()<began+data.strike.windup+.055f,"Impact timing");
                        Capture(p,"step"+(step+1)+"-impact");
                        if(step<2)
                        {
                            while(p.StrikeElapsed<data.bufferOpen+.025f)yield return null;
                            Button(button,true);yield return null;Button(button,false);yield return null;
                            Require(p.ComboBuffered,"Single buffered follow-up");
                            for(int spam=0;spam<8;spam++)Require(!p.TryAttack(false),"Repeated requests cannot overwrite buffer");
                            int serial=p.AttackSequence;var animator=p.GetComponent<EthanVisualAnimator>();
                            while(p.AttackSequence==serial)
                            {Require(p.State==CombatState.Attacking && animator.Pose==EthanPose.BasicAttack,"No normal or idle frame in queued chain");yield return null;}
                            Require(p.ComboStepIndex==step+1 && !p.ComboBuffered && p.AttackSequence==serial+1,"Buffer consumed exactly once");
                            Require(Time.time>=began+Mathf.Max(data.strike.Duration,data.strike.cooldown)-.025f,"No recovery/cooldown bypass");
                            Capture(p,"step"+(step+2)+"-transition");
                        }
                        else
                        {
                            Require(!p.TryAttack(false),"Finisher cannot queue restart");
                            while(p.State==CombatState.Attacking)yield return null;
                        }
                    }
                    int expected=p.StyleDefinition.combo.Sum(s=>DamageCalculator.Calculate(p.GetComponent<PlayerStats>().Attack,0,s.strike.multiplier));
                    Require(hits==3 && total==expected && order.SequenceEqual(new[]{0,1,2}),"Three exact damage applications "+style);
                    Require(Vector3.ProjectOnPlane(p.transform.position-root,Vector3.up).magnitude<.01f && Quaternion.Angle(facing,p.transform.rotation)<.01f,"Root/facing stable");
                    var wait=Wait(1);while(wait.MoveNext())yield return wait.Current;Require(hits==3 && !p.ComboBuffered,"No automatic fourth attack");
                    p.ResetCombat();hits=0;int heldSequence=p.AttackSequence;
                    Button(button,true);wait=Wait(2);while(wait.MoveNext())yield return wait.Current;
                    Require(hits==1 && p.AttackSequence==heldSequence+1 && !p.ComboBuffered,"Held input never repeats or queues "+style);
                    Button(button,false);yield return null;
                }
                // Run a full chain with the skinned adapter disabled. Later steps retain active/recovery hit boundaries.
                var rig=p.GetComponent<QuaterniusPresentation>();rig.enabled=false;
                target.transform.position=new Vector3(20,.9f,20);Physics.SyncTransforms();p.ResetCombat();hits=0;p.TryAttack(false);
                while(p.StrikeElapsed<p.ComboStep.bufferOpen+.025f)yield return null;
                Require(p.TryAttack(false),"Fallback queue step two");while(p.ComboStepIndex==0)yield return null;
                while(p.IsWindingUp)yield return null;
                Require(hits==0,"Absent target not hit at follow-up impact");
                target.transform.position=new Vector3(0,.9f,6.5f);Physics.SyncTransforms();yield return null;yield return null;
                Require(hits==1,"Late entrant hit once inside follow-up active window on fallback");
                while(p.StrikeElapsed<p.ComboStep.bufferOpen+.025f)yield return null;
                target.transform.position=new Vector3(20,.9f,20);Physics.SyncTransforms();Require(p.TryAttack(false),"Fallback queue finisher");
                while(p.ComboStepIndex==1)yield return null;
                while(p.StrikeElapsed<p.CurrentStrike.windup+p.CurrentStrike.active+.03f)yield return null;
                target.transform.position=new Vector3(0,.9f,6.5f);Physics.SyncTransforms();
                while(p.State==CombatState.Attacking)yield return null;
                Require(hits==1 && !p.ComboBuffered,"Recovery entrant not hit by finisher on fallback");
                rig.enabled=true;yield return null;
                // No input: chain times out. A wall blocks every step, not just the opener.
                p.ResetCombat();hits=0;Require(p.TryAttack(false),"Timeout opener");
                var delay=Wait(2);while(delay.MoveNext())yield return delay.Current;
                Require(!p.ComboCanContinue && p.ComboStepIndex==-1 && hits==1,"Inactivity resets chain");
                var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.transform.position=new Vector3(0,1,5.8f);wall.transform.localScale=new Vector3(4,2,.1f);Physics.SyncTransforms();
                p.ResetCombat();hits=0;p.TryAttack(false);
                for(int step=0;step<3;step++)
                {
                    if(step<2){while(p.StrikeElapsed<p.ComboStep.bufferOpen+.02f)yield return null;Require(p.TryAttack(false),"Wall buffer");while(p.ComboStepIndex==step)yield return null;}
                    else while(p.State==CombatState.Attacking)yield return null;
                }
                Require(hits==0,"LOS blocks whole combo");UnityEngine.Object.Destroy(wall);yield return null;
                p.ResetCombat();p.TryAttack(false);while(p.StrikeElapsed<p.ComboStep.bufferOpen+.02f)yield return null;
                Require(p.TryAttack(false) && p.ComboBuffered,"Pause fixture queued");int serialBefore=p.AttackSequence;
                Time.timeScale=0;for(int i=0;i<4;i++)yield return null;
                Require(!p.ComboBuffered && !p.ComboCanContinue && !p.TryAttack(false),"Pause discards continuation");Time.timeScale=1;
                delay=Wait(2);while(delay.MoveNext())yield return delay.Current;Require(p.AttackSequence==serialBefore,"No stale input after resume");
                p.ResetCombat();p.TryAttack(false);while(p.StrikeElapsed<p.ComboStep.bufferOpen+.02f)yield return null;p.TryAttack(false);
                health.ClearInvulnerability();health.TakeDamage(999);serialBefore=p.AttackSequence;hits=0;
                delay=Wait(2);while(delay.MoveNext())yield return delay.Current;
                Require(p.State==CombatState.Dead && !p.ComboBuffered && hits==0 && p.AttackSequence==serialBefore,"Death cancels pending chain");
                p.GetComponent<PlayerRespawn>().Respawn();yield return null;Position(p,new Vector3(0,.05f,5));yield return null;
                p.TryAttack(false);while(p.State==CombatState.Attacking)yield return null;
                Require(rpg.TryEquip(0) && !p.ComboCanContinue,"Equipment clears chain including same-style selection");
                Require(rpg.TryEquip(slot),"Restore style");
                // The cooldown gap accepts a fresh edge without delivering early damage.
                p.ResetCombat();p.TryAttack(false);while(p.State==CombatState.Attacking)yield return null;
                serialBefore=p.AttackSequence;Require(p.TryAttack(false) && p.ComboBuffered && p.AttackSequence==serialBefore,"Boundary-gap buffering");
                p.SuppressActionsThisFrame();Require(!p.ComboBuffered && !p.ComboCanContinue,"Action suppression clears buffer");
                delay=Wait(2);while(delay.MoveNext())yield return delay.Current;Require(p.AttackSequence==serialBefore,"Suppression prevents stale follow-up");
                p.ResetCombat();p.TryAttack(false);while(p.StrikeElapsed<p.ComboStep.bufferOpen+.02f)yield return null;p.TryAttack(false);
                p.enabled=false;hits=0;delay=Wait(2);while(delay.MoveNext())yield return delay.Current;
                Require(hits==0 && !p.ComboBuffered && p.ComboStepIndex==-1,"Disable cancels all pending hits");p.enabled=true;yield return null;
                // Optional stun integration: no stun component is added to the authored player.
                var stun=p.gameObject.AddComponent<StaggerSystem>();p.enabled=false;p.enabled=true;yield return null;
                p.TryAttack(false);stun.Apply(.3f);yield return null;hits=0;
                Require(!p.ComboBuffered && !p.TryAttack(false) && !p.TryDodge() && !p.GetComponent<ParrySystem>().TryParry(),"Stun cancels and blocks actions");
                delay=Wait(1.2f);while(delay.MoveNext())yield return delay.Current;Require(hits==0,"No stale hit after stun");UnityEngine.Object.Destroy(stun);yield return null;
                Debug.Log("COMBO_STYLE_PASS: "+style+" keyboard/DS4 order buffer timing damage dedup walls timeout pause death switch");
            }
            UnityEngine.Object.Destroy(target);p.ResetCombat();
            UnityEngine.Object.FindAnyObjectByType<Stage01Progress>().RestartStage();yield return null;
            Require(p.ComboStepIndex==-1 && !p.ComboBuffered && rpg.EquippedWeapon.Id=="weapon.rusty-sword","Restart rollback clears chain");
            load=SceneManager.LoadSceneAsync(Stage01Generator.ScenePath);while(!load.isDone)yield return null;for(int i=0;i<5;i++)yield return null;
            p=UnityEngine.Object.FindAnyObjectByType<PlayerCombat>();Require(p.ComboStepIndex==-1 && !p.ComboBuffered,"Scene-local combo reset");
        }
    }
}

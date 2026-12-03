using System;
using System.Collections;
using System.IO;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using TheHollowBelow.Memory;
using TheHollowBelow.Stage;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.SceneManagement;
using static TheHollowBelow.Editor.Stage04Checks;

namespace TheHollowBelow.Editor
{
    public static class WeaponStylesChecks
    {
        public static void RunWithGraphics()
        {SessionState.SetBool("Hollow.WeaponStylesChecks.Capture",true);Run();}
        private static void Capture(PlayerCombat p,string pose)
        {
            if(!SessionState.GetBool("Hollow.WeaponStylesChecks.Capture",false))return;
            var camera=Camera.main;var previous=camera.targetTexture;var active=RenderTexture.active;
            var rt=new RenderTexture(1024,768,24);var image=new Texture2D(1024,768,TextureFormat.RGB24,false);
            try
            {
                camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;
                image.ReadPixels(new Rect(0,0,1024,768),0,0);image.Apply();
                File.WriteAllBytes("C:/Users/acer/AppData/Local/Temp/opencode/weapon-"+p.Style+"-"+pose+".png",image.EncodeToPNG());
            }
            finally{camera.targetTexture=previous;RenderTexture.active=active;UnityEngine.Object.Destroy(rt);UnityEngine.Object.Destroy(image);}
        }
        public static void Run()
        {
            WeaponStylesSetup.Run();var files=Directory.GetFiles("Assets/_Project","*",SearchOption.AllDirectories);var bytes=files.Select(File.ReadAllBytes).ToArray();
            WeaponStylesSetup.Run();for(int i=0;i<files.Length;i++)Require(bytes[i].SequenceEqual(File.ReadAllBytes(files[i])),"Rerun bytes "+files[i]);
            SessionState.SetBool("Hollow.WeaponStylesChecks.Run",true);QuaterniusChecks.Run();
        }
        private static void Require(bool v,string m){if(!v)throw new InvalidOperationException("WEAPON_STYLES_FAILED: "+m);}
        private static IEnumerator Wait(float seconds){float end=Time.time+seconds;while(Time.time<end)yield return null;yield return null;}
        private static GameObject Target(string name,Vector3 position)
        {
            var go=new GameObject(name,typeof(Health),typeof(BoxCollider));go.AddComponent<SphereCollider>();go.transform.position=position;return go;
        }
        private static IEnumerator Timing(PlayerCombat p,Keyboard keyboard, bool heavy)
        {
            Position(p,new Vector3(0,.05f,5));yield return null;
            var definition=p.StyleDefinition;var attack=heavy?definition.heavy:definition.basic;
            var target=Target("TimingFirst",new Vector3(0,.9f,6.5f));var late=Target("TimingLate",new Vector3(20,.9f,5));
            var after=Target("TimingRecovery",new Vector3(20,.9f,6));
            var hp=target.GetComponent<Health>();int hits=0,frame=-1;float impact=-1;
            hp.OnDamaged+=v=>{hits++;frame=Time.frameCount;impact=Time.time;};Physics.SyncTransforms();
            float start=Time.time;Vector3 origin=p.transform.position;Quaternion facing=p.transform.rotation;
            Require(p.TryAttack(heavy),"Timing begins");
            p.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse",keyboard,Mouse.current);
            Button(keyboard.dKey,true);
            while(Time.time<start+attack.windup)
            {Require(hits==0 && p.State==CombatState.Attacking && p.IsWindingUp,"Exact windup guard");if(heavy && Time.time>start+attack.windup*.5f && Time.time<start+attack.windup*.5f+.02f)Capture(p,"heavy-startup");yield return null;}
            for(int i=0;i<3 && hits==0;i++)yield return null;
            Require(hits==1 && impact>=start+attack.windup-.001f && impact<start+attack.windup+.05f,"First impact at startup boundary");
            Require(p.GetComponent<EthanVisualAnimator>().ImpactFrame==frame,"Gameplay-authoritative presentation frame");
            if(heavy)Capture(p,"heavy-impact");
            late.transform.position=new Vector3(.4f,.9f,6.5f);Physics.SyncTransforms();
            while(Time.time<start+attack.windup+attack.active+.025f)yield return null;
            Require(late.GetComponent<Health>().CurrentHP<100 && hits==1,"Late active entrant hit, original deduplicated");
            after.transform.position=new Vector3(-.4f,.9f,6.5f);Physics.SyncTransforms();
            while(Time.time<start+attack.Duration-.025f)
            {Require(p.State==CombatState.Attacking && !p.IsWindingUp && !p.TryDodge() && !p.GetComponent<PlayerRpg>().TryUsePotion(),"Recovery commitment");yield return null;}
            Require(Vector3.ProjectOnPlane(p.transform.position-origin,Vector3.up).magnitude<.01f && Quaternion.Angle(p.transform.rotation,facing)<.01f,"Input cannot move/turn locked strike");
            Button(keyboard.dKey,false);
            while(Time.time<start+attack.Duration+.025f)yield return null;
            Require(p.State==CombatState.Normal && after.GetComponent<Health>().CurrentHP==100 && hits==1,"Recovery ends without more damage");
            if(!heavy && p.StyleDefinition.combo!=null && p.StyleDefinition.combo.Length==3)
            {
                int sequence=p.AttackSequence;
                Require(p.TryAttack(false) && p.ComboBuffered && p.AttackSequence==sequence,"Cooldown-gap input buffers without starting a strike");
                p.InvalidateCombo(); // Preserve the original cooldown-expiration assertion below.
            }
            else Require(!p.TryAttack(heavy),"Cooldown outlasts lock");
            while(Time.time<start+attack.cooldown+.025f)yield return null;
            Require(p.TryAttack(heavy),"Cooldown ready at authored time");p.ResetCombat();
            UnityEngine.Object.Destroy(target);UnityEngine.Object.Destroy(late);UnityEngine.Object.Destroy(after);yield return null;
        }
        public static IEnumerator Gameplay(Keyboard keyboard,Mouse mouse,DualShockGamepad pad)
        {
            var load=SceneManager.LoadSceneAsync(Stage01Generator.ScenePath);while(!load.isDone)yield return null;for(int i=0;i<5;i++)yield return null;
            var stage=UnityEngine.Object.FindAnyObjectByType<Stage01Progress>();var p=stage.Player;var rpg=p.GetComponent<PlayerRpg>();var hp=p.GetComponent<Health>();
            foreach(var enemy in UnityEngine.Object.FindObjectsByType<Enemies.EnemyBrain>())enemy.Health.TakeDamage(999);
            WeaponStylesSetup.Grant();WeaponStylesSetup.Grant();
            Require(rpg.Inventory.Count("weapon.demo-greatsword")==1 && rpg.Inventory.Count("weapon.demo-battle-axe")==1,"Grant dedup");
            foreach(string name in new[]{"RustySword","Greatsword","BattleAxe"})
            {
                var item=AssetDatabase.LoadAssetAtPath<ItemDefinition>(RpgStageSetup.ItemsPath+"/"+name+".asset");int slot=Enumerable.Range(0,rpg.Inventory.Capacity).First(i=>rpg.Inventory[i].Item==item);
                Position(p,new Vector3(0,.05f,5));yield return null;Require(rpg.TryEquip(slot) && p.Style==item.WeaponStyle.presentation,"Equip style "+name);
                if(name!="RustySword")
                {
                    hp.ClearInvulnerability();hp.TakeDamage(1);
                    var timing=Timing(p,keyboard,false);while(timing.MoveNext())yield return timing.Current;
                    timing=Timing(p,keyboard,true);while(timing.MoveNext())yield return timing.Current;
                }
                yield return null;
                var rig=p.GetComponent<QuaterniusPresentation>();
                foreach(var anchor in new[]{p.transform.Find("VisualRoot/Body/RightArm/WeaponAnchor"),rig.sword})
                {
                    Require(anchor.Find("AxeHead")!=null && anchor.GetComponentsInChildren<Collider>(true).Length==0,"Collider-free presentation references");
                    Require(anchor.Find("AxeHead").gameObject.activeSelf==(p.Style==WeaponStyle.BattleAxe) && anchor.Find("Guard").gameObject.activeSelf==(p.Style!=WeaponStyle.BattleAxe),"Style visual selection");
                }
                Require(rig.sword.parent.name=="hand_r" && rig.model.gameObject.activeSelf && !p.transform.Find("VisualRoot/Body/RightArm/WeaponAnchor/Blade").GetComponent<Renderer>().enabled,"One attached visible weapon");
                Capture(p,"equipped");
                var target=new GameObject("StyleTarget",typeof(Health),typeof(BoxCollider));target.AddComponent<SphereCollider>();target.transform.position=new Vector3(0,.9f,6.5f);
                var victim=target.GetComponent<Health>();int hits=0;victim.OnDamaged+=v=>hits++;
                Physics.SyncTransforms();int before=victim.CurrentHP;int power=p.GetComponent<PlayerStats>().Attack;
                p.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse",keyboard,mouse);
                Button(mouse.leftButton,true);yield return null;Button(mouse.leftButton,false);yield return null;
                Require(p.State==CombatState.Attacking && !p.TryDodge() && !rpg.TryEquip(0),"Non-parry action locks "+name);
                // Phase15B: Sword instant opener is recovery-cancelable (asserted in AttackParryChecks).
                if(name!="RustySword")Require(!p.GetComponent<ParrySystem>().TryParry(),"Startup parry lock "+name);
                if(name!="RustySword")Require(hits==0 && p.IsWindingUp,"No early damage "+name);
                var wait=Wait(1.4f);while(wait.MoveNext())yield return wait.Current;
                Require(hits==1 && before-victim.CurrentHP==DamageCalculator.Calculate(power,0,item.WeaponStyle.basic.multiplier),"Basic damage once "+name);
                Require(p.State==CombatState.Normal,"Basic recovery "+name);
                p.ResetCombat();victim.ResetHealth();hits=0;target.transform.position=new Vector3(0,.9f,name=="BattleAxe"?3.5f:6.5f);Physics.SyncTransforms();
                p.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad",pad);
                Button(pad.rightShoulder,true);yield return null;Button(pad.rightShoulder,false);yield return null;
                if(name!="RustySword")Require(hits==0,"Heavy startup");
                wait=Wait(2);while(wait.MoveNext())yield return wait.Current;
                Require(hits==1 && victim.MaxHP-victim.CurrentHP==DamageCalculator.Calculate(power,0,item.WeaponStyle.heavy.multiplier),"Heavy radial/cleave exactly once "+name);
                Require(!p.TryAttack(true),"Heavy cooldown");
                target.transform.position=new Vector3(0,.9f,6.5f);var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.transform.position=new Vector3(0,1,5.8f);wall.transform.localScale=new Vector3(4,2,.1f);Physics.SyncTransforms();
                p.ResetCombat();hits=0;Require(p.TryAttack(true),"Wall attempt");wait=Wait(2);while(wait.MoveNext())yield return wait.Current;Require(hits==0,"LOS "+name);UnityEngine.Object.Destroy(wall);yield return null;
                if(name!="RustySword")
                {
                    p.ResetCombat();hits=0;p.TryAttack(true);Time.timeScale=0;for(int i=0;i<10;i++)yield return null;Require(hits==0 && p.IsWindingUp,"Pause freezes windup");Time.timeScale=1;
                    hp.ClearInvulnerability();hp.TakeDamage(999);wait=Wait(2);while(wait.MoveNext())yield return wait.Current;Require(hits==0 && !p.TryAttack(false),"Death cancels pending");
                    p.GetComponent<PlayerRespawn>().Respawn();yield return null;Require(rpg.EquippedWeapon==item,"Respawn retains equipment");Position(p,new Vector3(0,.05f,5));yield return null;
                    p.TryAttack(true);p.enabled=false;wait=Wait(2);while(wait.MoveNext())yield return wait.Current;Require(hits==0,"Disable cancels pending");p.enabled=true;yield return null;
                }
                p.ResetCombat();var parry=p.GetComponent<ParrySystem>();var energy=p.GetComponent<EchoEnergy>();
                var echo=AssetDatabase.FindAssets("t:MemoryEchoDefinition").Select(g=>AssetDatabase.LoadAssetAtPath<MemoryEchoDefinition>(AssetDatabase.GUIDToAssetPath(g))).First(e=>e.AbilityUnlockId==EchoEnergy.CounterAbility);
                p.GetComponent<PlayerMemory>().TryCollect(echo);
                for(int i=0;i<2;i++)
                {p.ResetCombat();yield return null;Require(parry.TryParry(),"Parry style");Require(IncomingHitResolver.Resolve(new IncomingHit(victim,10,true),hp,target.transform.position)==HitResult.Parried,"Parry success "+name);wait=Wait(.5f);while(wait.MoveNext())yield return wait.Current;}
                victim.ResetHealth();hits=0;int oldEnergy=energy.Current;Require(energy.TryCounter() && hits==1 && !p.IsWindingUp,"Counter immediate preserved "+name);
                Require(victim.MaxHP-victim.CurrentHP==DamageCalculator.Calculate(p.GetComponent<PlayerStats>().Attack,0,2) && energy.Current==oldEnergy-50 && !energy.TryCounter(),"Counter damage/cost/cooldown preserved");
                wait=Wait(.4f);while(wait.MoveNext())yield return wait.Current;
                var snapshot=new PlayerStageSnapshot(p);rpg.TryEquip(0);snapshot.Restore(p);Require(rpg.EquippedWeapon==item && p.Style==item.WeaponStyle.presentation,"Snapshot restores style");
                var q=p.GetComponent<QuaterniusPresentation>();q.enabled=false;yield return null;Require(p.transform.Find("VisualRoot/Body/Jacket").GetComponent<Renderer>().enabled,"Modular fallback");q.enabled=true;
                p.ResetCombat();Require(p.TryDodge() && !p.TryAttack(false) && !p.TryAttack(true),"Dodge rejects attacks "+name);
                wait=Wait(.4f);while(wait.MoveNext())yield return wait.Current;
                UnityEngine.Object.Destroy(target);yield return null;
            }
            stage.RestartStage();yield return null;Require(rpg.EquippedWeapon.Id=="weapon.rusty-sword" && p.Style==WeaponStyle.Sword && rpg.Inventory.Count("weapon.demo-battle-axe")==0,"Stage1 restart resets demo grants");
            Debug.Log("WEAPON_STYLES_PASS: grants, keyboard basic/gamepad heavy, exact startup/late active entrant/recovery boundaries, damage/dedup/LOS/cooldowns, movement/facing/potion locks, parry/Counter/dodge, pause/death/disable, snapshot/respawn/restart/visual references/fallback");
        }
    }
}

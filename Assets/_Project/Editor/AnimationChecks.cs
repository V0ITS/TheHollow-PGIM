using System;
using System.Collections;
using System.IO;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Player;
using TheHollowBelow.Stage;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static TheHollowBelow.Editor.Stage04Checks;

namespace TheHollowBelow.Editor
{
    public static class AnimationChecks
    {
        public static void Run()
        {
            EthanVisualSetup.Run();
            var files=Directory.GetFiles("Assets/_Project","*",SearchOption.AllDirectories);
            var bytes=files.Select(File.ReadAllBytes).ToArray(); EthanVisualSetup.Run();
            for(int i=0;i<files.Length;i++) Require(bytes[i].SequenceEqual(File.ReadAllBytes(files[i])),"Rerun modified "+files[i]);
            Require(files.Length==Directory.GetFiles("Assets/_Project","*",SearchOption.AllDirectories).Length,"Rerun duplicated files");
            Debug.Log("ANIMATION_PASS: migration rerun byte preservation");
            SessionState.SetBool("Hollow.AnimationChecks.Run",true); PuzzlePolishChecks.Run();
        }
        private static void Require(bool value,string message) { if(!value)throw new InvalidOperationException("ANIMATION_FAILED: "+message); }
        public static void Hierarchy(PlayerCombat player)
        {
            var visual=player.GetComponent<EthanVisualAnimator>();
            Require(visual!=null && visual.transform==player.transform,"Controller on authoritative Ethan");
            var root=player.transform.Find("VisualRoot");
            Require(root!=null && player.GetComponentsInChildren<EthanVisualAnimator>(true).Length==1,"One visual hierarchy");
            Require(root.GetComponentsInChildren<Collider>(true).Length==0 && root.GetComponentsInChildren<PlayerController>(true).Length==0,"Visuals have no gameplay/collision authority");
            Require(player.GetComponentsInChildren<Animator>(true).All(a=>!a.applyRootMotion),"Root motion off");
            Require(root.Find("Body/RightArm/WeaponAnchor/Blade")!=null,"Sword attached to hand");
            Require(UnityEngine.Object.FindObjectsByType<PlayerCombat>().Length==1,"One Ethan");
            if(SessionState.GetBool("Hollow.QuaterniusChecks.Run",false) && Application.isPlaying)QuaterniusChecks.Verify(player);
        }
        public static IEnumerator Gameplay(Keyboard keyboard,Mouse mouse)
        {
            foreach(var path in new[]{Stage01Generator.ScenePath,StageTravel.Stage02Path,StageTravel.Stage03Path,StageTravel.Stage04Path,StageTravel.Stage05Path})
            {
                var load=SceneManager.LoadSceneAsync(path); while(!load.isDone)yield return null;
                for(int i=0;i<4;i++)yield return null;
                Hierarchy(UnityEngine.Object.FindAnyObjectByType<PlayerCombat>());
            }
            var op=SceneManager.LoadSceneAsync(Stage01Generator.ScenePath); while(!op.isDone)yield return null;
            for(int i=0;i<5;i++)yield return null;
            foreach(var enemy in UnityEngine.Object.FindObjectsByType<EnemyBrain>())enemy.Health.TakeDamage(999);
            var player=UnityEngine.Object.FindAnyObjectByType<PlayerCombat>(); var hp=player.GetComponent<Health>();
            var visual=player.GetComponent<EthanVisualAnimator>(); var parry=player.GetComponent<ParrySystem>();
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse",keyboard,mouse);
            Position(player,new Vector3(0,.05f,5));
            for(int i=0;i<3;i++)yield return null;
            Require(visual.Pose==EthanPose.Idle && !visual.UsingFallback,"Idle");
            Button(keyboard.wKey,true); for(int i=0;i<15;i++)yield return null;
            Require(visual.Pose==EthanPose.Walk,"Walk from actual displacement");
            Require(Quaternion.Angle(visual.VisualRoot.rotation,player.transform.rotation)<.01f,"Facing follows root");
            Button(keyboard.wKey,false); for(int i=0;i<25;i++)yield return null;
            Require(visual.Pose==EthanPose.Idle,"Walk settles to idle");
            Position(player,new Vector3(0,.05f,5)); yield return null;
            var target=new GameObject("AnimationHitFixture",typeof(Health),typeof(BoxCollider)); target.transform.position=new Vector3(0,.9f,6.4f);
            target.AddComponent<SphereCollider>(); var victim=target.GetComponent<Health>(); int hits=0,damageFrame=-1;
            victim.OnDamaged+=amount=>{hits++;damageFrame=Time.frameCount;}; Physics.SyncTransforms();
            Vector3 origin=player.transform.position; Quaternion facing=player.transform.rotation;
            int before=victim.CurrentHP;
            var q=player.GetComponent<QuaterniusPresentation>();
            Quaternion skeletalBefore=q!=null?q.bones[1].rotation:Quaternion.identity;
            Require(player.TryAttack(false),"Basic accepted");
            if(q!=null)Require(q.model.gameObject.activeSelf && Quaternion.Angle(skeletalBefore,q.bones[1].rotation)>20,"Skinned strike updates synchronously with damage");
            Require(hits==1 && victim.CurrentHP<before && visual.ImpactFrame==damageFrame && visual.Pose==EthanPose.BasicAttack,"Immediate same-frame impact and one hit across two colliders");
            Require(!player.TryAttack(false),"Action lock duplicate rejected");
            for(int i=0;i<35;i++)yield return null;
            Require(hits==1 && visual.Pose==EthanPose.Idle,"Recovery never reapplies damage");
            Require(Vector3.ProjectOnPlane(player.transform.position-origin,Vector3.up).magnitude<.01f && Quaternion.Angle(facing,player.transform.rotation)<.01f,"No root translation/rotation from attack");
            Require(player.TryAttack(true) && visual.Pose==EthanPose.WideSlash && hits==2 && visual.ImpactFrame==damageFrame,"Wide immediate impact");
            for(int i=0;i<20;i++)yield return null;
            var wall=GameObject.CreatePrimitive(PrimitiveType.Cube); wall.name="AnimationDodgeWall";
            wall.transform.position=new Vector3(0,1,6); wall.transform.localScale=new Vector3(4,2,.2f); Physics.SyncTransforms();
            Require(player.TryDodge(),"Dodge accepted"); for(int i=0;i<3;i++)yield return null;
            Require(visual.Pose==EthanPose.Dodge && hp.IsInvulnerable,"Dodge pose/iframe");
            for(int i=0;i<20;i++)yield return null;
            Require(player.transform.position.z<5.7f && visual.Pose==EthanPose.Idle,"Collision bounds dodge, recovery idle");
            UnityEngine.Object.Destroy(wall); UnityEngine.Object.Destroy(target); yield return null;
            player.ResetCombat(); yield return null;
            Require(parry.TryParry(),"Parry accepted"); for(int i=0;i<2;i++)yield return null;
            Require(parry.IsActive && visual.Pose==EthanPose.Parry,"Active guard pose");
            Quaternion activePose=visual.WeaponAnchor.parent.localRotation;
            Time.timeScale=0; for(int i=0;i<8;i++)yield return null;
            Require(Quaternion.Angle(activePose,visual.WeaponAnchor.parent.localRotation)<.01f && !player.TryAttack(false),"Paused pose frozen/actions blocked");
            Time.timeScale=1; for(int i=0;i<14;i++)yield return null;
            Require(!parry.IsActive && player.State==CombatState.Normal && visual.Pose==EthanPose.Idle,"Pause interrupts defense without stale reactivation");
            player.ResetCombat();yield return null;
            Require(parry.TryParry(),"Fresh parry after pause");for(int i=0;i<16;i++)yield return null;
            Require(!parry.IsActive && player.State==CombatState.Parrying && visual.Pose==EthanPose.Parry && Quaternion.Angle(activePose,visual.WeaponAnchor.parent.localRotation)>10,"Expired parry uses lowered recovery guard");
            for(int i=0;i<20;i++)yield return null;
            Require(visual.Pose==EthanPose.Idle,"Parry recovery completes");
            player.ResetCombat(); yield return null;
            var attacker=new GameObject("AnimationParryFixture",typeof(Health)); attacker.transform.position=player.transform.position+player.transform.forward;
            int guardedHP=hp.CurrentHP;
            Require(parry.TryParry(),"Second parry accepted"); yield return null;
            var token=new IncomingHit(attacker.GetComponent<Health>(),10,true);
            Require(IncomingHitResolver.Resolve(token,hp,attacker.transform.position+Vector3.up)==HitResult.Parried && hp.CurrentHP==guardedHP,"Successful parry preserves HP");
            for(int i=0;i<2;i++)yield return null;
            Require(!parry.IsActive && visual.Pose==EthanPose.Parry && Quaternion.Angle(activePose,visual.WeaponAnchor.parent.localRotation)>10,"Success exits active visual window");
            Require(IncomingHitResolver.Resolve(token,hp,attacker.transform.position)==HitResult.Duplicate,"Parried token remains exactly once");
            UnityEngine.Object.Destroy(attacker); for(int i=0;i<20;i++)yield return null;
            hp.ClearInvulnerability(); hp.TakeDamage(1); for(int i=0;i<2;i++)yield return null;
            Require(visual.Pose==EthanPose.Hit,"Hit reaction"); for(int i=0;i<15;i++)yield return null;
            Require(player.TryAttack(false),"Hit leaves controls functional"); hp.TakeDamage(999); for(int i=0;i<2;i++)yield return null;
            Require(visual.Pose==EthanPose.Death && !player.TryAttack(true),"Death overrides attack");
            player.GetComponent<PlayerRespawn>().Respawn(); for(int i=0;i<4;i++)yield return null;
            Require(visual.Pose==EthanPose.Idle && !hp.IsDead,"Respawn pose reset");
            var clue=UnityEngine.Object.FindObjectsByType<StageClue>().First();
            Position(player,clue.transform.position+Vector3.back*1.2f+Vector3.up*.05f); yield return null;
            Require(player.GetComponent<StageInteraction>().TryInteract(),"Real interaction"); for(int i=0;i<2;i++)yield return null;
            Require(visual.Pose==EthanPose.Interaction,"Interaction gesture");
            visual.enabled=false; Require(!visual.VisualRoot.gameObject.activeSelf && player.transform.Find("Torso").GetComponent<Renderer>().enabled,"Disable restores original fallback");
            visual.enabled=true; yield return null;
            Require(!visual.UsingFallback && !player.transform.Find("Torso").GetComponent<Renderer>().enabled,"Reenable has no duplicate bodies");
            UnityEngine.Object.Destroy(visual.WeaponAnchor.gameObject); for(int i=0;i<2;i++)yield return null;
            Require(visual.UsingFallback && player.transform.Find("Torso").GetComponent<Renderer>().enabled,"Missing visual anchor safely restores fallback");
            for(int i=0;i<40;i++)yield return null;
            Require(player.TryAttack(false),"Fallback combat functional");
            Debug.Log("ANIMATION_PASS: five stage hierarchies, idle/walk/facing, immediate basic/wide exactly-once impact, collision dodge, guard timing/pause, hit/death/respawn, interaction, missing-anchor/disable fallback");
        }
    }
}

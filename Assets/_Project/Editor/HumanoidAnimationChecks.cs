using System;
using System.Collections;
using System.Linq;
using System.IO;
using TheHollowBelow.Player;
using TheHollowBelow.Combat;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static TheHollowBelow.Editor.Stage04Checks;

namespace TheHollowBelow.Editor
{
    public static class HumanoidAnimationChecks
    {
        public const string Flag="Hollow.HumanoidChecks.Run";
        public static void Locomotion()
        {HumanoidAnimationSetup.Install(false);SessionState.SetBool(Flag,true);Stage01Checks.Run();}
        public static void Run()
        {
            HumanoidAnimationSetup.Install(true);
            var before=File.ReadAllBytes(EthanVisualSetup.PrefabPath);HumanoidAnimationSetup.Install(true);
            Require(before.SequenceEqual(File.ReadAllBytes(EthanVisualSetup.PrefabPath)),"idempotent prefab integration");
            SessionState.SetBool(Flag,true);ComboCombatChecks.RunWithGraphics();
        }
        private static void Capture(PlayerCombat p,string name)
        {
            if(ParryAnimationChecks.NoCapture||SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;
            var obj=new GameObject("HumanoidCapture",typeof(Camera));var camera=obj.GetComponent<Camera>();camera.CopyFrom(Camera.main);
            camera.transform.position=p.transform.position+p.transform.rotation*new Vector3(2,2,3);
            camera.transform.LookAt(p.transform.position+Vector3.up*.9f);camera.orthographicSize=1.45f;
            var rt=new RenderTexture(960,960,24);var image=new Texture2D(960,960,TextureFormat.RGB24,false);var active=RenderTexture.active;
            string evidence=SessionState.GetBool(EnemyVarietyChecks.Flag,false)?EnemyVarietySetup.Evidence:SessionState.GetBool(EnemyVisualChecks.Flag,false)?EnemyVisualSetup.Evidence:"Docs/Evidence/Phase12B5A";
            evidence=LivingDungeonChecks.Route(evidence);
            try{camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,960,960),0,0);image.Apply();Directory.CreateDirectory(evidence);File.WriteAllBytes(evidence+"/humanoid-runtime-"+name+".png",image.EncodeToPNG());}
            finally{RenderTexture.active=active;UnityEngine.Object.Destroy(obj);UnityEngine.Object.Destroy(rt);UnityEngine.Object.Destroy(image);}
        }
        private static void Require(bool condition,string message)
        {if(!condition)throw new InvalidOperationException("HUMANOID_FAILED: "+message);}
        public static IEnumerator Gameplay(Keyboard keyboard,Mouse mouse,Gamepad pad)
        {
            var load=SceneManager.LoadSceneAsync(Stage01Generator.ScenePath);while(!load.isDone)yield return null;
            for(int i=0;i<6;i++)yield return null;
            var p=UnityEngine.Object.FindAnyObjectByType<PlayerCombat>();var a=p.GetComponent<HumanoidAnimation>();var rig=p.GetComponent<QuaterniusPresentation>();
            foreach(var e in UnityEngine.Object.FindObjectsByType<Enemies.EnemyBrain>())e.Health.TakeDamage(999);
            Require(a!=null && a.Ready,"valid humanoid/references");
            Require(a.clips.Select(c=>c.name).SequenceEqual(HumanoidAnimationSetup.Names) && a.clips.All(c=>c.events.Length==0),"exact mappings/no events");
            if(a.DirectionalReady)Require(a.directionalClips.Select(c=>c.name).SequenceEqual(DirectionalAnimationSetup.Names) && a.directionalClips.All(c=>c.isLooping && c.events.Length==0),"exact directional mappings/loops/no events");
            Position(p,new Vector3(0,.05f,5));for(int i=0;i<12;i++)yield return null;
            Require(a.OwnsSkeleton && a.Motion=="Idle_Loop","skeletal idle");
            Vector3 idleRoot=p.transform.position;
            for(int i=0;i<20;i++)yield return null;
            Require(Vector3.ProjectOnPlane(p.transform.position-idleRoot,Vector3.up).magnitude<.001f,"idle has no animation-driven displacement");
            Capture(p,"idle");
            var animator=rig.model.GetComponent<Animator>();Require(animator.enabled && !animator.applyRootMotion,"Animator ownership/root motion off");
            Quaternion idle=animator.GetBoneTransform(HumanBodyBones.RightUpperLeg).rotation;
            p.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse",keyboard,mouse);
            Button(keyboard.wKey,true);for(int i=0;i<20;i++)yield return null;
            Require(a.OwnsSkeleton && a.Motion==(a.DirectionalReady?DirectionalAnimationSetup.Names[0]:"Jog_Fwd_Loop") && Quaternion.Angle(idle,animator.GetBoneTransform(HumanBodyBones.RightUpperLeg).rotation)>5,"keyboard forward skeletal gait");
            Capture(p,"jog");
            Button(keyboard.wKey,false);for(int i=0;i<25;i++)yield return null;
            p.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad",pad);
            InputSystem.QueueDeltaStateEvent(pad.leftStick,new Vector2(0,.35f));InputSystem.Update();for(int i=0;i<20;i++)yield return null;
            Require(a.OwnsSkeleton && a.Motion=="Walk_Loop","virtual DS4 analog walk");
            Capture(p,"walk");
            InputSystem.QueueDeltaStateEvent(pad.rightStick,new Vector2(0,-1));InputSystem.Update();for(int i=0;i<25;i++)yield return null;
            if(a.DirectionalReady)
            {
                Require(a.OwnsSkeleton && animator.enabled && a.LocalVelocity.z<-.2f,"independent aim backward skeletal movement");
                Capture(p,"backward");
                for(int direction=0;direction<8;direction++)
                {
                    Position(p,new Vector3(0,.05f,5));
                    float angle=direction*Mathf.PI/4;
                    InputSystem.QueueDeltaStateEvent(pad.leftStick,new Vector2(Mathf.Sin(angle),Mathf.Cos(angle))*.7f);
                    InputSystem.QueueDeltaStateEvent(pad.rightStick,Vector2.up);InputSystem.Update();
                    Vector3 start=p.transform.position;
                    for(int i=0;i<25;i++)yield return null;
                    Vector3 expected=p.GetComponent<PlayerController>().MovementDirection;
                    Require(a.OwnsSkeleton && !animator.applyRootMotion && Vector3.Dot((p.transform.position-start).normalized,expected.normalized)>.85f,"directional movement authority "+direction);
                    Require(Vector3.Dot(p.transform.forward,p.GetComponent<PlayerController>().CameraRelative(Vector2.up).normalized)>.95f,"independent facing "+direction);
                    if(direction==2 || direction==6)Capture(p,"side-"+direction);
                }
                var directional=a.directionalClips[4];a.directionalClips[4]=null;
                InputSystem.QueueDeltaStateEvent(pad.leftStick,Vector2.down*.7f);InputSystem.Update();for(int i=0;i<25;i++)yield return null;
                Require(!a.OwnsSkeleton && !animator.enabled,"missing directional clip restores backward fallback");a.directionalClips[4]=directional;
            }
            else Require(!a.OwnsSkeleton && !animator.enabled,"independent aim backward movement uses procedural fallback");
            InputSystem.QueueDeltaStateEvent(pad.rightStick,Vector2.zero);InputSystem.Update();
            InputSystem.QueueDeltaStateEvent(pad.leftStick,Vector2.zero);InputSystem.Update();for(int i=0;i<25;i++)yield return null;
            var bone=animator.GetBoneTransform(HumanBodyBones.RightHand);Quaternion frozen=bone.rotation;
            Time.timeScale=0;for(int i=0;i<5;i++)yield return null;
            Require(Quaternion.Angle(frozen,bone.rotation)<.01f,"pause freezes skeletal pose");Time.timeScale=1;
            a.enabled=false;rig.Apply();Require(!a.OwnsSkeleton && !animator.enabled,"disable returns procedural ownership");a.enabled=true;
            for(int i=0;i<12;i++)yield return null;
            Require(a.OwnsSkeleton,"re-enable skeletal ownership");
            var saved=a.clips[0];a.clips[0]=null;rig.Apply();Require(!a.OwnsSkeleton && !animator.enabled,"missing clip safe fallback");a.clips[0]=saved;
            for(int i=0;i<12;i++)yield return null;
            if(a.swordEnabled)
            {
                Position(p,new Vector3(0,.05f,5));p.ResetCombat();for(int i=0;i<10;i++)yield return null;
                Vector3 root=p.transform.position;Quaternion facing=p.transform.rotation;
                var target=new GameObject("HumanoidImpact",typeof(Health),typeof(BoxCollider),typeof(SphereCollider));target.transform.position=new Vector3(0,.9f,6.4f);Physics.SyncTransforms();
                int hits=0;target.GetComponent<Health>().OnDamaged+=n=>hits++;
                Quaternion before=rig.bones[1].rotation;
                Require(p.TryAttack(false) && a.Motion=="Sword_Regular_A" && hits==1 && Quaternion.Angle(before,rig.bones[1].rotation)>20,"instant A impact/one hit/synchronous skeleton");
                for(int step=0;step<3;step++)
                {
                    Require(a.Motion==HumanoidAnimationSetup.Names[3+step],"distinct sword mapping "+step);
                    while(p.IsWindingUp)yield return null;
                    Capture(p,"sword-"+(step+1)+"-impact");
                    if(step<2)
                    {
                        while(p.StrikeElapsed<p.ComboStep.bufferOpen+.02f)yield return null;
                        Require(p.TryAttack(false),"buffer accepted");
                        int seq=p.AttackSequence;
                        while(p.AttackSequence==seq)
                        {Require(a.OwnsSkeleton && a.Motion==HumanoidAnimationSetup.Names[3+step],"no idle gap between queued strikes");yield return null;}
                        Quaternion transition=rig.bones[1].rotation;
                        yield return null;
                        Require(Quaternion.Angle(transition,rig.bones[1].rotation)<65,"bounded first blended transition frame");
                    }
                }
                for(int i=0;i<65;i++)yield return null;
                Require(a.Motion=="Idle_Loop" && a.OwnsSkeleton,"finisher recovery to idle");
                Require(Vector3.ProjectOnPlane(root-p.transform.position,Vector3.up).magnitude<.01f && Quaternion.Angle(facing,p.transform.rotation)<.01f,"attack root stable");
                p.ResetCombat();Require(p.TryAttack(true) && !a.OwnsSkeleton && !animator.enabled,"Sword heavy stays procedural");
                p.ResetCombat();
                UnityEngine.Object.Destroy(target);
            }
            Debug.Log("HUMANOID_PASS: Avatar/mappings, keyboard/virtual DS4 gaits, pause/ownership/fallback"+(a.swordEnabled?", distinct A/B/C buffered chain/instant impact/root stability":" (locomotion stage)"));
        }
    }
}

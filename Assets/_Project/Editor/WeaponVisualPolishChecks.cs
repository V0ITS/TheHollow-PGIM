using System;
using System.Collections;
using System.IO;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using static TheHollowBelow.Editor.Stage04Checks;

namespace TheHollowBelow.Editor
{
    public static class WeaponVisualPolishChecks
    {
        public const string Flag="Hollow.WeaponVisualPolishChecks.Run";
        public static void Run()
        {
            WeaponVisualPolishSetup.Run();
            var paths=Directory.GetFiles("Assets/_Project","*",SearchOption.AllDirectories);var bytes=paths.Select(File.ReadAllBytes).ToArray();
            WeaponVisualPolishSetup.Run();for(int i=0;i<paths.Length;i++)Require(bytes[i].SequenceEqual(File.ReadAllBytes(paths[i])),"Rerun changed "+paths[i]);
            SessionState.SetBool(Flag,true);WeaponStylesChecks.Run();
        }
        public static void RunWithGraphics(){SessionState.SetBool("Hollow.VisualPolish.Capture",true);Run();}
        private static void Require(bool value,string message){if(!value)throw new InvalidOperationException("WEAPON_VISUAL_POLISH_FAILED: "+message);}
        private static IEnumerator Wait(float seconds){float end=Time.time+seconds;while(Time.time<end)yield return null;yield return null;}
        private static void Capture(PlayerCombat p,string name,bool close=false)
        {
            if(!SessionState.GetBool("Hollow.VisualPolish.Capture",false))return;
            Camera camera=Camera.main;GameObject preview=null;
            if(close)
            {
                preview=new GameObject("GripCapture",typeof(Camera));camera=preview.GetComponent<Camera>();camera.CopyFrom(Camera.main);
                camera.transform.position=p.transform.position+new Vector3(2,1.9f,2.6f);camera.transform.LookAt(p.transform.position+Vector3.up*1.15f);camera.orthographicSize=1.15f;
            }
            var old=camera.targetTexture;var active=RenderTexture.active;var rt=new RenderTexture(1280,960,24);var image=new Texture2D(1280,960,TextureFormat.RGB24,false);
            try{camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,1280,960),0,0);image.Apply();File.WriteAllBytes("C:/Users/acer/AppData/Local/Temp/opencode/polish-"+p.Style+"-"+name+".png",image.EncodeToPNG());}
            finally{camera.targetTexture=old;RenderTexture.active=active;UnityEngine.Object.Destroy(rt);UnityEngine.Object.Destroy(image);if(preview!=null)UnityEngine.Object.Destroy(preview);}
        }
        public static IEnumerator Gameplay()
        {
            var load=SceneManager.LoadSceneAsync(Stage01Generator.ScenePath);while(!load.isDone)yield return null;for(int i=0;i<6;i++)yield return null;
            var p=UnityEngine.Object.FindAnyObjectByType<PlayerCombat>();var rpg=p.GetComponent<PlayerRpg>();var polish=p.GetComponent<WeaponVisualPolish>();var bones=p.GetComponent<HumanoidPolish>();var rig=p.GetComponent<QuaterniusPresentation>();
            foreach(var enemy in UnityEngine.Object.FindObjectsByType<Enemies.EnemyBrain>())enemy.Health.TakeDamage(999);
            WeaponStylesSetup.Grant();Require(bones.Ready && rig.IsReady,"Bone mappings");
            foreach(WeaponStyle style in Enum.GetValues(typeof(WeaponStyle)))
            {
                Position(p,new Vector3(0,.05f,5));yield return null;
                int slot=Enumerable.Range(0,rpg.Inventory.Capacity).First(i=>rpg.Inventory[i].Item?.WeaponStyle?.presentation==style);
                Require(rpg.TryEquip(slot),"Equip "+style);for(int i=0;i<4;i++)yield return null;
                Require(polish.PresentedStyle==style && polish.ActiveWeapon.parent==rig.sword && rig.sword.parent==bones.rightHand,"Hand attachment/style");
                var visible=p.GetComponentsInChildren<MeshRenderer>().Where(r=>r.enabled && r.name.StartsWith("Polished")).ToArray();
                Require(visible.Length==1 && visible[0].name=="Polished"+style,"Exactly one visible weapon");
                foreach(var renderer in p.GetComponentsInChildren<MeshRenderer>())
                    if(renderer.name.StartsWith("RustySword") || renderer.name=="PracticeSword")Require(!renderer.enabled,"Legacy weapon suppressed: "+renderer.name);
                Require(visible[0].sharedMaterials.All(m=>m!=null && m.shader.name=="Universal Render Pipeline/Lit"),"URP materials");
                Require(polish.ActiveWeapon.GetComponent<MeshFilter>().sharedMesh.vertexCount<3000,"Mesh budget");
                rig.Apply();Vector3 hand=bones.rightHand.position;Quaternion wrist=bones.rightHand.rotation;
                for(int repeat=0;repeat<4;repeat++)rig.Apply();
                Require(Vector3.Distance(hand,bones.rightHand.position)<.0001f && Quaternion.Angle(wrist,bones.rightHand.rotation)<.05f,"Repeated pose application does not accumulate bone offsets");
                Capture(p,"idle");Capture(p,"grip",true);
                var guard=p.transform.Find("ParryGuard").GetComponent<Renderer>();
                Require(!guard.enabled,"No floating parry guard at idle");
                p.ResetCombat();Require(p.GetComponent<ParrySystem>().TryParry(),"Parry cue start");
                yield return null;yield return null;var humanoid=p.GetComponent<HumanoidAnimation>();Require(guard.enabled || humanoid!=null&&humanoid.OwnsSkeleton&&humanoid.Motion=="Sword_Block","Parry cue: defensive weapon or legacy fallback");
                Capture(p,"parry",true);p.ResetCombat();yield return null;yield return null;
                Require(!guard.enabled,"Parry cue clears on reset");
                var target=new GameObject("PolishHit",typeof(Health),typeof(BoxCollider),typeof(SphereCollider));target.transform.position=new Vector3(0,.9f,6.5f);Physics.SyncTransforms();
                int damageFrame=-1;target.GetComponent<Health>().OnDamaged+=n=>damageFrame=Time.frameCount;
                int bursts=polish.ConfirmedBursts;Vector3 root=p.transform.position;Quaternion rotation=p.transform.rotation;
                for(int heavy=0;heavy<2;heavy++)
                {
                    p.ResetCombat();target.GetComponent<Health>().ResetHealth();damageFrame=-1;bursts=polish.ConfirmedBursts;
                    Require(p.TryAttack(heavy==1),"Attack "+style);
                    if(p.IsWindingUp)
                    {
                        Require(!polish.EffectsActive,"No VFX before active window");
                        while(p.IsWindingUp && p.WindupProgress<.7f)yield return null;
                        Capture(p,heavy==1?"heavy-anticipation":"basic-anticipation");
                        while(p.IsWindingUp)yield return null;
                    }
                    Require(polish.ImpactFrame==damageFrame && polish.ConfirmedBursts==bursts+1,"Same-frame impact and one confirmed burst");
                    Capture(p,heavy==1?"heavy-impact":"basic-impact");Capture(p,heavy==1?"heavy-grip":"basic-grip",true);
                    if(heavy==0)
                    {
                        Time.timeScale=0;for(int paused=0;paused<3;paused++)yield return null;
                        Require(polish.EffectsActive && polish.ConfirmedBursts==bursts+1,"Pause retains frozen effects without repeated bursts");Time.timeScale=1;
                    }
                    var wait=Wait(.08f);while(wait.MoveNext())yield return wait.Current;Capture(p,heavy==1?"heavy-followthrough":"basic-followthrough");
                    Require(polish.ConfirmedBursts==bursts+1,"No duplicate spark on active sweeps");
                    wait=Wait(2);while(wait.MoveNext())yield return wait.Current;
                    Require(!polish.EffectsActive && Vector3.ProjectOnPlane(p.transform.position-root,Vector3.up).magnitude<.01f && Quaternion.Angle(rotation,p.transform.rotation)<.01f,"Clean recovery, authoritative root stable");
                }
                p.ResetCombat();p.TryAttack(true);p.ResetCombat();yield return null;Require(!polish.EffectsActive,"Reset cleans effects");
                target.transform.position=new Vector3(20,.9f,5);Physics.SyncTransforms();
                bursts=polish.ConfirmedBursts;p.ResetCombat();Require(p.TryAttack(false),"Miss attack starts");
                var miss=Wait(2);while(miss.MoveNext())yield return miss.Current;
                Require(polish.ConfirmedBursts==bursts && !polish.EffectsActive,"Miss creates no confirmed-hit sparks");
                target.transform.position=new Vector3(0,.9f,6.5f);Physics.SyncTransforms();p.ResetCombat();
                p.TryAttack(false);p.GetComponent<Health>().ClearInvulnerability();p.GetComponent<Health>().TakeDamage(999);yield return null;Require(!polish.EffectsActive,"Death cleans effects");
                p.GetComponent<PlayerRespawn>().Respawn();yield return null;
                rig.enabled=false;yield return null;
                Require(polish.ActiveWeapon.parent==polish.anchors[0] && polish.ActiveWeapon.GetComponent<Renderer>().enabled && !rig.model.gameObject.activeSelf,"Modular fallback weapon");
                rig.enabled=true;yield return null;polish.enabled=false;yield return null;
                Require(!polish.EffectsActive && !polish.ActiveWeapon.gameObject.activeSelf && guard.enabled,"Polish disable returns originals and legacy cue");polish.enabled=true;yield return null;
                UnityEngine.Object.Destroy(target);yield return null;
            }
            var old=polish;load=SceneManager.LoadSceneAsync(Stage01Generator.ScenePath);while(!load.isDone)yield return null;for(int i=0;i<5;i++)yield return null;
            Require(old==null && UnityEngine.Object.FindObjectsByType<WeaponVisualPolish>().Length==1 && !UnityEngine.Object.FindAnyObjectByType<WeaponVisualPolish>().EffectsActive,"Scene-local effects destroyed");
            Debug.Log("WEAPON_VISUAL_POLISH_PASS: three visuals/one visible mesh, hand anchors, bones, immediate confirmed-hit effects/dedup, cancellation/death/transition/fallback, root unchanged");
        }
    }
}

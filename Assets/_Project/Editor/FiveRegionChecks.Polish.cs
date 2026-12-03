using System.Collections;
using System.IO;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static partial class FiveRegionChecks
    {
        static IEnumerator PolishTests()
        {
            var p=world.player;var hp=p.GetComponent<Health>();var a=p.GetComponent<HumanoidAnimation>();var rig=p.GetComponent<QuaterniusPresentation>();var pose=p.GetComponent<EthanVisualAnimator>();var parry=p.GetComponent<ParrySystem>();var rpg=p.GetComponent<PlayerRpg>();
            Require(a.Ready&&a.DirectionalReady&&rig.IsReady,"15D humanoid/rig ready");
            var animator=rig.model.GetComponent<Animator>();
            Require(animator.avatar.isValid&&animator.avatar.isHuman&&animator.runtimeAnimatorController==null&&!animator.applyRootMotion&&!animator.fireEvents,"15D manual graph owns events/root motion");
            Require(a.clips.Concat(a.directionalClips).Append(a.parryClip).All(c=>c!=null&&c.humanMotion&&c.events.Length==0),"15D imported clips/event integrity");
            Require(p.GetComponent<WeaponVisualPolish>().anchors.All(t=>t!=null&&t.IsChildOf(p.transform)),"15D attachments");
            Pass("15D-character-avatar-clips-attachments");
            hp.GrantInvulnerability(120);var saved=rpg.CaptureSession();
            foreach(string name in new[]{"RustySword","Greatsword","BattleAxe","GuardianBlade"})
            {
                p.ResetCombat();var item=AssetDatabase.LoadAssetAtPath<ItemDefinition>(RpgStageSetup.ItemsPath+"/"+name+".asset");if(rpg.Inventory.Count(item.Id)==0)Require(rpg.Inventory.TryAdd(item,1),"15D weapon fixture");Require(rpg.TryEquip(Enumerable.Range(0,rpg.Inventory.Capacity).First(i=>rpg.Inventory[i].Item==item)),"15D equip");
                Require(p.TryAttack(false),"15D attack");yield return Wait(2);Require(pose.Pose==EthanPose.BasicAttack,"15D basic pose");
                while(p.State==CombatState.Attacking&&Time.time<Field<float>(p,"activeEnds"))yield return null;
                Require(parry.TryParry(),"15D attack recovery parry");yield return Wait(2);
                Require(a.OwnsSkeleton&&a.Motion=="Sword_Block"&&parry.IsActive,"15D immediate parry presentation");
                Require(Mathf.Abs(Field<float>(parry,"activeWindow")-.2f)<.00001f&&Field<float>(parry,"recovery")==.25f&&Field<float>(parry,"cooldown")==1,"15D timers preserved");
                yield return Wait(65);Require(p.State==CombatState.Normal,"15D parry recovery");
                Require(!animator.applyRootMotion&&!animator.fireEvents&&rig.sword.IsChildOf(p.transform),"15D graph/attachment after cancel");
            }
            rpg.RestoreSession(saved);p.ResetCombat();Require(p.TryDodge(),"15D dodge");yield return Wait(2);
            var feedback=p.GetComponent<EncounterFeedback>();Require(Field<float>(feedback,"flashUntil")>Time.time,"15D dodge feedback survives owner");
            var block=new MaterialPropertyBlock();var renderers=Field<Renderer[]>(feedback,"renderers");var renderer=renderers.First(r=>r!=null);renderer.GetPropertyBlock(block);Require(block.GetColor("_BaseColor")==new Color(.4f,.7f,.8f),"15D dodge visible color");
            yield return Wait(70);Require(p.State==CombatState.Normal&&a.OwnsSkeleton,"15D return locomotion");
            Pass("15D-four-weapons-parry-dodge-transitions");Ownership();
            foreach(var boss in new[]{((TheHollowBelow.Stage.Stage04Progress)world.Fourth.Region.Status).Boss,((TheHollowBelow.Stage.Stage05Progress)world.Fifth.Region.Status).Boss})
            {
                var region=boss==((TheHollowBelow.Stage.Stage04Progress)world.Fourth.Region.Status).Boss?world.Fourth.Region:world.Fifth.Region;
                region.Enter();Place(new Vector3((boss.ArenaMin.x+boss.ArenaMax.x)*.5f,boss.transform.position.y,boss.ArenaMin.y+2));
                hp.GrantInvulnerability(120);yield return Wait(5);Require(boss.Engaged,"15D boss engaged");
                var adapter=boss.GetComponent<EnemyVisualAdapter>();Require(adapter.GraphReady&&!adapter.animator.applyRootMotion&&!adapter.animator.fireEvents,"15D boss graph");
                var actorPosition=boss.transform.position;var visualPosition=adapter.pivot.localPosition;
                boss.Health.TakeDamage(boss.Health.MaxHP/2);yield return Wait(35);
                Require(boss.Phase==2&&boss.TransitionCount==1&&boss.IsTransitioning,"15D phase once");
                Require(Vector3.Distance(actorPosition,boss.transform.position)<.001f&&adapter.pivot.localPosition.y>visualPosition.y,"15D phase visual only");
                yield return Wait(65);Require(!boss.IsTransitioning,"15D unchanged phase pause");
                boss.ResetEncounter();
            }
            Pass("15D-both-boss-phase-visual-only");
            yield return Wait(10);
            var lights=Object.FindObjectsByType<Light>();Require(lights.Length==37&&lights.Count(l=>l.shadows!=LightShadows.None)==1,"15D 37 lights one shadow");
            Require(world.sun!=null&&world.gameplayCamera==Camera.main,"15D lighting/camera references");
            foreach(var cutaway in Object.FindObjectsByType<TheHollowBelow.Stage.AtmosphereOcclusion>())
            {
                Require(cutaway.candidates!=null&&cutaway.candidates.Any(r=>r!=null)&&cutaway.candidates.All(r=>r==null||r.GetComponentInParent<Health>()==null),"15D authored geometry only "+cutaway.gameObject.scene.path);
                File.AppendAllText(Evidence+"/occlusion.txt",cutaway.gameObject.scene.path+" candidates="+cutaway.candidates.Length+" removed/null="+cutaway.candidates.Count(r=>r==null)+"\n");
                var originals=Field<bool[]>(cutaway,"originals");cutaway.Restore();Require(cutaway.candidates.Select((r,i)=>r==null||r.forceRenderingOff==originals[i]).All(x=>x),"15D occlusion restore");
                Require(Field<Camera>(cutaway,"view")==world.gameplayCamera,"15D cutaway acquired shared camera");
                var blocks=typeof(TheHollowBelow.Stage.AtmosphereOcclusion).GetMethod("Blocks",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
                var target=p.transform.position+Vector3.up*.9f;var origin=world.gameplayCamera.transform.position;
                Require((bool)blocks.Invoke(cutaway,new object[]{new Bounds(Vector3.Lerp(origin,target,.5f),Vector3.one),target}),"15D camera blocker cutaway");
                Require(!(bool)blocks.Invoke(cutaway,new object[]{new Bounds(target+(target-origin).normalized*3,Vector3.one),target}),"15D behind target remains");
            }
            Pass("15D-camera-cutaway-light-budget");
            world.Fifth.Region.Enter();var memory=p.GetComponent<TheHollowBelow.Memory.PlayerMemory>();
            var pickup=world.Fifth.GetComponentsInChildren<TheHollowBelow.Memory.MemoryEchoPickup>().First();
            Place(pickup.transform.position+Vector3.back);yield return Wait(3);
            var interaction=p.GetComponent<TheHollowBelow.Stage.StageInteraction>();interaction.RefreshTarget();Require(interaction.Current==pickup,"15D memory fixture reachable");
            int cues=Field<int>(world.hud,"memoryCueCount"),count=memory.Count;Require(interaction.TryInteract(),"15D memory interaction");yield return Wait(3);
            Require(memory.Count==count+1&&Field<int>(world.hud,"memoryCueCount")==cues+1&&Field<float>(world.hud,"memoryNoticeUntil")>Time.time,"15D one pickup notification");
            var sources=world.hud.GetComponents<AudioSource>();var ui=Field<AudioSource>(world.hud,"uiAudio");var voices=Field<AudioSource[]>(world.hud,"combatVoices");Require(sources.Length==4+voices.Count(s=>s!=null)&&sources.Length<=11&&ui.volume==.18f&&ui.ignoreListenerPause&&!ui.ignoreListenerVolume,"15D2 bounded combat pool plus preserved gameplay/UI ownership/volume");
            Require(Field<AudioClip>(world.hud,"confirmSound")!=null&&ui.isPlaying,"15D actual UI cue playback");
            pickup.Interact();yield return Wait(3);Require(Field<int>(world.hud,"memoryCueCount")==cues+1,"15D duplicate pickup silent");
            var snapshot=memory.CaptureSession();memory.RestoreSession(snapshot);yield return Wait(3);Require(Field<int>(world.hud,"memoryCueCount")==cues+1,"15D restore silent");
            world.hud.SetPaused(true);float notice=Field<float>(world.hud,"memoryNoticeUntil")-Time.time;yield return Wait(10);Require(!interaction.TryInteract()&&Mathf.Abs(Field<float>(world.hud,"memoryNoticeUntil")-Time.time-notice)<.001f,"15D pause freezes memory notice");world.hud.SetPaused(false);
            Pass("15D-memory-ui-single-cue-restore-pause");
            var clips=Resources.FindObjectsOfTypeAll<AnimationClip>();var audio=Resources.FindObjectsOfTypeAll<AudioClip>();
            File.WriteAllLines(Evidence+"/presentation-metrics.txt",new[]{"animationClips="+clips.Length,"animationBytes="+clips.Sum(c=>UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(c)),"audioClips="+audio.Length,"audioBytes="+audio.Sum(c=>UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(c)),"materials="+Resources.FindObjectsOfTypeAll<Material>().Length,"particles="+Object.FindObjectsByType<ParticleSystem>().Length,"audioSources="+Object.FindObjectsByType<AudioSource>().Length});
        }
    }
}

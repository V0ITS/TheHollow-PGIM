using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Player;
using TheHollowBelow.Stage;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static partial class FiveRegionChecks
    {
        static int Cue(string field)=>Field<int>(world.hud,field);
        static AudioSource[] Voices=>Field<AudioSource[]>(world.hud,"combatVoices");
        static int peakCombatPlaying,peakTotalPlaying,audioSamples;
        static void SampleCombatAudio()
        {
            audioSamples++;peakCombatPlaying=Math.Max(peakCombatPlaying,Voices.Count(s=>s!=null&&s.isPlaying));peakTotalPlaying=Math.Max(peakTotalPlaying,world.hud.GetComponents<AudioSource>().Count(s=>s.isPlaying));
        }
        static int Subs(object owner,string field)=>Field<Delegate>(owner,field)?.GetInvocationList().Count(d=>d.Target==world.hud)??0;
        static IEnumerator CombatAudioTests()
        {
            Directory.CreateDirectory(Evidence);var p=world.player;var hp=p.GetComponent<Health>();var parry=p.GetComponent<ParrySystem>();var hud=world.hud;
            foreach(var name in CombatAudioImportChecks.Names)
            {
                var clip=Resources.Load<AudioClip>("HollowAudio/"+Path.GetFileNameWithoutExtension(name));var importer=(AudioImporter)AssetImporter.GetAtPath(AudioIntegrationChecks.Folder+name);
                Require(clip!=null&&clip.length>0&&clip.channels==1&&importer.forceToMono&&importer.defaultSampleSettings.compressionFormat==AudioCompressionFormat.PCM&&importer.defaultSampleSettings.loadType==AudioClipLoadType.DecompressOnLoad,"combat import "+name);
            }
            foreach(var name in AudioIntegrationChecks.Names)Require(Resources.Load<AudioClip>("HollowAudio/"+name)!=null,"preserved clip "+name);
            Require(Field<AudioSource>(hud,"ambienceAudio").isPlaying&&Field<AudioSource>(hud,"explorationAudio").isPlaying,"preserved beds");Pass("15D2-01-existing-audio-preservation-import");
            Place(new Vector3(0,.05f,4));yield return Wait(3);var probe=new GameObject("AudioParryProbe");probe.transform.position=p.transform.position+Vector3.forward*1.5f;var attacker=probe.AddComponent<Health>();
            int n=Cue("parrySoundCount"),damage=Cue("playerDamageSoundCount");Require(parry.TryParry(),"accepted parry");var hit=new IncomingHit(attacker,10,true);
            Require(IncomingHitResolver.Resolve(hit,hp,probe.transform.position)==HitResult.Parried&&Cue("parrySoundCount")==n+1&&Voices[0].clip.name=="sword-clash-03"&&Voices[0].isPlaying,"outcome success cue");
            IncomingHitResolver.Resolve(hit,hp,probe.transform.position);Require(Cue("parrySoundCount")==n+1&&Cue("playerDamageSoundCount")==damage,"consumed no duplicate");yield return Wait(30);
            p.ResetCombat();yield return Wait(2);n=Cue("failedParrySoundCount");Require(parry.TryParry(),"empty parry");yield return Wait(14);Require(Cue("failedParrySoundCount")==n+1&&Voices[0].clip.name=="tube-plastic-whoosh-01","expired window empty movement cue");Pass("15D2-02-authoritative-parry-success-failure");
            n=Cue("parrySoundCount");int dodge=Cue("dodgeSoundCount");Require(!parry.TryParry()&&!p.TryDodge()&&Cue("parrySoundCount")==n&&Cue("dodgeSoundCount")==dodge,"recovery rejection silent");
            hud.SetPaused(true);yield return Wait(2);Require(!parry.TryParry()&&!p.TryDodge()&&Cue("dodgeSoundCount")==dodge,"paused rejection silent");hud.SetPaused(false);yield return Wait(2);Pass("15D2-03-rejected-action-silence");
            p.ResetCombat();yield return Wait(2);Require(p.TryDodge()&&Cue("dodgeSoundCount")==dodge+1&&Voices[0].clip.name=="tube-plastic-whoosh-01"&&Voices[0].isPlaying,"actual dodge once");Require(!p.TryDodge()&&Cue("dodgeSoundCount")==dodge+1,"duplicate dodge rejected");yield return Wait(30);Require(Cue("dodgeSoundCount")==dodge+1,"no delayed dodge cue");Object.Destroy(probe);Pass("15D2-04-dodge-once");
            Place(new Vector3(0,.05f,4));yield return Wait(4);n=Cue("footSoundCount");yield return Walk(new Vector3(0,0,10));int steps=Cue("footSoundCount")-n;Require(steps>=3&&steps<=4,"distance footsteps "+steps);n=Cue("footSoundCount");yield return Wait(30);Require(Cue("footSoundCount")==n,"stationary silence");Pass("15D2-05-distance-cadence");
            hud.SetPaused(true);InputSystem.QueueStateEvent(pad,new GamepadState{leftStick=Vector2.up});yield return Wait(30);Require(Cue("footSoundCount")==n,"pause steps suppressed");InputSystem.QueueStateEvent(pad,new GamepadState());hud.SetPaused(false);yield return Wait(3);
            hp.ClearInvulnerability();hp.TakeDamage(10000);yield return Wait(15);Require(Cue("footSoundCount")==n&&Voices.Take(5).All(s=>!s.isPlaying),"death steps and combat stopped");Require(p.GetComponent<PlayerRespawn>().Respawn(),"respawn");yield return Wait(4);Require(Cue("footSoundCount")==n,"respawn no step");Pass("15D2-06-death-pause-respawn-suppression");
            foreach(var kind in new[]{EnemyKind.LostSkeleton,EnemyKind.MireCrawler,EnemyKind.ArcaneWisp})
            {
                var enemy=Object.FindObjectsByType<EnemyBrain>().First(e=>e.Kind==kind);var region=enemy.GetComponentInParent<TheHollowBelow.World.WorldRegion>();region.Enter();
                hp.ResetHealth();hp.GrantInvulnerability(100);Place(enemy.transform.position+enemy.transform.forward*(kind==EnemyKind.ArcaneWisp?4:1.4f));yield return Wait(3);n=Cue("enemySoundCount");
                for(int i=0;i<600&&Cue("enemySoundCount")==n;i++)yield return null;
                Require(Cue("enemySoundCount")>n,"actual enemy execution "+kind);Require(Voices.Skip(3).Take(2).Any(s=>s.clip!=null&&s.clip.name==(kind==EnemyKind.ArcaneWisp?"magical_1":"tube-plastic-whoosh-01")),"enemy clip "+kind);
                if(kind==EnemyKind.ArcaneWisp){MagicProjectile.ClearOwner(enemy.GetComponent<Health>());yield return Wait(2);Require(!MagicProjectile.HasLiveOwner(enemy.GetComponent<Health>())&&Voices.Skip(3).Take(2).All(s=>s.clip==null||s.clip.name!="magical_1"||!s.isPlaying),"projectile cleanup silences cast");}
                if(kind==EnemyKind.ArcaneWisp){n=Cue("enemySoundCount");enemy.GetComponent<Health>().ClearInvulnerability();enemy.GetComponent<Health>().TakeDamage(1);Require(Cue("enemySoundCount")==n+1&&Voices.Skip(3).Take(2).Any(s=>s.clip.name=="magical_2"&&s.isPlaying),"Wisp damage texture");}
                n=Cue("enemySoundCount");enemy.GetComponent<Health>().ClearInvulnerability();enemy.GetComponent<Health>().TakeDamage(10000);Require(Cue("enemySoundCount")==n+1,"defeat once "+kind);enemy.gameObject.SetActive(false);yield return Wait(2);
                var owners=Field<Component[]>(hud,"voiceOwners");for(int i=3;i<=4;i++)if(owners[i]==enemy)Require(!Voices[i].isPlaying,"disabled owner stop");enemy.gameObject.SetActive(true);
            }
            Pass("15D2-07-three-enemy-lifecycle-projectile-cleanup");
            int phases=Cue("bossPhaseSoundCount"),defeats=Cue("bossDefeatSoundCount"),pulses=Cue("pulseSoundCount");
            foreach(var region in new[]{world.Fourth.Region,world.Fifth.Region})
            {
                region.Enter();var boss=region.GetComponentInChildren<LastWarden>();hp.ResetHealth();hp.GrantInvulnerability(1000);boss.ResetEncounter();Place(boss.transform.position+Vector3.back*1.7f);
                n=Cue("bossActivationSoundCount");yield return Wait(5);Require(boss.Engaged&&Cue("bossActivationSoundCount")==n+1,"boss activation "+boss.BossName);
                for(int index=0;index<3;index++)
                {
                    n=Cue("bossAttackSoundCount");yield return Windup(boss,index);yield return Wait(2);Require(Cue("bossAttackSoundCount")>n&&Voices[2].isPlaying&&Voices[2].clip.name==(index==2?"magical_3":"tube-plastic-whoosh-01"),"boss windup mapping "+boss.BossName+" "+index);
                    Require(boss.GetComponentInChildren<LineRenderer>(true).enabled,"visual telegraph retained");while(boss.State==EnemyState.Windup)yield return null;
                }
                n=Cue("playerDamageSoundCount");hp.ClearInvulnerability();yield return Windup(boss,0);while(boss.State==EnemyState.Windup)yield return null;Require(Cue("playerDamageSoundCount")==n+1,"confirmed boss impact");hp.GrantInvulnerability(1000);
                boss.Health.TakeDamage(boss.Health.MaxHP/2);yield return Wait(2);Require(Cue("bossPhaseSoundCount")==++phases&&Voices[2].clip.name=="magical_4"&&boss.Phase==2,"phase once");yield return Wait(3);Require(Cue("bossPhaseSoundCount")==phases,"phase no duplicate");
                boss.Health.TakeDamage(10000);Require(Cue("bossDefeatSoundCount")==++defeats&&Voices[2].clip.name=="magical_7","boss defeat");yield return Wait(110);
            }
            Pass("15D2-08-both-bosses-activation-three-attacks-impact-defeat");Pass("15D2-09-both-bosses-phase-once");Require(Cue("pulseSoundCount")==pulses+1,"Pulse separate from Judgment");Pass("15D2-10-distinct-unparryable-Pulse");
            var finale=(Stage05Progress)world.Fifth.Region.Status;
            foreach(var ending in new[]{HollowEnding.Seal,HollowEnding.Release})
            {
                n=Cue("endingSoundCount");Require(finale.PreviewChoice(ending),"preview");yield return Wait(2);Require(Cue("endingSoundCount")==n,"preview no ending cue");finale.CancelChoice();Require(finale.PreviewChoice(ending),"second preview");yield return Wait(2);finale.ObserveConfirmationRelease(false);Require(finale.ConfirmChoice(),"confirm");
                Require(Cue("endingSoundCount")==n+1&&Voices[5].isPlaying&&Voices[5].clip.name==(ending==HollowEnding.Seal?"magical_5":"magical_4"),"confirmed ending cue");Require(!finale.ConfirmChoice()&&Cue("endingSoundCount")==n+1,"ending duplicate silent");
                var state=world.Fifth.Region.Capture();world.Fifth.Region.Restore(state);Require(Cue("endingSoundCount")==n+1,"snapshot no ending replay");
                hud.Restart();yield return Wait(4);Require(!Voices[5].isPlaying&&Cue("endingSoundCount")==n+1,"rollback clears ending");
                if(ending==HollowEnding.Seal){world.Fifth.Region.Enter();yield return VictoryFixture();}
            }
            Pass("15D2-11-Seal-Release-confirmation-restore");
            foreach(var region in new[]{world.Second.Region,world.Third.Region,world.Fourth.Region,world.Fifth.Region,world.First.Region}){region.Enter();Require(Voices.All(s=>!s.isPlaying),"rebind stops voices");}
            Require(Subs(p,"OnDodgeStarted")==1&&Subs(parry,"OnSucceeded")==1&&Subs(parry,"OnFailed")==1,"one subscription each");
            var oldHeart=world.Fifth;yield return world.ReloadHeart();yield return Wait(4);Require(oldHeart==null&&Voices.All(s=>!s.isPlaying),"actual unload/reload silent");Pass("15D2-12-region-rebind-unload");
            Place(new Vector3(0,.05f,4));yield return Wait(3);p.ResetCombat();Require(p.TryDodge(),"mute fixture dodge");AudioListener.pause=true;float clock=Voices[0].time;yield return Wait(5);Require(Mathf.Abs(Voices[0].time-clock)<.02f,"listener pause");AudioListener.pause=false;
            AudioListener.volume=0;Require(Voices.All(s=>!s.ignoreListenerVolume&&!s.ignoreListenerPause),"mute policies");AudioListener.volume=1;hud.SetPaused(true);yield return Wait(2);Require(Voices.Take(5).All(s=>!s.isPlaying),"game pause stops combat");hud.SetPaused(false);yield return Wait(2);Pass("15D2-13-pause-mute");
            Require(Object.FindObjectsByType<AudioListener>().Length==1,"single listener");Pass("15D2-14-single-listener");
            hud.enabled=false;Require(Subs(p,"OnDodgeStarted")==0&&Subs(parry,"OnSucceeded")==0&&Voices.All(s=>!s.isPlaying),"disable unsubscribes");hud.enabled=true;yield return Wait(2);Ownership();
            Require(Object.FindObjectsByType<AudioSource>().All(s=>s.gameObject==hud.gameObject)&&hud.GetComponents<AudioSource>().Length==11&&Voices.Length==7&&Subs(p,"OnDodgeStarted")==1,"bounded HUD authority with independent player damage voice");Pass("15D2-15-single-authority-bounded-pool");
            // Destroyed Unity-object references differ from CLR null; test the actual pooled cleanup path.
            var ownerProbe=new GameObject("DestroyedAudioOwner");ownerProbe.transform.position=p.transform.position;
            var cue=typeof(TheHollowBelow.UI.Stage01HUD).GetMethod("CombatCue",BindingFlags.NonPublic|BindingFlags.Instance);
            Require((bool)cue.Invoke(hud,new object[]{3,"magical_7",.1f,ownerProbe.transform,1f,false}),"owner fixture cue");Object.Destroy(ownerProbe);yield return Wait(2);Require(!Voices[3].isPlaying,"destroyed owner stops");
            Require(Voices[2].priority<Voices[0].priority&&Voices[0].priority<Field<AudioSource>(hud,"impactAudio").priority&&Field<AudioSource>(hud,"impactAudio").priority<Voices[3].priority&&Voices[3].priority<Voices[1].priority&&Voices[1].priority<Field<AudioSource>(hud,"ambienceAudio").priority,"mix voice priority");
            Require(Field<float>(parry,"activeWindow")==.2f&&Field<float>(parry,"recovery")==.25f&&Field<float>(parry,"cooldown")==1&&Field<float>(p,"dodgeDistance")==3&&Field<float>(p,"dodgeDuration")==.25f&&Field<float>(p,"invulnerabilityDuration")==.2f,"defense timings unchanged");Pass("15D2-16-gameplay-timings-preserved");
            var observe=typeof(TheHollowBelow.UI.Stage01HUD).GetMethod("LateUpdate",BindingFlags.NonPublic|BindingFlags.Instance);Action tick=(Action)Delegate.CreateDelegate(typeof(Action),hud,observe);tick();long allocated=GC.GetAllocatedBytesForCurrentThread();for(int i=0;i<1000;i++)tick();allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;
            Require(peakCombatPlaying<=6&&peakTotalPlaying<=10,"bounded observed concurrency");
            var clips=Resources.FindObjectsOfTypeAll<AudioClip>();File.WriteAllLines(Evidence+"/combat-audio-metrics.txt",new[]{"newClips=11","newOriginalBytes=556821","hudSources="+hud.GetComponents<AudioSource>().Length,"maxPossibleSources=10","listeners="+Object.FindObjectsByType<AudioListener>().Length,"loadedAudioClips="+clips.Length,"clipRuntimeBytes="+clips.Sum(c=>UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(c)),"idleAudioObserver1000CallsManagedBytes="+allocated,"sampledFrames="+audioSamples,"peakCombatVoicesPlaying="+peakCombatPlaying,"peakTotalSourcesPlaying="+peakTotalPlaying,"Human listening NOT TESTED; clip memory excludes DSP/stream buffers"});
        }
    }
}

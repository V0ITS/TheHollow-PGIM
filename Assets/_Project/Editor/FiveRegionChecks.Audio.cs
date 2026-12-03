using System;
using System.Collections;
using System.IO;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using TheHollowBelow.Stage;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static partial class FiveRegionChecks
    {
        static int AudioSubscriptions(string name)=>Field<Delegate>(world.player,name).GetInvocationList().Count(d=>d.Target==world.hud);
        static IEnumerator AudioTests()
        {
            var p=world.player;var hud=world.hud;var hp=p.GetComponent<Health>();var rpg=p.GetComponent<PlayerRpg>();
            var impact=Field<AudioSource>(hud,"impactAudio");var bed=Field<AudioSource>(hud,"ambienceAudio");var music=Field<AudioSource>(hud,"explorationAudio");
            Require(impact!=null&&bed!=null&&music!=null&&bed.isPlaying&&music.isPlaying,"audio sources playing");
            foreach(var name in AudioIntegrationChecks.Names)
            {
                var clip=Resources.Load<AudioClip>("HollowAudio/"+name);var importer=(AudioImporter)AssetImporter.GetAtPath(AudioIntegrationChecks.Folder+name+".ogg");bool shortClip=name.StartsWith("impact");
                Require(clip!=null&&clip.loadState==AudioDataLoadState.Loaded&&clip.length>0,"loaded clip "+name);
                Require(importer.forceToMono==shortClip&&importer.defaultSampleSettings.loadType==(shortClip?AudioClipLoadType.DecompressOnLoad:AudioClipLoadType.Streaming)&&importer.defaultSampleSettings.compressionFormat==(shortClip?AudioCompressionFormat.PCM:AudioCompressionFormat.Vorbis),"import settings "+name);
            }
            Require(new[]{impact,bed,music}.All(s=>!s.playOnAwake&&!s.ignoreListenerPause&&!s.ignoreListenerVolume&&s.spatialBlend==0)&&bed.loop&&!music.loop,"source policies");
            Require(AudioSubscriptions("OnHitConfirmed")==1&&AudioSubscriptions("OnCombatReset")==1,"single subscriptions");
            Pass("audio-import-streaming-single-ownership");
            Place(new Vector3(0,.05f,4));hp.GrantInvulnerability(1000);var saved=rpg.CaptureSession();
            var probes=new[]{new GameObject("AudioHitProbeA"),new GameObject("AudioHitProbeB")};
            for(int i=0;i<2;i++){probes[i].transform.position=p.transform.position+new Vector3(i==0?-.3f:.3f,.9f,1.5f);probes[i].AddComponent<SphereCollider>().radius=.2f;probes[i].AddComponent<Health>();}Physics.SyncTransforms();
            int notifications=0;Action<Vector3> observed=_=>notifications++;p.OnHitConfirmed+=observed;
            foreach(string name in new[]{"RustySword","Greatsword","BattleAxe","GuardianBlade"})
            {
                p.ResetCombat();var item=AssetDatabase.LoadAssetAtPath<ItemDefinition>(RpgStageSetup.ItemsPath+"/"+name+".asset");if(rpg.Inventory.Count(item.Id)==0)Require(rpg.Inventory.TryAdd(item,1),"audio fixture item");Require(rpg.TryEquip(Enumerable.Range(0,rpg.Inventory.Capacity).First(i=>rpg.Inventory[i].Item==item)),"audio equip");
                foreach(var probe in probes)probe.GetComponent<Health>().ResetHealth();yield return Wait(2);
                int cues=Field<int>(hud,"impactCueCount"),hits=notifications;Require(p.TryAttack(false),"audio attack");
                for(int i=0;i<90&&Field<int>(hud,"impactCueCount")==cues;i++)yield return null;
                Require(notifications==hits+2&&probes.All(g=>g.GetComponent<Health>().CurrentHP<100)&&Field<int>(hud,"impactCueCount")==cues+1,"two damage notifications one cue "+name);
                Require(impact.clip.name==(p.Style==WeaponStyle.Sword?"impactGeneric_light_000":"impactPunch_heavy_000")&&impact.isPlaying,"mapped actual playback "+name);
                yield return Wait(45);Require(Field<int>(hud,"impactCueCount")==cues+1,"no repeated sweep cue");
            }
            foreach(var probe in probes)Object.Destroy(probe);yield return Wait(2);p.ResetCombat();int quiet=Field<int>(hud,"impactCueCount");Require(p.TryAttack(false),"miss fixture");yield return Wait(65);Require(Field<int>(hud,"impactCueCount")==quiet,"miss silent");p.OnHitConfirmed-=observed;rpg.RestoreSession(saved);p.ResetCombat();
            Pass("audio-four-weapons-authoritative-multihit-dedup-miss");
            hud.SetPaused(true);yield return Wait(3);float bt=bed.time,mt=music.time;yield return Wait(10);
            Require(!bed.isPlaying&&!music.isPlaying&&!impact.isPlaying&&Mathf.Abs(bed.time-bt)<.1f&&Mathf.Abs(music.time-mt)<.1f,"game pause holds tracks");
            hud.SetPaused(false);yield return Wait(5);Require(bed.isPlaying&&music.isPlaying&&bed.time>=bt,"resume tracks");
            AudioListener.pause=true;yield return Wait(3);bt=bed.time;yield return Wait(10);Require(Mathf.Abs(bed.time-bt)<.1f,"listener pause holds stream");AudioListener.pause=false;
            AudioListener.volume=0;yield return Wait(3);Require(AudioListener.volume==0&&bed.isPlaying&&new[]{impact,bed,music}.All(s=>!s.ignoreListenerVolume),"global mute respected");AudioListener.volume=1;
            Pass("audio-pause-resume-listener-mute");
            // Seek fixtures exercise the real streaming end/restart rather than simulating an audio clock.
            bed.time=bed.clip.length-.15f;music.time=music.clip.length-.15f;
            for(int i=0;i<600&&(bed.time>2||music.time>2);i++)yield return null;
            Require(bed.isPlaying&&music.isPlaying&&bed.time<2&&music.time<2,"stream loop and music restart");
            Pass("audio-ambience-loop-music-envelope-restart");
            var first=(Stage01Progress)world.First.Region.Status;first.EnterHall();first.InspectGate();Require(first.CollectKey()&&first.UnlockGate(),"regional complete fixture");yield return Wait(110);Require(first.CompleteStage(),"first complete");yield return Wait(3);
            Require(bed.isPlaying&&music.isPlaying&&!Field<bool>(hud,"gameplayAudioPaused"),"completed nonfinal region stays audible");
            foreach(var region in new[]{world.Second.Region,world.Third.Region,world.Fourth.Region,world.Fifth.Region,world.First.Region})region.Enter();
            yield return Wait(3);Require(Field<AudioSource>(hud,"ambienceAudio")==bed&&AudioSubscriptions("OnHitConfirmed")==1,"region rebind no duplicate");
            hud.enabled=false;Require(AudioSubscriptions("OnHitConfirmed")==0&&!bed.isPlaying&&!music.isPlaying,"disable stops unsubscribes");hud.enabled=true;yield return Wait(3);Require(AudioSubscriptions("OnHitConfirmed")==1&&bed.isPlaying&&music.isPlaying,"reenable resumes one owner");
            hp.ClearInvulnerability();hp.TakeDamage(10000);yield return Wait(3);Require(!bed.isPlaying&&!music.isPlaying,"death silence");Require(p.GetComponent<PlayerRespawn>().Respawn(),"audio respawn");yield return Wait(5);Require(bed.isPlaying&&music.isPlaying&&AudioSubscriptions("OnHitConfirmed")==1,"respawn audio");
            hud.Restart();yield return Wait(5);Require(bed.isPlaying&&music.isPlaying&&Field<AudioSource>(hud,"ambienceAudio")==bed,"restart keeps owners");
            Pass("audio-completed-region-rebind-disable-death-restart");
            world.Fifth.Region.Enter();var finale=(Stage05Progress)world.Fifth.Region.Status;Place(Local(0,32));hp.GrantInvulnerability(1000);yield return Wait(90);
            Require(finale.Boss.Engaged&&bed.isPlaying&&!music.isPlaying&&music.volume==0,"boss suppresses exploration only");
            yield return VictoryFixture();yield return Wait(70);Require(music.isPlaying&&music.volume>0,"exploration returns after boss");
            Require(finale.PreviewChoice(HollowEnding.Seal),"audio choice preview");yield return Wait(3);Require(!bed.isPlaying&&!music.isPlaying,"preview silence");finale.CancelChoice();yield return Wait(5);Require(bed.isPlaying&&music.isPlaying,"cancel resumes");
            Require(finale.PreviewChoice(HollowEnding.Seal),"audio ending preview");yield return Wait(2);finale.ObserveConfirmationRelease(false);Require(finale.ConfirmChoice(),"audio ending confirm");yield return Wait(3);Require(!bed.isPlaying&&!music.isPlaying&&!impact.isPlaying,"ending silence");
            hud.Restart();yield return Wait(5);Require(bed.isPlaying&&music.isPlaying&&AudioSubscriptions("OnHitConfirmed")==1,"ending rollback resumes");Ownership();
            Pass("audio-boss-preview-ending-rollback");
            // Run existing visual/Memory assertions with the explicitly updated four-source budget.
            yield return PolishTests();
            var clips=Resources.FindObjectsOfTypeAll<AudioClip>();
            File.WriteAllLines(Evidence+"/audio-metrics.txt",new[]{"selectedFiles=4","selectedOriginalBytes=2995660","hudSources="+hud.GetComponents<AudioSource>().Length,"listeners="+Object.FindObjectsByType<AudioListener>().Length,"loadedAudioClips="+clips.Length,"audioRuntimeBytes="+clips.Sum(c=>UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(c)),"Human listening/mix/seam acceptance: NOT TESTED"});
        }
    }
}

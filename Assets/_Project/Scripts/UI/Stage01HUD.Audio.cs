using TheHollowBelow.Player;
using TheHollowBelow.Combat;
using TheHollowBelow.World;
using UnityEngine;

namespace TheHollowBelow.UI
{
    // Gameplay audio belongs to the existing HUD. Reads authority; never schedules combat.
    public sealed partial class Stage01HUD
    {
        private AudioSource impactAudio, ambienceAudio, explorationAudio;
        private AudioClip lightImpact, heavyImpact;
        private PlayerCombat audioPlayer;
        private bool gameplayAudioPaused;
        private int impactSequence=-1, impactCueCount;
        private float explorationGain;
        private void BindGameplayAudio()
        {
            BindCombatAudio();
            if(audioPlayer!=null){audioPlayer.OnHitConfirmed-=ImpactSound;audioPlayer.OnCombatReset-=ResetImpactSound;}
            audioPlayer=player;
            if(audioPlayer!=null&&isActiveAndEnabled){audioPlayer.OnHitConfirmed+=ImpactSound;audioPlayer.OnCombatReset+=ResetImpactSound;}
        }
        private AudioSource GameplaySource(string clipName,bool loop,float volume)
        {
            var s=gameObject.AddComponent<AudioSource>();s.playOnAwake=false;s.loop=loop;s.spatialBlend=0;
            s.ignoreListenerPause=false;s.ignoreListenerVolume=false;s.volume=volume*PresentationSettings.Sfx;
            if(clipName!=null)s.clip=Resources.Load<AudioClip>("HollowAudio/"+clipName);
            return s;
        }
        private void EnsureGameplayAudio()
        {
            if(impactAudio!=null)return;
            lightImpact=Resources.Load<AudioClip>("HollowAudio/impactGeneric_light_000");
            heavyImpact=Resources.Load<AudioClip>("HollowAudio/impactPunch_heavy_000");
            impactAudio=GameplaySource(null,false,.22f);
            ambienceAudio=GameplaySource("dungeon_ambient_1",true,.16f);
            explorationAudio=GameplaySource("dungeonmystic",false,0);
            impactAudio.priority=64;ambienceAudio.priority=192;explorationAudio.priority=224;
        }
        private void ImpactSound(Vector3 position)
        {
            if(!isActiveAndEnabled||Time.timeScale<=0||health==null||health.IsDead||AudioListener.pause||WorldSession.Instance!=null&&WorldSession.Instance.Restoring)return;
            // One cue per attack sequence, even when the authoritative sweep hits several actors.
            if(impactSequence==player.AttackSequence)return;
            EnsureGameplayAudio();impactSequence=player.AttackSequence;
            var clip=HollowAudioKit.Pick(player.HeavyAttack||player.Style!=WeaponStyle.Sword?"heavyhit":"hit")??(player.Style==WeaponStyle.Sword?lightImpact:heavyImpact);
            impactAudio.pitch=UnityEngine.Random.Range(.92f,1.08f);impactAudio.volume=.3f*PresentationSettings.Sfx;
            if(clip==null)return;
            impactAudio.clip=clip;impactAudio.Play();impactCueCount++;
        }
        private void ResetImpactSound(){impactSequence=-1;if(impactAudio!=null)impactAudio.Stop();ResetCombatAudio();}
        private void ObserveGameplayAudio()
        {
            bool stopped=Time.timeScale<=0||health==null||health.IsDead||(Status.IsComplete&&(!worldMode||stage is TheHollowBelow.Stage.Stage05Progress))||WorldSession.Instance!=null&&WorldSession.Instance.Restoring;
            if(impactAudio==null){if(stopped)return;EnsureGameplayAudio();}
            if(stopped)
            {
                if(!gameplayAudioPaused){impactAudio.Stop();ambienceAudio.Pause();explorationAudio.Pause();PauseSoundscape(true);gameplayAudioPaused=true;}
                return;
            }
            if(gameplayAudioPaused){ambienceAudio.UnPause();explorationAudio.UnPause();PauseSoundscape(false);gameplayAudioPaused=false;}
            if(AudioListener.pause)return;
            if(!ambienceAudio.isPlaying&&ambienceAudio.clip!=null)ambienceAudio.Play();
            ObserveSoundscape();
            // This is exploration music, not a substituted boss track or ending cue.
            bool boss=PresentedBoss!=null&&PresentedBoss.Engaged&&!PresentedBoss.Health.IsDead;
            explorationGain=Mathf.MoveTowards(explorationGain,boss?0:.055f*(1-shrineMix),Time.unscaledDeltaTime*.055f);
            if(!boss&&ExplorationTrackSwitching())return;
            if(explorationAudio.clip==null)return;
            if(boss&&explorationGain<=0){explorationAudio.volume=0;explorationAudio.Pause();return;}
            if(!explorationAudio.isPlaying){explorationAudio.UnPause();if(!explorationAudio.isPlaying)explorationAudio.Play();}
            // Source isn't advertised as seamless: fade both ends instead of a hard loop.
            float envelope=Mathf.Min(Mathf.Clamp01(explorationAudio.time),Mathf.Clamp01(explorationAudio.clip.length-explorationAudio.time));
            explorationAudio.volume=explorationGain*envelope*PresentationSettings.Music;
        }
        private void DisableGameplayAudio()
        {
            DisableCombatAudio();
            if(audioPlayer!=null){audioPlayer.OnHitConfirmed-=ImpactSound;audioPlayer.OnCombatReset-=ResetImpactSound;}
            if(impactAudio!=null){impactAudio.Stop();ambienceAudio.Stop();explorationAudio.Stop();}
            StopSoundscape();
            gameplayAudioPaused=false;explorationGain=0;impactSequence=-1;
        }
    }
}

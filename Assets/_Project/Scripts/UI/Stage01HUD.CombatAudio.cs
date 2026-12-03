using System;
using System.Collections.Generic;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Player;
using TheHollowBelow.Stage;
using TheHollowBelow.World;
using UnityEngine;

namespace TheHollowBelow.UI
{
    public sealed partial class Stage01HUD
    {
        // Bounded presentation voices owned by the existing HUD, never a gameplay authority.
        // 0 defense, 1 feet, 2 boss danger/stinger, 3-4 nearby enemies, 5 ending, 6 player damage.
        private readonly AudioSource[] combatVoices=new AudioSource[7];
        private readonly Component[] voiceOwners=new Component[7];
        private readonly Dictionary<string,AudioClip> combatClips=new Dictionary<string,AudioClip>();
        private sealed class EnemyAudioBinding
        {
            public EnemyBrain enemy;public Health health;public EnemyState state;public Action<int> damaged;public Action died;
        }
        private readonly List<EnemyAudioBinding> audioEnemies=new List<EnemyAudioBinding>();
        private ParrySystem soundParry;private PlayerCombat soundPlayer;private Health soundHealth;
        private PlayerController soundMovement;private StaggerSystem soundStagger;
        private LastWarden soundBoss;private Health soundBossHealth;private Stage05Progress soundEnding;
        private EnemyState bossAudioState;private bool bossAudioEngaged;
        private Vector3 footPosition;private float footDistance,nextFootTime;private int footVariant,enemyVoice;
        private int parrySoundCount,failedParrySoundCount,dodgeSoundCount,footSoundCount,enemySoundCount,bossAttackSoundCount,bossPhaseSoundCount,bossDefeatSoundCount,pulseSoundCount,dangerSoundCount,bossActivationSoundCount,endingSoundCount,playerDamageSoundCount;
        private bool CombatSoundAllowed=>isActiveAndEnabled&&soundHealth!=null&&!soundHealth.IsDead&&Time.timeScale>0&&!AudioListener.pause&&(WorldSession.Instance==null||!WorldSession.Instance.Restoring);
        private void EnsureCombatVoices()
        {
            if(combatVoices[0]!=null)return;
            string[] names={"footstep_concrete_000","footstep_concrete_001","impactBell_heavy_000","sword-clash-03","tube-plastic-whoosh-01","magical_1","magical_2","magical_3","magical_4","magical_5","magical_7","impactGeneric_light_000","impactPunch_heavy_000"};
            foreach(var name in names)combatClips[name]=Resources.Load<AudioClip>("HollowAudio/"+name);
            for(int i=0;i<combatVoices.Length;i++)
            {
                var s=GameplaySource(null,false,1);combatVoices[i]=s;s.priority=i==2?32:i==0?48:i==1?160:96;
                s.dopplerLevel=0;s.minDistance=3;s.maxDistance=22;s.rolloffMode=AudioRolloffMode.Linear;
            }
        }
        private bool CombatCue(int channel,string name,float gain,Component owner=null,float pitch=1,bool ending=false)
        {
            if(!ending&&!CombatSoundAllowed)return false;
            if(ending&&(!isActiveAndEnabled||AudioListener.pause||WorldSession.Instance!=null&&WorldSession.Instance.Restoring))return false;
            EnsureCombatVoices();if(!combatClips.TryGetValue(name,out var clip)||clip==null)return false;
            if(owner!=null&&Vector3.Distance(player.transform.position,owner.transform.position)>22)return false;
            var s=combatVoices[channel];s.Stop();s.clip=clip;s.volume=gain*PresentationSettings.Sfx;s.pitch=pitch;
            // Sources live on the shared HUD: positional attenuation is explicit, avoiding moving its Transform.
            if(owner!=null)s.volume*=Mathf.Clamp01(1-Vector3.Distance(player.transform.position,owner.transform.position)/22);
            voiceOwners[channel]=owner;s.Play();return true;
        }
        private void BindCombatAudio()
        {
            DisableCombatAudio();soundPlayer=player;if(player==null||!isActiveAndEnabled)return;
            soundHealth=health;soundMovement=player.GetComponent<PlayerController>();soundStagger=player.GetComponent<StaggerSystem>();soundParry=player.GetComponent<ParrySystem>();
            soundPlayer.OnDodgeStarted+=DodgeSound;soundHealth.OnDamaged+=PlayerDamageSound;
            if(soundParry!=null){soundParry.OnSucceeded+=ParrySound;soundParry.OnFailed+=FailedParrySound;soundParry.OnGuarded+=GuardSound;}
            soundBoss=PresentedBoss;soundBossHealth=soundBoss!=null?soundBoss.GetComponent<Health>():null;
            if(soundBoss!=null){soundBoss.OnPhaseChanged+=BossPhaseSound;soundBossHealth.OnDied+=BossDefeatSound;}
            soundEnding=stage as Stage05Progress;if(soundEnding!=null)soundEnding.OnEndingConfirmed+=EndingSound;
            // Scene-local census at bind only, including dormant population; no per-frame Find/allocations.
            foreach(var root in stage.gameObject.scene.GetRootGameObjects())foreach(var enemy in root.GetComponentsInChildren<EnemyBrain>(true))
            {
                var b=new EnemyAudioBinding{enemy=enemy,health=enemy.GetComponent<Health>(),state=enemy.State};
                b.damaged=_=>EnemyDamageSound(b);b.died=()=>EnemyDefeatSound(b);b.health.OnDamaged+=b.damaged;b.health.OnDied+=b.died;audioEnemies.Add(b);
            }
            ResetCombatAudio();
        }
        private void ParrySound(){if(CombatCue(0,"sword-clash-03",.16f))parrySoundCount++;}
        private void GuardSound()=>CombatCue(0,"sword-clash-03",.07f,null,.85f);
        // A quiet empty defensive movement, not a metal contact or success cue.
        private void FailedParrySound(){if(CombatCue(0,"tube-plastic-whoosh-01",.035f,null,.85f))failedParrySoundCount++;}
        private void DodgeSound(){footDistance=0;footPosition=player.transform.position;if(CombatCue(0,"tube-plastic-whoosh-01",.065f))dodgeSoundCount++;}
        private void PlayerDamageSound(int amount){if(CombatCue(6,"impactPunch_heavy_000",.14f))playerDamageSoundCount++;}
        private void EnemyDamageSound(EnemyAudioBinding b)
        {
            if(b.enemy==null||!b.enemy.isActiveAndEnabled||!b.enemy.WorldMovementAllowed||b.health.IsDead)return;
            // Physical player-hit impacts already own melee enemy damage; only magical Wisp adds its dissipation texture.
            if(b.enemy.Kind==EnemyKind.ArcaneWisp&&CombatCue(3+(enemyVoice++%2),"magical_2",.10f,b.enemy))enemySoundCount++;
        }
        private void EnemyDefeatSound(EnemyAudioBinding b)
        {
            if(b.enemy==null||!b.enemy.isActiveAndEnabled||!b.enemy.WorldMovementAllowed)return;
            if(CombatCue(3+(enemyVoice++%2),b.enemy.Kind==EnemyKind.ArcaneWisp?"magical_7":"impactPunch_heavy_000",.10f,b.enemy))enemySoundCount++;
        }
        private void BossPhaseSound(){if(CombatCue(2,"magical_4",.30f,soundBoss))bossPhaseSoundCount++;}
        private void BossDefeatSound(){if(CombatCue(2,"magical_7",.25f,soundBoss))bossDefeatSoundCount++;}
        private void EndingSound(HollowEnding ending)
        {
            // Both are short tonal transitions, not ending music; only confirmed choice publishes this event.
            if(CombatCue(5,ending==HollowEnding.Seal?"magical_5":"magical_4",.22f,null,1,true))endingSoundCount++;
        }
        private void ResetCombatAudio()
        {
            for(int i=0;i<combatVoices.Length;i++){if(combatVoices[i]!=null)combatVoices[i].Stop();voiceOwners[i]=null;}
            footPosition=player!=null?player.transform.position:Vector3.zero;footDistance=0;nextFootTime=Time.time+.18f;
            if(soundBoss!=null){bossAudioState=soundBoss.State;bossAudioEngaged=soundBoss.Engaged;}
            foreach(var b in audioEnemies)if(b.enemy!=null)b.state=b.enemy.State;
        }
        private void DisableCombatAudio()
        {
            if(soundPlayer!=null)soundPlayer.OnDodgeStarted-=DodgeSound;
            if(soundHealth!=null)soundHealth.OnDamaged-=PlayerDamageSound;
            if(soundParry!=null){soundParry.OnSucceeded-=ParrySound;soundParry.OnFailed-=FailedParrySound;soundParry.OnGuarded-=GuardSound;}
            if(soundBoss!=null)soundBoss.OnPhaseChanged-=BossPhaseSound;
            if(soundBossHealth!=null)soundBossHealth.OnDied-=BossDefeatSound;
            if(soundEnding!=null)soundEnding.OnEndingConfirmed-=EndingSound;
            foreach(var b in audioEnemies)if(b.health!=null){b.health.OnDamaged-=b.damaged;b.health.OnDied-=b.died;}audioEnemies.Clear();ResetCombatAudio();
        }
        private void LateUpdate()
        {
            if(soundPlayer==null)return;
            bool allowed=CombatSoundAllowed;
            for(int i=0;i<combatVoices.Length;i++)
            {
                var s=combatVoices[i];if(s==null)continue;
                if(i!=5&&!allowed&&!AudioListener.pause)s.Stop();
                if(!ReferenceEquals(voiceOwners[i],null)&&(voiceOwners[i]==null||!voiceOwners[i].gameObject.activeInHierarchy||voiceOwners[i] is Behaviour behaviour&&!behaviour.isActiveAndEnabled))s.Stop();
            }
            var position=player.transform.position;float distance=Vector3.ProjectOnPlane(position-footPosition,Vector3.up).magnitude;footPosition=position;
            if(!allowed||soundMovement==null||!soundMovement.isActiveAndEnabled||!soundMovement.IsGrounded||soundMovement.IsDodging||player.State!=CombatState.Normal||player.ActionsSuppressedThisFrame||soundStagger!=null&&soundStagger.IsStaggered||soundMovement.MovementDirection.sqrMagnitude<.01f||distance>.5f)
                footDistance=0;
            else
            {
                footDistance+=distance;
                if(footDistance>=1.5f&&Time.time>=nextFootTime){footDistance=0;nextFootTime=Time.time+.18f;if(CombatCue(1,(footVariant++%2)==0?"footstep_concrete_000":"footstep_concrete_001",.08f))footSoundCount++;}
            }
            foreach(var b in audioEnemies)
            {
                if(b.enemy==null)continue;var state=b.enemy.State;
                if(allowed&&b.enemy.isActiveAndEnabled&&b.enemy.WorldMovementAllowed&&state!=b.state&&state==EnemyState.Attack)
                    if(CombatCue(3+(enemyVoice++%2),b.enemy.Kind==EnemyKind.ArcaneWisp?"magical_1":"tube-plastic-whoosh-01",b.enemy.Kind==EnemyKind.ArcaneWisp?.20f:.08f,b.enemy))enemySoundCount++;
                // Wisp cast voice is bounded to execution; no projectile-following loop survives cleanup.
                if(b.enemy.Kind==EnemyKind.ArcaneWisp&&(state!=EnemyState.Attack||!MagicProjectile.HasLiveOwner(b.health)))for(int i=3;i<=4;i++)if(voiceOwners[i]==b.enemy&&combatVoices[i]!=null&&combatVoices[i].clip==combatClips["magical_1"])combatVoices[i].Stop();
                b.state=state;
            }
            if(soundBoss!=null)
            {
                if(allowed&&soundBoss.isActiveAndEnabled)
                {
                    if(soundBoss.Engaged&&!bossAudioEngaged&&CombatCue(2,"impactBell_heavy_000",.13f,soundBoss))bossActivationSoundCount++;
                    if(soundBoss.State==EnemyState.Windup&&bossAudioState!=EnemyState.Windup)
                    {
                        bool danger=!soundBoss.CurrentStrike.parryable;
                        if(CombatCue(2,danger?"magical_3":"tube-plastic-whoosh-01",danger?.28f:.13f,soundBoss)){bossAttackSoundCount++;if(danger){dangerSoundCount++;if(soundBoss.CurrentStrike.name=="Forgotten Pulse")pulseSoundCount++;}}
                    }
                    if(!soundBoss.Engaged&&!soundBoss.Health.IsDead&&combatVoices[2]!=null)combatVoices[2].Stop();
                }
                bossAudioState=soundBoss.State;bossAudioEngaged=soundBoss.Engaged;
            }
        }
    }
}

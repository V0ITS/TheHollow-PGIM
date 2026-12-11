using TheHollowBelow.Combat;
using TheHollowBelow.Save;
using UnityEngine;

namespace TheHollowBelow.UI
{
    // Living soundscape (CC0 sources, see Audio/Resources/HollowAudio/Sfx21/CREDITS-CC0.txt):
    // boss music, a calm shrine theme near Ember Shrines, wind, drips, a dark bed per region,
    // weapon swings, potion, gear rustle, foe alerts and posture stingers. Presentation only.
    public sealed partial class Stage01HUD
    {
        private AudioSource bossMusic, shrineMusic, windBed, dripBed, darkBed, oneShots;
        private float bossMix, shrineMix, nextShrineScan;
        private int heardSequence = -1, heardPotions = -1, heardRegion = -1;
        private bool soundscapeHooked;
        private SaveShrine[] shrines = new SaveShrine[0];

        private AudioSource Bed(string clip, float spatial = 0)
        {
            var s = gameObject.AddComponent<AudioSource>(); s.playOnAwake = false; s.loop = true; s.spatialBlend = spatial; s.volume = 0; s.priority = 200;
            s.clip = clip != null ? HollowAudioKit.Loop(clip) : null; return s;
        }

        private void EnsureSoundscape()
        {
            if (oneShots != null) return;
            bossMusic = Bed("music_boss"); shrineMusic = Bed("music_shrine"); windBed = Bed("amb_wind"); dripBed = Bed("amb_drip"); darkBed = Bed(null);
            oneShots = gameObject.AddComponent<AudioSource>(); oneShots.playOnAwake = false; oneShots.spatialBlend = 0; oneShots.priority = 80;
            bossMusic.priority = 40;
            if (!soundscapeHooked)
            {
                soundscapeHooked = true;
                PostureSystem.OnAnyDeathblow += (p, point) => { if (this != null) OneShot("deathblow", .55f, .9f); };
                PostureSystem.OnAnyBroken += p => { if (this != null) OneShot("broken", .3f, 1.15f); };
            }
        }

        private void OneShot(string group, float gain, float pitch = 1)
        {
            if (oneShots == null || AudioListener.pause) return;
            var clip = HollowAudioKit.Pick(group); if (clip == null) return;
            oneShots.pitch = pitch * Random.Range(.95f, 1.05f); oneShots.PlayOneShot(clip, gain * PresentationSettings.Sfx);
        }
        private void Gear() => OneShot("gear", .05f);

        private static void Mix(AudioSource s, float target, float rate)
        {
            if (s == null || s.clip == null) return;
            float v = Mathf.MoveTowards(s.volume, target, Time.unscaledDeltaTime * rate);
            if (v > .001f && !s.isPlaying) s.Play();
            s.volume = v; if (v <= .001f && s.isPlaying) s.Pause();
        }

        private void ObserveSoundscape()
        {
            EnsureSoundscape();
            if (Time.unscaledTime >= nextShrineScan) { nextShrineScan = Time.unscaledTime + 1; shrines = FindObjectsByType<SaveShrine>(FindObjectsSortMode.None); }

            // Weapon swing at the start of every strike; heavier styles cut lower.
            if (player.AttackSequence != heardSequence)
            {
                if (heardSequence >= 0) OneShot("swing", player.HeavyAttack ? .3f : .22f, player.HeavyAttack || player.Style != WeaponStyle.Sword ? .78f : 1.05f);
                heardSequence = player.AttackSequence;
            }
            if (rpg != null) { if (heardPotions >= 0 && rpg.PotionQuantity < heardPotions) OneShot("heal", .3f); heardPotions = rpg.PotionQuantity; }

            var boss = PresentedBoss; bool fighting = boss != null && boss.Engaged && !boss.Health.IsDead;
            bossMix = Mathf.MoveTowards(bossMix, fighting ? 1 : 0, Time.unscaledDeltaTime * (fighting ? .5f : .25f));
            Mix(bossMusic, .3f * bossMix * PresentationSettings.Music, 1);
            if (!fighting && bossMix <= 0 && bossMusic.isPlaying) bossMusic.Stop();

            float nearest = 99; foreach (var s in shrines) if (s != null) nearest = Mathf.Min(nearest, Vector3.Distance(s.transform.position, player.transform.position));
            shrineMix = Mathf.MoveTowards(shrineMix, fighting ? 0 : Mathf.InverseLerp(9, 3.5f, nearest), Time.unscaledDeltaTime * .4f);
            Mix(shrineMusic, .16f * shrineMix * PresentationSettings.Music, 1);

            int region = RegionIndex;
            if (region != heardRegion)
            {
                heardRegion = region; var clip = HollowAudioKit.Loop("amb_dark_" + (new[] { 1, 2, 3, 4, 1 })[Mathf.Clamp(region, 0, 4)]);
                if (darkBed.clip != clip) { darkBed.Stop(); darkBed.volume = 0; darkBed.clip = clip; }
            }
            float calm = 1 - bossMix * .6f;
            Mix(darkBed, .1f * calm * PresentationSettings.Sfx, .08f);
            Mix(windBed, (region == 4 ? .09f : .045f) * calm * PresentationSettings.Sfx, .05f);
            Mix(dripBed, (region == 1 ? .12f : region == 2 ? .02f : .04f) * calm * PresentationSettings.Sfx, .05f);
            ObserveAmbience27(region, calm);
        }

        private void PauseSoundscape(bool paused)
        {
            foreach (var s in new[] { bossMusic, shrineMusic, windBed, dripBed, darkBed }) if (s != null) { if (paused) s.Pause(); else if (s.volume > .001f) s.UnPause(); }
            PauseAmbience27(paused);
        }
        private void StopSoundscape()
        {
            foreach (var s in new[] { bossMusic, shrineMusic, windBed, dripBed, darkBed }) if (s != null) { s.Stop(); s.volume = 0; }
            bossMix = shrineMix = 0; heardRegion = -1; StopAmbience27();
        }
    }
}

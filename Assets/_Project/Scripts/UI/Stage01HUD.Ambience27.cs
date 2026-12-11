using System.Collections.Generic;
using TheHollowBelow.Save;
using TheHollowBelow.Stage;
using UnityEngine;

namespace TheHollowBelow.UI
{
    // Region-aware presentation audio (CC0 sources, see Audio/PROVENANCE.md "Phase 27"):
    // exploration track per region, footstep surface (wet Drowned floors, carpets), positional
    // fire crackle at nearby torches, sparse positional accents per region, gate and interaction cues.
    // Reads world state only; never drives gameplay.
    public sealed partial class Stage01HUD
    {
        private static readonly string[] RegionTracks = { "dungeonmystic", "dungeonmystic", "dungeon", "dungeon", "dungeonfire" };
        private readonly AudioSource[] spatialPool = new AudioSource[4];
        private readonly AudioSource[] fireEmitters = new AudioSource[2];
        private readonly List<Transform> flames = new List<Transform>();
        private readonly List<Bounds> carpets = new List<Bounds>();
        private int spatialNext, surveyedRegion = -1, worldCueCount;
        private float nextAccentAt, nextFireScan, nextSurveyAt;
        private bool worldCuesHooked;

        private string RegionTrack => RegionTracks[Mathf.Clamp(RegionIndex, 0, RegionTracks.Length - 1)];

        private AudioSource SpatialSource(string label, float maxDistance)
        {
            var go = new GameObject(label); go.transform.SetParent(transform, false);
            var s = go.AddComponent<AudioSource>(); s.playOnAwake = false; s.spatialBlend = 1; s.dopplerLevel = 0;
            s.rolloffMode = AudioRolloffMode.Linear; s.minDistance = 1.5f; s.maxDistance = maxDistance; s.priority = 150;
            return s;
        }

        private void EnsureAmbience27()
        {
            if (spatialPool[0] != null) return;
            for (int i = 0; i < spatialPool.Length; i++) spatialPool[i] = SpatialSource("SpatialCue", 26);
            for (int i = 0; i < fireEmitters.Length; i++)
            {
                var f = fireEmitters[i] = SpatialSource("TorchFire", 8); f.loop = true; f.volume = 0; f.minDistance = 1; f.priority = 210;
                f.clip = HollowAudioKit.Loop("amb_fire");
            }
            nextAccentAt = Time.time + Random.Range(6f, 12f);
            if (worldCuesHooked) return;
            worldCuesHooked = true;
            StageGate.OnAnyOpening += gate => { if (this != null && WorldCueAllowed) SpatialCue("gate", gate.transform.position + Vector3.up * 1.5f, .5f, .95f); };
            StageInteraction.OnAnyInteracting += InteractionCue;
        }

        private bool WorldCueAllowed => isActiveAndEnabled && player != null && Time.timeScale > 0 && !AudioListener.pause
            && (TheHollowBelow.World.WorldSession.Instance == null || !TheHollowBelow.World.WorldSession.Instance.Restoring);

        private void SpatialCue(string group, Vector3 at, float gain, float pitch = 1)
        {
            EnsureAmbience27();
            var clip = HollowAudioKit.Pick(group); if (clip == null) return;
            var s = spatialPool[spatialNext++ % spatialPool.Length];
            s.transform.position = at; s.pitch = pitch * Random.Range(.95f, 1.05f);
            s.PlayOneShot(clip, gain * PresentationSettings.Sfx); worldCueCount++;
        }

        private void InteractionCue(StageInteractable target)
        {
            if (this == null || target == null || !WorldCueAllowed) return;
            string group = null; float pitch = 1;
            switch (target.GetType().Name)
            {
                case "Stage02Lever": case "PuzzleSwitch": group = "lever"; break;
                case "Stage03Symbol": group = "lever"; pitch = 1.25f; break;
                case "StageClue": case "SealReadingInteractable": group = "book"; break;
                case "StageKey": case "Stage02Sword": case "Stage04Sword": case "MemoryEchoPickup": group = "pickup"; break;
                case "StageGateInteraction": group = "unlock"; break;
            }
            if (group != null) SpatialCue(group, target.transform.position + Vector3.up, .4f, pitch);
        }

        // Wet stone in the Drowned region, soft steps on carpets, the existing hard-floor set elsewhere.
        private string FootstepGroup
        {
            get
            {
                var p = player.transform.position;
                foreach (var b in carpets) if (p.x >= b.min.x && p.x <= b.max.x && p.z >= b.min.z && p.z <= b.max.z && Mathf.Abs(p.y - b.center.y) < 1.5f) return "stepcarpet";
                return RegionIndex == 1 ? "stepwet" : "step";
            }
        }

        private void SurveyRegion(int region)
        {
            surveyedRegion = region; flames.Clear(); carpets.Clear();
            foreach (var ps in FindObjectsByType<ParticleSystem>())
            {
                string n = ps.name.ToLowerInvariant();
                if ((n.Contains("flame") || n.Contains("fire") || n.Contains("brazier")) && ps.GetComponentInParent<SaveShrine>() == null) flames.Add(ps.transform);
            }
            foreach (var r in FindObjectsByType<MeshRenderer>())
            {
                string n = r.name, parent = r.transform.parent != null ? r.transform.parent.name : "";
                if (n.Contains("Carpet") || parent.Contains("Carpet") || n.Contains("Rug")) carpets.Add(r.bounds);
            }
        }

        private void ObserveAmbience27(int region, float calm)
        {
            EnsureAmbience27();
            // Region roots activate as the player arrives, so the census is refreshed now and then.
            if (region != surveyedRegion || Time.unscaledTime >= nextSurveyAt) { SurveyRegion(region); nextSurveyAt = Time.unscaledTime + 8; }
            var p = player.transform.position;

            // Torch crackle: the two nearest flames within reach carry a quiet positional loop.
            if (Time.unscaledTime >= nextFireScan)
            {
                nextFireScan = Time.unscaledTime + .5f;
                Transform a = null, b = null; float da = 100, db = 100;
                foreach (var f in flames)
                {
                    if (f == null || !f.gameObject.activeInHierarchy) continue;
                    float d = (f.position - p).sqrMagnitude;
                    if (d < da) { b = a; db = da; a = f; da = d; } else if (d < db) { b = f; db = d; }
                }
                Place(fireEmitters[0], da < 100 ? a : null); Place(fireEmitters[1], db < 100 ? b : null);
            }
            foreach (var f in fireEmitters) Mix(f, fireTarget(f) ? .35f * calm * PresentationSettings.Sfx : 0, .5f);

            // Sparse region accents somewhere in the dark around the player: drips, chains, pages, chimes.
            if (Time.time >= nextAccentAt)
            {
                nextAccentAt = Time.time + Random.Range(9f, 18f) * (region == 1 ? .7f : 1);
                var dir = Quaternion.Euler(0, Random.Range(0f, 360f), 0) * Vector3.forward;
                SpatialCue("acc" + region, p + dir * Random.Range(5f, 11f) + Vector3.up * 1.6f, .3f * calm, region == 4 ? .8f : 1);
            }
        }

        private readonly Dictionary<AudioSource, bool> fireActive = new Dictionary<AudioSource, bool>();
        private bool fireTarget(AudioSource s) => fireActive.TryGetValue(s, out bool on) && on;
        private void Place(AudioSource s, Transform flame)
        {
            fireActive[s] = flame != null;
            if (flame != null) s.transform.position = flame.position;
        }

        // Region exploration track: fade the current one out before switching, then the usual envelope fades it in.
        private bool ExplorationTrackSwitching()
        {
            string want = RegionTrack;
            if (explorationAudio.clip != null && explorationAudio.clip.name == want) return false;
            explorationGain = Mathf.MoveTowards(explorationGain, 0, Time.unscaledDeltaTime * .1f);
            explorationAudio.volume = explorationGain * PresentationSettings.Music;
            if (explorationGain > 0 && explorationAudio.clip != null) return true;
            explorationAudio.Stop(); explorationAudio.clip = Resources.Load<AudioClip>("HollowAudio/" + want);
            return explorationAudio.clip == null;
        }

        private void PauseAmbience27(bool paused)
        {
            foreach (var s in fireEmitters) if (s != null) { if (paused) s.Pause(); else if (s.volume > .001f) s.UnPause(); }
        }
        private void StopAmbience27()
        {
            foreach (var s in fireEmitters) if (s != null) { s.Stop(); s.volume = 0; }
            foreach (var s in spatialPool) if (s != null) s.Stop();
            surveyedRegion = -1;
        }
    }
}

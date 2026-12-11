using System.Collections.Generic;
using UnityEngine;

namespace TheHollowBelow.UI
{
    // Variant sets for CC0 sound groups in Resources/HollowAudio/Sfx21 (group_1.ogg … group_n.ogg).
    // Random pick without immediate repetition keeps footsteps, clashes and swings from sounding mechanical.
    public static class HollowAudioKit
    {
        private static readonly Dictionary<string, AudioClip[]> groups = new Dictionary<string, AudioClip[]>();
        private static readonly Dictionary<string, int> last = new Dictionary<string, int>();

        public static AudioClip[] Group(string name)
        {
            if (groups.TryGetValue(name, out var clips)) return clips;
            var list = new List<AudioClip>();
            for (int i = 1; i < 32; i++) { var c = Resources.Load<AudioClip>("HollowAudio/Sfx21/" + name + "_" + i); if (c == null) break; list.Add(c); }
            if (list.Count == 0) { var single = Resources.Load<AudioClip>("HollowAudio/Sfx21/" + name); if (single != null) list.Add(single); }
            clips = list.ToArray(); groups[name] = clips; return clips;
        }

        public static AudioClip Pick(string name)
        {
            var clips = Group(name);
            if (clips.Length == 0) return null;
            if (clips.Length == 1) return clips[0];
            last.TryGetValue(name, out int previous);
            int index = Random.Range(0, clips.Length - 1); if (index >= previous) index++;
            last[name] = index; return clips[index];
        }

        public static AudioClip Loop(string name) => Resources.Load<AudioClip>("HollowAudio/Sfx21/" + name);
    }
}

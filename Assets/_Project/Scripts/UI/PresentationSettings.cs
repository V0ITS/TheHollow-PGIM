using UnityEngine;

namespace TheHollowBelow.UI
{
    // Session-only user preferences. No gameplay data is serialized.
    public static class PresentationSettings
    {
        public static float Master { get; private set; } = 1;
        public static float Music { get; private set; } = 1;
        public static float Sfx { get; private set; } = 1;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() { Master=Music=Sfx=1; AudioListener.volume=1; }
        public static void SetAudio(float master,float music,float sfx)
        { Master=Mathf.Clamp01(master);Music=Mathf.Clamp01(music);Sfx=Mathf.Clamp01(sfx);AudioListener.volume=Master; }
    }
}

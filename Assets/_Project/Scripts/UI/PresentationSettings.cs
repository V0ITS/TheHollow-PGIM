using UnityEngine;

namespace TheHollowBelow.UI
{
    // Audio preferences, remembered between sessions via PlayerPrefs. Gameplay progress lives in SaveSystem slots.
    public static class PresentationSettings
    {
        private const string MasterKey = "hollow.audio.master", MusicKey = "hollow.audio.music", SfxKey = "hollow.audio.sfx";
        public static float Master { get; private set; } = 1;
        public static float Music { get; private set; } = 1;
        public static float Sfx { get; private set; } = 1;
        // Automated test runs (-mute or -hollowProbe) play silently without touching the player's saved levels.
        public static bool Muted => System.Array.Exists(System.Environment.GetCommandLineArgs(), a => a == "-mute" || a == "-hollowProbe");
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() { Master=Music=Sfx=1; AudioListener.volume=1; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Load()
        { SetAudio(PlayerPrefs.GetFloat(MasterKey,1),PlayerPrefs.GetFloat(MusicKey,1),PlayerPrefs.GetFloat(SfxKey,1),false); }
        public static void SetAudio(float master,float music,float sfx) => SetAudio(master,music,sfx,true);
        private static void SetAudio(float master,float music,float sfx,bool persist)
        {
            Master=Mathf.Round(Mathf.Clamp01(master)*10)/10;Music=Mathf.Round(Mathf.Clamp01(music)*10)/10;Sfx=Mathf.Round(Mathf.Clamp01(sfx)*10)/10;AudioListener.volume=Muted?0:Master;
            if(!persist)return;
            PlayerPrefs.SetFloat(MasterKey,Master);PlayerPrefs.SetFloat(MusicKey,Music);PlayerPrefs.SetFloat(SfxKey,Sfx);PlayerPrefs.Save();
        }
    }
}

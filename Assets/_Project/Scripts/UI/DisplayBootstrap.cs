using UnityEngine;

namespace TheHollowBelow.UI
{
    // The game opens fullscreen (borderless, monitor's native resolution) on every launch. Unity otherwise reuses the
    // last window size it stored, which could leave the game stuck in a 1280x720 window. A display mode the player
    // confirms in Settings is remembered and used instead. Alt+Enter still toggles fullscreen.
    public static class DisplayBootstrap
    {
        private const string Custom = "Hollow.Display.Custom", Width = "Hollow.Display.Width", Height = "Hollow.Display.Height", Windowed = "Hollow.Display.Windowed";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Apply()
        {
            if (Application.isEditor) return;
            if (PlayerPrefs.GetInt(Custom, 0) == 1)
            {
                int w = PlayerPrefs.GetInt(Width, 0), h = PlayerPrefs.GetInt(Height, 0);
                if (w >= 800 && h >= 600) { Screen.SetResolution(w, h, PlayerPrefs.GetInt(Windowed, 0) == 1 ? FullScreenMode.Windowed : FullScreenMode.FullScreenWindow); return; }
            }
            int nw = Display.main.systemWidth, nh = Display.main.systemHeight;
            if (nw <= 0 || nh <= 0) { var r = Screen.currentResolution; nw = r.width; nh = r.height; }
            Screen.SetResolution(nw, nh, FullScreenMode.FullScreenWindow);
        }

        // Called when the player keeps a display change in Settings.
        public static void Remember(int width, int height, bool fullscreen)
        {
            PlayerPrefs.SetInt(Custom, 1); PlayerPrefs.SetInt(Width, width); PlayerPrefs.SetInt(Height, height); PlayerPrefs.SetInt(Windowed, fullscreen ? 0 : 1);
            PlayerPrefs.Save();
        }
    }
}

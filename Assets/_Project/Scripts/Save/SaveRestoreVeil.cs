using UnityEngine;

namespace TheHollowBelow.Save
{
    // Presentation only: hides the streamed world until a saved timeline has been restored.
    public sealed class SaveRestoreVeil : MonoBehaviour
    {
        private string location = "";
        private float alpha = 1;
        private bool finishing;
        private GUIStyle style, small;
        public void Begin(string title) { location = string.IsNullOrEmpty(title) ? "the Hollow" : title; alpha = 1; finishing = false; }
        public void Finish() => finishing = true;
        private void Update()
        {
            if (!finishing) return;
            alpha -= Time.unscaledDeltaTime / .6f;
            if (alpha <= 0) Destroy(this);
        }
        private void OnGUI()
        {
            if (style == null)
            {
                style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.Max(18, Screen.height / 34) };
                small = new GUIStyle(style) { fontSize = Mathf.Max(14, Screen.height / 52) };
            }
            var color = GUI.color; int depth = GUI.depth; GUI.depth = -9000;
            GUI.color = new Color(.015f, .02f, .027f, alpha); GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = new Color(.95f, .62f, .3f, alpha * .9f);
            GUI.Label(new Rect(0, Screen.height * .46f, Screen.width, 60), "Menyalakan kembali Ember Shrine", style);
            GUI.color = new Color(.86f, .83f, .72f, alpha * .8f);
            int dots = 1 + (int)(Time.unscaledTime * 3) % 3;
            GUI.Label(new Rect(0, Screen.height * .55f, Screen.width, 45), "Kembali ke " + location + new string('.', dots), small);
            GUI.color = color; GUI.depth = depth;
        }
    }
}

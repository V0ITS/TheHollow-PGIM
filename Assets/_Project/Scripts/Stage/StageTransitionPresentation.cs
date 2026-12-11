using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheHollowBelow.Stage
{
    // Presentation only. StageTravel owns the one-shot snapshot and the existing async load.
    public sealed class StageTransitionPresentation : MonoBehaviour
    {
        private AsyncOperation operation;
        private float alpha;
        private string title;
        private bool arrived;
        public float Opacity=>alpha;
        private string heading="Descending to ";
        public static void Begin(AsyncOperation load,string nextTitle)=>Begin(load,nextTitle,"Descending to ");
        public static void Begin(AsyncOperation load,string nextTitle,string heading)
        {
            var view=new GameObject("StageTransitionPresentation").AddComponent<StageTransitionPresentation>();
            DontDestroyOnLoad(view.gameObject);view.operation=load;view.title=nextTitle;view.heading=heading;
            load.allowSceneActivation=false;SceneManager.sceneLoaded+=view.Arrived;view.StartCoroutine(view.Present());
        }
        private void Arrived(Scene scene,LoadSceneMode mode){arrived=true;}
        private IEnumerator Present()
        {
            for(float t=0;t<.22f;t+=Time.unscaledDeltaTime){alpha=Mathf.Clamp01(t/.22f);yield return null;}
            alpha=1;operation.allowSceneActivation=true;
            while(!operation.isDone&&!arrived)yield return null;
            yield return null; // Destination Start consumes the snapshot before the reveal.
            for(float t=0;t<.3f;t+=Time.unscaledDeltaTime){alpha=1-Mathf.Clamp01(t/.3f);yield return null;}
            alpha=0;Destroy(gameObject);
        }
        private void OnGUI()
        {
            var color=GUI.color;var matrix=GUI.matrix;int depth=GUI.depth;
            GUI.matrix=Matrix4x4.identity;GUI.depth=-10000;
            GUI.color=new Color(.015f,.02f,.027f,alpha);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
            GUI.color=new Color(.86f,.83f,.72f,alpha);
            var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=Mathf.Max(18,Screen.height/36)};
            GUI.Label(new Rect(0,Screen.height*.48f,Screen.width,60),heading+title,style);
            int dots=1+(int)(Time.unscaledTime*3)%3;
            GUI.Label(new Rect(0,Screen.height*.58f,Screen.width,45),arrived?"The path continues":"Following the old passage"+new string('.',dots),style);
            GUI.color=color;GUI.matrix=matrix;GUI.depth=depth;
        }
        private void OnDestroy()
        {
            SceneManager.sceneLoaded-=Arrived;
            if(operation!=null&&!operation.isDone)operation.allowSceneActivation=true;
        }
    }
}

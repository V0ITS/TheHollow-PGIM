using System.Collections;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using TheHollowBelow.Stage;
using TheHollowBelow.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheHollowBelow.World
{
    public sealed class FirstConnectionWorld : MonoBehaviour
    {
        public const string Folder="Assets/_Project/World14B";
        public const string FirstPath=Folder+"/ForsakenRegion.unity", SecondPath=Folder+"/DrownedRegion.unity";
        public PlayerCombat player;
        public Camera gameplayCamera;
        public Stage01HUD hud;
        public Light sun;
        public Collider passageLock;
        public WorldSession Session { get; private set; }
        public ProductionRegion First { get; private set; }
        public ProductionRegion Second { get; private set; }
        public bool Ready { get; private set; }
        public bool Loading { get; private set; }
        public float FirstLoadMilliseconds { get; private set; }
        public float SecondLoadMilliseconds { get; private set; }
        public int LoadCount { get; private set; }
        private IEnumerator Start()
        {
            Session=gameObject.AddComponent<WorldSession>();Session.Bind(player,hud);
            Loading=true;
            float start=Time.realtimeSinceStartup;
            yield return Load(FirstPath);
            First=Find(FirstPath);First.Bind(Session);
            gameplayCamera.gameObject.SetActive(true);player.gameObject.SetActive(true);
            First.ActivateAndRegister(Session);hud.BindWorld(First.Region.Status);hud.gameObject.SetActive(true);First.Region.Enter();
            Physics.SyncTransforms();Session.Commit(First.GetComponentsInChildren<Checkpoint>().Single(c=>c.name=="AwakeningCheckpoint"));
            FirstLoadMilliseconds=(Time.realtimeSinceStartup-start)*1000;
            start=Time.realtimeSinceStartup;yield return Load(SecondPath);
            Second=Find(SecondPath);Second.Bind(Session);Second.ActivateAndRegister(Session);
            SecondLoadMilliseconds=(Time.realtimeSinceStartup-start)*1000;
            Ready=true;Loading=false;
        }
        private IEnumerator Load(string path)
        {
            if(SceneManager.GetSceneByPath(path).isLoaded)yield break;
            LoadCount++;
#if UNITY_EDITOR
            var op=UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(path,new LoadSceneParameters(LoadSceneMode.Additive));
#else
            var op=SceneManager.LoadSceneAsync(path,LoadSceneMode.Additive);
#endif
            while(!op.isDone)yield return null;
        }
        private static ProductionRegion Find(string path)=>SceneManager.GetSceneByPath(path).GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<ProductionRegion>(true)).Single();
        // Both regions stay resident during ordinary traversal: zero boundary load/unload and no pop-in.
        public IEnumerator ReloadSecond()
        {
            if(Loading || Second==null || Session.Current==Second.Region)yield break;
            Second.Region.Deactivate();var op=Session.Unload(Second.Region);
            if(op==null){Second.Region.Activate();yield break;}
            Loading=true;Ready=false;while(!op.isDone)yield return null;
            yield return Load(SecondPath);Second=Find(SecondPath);Second.Bind(Session);Second.ActivateAndRegister(Session);
            Ready=true;Loading=false;
        }
        private void Update()
        {
            if(First==null)return;
            bool open=Ready&&First.Region.Status.IsComplete;
            passageLock.enabled=!open;
            foreach(var renderer in passageLock.GetComponentsInChildren<Renderer>())renderer.enabled=!open;
            if(!Ready)return;
            if(open&&player.transform.position.z>83&&Session.Current!=Second.Region)Second.Region.Enter();
            else if(player.transform.position.z<80&&Session.Current==Second.Region)First.Region.Enter();
            float blend=Mathf.SmoothStep(0,1,Mathf.InverseLerp(62,84,player.transform.position.z));
            RenderSettings.ambientLight=Color.Lerp(First.ambient,Second.ambient,blend);
            sun.color=Color.Lerp(First.directionalColor,Second.directionalColor,blend);
            sun.intensity=Mathf.Lerp(First.directionalIntensity,Second.directionalIntensity,blend);
        }
    }
}

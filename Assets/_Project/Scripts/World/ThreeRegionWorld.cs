using System.Collections;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using TheHollowBelow.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheHollowBelow.World
{
    public sealed class ThreeRegionWorld : MonoBehaviour
    {
        public const string Folder="Assets/_Project/World14C";
        public const string SecondPath=Folder+"/DrownedThroughRegion.unity",ThirdPath=Folder+"/ArchiveRegion.unity";
        public PlayerCombat player;public Camera gameplayCamera;public Stage01HUD hud;public Light sun;
        public Collider firstLock,archiveLock;
        public WorldSession Session {get;private set;}
        public ProductionRegion First {get;private set;}
        public ProductionRegion Second {get;private set;}
        public ArchiveProductionRegion Third {get;private set;}
        public bool Ready {get;private set;}
        public bool Loading {get;private set;}
        public int LoadCount {get;private set;}
        public float[] LoadMilliseconds=new float[3];
        public long[] AllocatedAfterLoad=new long[3];
        private IEnumerator Start()
        {
            Loading=true;Session=gameObject.AddComponent<WorldSession>();Session.Bind(player,hud);
            float start=Time.realtimeSinceStartup;yield return Load(FirstConnectionWorld.FirstPath);
            First=Find<ProductionRegion>(FirstConnectionWorld.FirstPath);First.Bind(Session);
            gameplayCamera.gameObject.SetActive(true);player.gameObject.SetActive(true);
            First.ActivateAndRegister(Session);hud.BindWorld(First.Region.Status);hud.gameObject.SetActive(true);First.Region.Enter();
            Physics.SyncTransforms();Session.Commit(First.Region.Resolve("AwakeningCheckpoint"));Record(0,start);
            start=Time.realtimeSinceStartup;yield return Load(SecondPath);
            Second=Find<ProductionRegion>(SecondPath);Second.Bind(Session);Second.ActivateAndRegister(Session);Record(1,start);
            start=Time.realtimeSinceStartup;yield return Load(ThirdPath);
            Third=Find<ArchiveProductionRegion>(ThirdPath);Third.Bind(Session);Third.ActivateAndRegister(Session);Record(2,start);
            Ready=true;Loading=false;
        }
        private void Record(int index,float start)
        {LoadMilliseconds[index]=(Time.realtimeSinceStartup-start)*1000;AllocatedAfterLoad[index]=UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong();}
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
        private static T Find<T>(string path) where T:Component=>SceneManager.GetSceneByPath(path).GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).Single();
        // Ordinary traversal keeps all three resident. The existing coordinator guards controlled reloads.
        public IEnumerator ReloadArchive()
        {
            if(Loading||Third==null||Session.Current==Third.Region)yield break;
            Third.Region.Deactivate();var op=Session.Unload(Third.Region);
            if(op==null){Third.Region.Activate();yield break;}
            Loading=true;Ready=false;while(!op.isDone)yield return null;
            yield return Load(ThirdPath);Third=Find<ArchiveProductionRegion>(ThirdPath);Third.Bind(Session);Third.ActivateAndRegister(Session);
            Ready=true;Loading=false;
        }
        private static void Seal(Collider seal,bool open)
        {seal.enabled=!open;foreach(var renderer in seal.GetComponentsInChildren<Renderer>())renderer.enabled=!open;}
        private void Update()
        {
            if(First==null)return;
            bool firstOpen=Ready&&First.Region.Status.IsComplete,archiveOpen=Ready&&Second.Region.Status.IsComplete;
            Seal(firstLock,firstOpen);Seal(archiveLock,archiveOpen);if(!Ready)return;
            float z=player.transform.position.z;
            if(archiveOpen&&z>189&&Session.Current==Second.Region)Third.Region.Enter();
            else if(z<186&&Session.Current==Third.Region)Second.Region.Enter();
            else if(firstOpen&&z>83&&Session.Current==First.Region)Second.Region.Enter();
            else if(z<80&&Session.Current==Second.Region)First.Region.Enter();
            float a=Mathf.SmoothStep(0,1,Mathf.InverseLerp(62,84,z)),b=Mathf.SmoothStep(0,1,Mathf.InverseLerp(166,190,z));
            RenderSettings.ambientLight=Color.Lerp(Color.Lerp(First.ambient,Second.ambient,a),Third.ambient,b);
            sun.color=Color.Lerp(Color.Lerp(First.directionalColor,Second.directionalColor,a),Third.directionalColor,b);
            sun.intensity=Mathf.Lerp(Mathf.Lerp(First.directionalIntensity,Second.directionalIntensity,a),Third.directionalIntensity,b);
        }
    }
}

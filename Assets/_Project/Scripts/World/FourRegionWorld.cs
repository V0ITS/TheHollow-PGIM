using System;
using System.Collections;
using System.Linq;
using TheHollowBelow.Player;
using TheHollowBelow.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheHollowBelow.World
{
    public sealed class FourRegionWorld : MonoBehaviour
    {
        public const string Folder="Assets/_Project/World14D";
        public const string ThirdPath=Folder+"/ArchiveThroughRegion.unity",FourthPath=Folder+"/SanctumRegion.unity";
        public PlayerCombat player;public Camera gameplayCamera;public Stage01HUD hud;public Light sun;
        public Collider firstLock,archiveLock,sanctumLock;
        public float sanctumEnter=309,sanctumLeave=306,blendStart=288,blendEnd=310;
        public WorldSession Session {get;private set;}
        public ProductionRegion First {get;private set;}
        public ProductionRegion Second {get;private set;}
        public ArchiveProductionRegion Third {get;private set;}
        public SanctumProductionRegion Fourth {get;private set;}
        public bool Ready {get;private set;}
        public bool Loading {get;private set;}
        public int LoadCount {get;private set;}
        public float[] LoadMilliseconds=new float[4];
        public long[] AllocatedAfterLoad=new long[4];
        public void ValidateReferences()
        {
            if(player==null||gameplayCamera==null||hud==null||sun==null||firstLock==null||archiveLock==null||sanctumLock==null||
               sanctumEnter<=sanctumLeave||blendEnd<=blendStart||GetComponent<WorldSession>()!=null)
                throw new InvalidOperationException("Four-region ownership/geometry references invalid.");
        }
        private IEnumerator Start()
        {
            ValidateReferences();Loading=true;Session=gameObject.AddComponent<WorldSession>();Session.Bind(player,hud);
            float start=Time.realtimeSinceStartup;yield return Load(FirstConnectionWorld.FirstPath);
            First=Find<ProductionRegion>(FirstConnectionWorld.FirstPath);First.Bind(Session);
            gameplayCamera.gameObject.SetActive(true);player.gameObject.SetActive(true);
            First.ActivateAndRegister(Session);hud.BindWorld(First.Region.Status);hud.gameObject.SetActive(true);First.Region.Enter();
            Physics.SyncTransforms();Session.Commit(First.Region.Resolve("AwakeningCheckpoint"));Record(0,start);
            start=Time.realtimeSinceStartup;yield return Load(ThreeRegionWorld.SecondPath);
            Second=Find<ProductionRegion>(ThreeRegionWorld.SecondPath);Second.Bind(Session);Second.ActivateAndRegister(Session);Record(1,start);
            start=Time.realtimeSinceStartup;yield return Load(ThirdPath);
            Third=Find<ArchiveProductionRegion>(ThirdPath);Third.Bind(Session);Third.ActivateAndRegister(Session);Record(2,start);
            start=Time.realtimeSinceStartup;yield return Load(FourthPath);
            Fourth=Find<SanctumProductionRegion>(FourthPath);Fourth.Bind(Session);Fourth.ActivateAndRegister(Session);Record(3,start);
            Ready=true;Loading=false;
        }
        private void Record(int index,float start)
        {LoadMilliseconds[index]=(Time.realtimeSinceStartup-start)*1000;AllocatedAfterLoad[index]=UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong();}
        private IEnumerator Load(string path)
        {
            if(SceneManager.GetSceneByPath(path).isLoaded)yield break;LoadCount++;
 #if UNITY_EDITOR
            var op=UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(path,new LoadSceneParameters(LoadSceneMode.Additive));
 #else
            var op=SceneManager.LoadSceneAsync(path,LoadSceneMode.Additive);
 #endif
            while(!op.isDone)yield return null;
        }
        private static T Find<T>(string path) where T:Component=>SceneManager.GetSceneByPath(path).GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).Single();
        public IEnumerator ReloadArchive()=>Reload(false);
        public IEnumerator ReloadSanctum()=>Reload(true);
        private IEnumerator Reload(bool sanctum)
        {
            var region=sanctum?Fourth?.Region:Third?.Region;
            if(Loading||region==null||Session.Current==region)yield break;
            bool active=region.GameplayActive;region.Deactivate();var op=Session.Unload(region);
            if(op==null){if(active)region.Activate();yield break;}
            Loading=true;Ready=false;while(!op.isDone)yield return null;
            if(sanctum){yield return Load(FourthPath);Fourth=Find<SanctumProductionRegion>(FourthPath);Fourth.Bind(Session);Fourth.ActivateAndRegister(Session);}
            else{yield return Load(ThirdPath);Third=Find<ArchiveProductionRegion>(ThirdPath);Third.Bind(Session);Third.ActivateAndRegister(Session);}
            Ready=true;Loading=false;
        }
        private static void Seal(Collider seal,bool open)
        {seal.enabled=!open;foreach(var renderer in seal.GetComponentsInChildren<Renderer>())renderer.enabled=!open;}
        private void Update()
        {
            if(First==null)return;
            bool firstOpen=Ready&&First.Region.Status.IsComplete,archiveOpen=Ready&&Second.Region.Status.IsComplete,sanctumOpen=Ready&&Third.Region.Status.IsComplete;
            Seal(firstLock,firstOpen);Seal(archiveLock,archiveOpen);Seal(sanctumLock,sanctumOpen);if(!Ready)return;
            float z=player.transform.position.z;
            if(sanctumOpen&&z>sanctumEnter&&Session.Current==Third.Region)Fourth.Region.Enter();
            else if(z<sanctumLeave&&Session.Current==Fourth.Region)Third.Region.Enter();
            else if(archiveOpen&&z>189&&Session.Current==Second.Region)Third.Region.Enter();
            else if(z<186&&Session.Current==Third.Region)Second.Region.Enter();
            else if(firstOpen&&z>83&&Session.Current==First.Region)Second.Region.Enter();
            else if(z<80&&Session.Current==Second.Region)First.Region.Enter();
            float a=Mathf.SmoothStep(0,1,Mathf.InverseLerp(62,84,z)),b=Mathf.SmoothStep(0,1,Mathf.InverseLerp(166,190,z)),c=Mathf.SmoothStep(0,1,Mathf.InverseLerp(blendStart,blendEnd,z));
            RenderSettings.ambientLight=Color.Lerp(Color.Lerp(Color.Lerp(First.ambient,Second.ambient,a),Third.ambient,b),Fourth.ambient,c);
            sun.color=Color.Lerp(Color.Lerp(Color.Lerp(First.directionalColor,Second.directionalColor,a),Third.directionalColor,b),Fourth.directionalColor,c);
            sun.intensity=Mathf.Lerp(Mathf.Lerp(Mathf.Lerp(First.directionalIntensity,Second.directionalIntensity,a),Third.directionalIntensity,b),Fourth.directionalIntensity,c);
        }
    }
}

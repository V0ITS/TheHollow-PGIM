using System;
using System.Collections;
using System.Linq;
using TheHollowBelow.Player;
using TheHollowBelow.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheHollowBelow.World
{
    public sealed class FiveRegionWorld : MonoBehaviour
    {
        public const string Folder="Assets/_Project/World14E";
        public const string FourthPath=Folder+"/SanctumThroughRegion.unity",FifthPath=Folder+"/HeartRegion.unity";
        public PlayerCombat player;public Camera gameplayCamera;public Stage01HUD hud;public Light sun;
        public Collider firstLock,archiveLock,sanctumLock,heartLock;
        public float heartEnter,heartLeave,blendStart,blendEnd;
        public WorldSession Session {get;private set;}
        public ProductionRegion First {get;private set;}
        public ProductionRegion Second {get;private set;}
        public ArchiveProductionRegion Third {get;private set;}
        public SanctumProductionRegion Fourth {get;private set;}
        public HeartProductionRegion Fifth {get;private set;}
        public bool Ready {get;private set;}
        public bool Loading {get;private set;}
        public int LoadCount {get;private set;}
        public float[] LoadMilliseconds=new float[5];public long[] AllocatedAfterLoad=new long[5];
        public void ValidateReferences()
        {
            if(player==null||gameplayCamera==null||hud==null||sun==null||firstLock==null||archiveLock==null||sanctumLock==null||heartLock==null||heartEnter<=heartLeave||blendEnd<=blendStart||GetComponent<WorldSession>()!=null)
                throw new InvalidOperationException("Five-region ownership/geometry references invalid.");
        }
        private IEnumerator Start()
        {
            ValidateReferences();Loading=true;Session=gameObject.AddComponent<WorldSession>();Session.Bind(player,hud);
            float start=Time.realtimeSinceStartup;yield return Load(FirstConnectionWorld.FirstPath);
            First=Find<ProductionRegion>(FirstConnectionWorld.FirstPath);First.Bind(Session);
            gameplayCamera.gameObject.SetActive(true);player.gameObject.SetActive(true);First.ActivateAndRegister(Session);
            hud.BindWorld(First.Region.Status);hud.gameObject.SetActive(true);First.Region.Enter();Physics.SyncTransforms();Session.Commit(First.Region.Resolve("AwakeningCheckpoint"));Record(0,start);
            start=Time.realtimeSinceStartup;yield return Load(ThreeRegionWorld.SecondPath);Second=Find<ProductionRegion>(ThreeRegionWorld.SecondPath);Second.Bind(Session);Second.ActivateAndRegister(Session);Record(1,start);
            start=Time.realtimeSinceStartup;yield return Load(FourRegionWorld.ThirdPath);Third=Find<ArchiveProductionRegion>(FourRegionWorld.ThirdPath);Third.Bind(Session);Third.ActivateAndRegister(Session);Record(2,start);
            start=Time.realtimeSinceStartup;yield return Load(FourthPath);Fourth=Find<SanctumProductionRegion>(FourthPath);Fourth.Bind(Session);Fourth.ActivateAndRegister(Session);Record(3,start);
            start=Time.realtimeSinceStartup;yield return Load(FifthPath);Fifth=Find<HeartProductionRegion>(FifthPath);Fifth.Bind(Session);Fifth.ActivateAndRegister(Session);Record(4,start);
            Ready=true;Loading=false;
        }
        private void Record(int i,float start){LoadMilliseconds[i]=(Time.realtimeSinceStartup-start)*1000;AllocatedAfterLoad[i]=UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong();}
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
        public IEnumerator ReloadHeart()
        {
            if(Loading||Fifth==null||Session.Current==Fifth.Region)yield break;
            var region=Fifth.Region;bool active=region.GameplayActive;region.Deactivate();var op=Session.Unload(region);
            if(op==null){if(active)region.Activate();yield break;}
            Loading=true;Ready=false;while(!op.isDone)yield return null;
            yield return Load(FifthPath);Fifth=Find<HeartProductionRegion>(FifthPath);Fifth.Bind(Session);Fifth.ActivateAndRegister(Session);Ready=true;Loading=false;
        }
        private static void Seal(Collider seal,bool open){seal.enabled=!open;foreach(var renderer in seal.GetComponentsInChildren<Renderer>())renderer.enabled=!open;}
        private void Update()
        {
            if(First==null)return;
            bool aOpen=Ready&&First.Region.Status.IsComplete,bOpen=Ready&&Second.Region.Status.IsComplete,cOpen=Ready&&Third.Region.Status.IsComplete,dOpen=Ready&&Fourth.Region.Status.IsComplete;
            Seal(firstLock,aOpen);Seal(archiveLock,bOpen);Seal(sanctumLock,cOpen);Seal(heartLock,dOpen);if(!Ready)return;
            float z=player.transform.position.z;
            if(dOpen&&z>heartEnter&&Session.Current==Fourth.Region)Fifth.Region.Enter();
            else if(z<heartLeave&&Session.Current==Fifth.Region)Fourth.Region.Enter();
            else if(cOpen&&z>309&&Session.Current==Third.Region)Fourth.Region.Enter();
            else if(z<306&&Session.Current==Fourth.Region)Third.Region.Enter();
            else if(bOpen&&z>189&&Session.Current==Second.Region)Third.Region.Enter();
            else if(z<186&&Session.Current==Third.Region)Second.Region.Enter();
            else if(aOpen&&z>83&&Session.Current==First.Region)Second.Region.Enter();
            else if(z<80&&Session.Current==Second.Region)First.Region.Enter();
            float a=Mathf.SmoothStep(0,1,Mathf.InverseLerp(62,84,z)),b=Mathf.SmoothStep(0,1,Mathf.InverseLerp(166,190,z)),c=Mathf.SmoothStep(0,1,Mathf.InverseLerp(288,310,z)),d=Mathf.SmoothStep(0,1,Mathf.InverseLerp(blendStart,blendEnd,z));
            RenderSettings.ambientLight=Color.Lerp(Color.Lerp(Color.Lerp(Color.Lerp(First.ambient,Second.ambient,a),Third.ambient,b),Fourth.ambient,c),Fifth.ambient,d);
            sun.color=Color.Lerp(Color.Lerp(Color.Lerp(Color.Lerp(First.directionalColor,Second.directionalColor,a),Third.directionalColor,b),Fourth.directionalColor,c),Fifth.directionalColor,d);
            sun.intensity=Mathf.Lerp(Mathf.Lerp(Mathf.Lerp(Mathf.Lerp(First.directionalIntensity,Second.directionalIntensity,a),Third.directionalIntensity,b),Fourth.directionalIntensity,c),Fifth.directionalIntensity,d);
        }
    }
}

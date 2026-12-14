using System;
using System.Collections;
using System.Linq;
using TheHollowBelow.Player;
using TheHollowBelow.Save;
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
            // A saved journey keeps the world frozen behind a veil until every region exists to restore into.
            var pendingSave=SaveSystem.TakePendingLoad();bool newJourney=SaveSystem.TakePendingNewGame();
            AudioListener.pause=false;Time.timeScale=pendingSave!=null?0:1;TheHollowBelow.Stage.ResolveLedger.Reset();ShrineNetwork.Reset();TheHollowBelow.Stage.KeeperQuest.Reset();TheHollowBelow.Stage.StageInteraction.Roaming.Clear();
            if(pendingSave!=null){SaveSystem.Restoring=true;gameObject.AddComponent<SaveRestoreVeil>().Begin(pendingSave.locationTitle);}
            float start=Time.realtimeSinceStartup;yield return Load(FirstConnectionWorld.FirstPath);
            First=Find<ProductionRegion>(FirstConnectionWorld.FirstPath);First.Bind(Session);
            gameplayCamera.gameObject.SetActive(true);player.gameObject.SetActive(true);First.ActivateAndRegister(Session);
            hud.BindWorld(First.Region.Status);hud.gameObject.SetActive(true);if(newJourney)hud.BeginPrologue();First.Region.Enter();Physics.SyncTransforms();Session.Commit(First.Region.Resolve("AwakeningCheckpoint"));ShrineNetwork.Attune(First.Region.Id,"AwakeningCheckpoint");Record(0,start);
            start=Time.realtimeSinceStartup;yield return Load(ThreeRegionWorld.SecondPath);Second=Find<ProductionRegion>(ThreeRegionWorld.SecondPath);Second.Bind(Session);Second.ActivateAndRegister(Session);Record(1,start);
            start=Time.realtimeSinceStartup;yield return Load(FourRegionWorld.ThirdPath);Third=Find<ArchiveProductionRegion>(FourRegionWorld.ThirdPath);Third.Bind(Session);Third.ActivateAndRegister(Session);Record(2,start);
            start=Time.realtimeSinceStartup;yield return Load(FourthPath);Fourth=Find<SanctumProductionRegion>(FourthPath);Fourth.Bind(Session);Fourth.ActivateAndRegister(Session);Record(3,start);
            start=Time.realtimeSinceStartup;yield return Load(FifthPath);Fifth=Find<HeartProductionRegion>(FifthPath);Fifth.Bind(Session);Fifth.ActivateAndRegister(Session);Record(4,start);
            Ready=true;Loading=false;RegionRenderCull.Ensure(gameObject);
            if(pendingSave!=null)
            {
                bool restored=Session.ApplySave(pendingSave,out string error);RegionGate.SnapUntil=Time.unscaledTime+1.5f;
                SaveSystem.Restoring=false;Time.timeScale=1;GetComponent<SaveRestoreVeil>()?.Finish();
                if(restored){Session.AutosaveArmed=true;SaveSystem.Notify("PERJALANAN DIPULIHKAN","Slot "+(SaveSystem.ActiveSlot+1)+"  ·  "+pendingSave.locationTitle+" — "+pendingSave.checkpointLabel,true);}
                else SaveSystem.Notify("DATA SIMPAN TIDAK DAPAT DIPULIHKAN",error+" Perjalanan baru dimulai sebagai gantinya.",false,6);
            }
            else if(newJourney&&SaveSystem.Write(SaveSystem.ActiveSlot,Session.CaptureSave(),out _))
            {
                Session.AutosaveArmed=true;
                SaveSystem.Notify("PERJALANAN BARU","Slot "+(SaveSystem.ActiveSlot+1)+" dibuat. Progres tersimpan otomatis di setiap api checkpoint; beristirahatlah di Ember Shrine untuk memulihkan diri.",true,5);
            }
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
        // Seal state is applied only when it changes (was a GetComponentsInChildren allocation per seal every frame).
        private readonly System.Collections.Generic.Dictionary<Collider,bool> sealOpen=new System.Collections.Generic.Dictionary<Collider,bool>();
        private void Seal(Collider seal,bool open){if(sealOpen.TryGetValue(seal,out var was)&&was==open&&seal.enabled==!open)return;sealOpen[seal]=open;seal.enabled=!open;
            // A dressed seal (arch, portcullis, veil) animates; an undressed one simply hides.
            if(seal.TryGetComponent<RegionGate>(out var gate)){gate.SetOpen(open);return;}
            foreach(var renderer in seal.GetComponentsInChildren<Renderer>())renderer.enabled=!open;}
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
            // Atmospheric haze: distance dissolves into a region-tinted fog that also fills the open sky.
            var haze=Color.Lerp(RenderSettings.ambientLight*.42f,new Color(.035f,.04f,.055f),.45f);haze.a=1;
            RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=Mathf.Lerp(.024f,.034f,Mathf.Max(b*(1-c),d));RenderSettings.fogColor=haze;
            if(gameplayCamera!=null)
            {
                gameplayCamera.clearFlags=CameraClearFlags.SolidColor;gameplayCamera.backgroundColor=haze;
                // Performance: exp2 fog leaves under 0.1 % of a surface past 2.63/density (~110 m at the thinnest fog),
                // and the clear colour is the fog colour, so nothing beyond that is visible. Clip there instead of at
                // 1000 m so the other resident regions down the corridor are not drawn (or shadowed) at all.
                gameplayCamera.farClipPlane=Mathf.Clamp(2.8f/Mathf.Max(.001f,RenderSettings.fogDensity),60f,1000f);
            }
            sun.color=Color.Lerp(Color.Lerp(Color.Lerp(Color.Lerp(First.directionalColor,Second.directionalColor,a),Third.directionalColor,b),Fourth.directionalColor,c),Fifth.directionalColor,d);
            sun.intensity=Mathf.Lerp(Mathf.Lerp(Mathf.Lerp(Mathf.Lerp(First.directionalIntensity,Second.directionalIntensity,a),Third.directionalIntensity,b),Fourth.directionalIntensity,c),Fifth.directionalIntensity,d);
        }
    }
}

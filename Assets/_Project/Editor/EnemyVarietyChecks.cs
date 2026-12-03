using System;
using System.Collections;
using System.IO;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using TheHollowBelow.Stage;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace TheHollowBelow.Editor
{
    public static class EnemyVarietyChecks
    {
        public const string Flag="Hollow.EnemyVariety12C3";
        public const string GateOnly=Flag+".GateOnly";
        public static bool LivePopulation;
        static void Require(bool value,string message){if(!value)throw new Exception("VARIETY_FAILED: "+message);}
        // Legacy fixtures measure exact original damage/EXP and input routes. Live population is
        // exercised separately and in CoreAcceptance's continuous campaigns, never removed from scenes.
        [InitializeOnLoadMethod] static void FixtureHook(){SceneManager.sceneLoaded-=Fixture;SceneManager.sceneLoaded+=Fixture;}
        static void Fixture(Scene scene,LoadSceneMode mode)
        {
            if(!SessionState.GetBool("Hollow.Stage01Checks.Running",false) || LivePopulation)return;
            foreach(var root in scene.GetRootGameObjects())foreach(var p in root.GetComponentsInChildren<DungeonPopulation>())p.enabled=false;
        }
        public static void ValidateScene(int gate)
        {
            var pop=UnityEngine.Object.FindAnyObjectByType<DungeonPopulation>();Require(pop!=null,"Director stage "+gate);
            Require(pop.residents.Length==new[]{6,6,6,2,3}[gate-1],"Authored count");
            foreach(var r in pop.residents)
            {
                Require(r.prefab!=null && r.prefab.GetComponent<EnemyExperienceReward>()==null,"Variant reference/reward policy "+r.role);
                foreach(var cp in UnityEngine.Object.FindObjectsByType<Checkpoint>())Require(Vector3.Distance(cp.transform.position,r.position)>4,"Checkpoint clearance "+r.role);
                var actor=PrefabUtility.LoadPrefabContents(AssetDatabase.GetAssetPath(r.prefab));
                try
                {
                    var v=actor.GetComponent<EnemyVisualAdapter>();Require(v!=null && v.animator.avatar!=null && v.animator.avatar.isValid,"Avatar "+r.role);
                    Require(v.pivot.GetComponentsInChildren<Animator>().Length==1 && v.pivot.GetComponentsInChildren<Collider>().Length==0,"Visual hierarchy "+r.role);
                    foreach(var t in actor.GetComponentsInChildren<Transform>())Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)==0,"Missing scripts");
                    foreach(var ren in v.pivot.GetComponentsInChildren<Renderer>())Require(ren.sharedMaterials.All(m=>m!=null && m.shader.name=="Universal Render Pipeline/Lit"),"Material "+r.role);
                    foreach(var clip in new[]{v.idle,v.locomotion,v.hit,v.death,v.attackClip}.Where(c=>c!=null).Distinct())
                    {
                        Require(clip.events.Length==0,"Events "+clip.name);
                        var bindings=AnimationUtility.GetCurveBindings(clip);Require(bindings.Length>0,"Curves "+clip.name);
                        foreach(var b in bindings)Require(string.IsNullOrEmpty(b.path)||v.animator.transform.Find(b.path)!=null,"Binding "+r.role+":"+b.path);
                        clip.SampleAnimation(v.animator.gameObject,0);var bones=v.animator.GetComponentsInChildren<Transform>();var poses=bones.Select(b=>b.localToWorldMatrix).ToArray();
                        clip.SampleAnimation(v.animator.gameObject,clip.length*.47f);Require(bones.Where((b,i)=>b.localToWorldMatrix!=poses[i]).Any(),"Animated pose "+clip.name);
                        File.AppendAllText(LivingDungeonChecks.Route(EnemyVarietySetup.Evidence)+"/binding-probes.tsv",r.role+"\t"+clip.name+"\t"+bindings.Length+"\n");
                    }
                    v.idle.SampleAnimation(v.animator.gameObject,0);
                    foreach(var ren in v.pivot.GetComponentsInChildren<Renderer>())Require(ren.bounds.size.magnitude<5,"Attachment size "+r.role+":"+ren.name);
                }
                finally{PrefabUtility.UnloadPrefabContents(actor);}
            }
            Debug.Log("HOLLOW_VARIETY_ASSETS_OK stage="+gate+" residents="+pop.residents.Length);
        }
        public static void RunGate()
        {
            int gate=EnemyVarietySetup.Gate;EditorSceneManager.OpenScene(EnemyVarietySetup.Scenes[gate-1]);ValidateScene(gate);
            SessionState.SetInt(Flag+".Gate",gate);SessionState.SetBool(GateOnly,true);Stage01Checks.Run();
        }
        public static void RunIntegrated()
        {
            for(int i=1;i<=5;i++){EditorSceneManager.OpenScene(EnemyVarietySetup.Scenes[i-1]);ValidateScene(i);}
            SessionState.SetBool(Flag,true);EnemyVisualChecks.RunIntegrated();
        }
        static IEnumerator Wait(float seconds){float end=Time.time+seconds;while(Time.time<end)yield return null;}
        static IEnumerator Await(Func<bool> predicate,float seconds,string label)
        {float end=Time.time+seconds;while(!predicate() && Time.time<end)yield return null;Require(predicate(),label);}
        static void Position(PlayerCombat player,Vector3 point)
        {Stage04Checks.Position(player,point);player.GetComponent<Health>().ResetHealth();}
        static void Clearance(Vector3 point,float radius,string label)
        {
            Require(NavMesh.SamplePosition(point,out var hit,.25f,NavMesh.AllAreas),"NavMesh "+label+" "+point);
            foreach(var c in Physics.OverlapCapsule(point+Vector3.up*.55f,point+Vector3.up*1.3f,radius,~0,QueryTriggerInteraction.Ignore))
                Require(c.GetComponentInParent<Health>()!=null,"Solid clearance "+label+":"+c.name);
        }
        public static IEnumerator Gameplay(int first=1,int last=5)
        {
            LivePopulation=true;
            for(int stage=first;stage<=last;stage++)
            {
                Time.timeScale=1;
                var load=EditorSceneManager.LoadSceneAsyncInPlayMode(EnemyVarietySetup.Scenes[stage-1],new LoadSceneParameters(LoadSceneMode.Single));while(!load.isDone)yield return null;
                for(int f=0;f<10;f++)yield return null;
                var pop=UnityEngine.Object.FindAnyObjectByType<DungeonPopulation>();var player=UnityEngine.Object.FindAnyObjectByType<PlayerCombat>();var hp=player.GetComponent<Health>();
                Require(pop.Ready && pop.SpawnedCount==0,"Lazy safe entry stage "+stage);
                foreach(var original in UnityEngine.Object.FindObjectsByType<EnemyBrain>())original.gameObject.SetActive(false);
                var boss=UnityEngine.Object.FindAnyObjectByType<LastWarden>();if(boss!=null)boss.gameObject.SetActive(false);
                foreach(var r in pop.residents)
                {
                    Clearance(r.position,.45f,r.role);Clearance(r.position+r.patrolOffset,.45f,r.role+" patrol");
                    var path=new NavMeshPath();Require(NavMesh.CalculatePath(r.position,r.position+r.patrolOffset,NavMesh.AllAreas,path)&&path.status==NavMeshPathStatus.PathComplete,"Patrol connectivity "+r.role);
                    Position(player,r.position+Vector3.back*6.8f);hp.GrantInvulnerability(999);
                    var routine=Await(()=>r.actor!=null && r.actor.gameObject.activeSelf,5,"Spawn "+r.role);while(routine.MoveNext())yield return null;
                    // Other residents stay registered but cannot interfere with this actor's combat assertions.
                    pop.enabled=false;foreach(var other in pop.residents)if(other!=r && other.actor!=null)other.actor.gameObject.SetActive(false);
                    var e=r.actor;e.ResetEnemy();var nav=e.GetComponent<NavMeshAgent>();var visual=e.GetComponent<EnemyVisualAdapter>();
                    Require(nav.isOnNavMesh && visual.GraphReady,"Runtime graph/nav "+r.role);
                    var initial=e.transform.position;
                    float patrolTravel=0;routine=Wait(5);while(routine.MoveNext()){patrolTravel=Mathf.Max(patrolTravel,Vector3.Distance(initial,e.transform.position));yield return null;}
                    if(r.patrolOffset.sqrMagnitude>.01f)Require(patrolTravel>.25f,"Actual idle patrol "+r.role+" travel="+patrolTravel+" state="+e.State);
                    Require(e.State==EnemyState.Idle,"Guard idle "+r.role);
                    bool ranged=e.Kind==EnemyKind.ArcaneWisp;
                    Position(player,e.transform.position+Vector3.back*(ranged?4.5f:1.25f));hp.ClearInvulnerability();
                    routine=Await(()=>hp.CurrentHP<hp.MaxHP,9,"Authoritative damage "+r.role);while(routine.MoveNext())yield return null;
                    Require(!hp.IsDead,"Survivable attack "+r.role);Capture(visual,r.role+"-attack");
                    Position(player,e.transform.position+Vector3.back*11);hp.GrantInvulnerability(999);
                    routine=Await(()=>e.State==EnemyState.Idle,8,"Disengage "+r.role);while(routine.MoveNext())yield return null;
                    if(!ranged)
                    {
                        e.ResetEnemy();Position(player,e.transform.position+Vector3.back*1.25f);hp.ClearInvulnerability();
                        routine=Await(()=>e.State==EnemyState.Windup,6,"Parry telegraph "+r.role);while(routine.MoveNext())yield return null;
                        while(e.StateRemaining>.1f)yield return null;
                        player.transform.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(e.transform.position-player.transform.position,Vector3.up));
                        Require(player.GetComponent<ParrySystem>().TryParry(),"Parry start");
                        routine=Await(()=>e.State==EnemyState.Staggered,1,"Parry stagger "+r.role);while(routine.MoveNext())yield return null;
                        Require(hp.CurrentHP==hp.MaxHP,"Parry prevents damage "+r.role);
                    }
                    else
                    {
                        player.ResetCombat();Require(player.GetComponent<ParrySystem>().TryParry(),"Ranged parry start");
                        Require(!player.GetComponent<ParrySystem>().TryIntercept(new IncomingHit(e.Health,7,false)),"Ranged remains unparryable");
                    }
                    e.Health.ClearInvulnerability();int before=e.Health.CurrentHP;e.Health.TakeDamage(10);Require(e.Health.CurrentHP<before,"Hit response "+r.role);
                    e.Health.TakeDamage(9999);yield return null;Require(e.State==EnemyState.Dead && e.GetComponentsInChildren<Collider>().All(c=>!c.enabled),"Death collision "+r.role);
                    routine=Wait(1.6f);while(routine.MoveNext())yield return null;Require(visual.ActiveClip==visual.death.name,"Death clip "+r.role);Capture(visual,r.role+"-death");
                    routine=Wait(1.6f);while(routine.MoveNext())yield return null;Require(!e.gameObject.activeSelf,"Cleanup "+r.role);
                    pop.enabled=true;yield return null;routine=Wait(.25f);while(routine.MoveNext())yield return null;
                    Require(r.defeated && pop.AliveActiveCount<=pop.activeBudget,"Ledger/budget "+r.role);
                    Debug.Log("HOLLOW_VARIETY_RESIDENT_OK stage="+stage+" role="+r.role+" home="+r.position);
                }
                Require(pop.SpawnedCount==pop.residents.Length && pop.residents.All(r=>r.defeated),"All appearances tested");
                hp.ClearInvulnerability();hp.TakeDamage(9999);Require(player.GetComponent<PlayerRespawn>().Respawn(),"Checkpoint respawn");yield return null;
                Require(pop.residents.All(r=>r.defeated),"Deaths retained on checkpoint");
                var status=UnityEngine.Object.FindObjectsByType<MonoBehaviour>().OfType<IStageStatus>().Single();status.RestartStage();yield return null;yield return null;
                Require(pop.SpawnedCount==0 && pop.residents.All(r=>r.actor==null&&!r.defeated),"Restart clears instances and ledger");
                foreach(var original in UnityEngine.Object.FindObjectsByType<EnemyBrain>())original.gameObject.SetActive(false);
                if(boss!=null)boss.gameObject.SetActive(false);
                var firstResident=pop.residents[0];Position(player,firstResident.position+Vector3.back*5);hp.GrantInvulnerability(999);
                var wait=Await(()=>firstResident.actor!=null,5,"Restart spawn");while(wait.MoveNext())yield return null;
                firstResident.actor.Health.TakeDamage(10);hp.ClearInvulnerability();hp.TakeDamage(9999);player.GetComponent<PlayerRespawn>().Respawn();yield return null;
                Require(firstResident.actor.Health.CurrentHP==firstResident.actor.Health.MaxHP && Vector3.Distance(firstResident.actor.transform.position,firstResident.position)<.2f,"Living reset at checkpoint");
                if(stage>=4)
                {
                    Position(player,new Vector3(0,.05f,21));wait=Wait(2.5f);while(wait.MoveNext())yield return null;
                    Require(pop.AliveActiveCount==0,"Boss approach isolation");
                }
                Debug.Log("HOLLOW_VARIETY_GATE_OK stage="+stage+" additional="+pop.residents.Length);
            }
            LivePopulation=false;
        }
        public static void Capture(EnemyVisualAdapter v,string label)
        {
            if(ParryAnimationChecks.NoCapture)return;
            var go=new GameObject("VarietyEvidenceCamera",typeof(Camera));var camera=go.GetComponent<Camera>();var target=v.transform.position+Vector3.up;
            camera.transform.position=target+v.transform.forward*4.7f+v.transform.right*2.1f+Vector3.up*1.2f;camera.transform.LookAt(target);camera.fieldOfView=40;
            var fill=new GameObject("VarietyEvidenceFill",typeof(Light));fill.GetComponent<Light>().type=LightType.Directional;fill.GetComponent<Light>().intensity=1.3f;fill.transform.rotation=camera.transform.rotation;
            var rt=new RenderTexture(960,720,24);var texture=new Texture2D(960,720,TextureFormat.RGB24,false);var old=RenderTexture.active;
            try{camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;texture.ReadPixels(new Rect(0,0,960,720),0,0);texture.Apply();File.WriteAllBytes(LivingDungeonChecks.Route(EnemyVarietySetup.Evidence)+"/"+label+".png",texture.EncodeToPNG());}
            finally{RenderTexture.active=old;camera.targetTexture=null;UnityEngine.Object.Destroy(rt);UnityEngine.Object.Destroy(texture);UnityEngine.Object.Destroy(go);UnityEngine.Object.Destroy(fill);}
        }
        public static IEnumerator CampaignPopulation()
        {
            var pop=UnityEngine.Object.FindAnyObjectByType<DungeonPopulation>();Require(pop!=null && pop.enabled,"Live campaign director");
            var player=UnityEngine.Object.FindAnyObjectByType<PlayerCombat>();var hp=player.GetComponent<Health>();var rpg=player.GetComponent<PlayerRpg>();
            Vector3 entry=player.transform.position;int health=hp.CurrentHP,level=rpg.Level,exp=rpg.Experience;
            foreach(var r in pop.residents)
            {
                Stage04Checks.Position(player,r.position+Vector3.back*3);hp.GrantInvulnerability(999);
                var wait=Await(()=>r.actor!=null&&r.actor.gameObject.activeSelf,6,"Campaign resident "+r.role);while(wait.MoveNext())yield return null;
                Require(pop.AliveActiveCount<=pop.activeBudget,"Campaign simultaneous AI budget");
                r.actor.Health.TakeDamage(9999);yield return null;
                wait=Wait(.25f);while(wait.MoveNext())yield return null;
            }
            Require(pop.residents.All(r=>r.defeated)&&pop.SpawnedCount==pop.residents.Length,"Campaign complete population");
            Require(rpg.Level==level&&rpg.Experience==exp,"Additional encounters preserve EXP contract");
            Stage04Checks.Position(player,entry);hp.RestoreCurrentHP(health);
            Debug.Log("HOLLOW_VARIETY_CAMPAIGN_POPULATION_OK scene="+SceneManager.GetActiveScene().name+" count="+pop.SpawnedCount);
        }
    }
}

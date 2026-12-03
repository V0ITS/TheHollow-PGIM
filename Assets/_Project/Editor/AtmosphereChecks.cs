using System;
using System.Collections;
using System.IO;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Player;
using TheHollowBelow.Stage;
using TheHollowBelow.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static class AtmosphereChecks
    {
        public const string Flag="Hollow.Atmosphere12C5", Baseline=Flag+".Baseline", Gate=Flag+".Gate";
        public static bool Active=>SessionState.GetBool(Flag,false)||SessionState.GetBool(Baseline,false)||SessionState.GetInt(Gate,0)>0;
        static void Require(bool ok,string label){if(!ok)throw new Exception("ATMOSPHERE_FAILED: "+label);}
        public static void RunBaseline(){SessionState.SetBool(Baseline,true);Stage01Checks.Run();}
        public static void RunGate(){SessionState.SetInt(Gate,EnemyVarietySetup.Gate);LivingDungeonChecks.RunGate();}
        public static void RunIntegrated(){SessionState.SetBool(Flag,true);LivingDungeonChecks.RunIntegrated();}
        public static IEnumerator Gameplay()
        {
            bool baseline=SessionState.GetBool(Baseline,false);int gate=SessionState.GetInt(Gate,0);
            EnemyVarietyChecks.LivePopulation=true;
            for(int stage=gate>0?gate:1;stage<=(gate>0?gate:5);stage++)
            {
                Time.timeScale=1;var load=EditorSceneManager.LoadSceneAsyncInPlayMode(EnemyVarietySetup.Scenes[stage-1],new LoadSceneParameters(LoadSceneMode.Single));while(!load.isDone)yield return null;
                for(int f=0;f<15;f++)yield return null;
                var player=Object.FindAnyObjectByType<PlayerCombat>();var hp=player.GetComponent<Health>();hp.GrantInvulnerability(999);
                var camera=Camera.main;Require(camera.GetComponent<IsometricCameraFollow>()!=null,"Actual camera follow");
                var root=GameObject.Find("LivingDungeon12C4");
                if(!baseline)
                {
                    LivingDungeonChecks.Validate(stage);
                    Require(root.GetComponentsInChildren<ParticleSystem>().Length==new[]{4,6,5,3,5}[stage-1],"Emitter preservation");
                    var polish=root.transform.Find("ArtDirection19");
                    // Keep the historical inventory exact; authorized Phase19 additions have their own exact inventory.
                    Require(root.transform.Cast<Transform>().Where(r=>r!=polish).Sum(r=>r.Cast<Transform>().Count(t=>t.GetComponent<ParticleSystem>()==null))==new[]{47,28,54,36,32}[stage-1],"Original prop preservation");
                    if(polish!=null)
                    {
                        Require(polish.childCount==new[]{8,4,20,14,12}[stage-1],"Phase19 prop inventory");
                        Require(polish.GetComponentsInChildren<Collider>(true).Length==0&&polish.GetComponentsInChildren<UnityEngine.AI.NavMeshObstacle>(true).Length==0,"Phase19 decoration has no collision authority");
                        Debug.Log("HOLLOW_PHASE19_PROP_INVENTORY_OK stage="+stage+" original="+new[]{47,28,54,36,32}[stage-1]+" added="+polish.childCount);
                    }
                    Require(Object.FindObjectsByType<Light>().All(l=>l.type==LightType.Directional||l.shadows==LightShadows.None),"Local shadow budget");
                    var atmosphere=root.GetComponent<LivingDungeonAtmosphere>();
                    Require(atmosphere.flickerLights.All(l=>l!=null)&&atmosphere.pulseRenderers.All(r=>r!=null),"Atmosphere references");
                    foreach(var r in root.GetComponentsInChildren<Renderer>())Require(r.sharedMaterials.All(m=>m!=null&&m.shader!=null&&m.shader.isSupported),"Supported materials");
                    var hud=Object.FindAnyObjectByType<Stage01HUD>();hud.SetPaused(true);yield return null;
                    var lights=atmosphere.flickerLights.Select(l=>l.intensity).ToArray();var systems=root.GetComponentsInChildren<ParticleSystem>();var times=systems.Select(p=>p.time).ToArray();
                    for(int f=0;f<20;f++)yield return null;
                    Require(lights.SequenceEqual(atmosphere.flickerLights.Select(l=>l.intensity)),"Paused lights");Require(times.SequenceEqual(systems.Select(p=>p.time)),"Paused particles");
                    hud.SetPaused(false);for(int f=0;f<20;f++)yield return null;
                    Require(systems.Where((p,i)=>p.time!=times[i]).Any(),"Resumed particles");
                    Require(!lights.SequenceEqual(atmosphere.flickerLights.Select(l=>l.intensity)),"Resumed lights");
                    var occlusion=Object.FindAnyObjectByType<AtmosphereOcclusion>();Require(occlusion!=null&&occlusion.candidates.Length>0&&occlusion.candidates.All(r=>r!=null),"Occlusion references");
                    var candidate=occlusion.candidates.OrderBy(r=>Vector3.Distance(r.bounds.center,player.transform.position)).First();
                    var materials=candidate.sharedMaterials;var follow=camera.GetComponent<IsometricCameraFollow>();follow.enabled=false;
                    Vector3 target=player.transform.position+Vector3.up*.9f;camera.transform.position=candidate.bounds.center+(candidate.bounds.center-target).normalized*6;
                    camera.transform.LookAt(target);
                    for(int f=0;f<15;f++)yield return null;
                    Require(candidate.forceRenderingOff,"Actual occluder hidden");occlusion.enabled=false;
                    Require(!candidate.forceRenderingOff&&materials.SequenceEqual(candidate.sharedMaterials),"Disable restores visibility and materials");
                    follow.enabled=true;follow.SnapToTarget();occlusion.enabled=true;
                    Debug.Log("HOLLOW_ATMOSPHERE_PAUSE_OK stage="+stage);
                }
                string prefix=(baseline?"before":"after")+"-stage"+stage;
                Vector3 corridor=new Vector3(stage==3?3:0,.05f,stage>=4?8:12);
                Vector3 room=stage==1?new Vector3(5,.05f,33):stage==2?new Vector3(12,.05f,43):stage==3?new Vector3(9,.05f,36):new Vector3(2,.05f,5);
                foreach(var point in new[]{corridor,room})
                {
                    Stage04Checks.Position(player,point);camera.GetComponent<IsometricCameraFollow>().SnapToTarget();for(int f=0;f<20;f++)yield return null;
                    Capture(prefix+(point==corridor?"-corridor":"-room"));
                }
                // Reload for genuine authored encounter state rather than a combat pose or spawned dummy.
                load=EditorSceneManager.LoadSceneAsyncInPlayMode(EnemyVarietySetup.Scenes[stage-1],new LoadSceneParameters(LoadSceneMode.Single));while(!load.isDone)yield return null;
                for(int f=0;f<15;f++)yield return null;
                player=Object.FindAnyObjectByType<PlayerCombat>();hp=player.GetComponent<Health>();hp.GrantInvulnerability(999);camera=Camera.main;
                if(stage<=3)
                {
                    var enemy=Object.FindObjectsByType<EnemyBrain>().OrderBy(e=>e.transform.position.z).First();
                    Stage04Checks.Position(player,enemy.transform.position+Vector3.back*(stage==3?4:1.5f));camera.GetComponent<IsometricCameraFollow>().SnapToTarget();
                    int f=0;while(enemy.State!=EnemyState.Windup&&f++<480)yield return null;
                    Require(enemy.State==EnemyState.Windup,"Actual windup stage "+stage);Require(Visible(enemy.transform.position+Vector3.up),"Enemy in gameplay frustum");
                    Capture(prefix+"-combat");
                    if(stage==3){f=0;while(Object.FindAnyObjectByType<MagicProjectile>()==null&&f++<240)yield return null;var projectile=Object.FindAnyObjectByType<MagicProjectile>();Require(projectile!=null&&Visible(projectile.transform.position),"Live projectile in camera");Capture(prefix+"-projectile");}
                }
                else
                {
                    var boss=Object.FindAnyObjectByType<LastWarden>();Stage04Checks.Position(player,boss.transform.position+Vector3.back*2);camera.GetComponent<IsometricCameraFollow>().SnapToTarget();
                    int f=0;while(boss.State!=EnemyState.Windup&&f++<600)yield return null;
                    Require(boss.State==EnemyState.Windup,"Boss telegraph stage "+stage);Require(Visible(boss.transform.position+Vector3.up),"Boss in camera");Capture(prefix+"-combat");Capture(prefix+"-boss-arena");
                }
                if(!baseline)Debug.Log("HOLLOW_ATMOSPHERE_GATE_OK stage="+stage);
            }
            EnemyVarietyChecks.LivePopulation=false;
        }
        static bool Visible(Vector3 position){var p=Camera.main.WorldToViewportPoint(position);return p.z>0&&p.x>0&&p.x<1&&p.y>0&&p.y<1;}
        public static void Capture(string label)
        {
            if(ParryAnimationChecks.NoCapture)return;
            var camera=Camera.main;var previous=camera.targetTexture;var active=RenderTexture.active;float aspect=camera.aspect;
            var rt=new RenderTexture(1920,1080,24);var texture=new Texture2D(1920,1080,TextureFormat.RGB24,false);
            try{camera.targetTexture=rt;camera.aspect=16f/9;camera.Render();RenderTexture.active=rt;texture.ReadPixels(new Rect(0,0,1920,1080),0,0);texture.Apply();File.WriteAllBytes(AtmosphereAudit.Evidence+"/"+label+".png",texture.EncodeToPNG());File.AppendAllText(AtmosphereAudit.Evidence+"/captures.tsv",label+"\t"+camera.name+"\t"+camera.transform.position+"\t"+camera.transform.eulerAngles+"\t"+camera.fieldOfView+"\n");}
            finally{camera.targetTexture=previous;camera.aspect=aspect;RenderTexture.active=active;Object.Destroy(rt);Object.Destroy(texture);}
        }
    }
}

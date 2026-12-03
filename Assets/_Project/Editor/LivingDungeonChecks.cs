using System;
using System.Collections;
using System.IO;
using System.Linq;
using TheHollowBelow.Player;
using TheHollowBelow.Stage;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace TheHollowBelow.Editor
{
    public static class LivingDungeonChecks
    {
        public const string Flag="Hollow.LivingDungeon12C4";
        public const string GateFlag=Flag+".Gate";
        public static string Route(string fallback)=>ParryAnimationChecks.Active?ParryAnimationChecks.Evidence:ConnectedWorldChecks.Active?ConnectedWorldChecks.Evidence:AtmosphereChecks.Active?AtmosphereAudit.Evidence:SessionState.GetBool(Flag,false)||SessionState.GetInt(GateFlag,0)>0?LivingDungeonSetup.Evidence:fallback;
        static void Require(bool value,string message){if(!value)throw new Exception("ENVIRONMENT_FAILED: "+message);}
        public static void Validate(int stage)
        {
            var root=GameObject.Find("LivingDungeon12C4");Require(root!=null,"Missing stage "+stage);
            Require(root.GetComponentsInChildren<Collider>(true).Length==0,"Decorative collision");
            Require(root.GetComponentsInChildren<NavMeshObstacle>(true).Length==0,"Decorative navigation obstacle");
            Require(root.GetComponentsInChildren<Light>().Length==0,"Additional light budget");
            Require(root.GetComponentsInChildren<ParticleSystem>().All(p=>p.main.maxParticles<=16),"Particle budget");
            foreach(var r in root.GetComponentsInChildren<MeshRenderer>())
            {
                Require(r.sharedMaterials.All(m=>m!=null&&m.shader.name=="Universal Render Pipeline/Lit"),"URP materials "+r.name);
                var b=r.bounds;Require(b.size.y<=3.21f,"Camera height "+r.name);
                if(stage>=4&&b.center.z>23&&b.center.z<42)Require(b.min.x>9.8f||b.max.x<-9.8f,"Arena footprint "+r.name);
            }
            Require(root.transform.childCount>=4,"Room coverage");
            Debug.Log("HOLLOW_ENVIRONMENT_ASSETS_OK stage="+stage+" meshes="+root.GetComponentsInChildren<MeshRenderer>().Length);
        }
        public static void RunGate()
        {
            int stage=EnemyVarietySetup.Gate;EditorSceneManager.OpenScene(EnemyVarietySetup.Scenes[stage-1]);Validate(stage);
            SessionState.SetInt(GateFlag,stage);
            // Full original stage mechanics, including actual controller movement, before environment/population probes.
            foreach(string name in new[]{"Stage02","Stage03","Stage04","Stage05"})SessionState.SetBool("Hollow."+name+"Checks.Run",true);
            Stage01Checks.Run();
        }
        public static void RunIntegrated()
        {
            for(int i=1;i<=5;i++){EditorSceneManager.OpenScene(EnemyVarietySetup.Scenes[i-1]);Validate(i);}
            SessionState.SetBool(Flag,true);EnemyVarietyChecks.RunIntegrated();
        }
        public static IEnumerator Gameplay(int first,int last)
        {
            for(int stage=first;stage<=last;stage++)
            {
                Time.timeScale=1;
                var load=EditorSceneManager.LoadSceneAsyncInPlayMode(EnemyVarietySetup.Scenes[stage-1],new LoadSceneParameters(LoadSceneMode.Single));while(!load.isDone)yield return null;
                for(int i=0;i<12;i++)yield return null;
                Validate(stage);var root=GameObject.Find("LivingDungeon12C4");var atmosphere=root.GetComponent<LivingDungeonAtmosphere>();
                float before=atmosphere.flickerLights[0].intensity;for(int i=0;i<25;i++)yield return null;
                Require(Mathf.Abs(atmosphere.flickerLights[0].intensity-before)>.00001f,"Actual flicker");
                for(int f=0;f<120&&!root.GetComponentsInChildren<ParticleSystem>().Any(p=>p.particleCount>0);f++)yield return null;
                Require(root.GetComponentsInChildren<ParticleSystem>().Any(p=>p.particleCount>0),"Live particles");
                var points=new System.Collections.Generic.List<Vector3>();
                foreach(Transform room in root.transform)
                {
                    var renderers=room.GetComponentsInChildren<MeshRenderer>();var center=renderers.Aggregate(Vector3.zero,(v,r)=>v+r.bounds.center)/renderers.Length;
                    points.Add(center);
                }
                for(int i=0;i<points.Count;i++){Capture(stage,i,points[i]);yield return null;}
                Debug.Log("HOLLOW_ENVIRONMENT_GATE_OK stage="+stage+" rooms="+points.Count);
            }
        }
        static void Capture(int stage,int room,Vector3 target)
        {
            if(ParryAnimationChecks.NoCapture)return;
            var obj=new GameObject("EnvironmentEvidence",typeof(Camera));var camera=obj.GetComponent<Camera>();camera.CopyFrom(Camera.main);camera.transform.position=target+new Vector3(-10,12,-10);camera.transform.rotation=Quaternion.Euler(40,45,0);camera.farClipPlane=140;
            var rt=new RenderTexture(1280,720,24);var texture=new Texture2D(1280,720,TextureFormat.RGB24,false);var old=RenderTexture.active;
            try{camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;texture.ReadPixels(new Rect(0,0,1280,720),0,0);texture.Apply();File.WriteAllBytes(Route(LivingDungeonSetup.Evidence)+"/stage"+stage+"-room"+room+".png",texture.EncodeToPNG());}
            finally{RenderTexture.active=old;camera.targetTexture=null;UnityEngine.Object.Destroy(rt);UnityEngine.Object.Destroy(texture);UnityEngine.Object.Destroy(obj);}
        }
    }
}

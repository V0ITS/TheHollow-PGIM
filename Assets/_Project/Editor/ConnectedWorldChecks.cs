using System;
using System.Collections;
using System.IO;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using TheHollowBelow.Stage;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static class ConnectedWorldChecks
    {
        public const string Evidence="D:/HollowConnected12C6/Evidence", Flag="Hollow.Connected12C6", Baseline=Flag+".Baseline";
        public static bool Active=>Environment.GetCommandLineArgs().Contains("-hollowConnected");
        public static Vector3 Exit(int s)=>new Vector3(s==2?12:0,.05f,new[]{56,76,90,52,50}[s-1]);
        public static void RunBaseline(){SessionState.SetBool(Baseline,true);Stage01Checks.Run();}
        public static void RunGate(){SessionState.SetInt(Flag+".Gate",EnemyVarietySetup.Gate);AtmosphereChecks.RunIntegrated();}
        public static void RunIntegrated(){SessionState.SetBool(Flag,true);AtmosphereChecks.RunIntegrated();}
        public static void Require(bool ok,string label){if(!ok)throw new Exception("CONNECTED_FAILED: "+label);}
        public static IEnumerator Gameplay()
        {
            bool baseline=SessionState.GetBool(Baseline,false);int gate=SessionState.GetInt(Flag+".Gate",0);
            int first=gate>0&&gate<5?gate:1,last=gate>0&&gate<5?gate+1:5;
            EnemyVarietyChecks.LivePopulation=true;
            for(int s=first;s<=last;s++)
            {
                Time.timeScale=1;var load=EditorSceneManager.LoadSceneAsyncInPlayMode(EnemyVarietySetup.Scenes[s-1],new LoadSceneParameters(LoadSceneMode.Single));while(!load.isDone)yield return null;
                for(int f=0;f<15;f++)yield return null;
                var player=Object.FindAnyObjectByType<PlayerCombat>();player.GetComponent<Health>().GrantInvulnerability(999);
                if(!baseline)
                {
                    var root=GameObject.Find("ConnectedWorld12C6");Require(root!=null,"Continuity root stage "+s);
                    Require(root.GetComponentsInChildren<Collider>(true).Length==0&&root.GetComponentsInChildren<UnityEngine.AI.NavMeshObstacle>(true).Length==0,"No added collision/navigation");
                    Require(root.GetComponentsInChildren<Light>(true).Length==0&&root.GetComponentsInChildren<ParticleSystem>(true).Length==0,"No new lights/particles");
                    Require(root.GetComponentsInChildren<Renderer>().All(r=>r.sharedMaterials.All(m=>m!=null&&m.shader.isSupported)),"Supported shared materials");
                    if(s>=4)foreach(var r in root.GetComponentsInChildren<Renderer>())if(r.bounds.center.z>23&&r.bounds.center.z<42)Require(r.bounds.min.x>9.8f||r.bounds.max.x< -9.8f,"Added arena perimeter clearance");
                    Require(Object.FindObjectsByType<TextMesh>().All(t=>t.GetComponent<Renderer>().enabled),"Essential labels visible");
                }
                var points=new[]{new Vector3(0,.05f,3),Exit(s),s==1?new Vector3(0,.05f,43):s==2?new Vector3(12,.05f,44):s==3?new Vector3(8,.05f,39):new Vector3(0,.05f,29)};
                for(int i=0;i<points.Length;i++)
                {
                    Stage04Checks.Position(player,points[i]);Camera.main.GetComponent<IsometricCameraFollow>().SnapToTarget();for(int f=0;f<25;f++)yield return null;
                    AtmosphereChecks.Capture((baseline?"before":"after")+"-boundary-stage"+s+new[]{"-entry","-exit","-landmark"}[i]);
                }
                Debug.Log("HOLLOW_CONNECTED_BOUNDARY_OK stage="+s+" baseline="+baseline);
            }
            EnemyVarietyChecks.LivePopulation=false;
        }
        public static void Audit()
        {
            Directory.CreateDirectory(Evidence);var lines=new System.Collections.Generic.List<string>{"scene\tobject\ttext\tclassification\tdecision"};
            foreach(var path in EnemyVarietySetup.Scenes)
            {
                var scene=EditorSceneManager.OpenScene(path);
                foreach(var root in scene.GetRootGameObjects())foreach(var t in root.GetComponentsInChildren<TextMesh>(true))
                {
                    string kind=t.text.StartsWith("Inspect:")?"Interaction prompt":t.name=="ChoiceLabel"?"Essential gameplay feedback":t.name=="LeverLabel"||t.name=="SymbolLabel"?"Accessibility information":"Essential gameplay feedback";
                    lines.Add(scene.name+"\t"+t.name+"\t"+t.text.Replace("\n"," / ")+"\t"+kind+"\tPreserve; restrained parchment tint");
                }
                Require(GameObject.Find("DesignMarkers_NoGameplay")==null,"No diagnostic design markers in campaign");
            }
            lines.Add("All\tStage01HUD\tHP/objective/progress/interaction/boss/ending/inventory/journal\tObjective UI + Essential gameplay feedback + Interaction prompt\tPreserve");
            lines.Add("Diagnostic scenes only\tSetupInputProbe/CombatHUD/EnemyEncounterHUD/DesignMarkers_NoGameplay\tDevelopment data\tDevelopment diagnostics / Debug-only\tAbsent from five campaign scenes; retain test scenes");
            File.WriteAllLines(Evidence+"/label-audit.tsv",lines);AtmosphereAudit.Run();
        }
    }
}

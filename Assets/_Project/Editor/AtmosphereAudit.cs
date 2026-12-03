using System.IO;
using System.Linq;
using System.Text;
using TheHollowBelow.Enemies;
using TheHollowBelow.Stage;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace TheHollowBelow.Editor
{
    public static class AtmosphereAudit
    {
        public static string Evidence=>ParryAnimationChecks.Active?ParryAnimationChecks.Evidence:System.Environment.GetCommandLineArgs().Contains("-hollowConnected")?ConnectedWorldChecks.Evidence:"D:/HollowAtmosphere12C5/Evidence";
        public static void Run()
        {
            var text=new StringBuilder("scene\tobject\ttype\tposition\tdetail\n");int total=0;
            foreach(var path in EnemyVarietySetup.Scenes)
            {
                var scene=EditorSceneManager.OpenScene(path);var root=GameObject.Find("LivingDungeon12C4");int props=0;
                foreach(Transform room in root.transform)foreach(Transform prop in room)
                    if(prop.GetComponent<ParticleSystem>()==null){props++;text.AppendLine(scene.name+"\t"+room.name+"/"+prop.name+"\tProp\t"+prop.position+"\t"+LivingDungeonSetup.BoundsOf(prop.gameObject)+" scale="+prop.localScale);}
                total+=props;
                foreach(var obj in scene.GetRootGameObjects())foreach(var t in obj.GetComponentsInChildren<Transform>(true))
                {
                    if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new System.Exception("Missing scripts");
                    foreach(var c in t.GetComponents<Component>())
                    {
                        if(c is Transform)continue;
                        string detail=c is Renderer r?string.Join(",",r.sharedMaterials.Select(m=>m==null?"NULL":m.name+":"+m.shader.name))+" bounds="+r.bounds:
                            c is Light l?"intensity="+l.intensity+" range="+l.range+" shadows="+l.shadows+" color="+l.color:
                            c is ParticleSystem ps?"max="+ps.main.maxParticles+" rate="+ps.emission.rateOverTime.constant+" unscaled="+ps.main.useUnscaledTime:
                            c is Collider col?"trigger="+col.isTrigger+" enabled="+col.enabled+" bounds="+col.bounds:
                            c is MonoBehaviour?EditorJsonUtility.ToJson(c):c is Camera camera?EditorJsonUtility.ToJson(camera):"";
                        text.AppendLine(scene.name+"\t"+t.name+"\t"+c.GetType().Name+"\t"+t.position+"\t"+detail);
                    }
                }
                var pop=Object.FindAnyObjectByType<DungeonPopulation>();foreach(var r in pop.residents)text.AppendLine(scene.name+"\t"+r.role+"\tResident\t"+r.position+"\tpatrol="+r.patrolOffset);
                text.AppendLine(scene.name+"\tSettings\tRender\t0\tambient="+RenderSettings.ambientLight+" fog="+RenderSettings.fog+" volumes="+Object.FindObjectsByType<Volume>().Length+" props="+props);
            }
            if(total!=197)throw new System.Exception("Unexpected prop count "+total);
            File.WriteAllText(Evidence+"/live-scene-preflight.tsv",text.ToString());Debug.Log("HOLLOW_ATMOSPHERE_PREFLIGHT_OK props="+total);EditorApplication.Exit(0);
        }
    }
}

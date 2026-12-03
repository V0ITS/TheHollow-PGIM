using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using TheHollowBelow.Enemies;
using TheHollowBelow.Stage;

namespace TheHollowBelow.Editor
{
    public static class LivingDungeonAudit
    {
        public const string Evidence="D:/HollowEnvironment12C4/Evidence";
        public static void ExportFinal()
        {
            var text=new StringBuilder("stage\troom\tprefab\tposition\tscale\tbounds\n");
            foreach(var path in EnemyVarietySetup.Scenes)
            {
                var scene=EditorSceneManager.OpenScene(path);var root=GameObject.Find("LivingDungeon12C4");
                foreach(Transform room in root.transform)foreach(Transform prop in room)
                {
                    if(prop.GetComponent<ParticleSystem>()!=null)continue;
                    text.AppendLine(scene.name+"\t"+room.name+"\t"+PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(prop)+"\t"+prop.position+"\t"+prop.localScale+"\t"+LivingDungeonSetup.BoundsOf(prop.gameObject));
                }
            }
            File.WriteAllText(Evidence+"/final-placements.tsv",text.ToString());Debug.Log("HOLLOW_ENVIRONMENT_EXPORT_OK");EditorApplication.Exit(0);
        }
        public static void Run()
        {
            Directory.CreateDirectory(Evidence);
            var text=new StringBuilder("scene\tobject\ttype\tposition\tdetail\n");
            foreach(var path in EnemyVarietySetup.Scenes)
            {
                var scene=EditorSceneManager.OpenScene(path);
                foreach(var root in scene.GetRootGameObjects())foreach(var t in root.GetComponentsInChildren<Transform>(true))
                {
                    if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new System.Exception("Missing script "+t.name);
                    foreach(var c in t.GetComponents<Component>())
                    {
                        if(c is Transform)continue;
                        string detail=c is Renderer r?string.Join(",",r.sharedMaterials.Select(m=>m==null?"NULL":m.name+":"+m.shader.name))+" bounds="+r.bounds:
                            c is Light l?"intensity="+l.intensity+" range="+l.range+" shadows="+l.shadows:
                            c is Collider col?"trigger="+col.isTrigger+" enabled="+col.enabled+" bounds="+col.bounds:
                            c is MonoBehaviour?EditorJsonUtility.ToJson(c):"";
                        text.AppendLine(scene.name+"\t"+t.name+"\t"+c.GetType().Name+"\t"+t.position+"\t"+detail);
                    }
                }
                var pop=Object.FindAnyObjectByType<DungeonPopulation>();
                foreach(var r in pop.residents)text.AppendLine(scene.name+"\t"+r.role+"\tResident\t"+r.position+"\tpatrol="+r.patrolOffset);
            }
            File.WriteAllText(Evidence+"/live-scene-audit.tsv",text.ToString());
            Debug.Log("HOLLOW_ENVIRONMENT_PREFLIGHT_OK");EditorApplication.Exit(0);
        }
    }
}

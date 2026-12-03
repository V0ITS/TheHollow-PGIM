using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using TheHollowBelow.Enemies;
using TheHollowBelow.Stage;
using TheHollowBelow.Memory;
using TheHollowBelow.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    public static class ArchiveWorldAudit
    {
        public static void Run()
        {
            var lines=new List<string>{"scene\ttype\tname\tposition\tdetail"};
            foreach(var path in new[]{FirstConnectionSetup.Bootstrap,FirstConnectionWorld.SecondPath,StageTravel.Stage03Path})
            {
                var scene=EditorSceneManager.OpenScene(path);
                var roots=scene.GetRootGameObjects();
                var all=roots.SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).ToArray();
                var colliders=roots.SelectMany(r=>r.GetComponentsInChildren<BoxCollider>(true)).Where(c=>!c.isTrigger&&c.enabled&&c.GetComponentInParent<Health>()==null).ToArray();
                Bounds bounds=new Bounds();bool first=true;
                foreach(var c in colliders)
                {
                    var b=new Bounds(c.transform.TransformPoint(c.center),Vector3.Scale(c.size,c.transform.lossyScale));
                    if(first){bounds=b;first=false;}else bounds.Encapsulate(b);
                }
                lines.Add(path+"\tbounds\tgeometry\t"+bounds.center+"\t"+bounds.size);
                foreach(var t in all)
                    if(t.GetComponent<Checkpoint>()!=null||t.GetComponent<EnemyBrain>()!=null||t.GetComponent<StageGate>()!=null||t.GetComponent<Stage03Symbol>()!=null||t.GetComponent<MemoryEchoPickup>()!=null||t.name.Contains("Exit")||t.name.Contains("Entrance")||t.name.StartsWith("StoneWall")&&Mathf.Abs(t.position.z-(path==FirstConnectionWorld.SecondPath?166:-2))<.2f)
                        lines.Add(path+"\tobject\t"+t.name+"\t"+t.position+"\t"+string.Join(",",t.GetComponents<Component>().Select(c=>c==null?"MISSING":c.GetType().Name)));
                foreach(var pop in roots.SelectMany(r=>r.GetComponentsInChildren<DungeonPopulation>(true)))
                    foreach(var resident in pop.residents)lines.Add(path+"\tresident\t"+resident.role+"\t"+resident.position+"\tpatrol="+resident.patrolOffset+" prefab="+AssetDatabase.GetAssetPath(resident.prefab));
                if(path==StageTravel.Stage03Path)
                {
                    var stage=roots.SelectMany(r=>r.GetComponentsInChildren<Stage03Progress>(true)).Single();
                    stage.Puzzle.Validate();
                    if(stage.Puzzle.Step(0)!=ArchiveSymbol.Shield||stage.Puzzle.Step(1)!=ArchiveSymbol.Eye||stage.Puzzle.Step(2)!=ArchiveSymbol.Flame)throw new Exception("Unexpected production symbol sequence");
                    if(roots.SelectMany(r=>r.GetComponentsInChildren<EnemyBrain>(true)).Count()!=3)throw new Exception("Unexpected authored archive population");
                }
                if(all.Any(t=>t.GetComponents<Component>().Any(c=>c==null)))throw new Exception("Missing production script");
            }
            File.WriteAllLines("Docs/Evidence/Phase14C/live-scene-audit.tsv",lines);
            Debug.Log("HOLLOW_14C_C1_SCENE_AUDIT_OK");
        }
    }
}

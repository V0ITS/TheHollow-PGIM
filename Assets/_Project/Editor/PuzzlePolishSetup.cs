using System;
using System.IO;
using System.Linq;
using TheHollowBelow.Memory;
using TheHollowBelow.Stage;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    // Explicit additive migration; the original generators continue preserving customized scenes.
    public static class PuzzlePolishSetup
    {
        public const string BellsLore = "Water still entering the basin defeated every attempt to drain it. Only an empty basin let the hoist lift the gate safely. The bell marks identify the controls, not their order. A wrong pull releases every latch; begin again without penalty.";
        [MenuItem("Tools/The Hollow Below/Apply Puzzle and World Clues")]
        public static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Edit Mode required.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string[] paths = { Stage01Generator.ScenePath, StageTravel.Stage02Path, StageTravel.Stage03Path, StageTravel.Stage04Path, StageTravel.Stage05Path };
            var guids = paths.Select(AssetDatabase.AssetPathToGUID).ToArray();
            var setup = EditorSceneManager.GetSceneManagerSetup();
            try
            {
                for (int i=0;i<paths.Length;i++)
                {
                    var scene=EditorSceneManager.OpenScene(paths[i]);
                    var existing=scene.GetRootGameObjects().FirstOrDefault(o=>o.name=="Phase12PuzzleClues");
                    if (existing!=null)
                    {
                        // Move only the known v1 note/label away from the key's full interaction circle.
                        var note=existing.transform.Find("Keeper's inventory");
                        if(i==0 && note!=null && note.position==new Vector3(24,0,42))
                        {
                            note.position=new Vector3(24,0,36);
                            foreach(var child in existing.GetComponentsInChildren<Transform>())
                                if(child.position==new Vector3(24,1.6f,42) || child.position==new Vector3(24,.04f,42)) child.position+=Vector3.back*6;
                            EditorSceneManager.SaveScene(scene);
                        }
                        continue;
                    }
                    var stage=UnityEngine.Object.FindObjectsByType<MonoBehaviour>().Single(s=>s is IStageStatus);
                    var root=new GameObject("Phase12PuzzleClues").transform;
                    if(i==0)
                    {
                        Clue(root,stage,"Keeper's inventory",new Vector3(24,0,36),"Supplies were counted here. The keeper hung the lock's twin beside the split-ring mark; it was never a soldier's trophy.");
                        Label(root,"Split ring - supplies",new Vector3(16,.12f,36));
                        Label(root,"Split ring",new Vector3(28,.12f,43.5f));
                        Label(root,"Split-ring lock",new Vector3(0,2,46));
                    }
                    else if(i==1)
                    {
                        Clue(root,stage,"Sluice diagram",new Vector3(16,0,54),"",true);
                        Clue(root,stage,"Pressure warning",new Vector3(4,0,46),"The hoist cannot bear a flooded basin. The drain cannot empty a basin while the inlet feeds it. Safety releases every latch on a bad pull.");
                        Label(root,"I - DRAIN",new Vector3(8,2.3f,60));
                        Label(root,"II - INLET",new Vector3(12,2.3f,60));
                        Label(root,"III - HOIST",new Vector3(16,2.3f,60));
                        // Flush inlaid conduits communicate one mechanism without adding collision or rebaking navigation.
                        foreach(float x in new[]{8f,12f,16f}) Mark(root,"Sluice conduit",new Vector3(x,.045f,63),new Vector3(.07f,.015f,5));
                    }
                    else if(i==2)
                    {
                        Clue(root,stage,"Archive index",new Vector3(8,0,72),"",true);
                        Clue(root,stage,"Archivist's note",new Vector3(4,0,26),"The fragments were scattered after the records fell. Shelf position and discovery order are not chronology. Compare the three witnesses in the Memory Journal.");
                        Label(root,"Records - witnesses, not directions",new Vector3(0,2,30));
                    }
                    else
                    {
                        var reading=root.gameObject.AddComponent<SealInterpretation>(); Set(reading,"stage",stage);
                        float z=i==3?15:10;
                        var inscription=new GameObject("OptionalInscription",typeof(SealReadingInteractable)); inscription.transform.SetParent(root); inscription.transform.position=new Vector3(0,0,z-3);
                        Set(inscription.GetComponent<SealReadingInteractable>(),"reading",reading); Bool(inscription.GetComponent<SealReadingInteractable>(),"inspect",true);
                        Label(root,"Optional oath reading",new Vector3(0,1.8f,z-3));
                        for(int s=0;s<3;s++)
                        {
                            var obj=new GameObject("Reading"+(ArchiveSymbol)s,typeof(SealReadingInteractable)); obj.transform.SetParent(root); obj.transform.position=new Vector3(-3+s*3,0,z);
                            Set(obj.GetComponent<SealReadingInteractable>(),"reading",reading);
                            var data=new SerializedObject(obj.GetComponent<SealReadingInteractable>()); data.FindProperty("symbol").enumValueIndex=s; data.ApplyModifiedPropertiesWithoutUndo();
                            Label(root,new[]{"Shield - protection","Eye - record","Flame - watch"}[s],obj.transform.position+Vector3.up*1.5f);
                            Mark(root,"Inlaid"+(ArchiveSymbol)s,obj.transform.position+Vector3.up*.045f,new Vector3(.8f,.015f,.8f));
                        }
                        var glow=Mark(root,"RestoredInscription",new Vector3(0,.05f,z+1),new Vector3(2,.02f,.2f)); Set(reading,"restoredVisual",glow); glow.SetActive(false);
                        Clue(root,stage,"Local role key",new Vector3(3,0,z-3),"Shield means protection of the world; Eye preserves the record of names; Flame is the keeper's watch. These roles can be read here even without old memories.");
                    }
                    var interaction=((IStageStatus)stage).Player.GetComponent<StageInteraction>();
                    var serialized=new SerializedObject(interaction); var targets=serialized.FindProperty("targets");
                    foreach(var target in root.GetComponentsInChildren<StageInteractable>(true))
                    { int index=targets.arraySize; targets.InsertArrayElementAtIndex(index); targets.GetArrayElementAtIndex(index).objectReferenceValue=target; }
                    serialized.ApplyModifiedPropertiesWithoutUndo(); PrefabUtility.RecordPrefabInstancePropertyModifications(interaction);
                    EditorSceneManager.SaveScene(scene);
                }
                var bells=AssetDatabase.LoadAssetAtPath<MemoryEchoDefinition>(Stage02Generator.CluePath);
                var echo=new SerializedObject(bells); var lore=echo.FindProperty("lore");
                if(lore.stringValue.Contains("We pulled the marked levers in that order:")) { lore.stringValue=BellsLore; echo.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(bells); }
                AssetDatabase.SaveAssets();
                for(int i=0;i<paths.Length;i++) if(guids[i]!=AssetDatabase.AssetPathToGUID(paths[i])) throw new InvalidOperationException("Scene GUID changed: "+paths[i]);
                Debug.Log("HOLLOW_PUZZLE_POLISH_SETUP_OK: additive clues in five scenes; scene GUIDs retained.");
            }
            finally
            {
                if (setup.Any(s=>s.isLoaded) && setup.Any(s=>s.isActive)) EditorSceneManager.RestoreSceneManagerSetup(setup);
                else EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            }
        }
        private static void Clue(Transform root,MonoBehaviour stage,string title,Vector3 position,string text,bool hint=false)
        {
            var obj=new GameObject(title,typeof(StageClue)); obj.transform.SetParent(root); obj.transform.position=position;
            var clue=obj.GetComponent<StageClue>(); Set(clue,"stage",stage);
            var data=new SerializedObject(clue); data.FindProperty("title").stringValue=title; data.FindProperty("text").stringValue=text; data.FindProperty("contextualHint").boolValue=hint; data.ApplyModifiedPropertiesWithoutUndo();
            Label(root,"Inspect: "+title,position+Vector3.up*1.6f);
            Mark(root,"Inlaid clue marker",position+Vector3.up*.04f,new Vector3(.7f,.015f,.7f));
        }
        private static void Label(Transform root,string text,Vector3 position)
        {
            var obj=new GameObject("ClueLabel",typeof(TextMesh)); obj.transform.SetParent(root); obj.transform.position=position; obj.transform.rotation=Camera.main.transform.rotation;
            var label=obj.GetComponent<TextMesh>(); label.text=text; label.characterSize=.085f; label.fontSize=40; label.anchor=TextAnchor.MiddleCenter;
        }
        private static GameObject Mark(Transform root,string name,Vector3 position,Vector3 size)
        {
            var obj=GameObject.CreatePrimitive(PrimitiveType.Cube); obj.name=name; obj.transform.SetParent(root); obj.transform.position=position; obj.transform.localScale=size;
            UnityEngine.Object.DestroyImmediate(obj.GetComponent<Collider>());
            obj.GetComponent<Renderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>(DungeonPrototypeGenerator.MaterialRoot+"/MagicalBlue.mat"); return obj;
        }
        private static void Set(UnityEngine.Object obj,string field,UnityEngine.Object value)
        { var data=new SerializedObject(obj); data.FindProperty(field).objectReferenceValue=value; data.ApplyModifiedPropertiesWithoutUndo(); }
        private static void Bool(UnityEngine.Object obj,string field,bool value)
        { var data=new SerializedObject(obj); data.FindProperty(field).boolValue=value; data.ApplyModifiedPropertiesWithoutUndo(); }
    }
}

using System;
using System.IO;
using TheHollowBelow.Memory;
using TheHollowBelow.Stage;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    public static class MemoryStageSetup
    {
        public const string EchoPath = "Assets/_Project/ScriptableObjects/Memories/GuardianLastStand.asset";
        [MenuItem("Tools/The Hollow Below/Configure Stage 1 Memory")]
        public static void Generate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Edit Mode required.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene(Stage01Generator.ScenePath);
            if (ConfigureScene()) EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets(); Debug.Log("HOLLOW_MEMORY_CONFIGURED: additive optional guardian memory.");
        }
        public static bool ConfigureScene()
        {
            var definition = AssetDatabase.LoadAssetAtPath<MemoryEchoDefinition>(EchoPath);
            if (definition == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(EchoPath)); AssetDatabase.Refresh();
                definition = ScriptableObject.CreateInstance<MemoryEchoDefinition>();
                var data = new SerializedObject(definition);
                data.FindProperty("stableId").stringValue = "echo.guardian-last-stand";
                data.FindProperty("displayName").stringValue = "The Guardian's Last Stand";
                data.FindProperty("description").stringValue = "An ancient guardian's final lesson: meet the blow, then answer it.";
                data.FindProperty("lore").stringValue = "We sealed The Unremembered beneath these stones so the world could keep its names. I can no longer recall my own. Yet my hands remember: turn aside the strike, gather what remains, and answer. If someone beyond this binding hears us, let them learn why we stayed.";
                data.FindProperty("source").stringValue = "An unnamed ancient guardian";
                data.FindProperty("category").enumValueIndex = (int)EchoCategory.Ability;
                data.FindProperty("abilityUnlockId").stringValue = EchoEnergy.CounterAbility;
                data.FindProperty("narrativeFlag").stringValue = "memory.guardian-oath";
                data.ApplyModifiedPropertiesWithoutUndo(); AssetDatabase.CreateAsset(definition, EchoPath);
            }
            var stage = UnityEngine.Object.FindAnyObjectByType<Stage01Progress>();
            if (stage == null) throw new InvalidOperationException("Stage01Progress required.");
            bool changed = false;
            var memory = stage.Player.GetComponent<PlayerMemory>();
            if (memory == null) { memory = stage.Player.gameObject.AddComponent<PlayerMemory>(); Assign(memory, "stage", stage); changed = true; }
            if (stage.Player.GetComponent<EchoEnergy>() == null)
            { Assign(stage.Player.gameObject.AddComponent<EchoEnergy>(), "stage", stage); changed = true; }
            MemoryEchoPickup pickup = null;
            foreach (var existing in UnityEngine.Object.FindObjectsByType<MemoryEchoPickup>(FindObjectsInactive.Include))
                if (existing.Definition == definition) pickup = existing;
            if (pickup == null)
            {
                var root = new GameObject("OptionalGuardianMemory", typeof(MemoryEchoPickup)); root.transform.position = new Vector3(4, 0, 5);
                pickup = root.GetComponent<MemoryEchoPickup>(); Assign(pickup, "definition", definition); Assign(pickup, "recipient", memory);
                var visual = GameObject.CreatePrimitive(PrimitiveType.Sphere); visual.name = "EchoVisual"; visual.transform.SetParent(root.transform, false);
                visual.transform.localPosition = Vector3.up; visual.transform.localScale = Vector3.one * .55f;
                UnityEngine.Object.DestroyImmediate(visual.GetComponent<Collider>());
                var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Dungeon/MagicalBlue.mat");
                if (material != null) visual.GetComponent<Renderer>().sharedMaterial = material;
                Assign(pickup, "visual", visual); changed = true;
            }
            var interaction = new SerializedObject(stage.Player.GetComponent<StageInteraction>());
            var targets = interaction.FindProperty("targets"); bool found = false;
            for (int i = 0; i < targets.arraySize; i++) if (targets.GetArrayElementAtIndex(i).objectReferenceValue == pickup) found = true;
            if (!found)
            {
                int index = targets.arraySize++; targets.GetArrayElementAtIndex(index).objectReferenceValue = pickup;
                interaction.ApplyModifiedPropertiesWithoutUndo(); PrefabUtility.RecordPrefabInstancePropertyModifications(interaction.targetObject); changed = true;
            }
            return changed;
        }
        private static void Assign(UnityEngine.Object obj, string field, UnityEngine.Object value)
        {
            var data = new SerializedObject(obj); data.FindProperty(field).objectReferenceValue = value;
            data.ApplyModifiedPropertiesWithoutUndo(); PrefabUtility.RecordPrefabInstancePropertyModifications(obj);
        }
    }
}

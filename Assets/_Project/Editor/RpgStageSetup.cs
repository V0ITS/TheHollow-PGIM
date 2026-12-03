using System;
using System.IO;
using TheHollowBelow.Enemies;
using TheHollowBelow.RPG;
using TheHollowBelow.Stage;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    public static class RpgStageSetup
    {
        public const string ItemsPath = "Assets/_Project/ScriptableObjects/Items";
        [MenuItem("Tools/The Hollow Below/Configure Stage 1 RPG")]
        public static void Generate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Edit Mode required.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene(Stage01Generator.ScenePath);
            if (ConfigureScene()) { EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets(); }
            Debug.Log("HOLLOW_RPG_CONFIGURED: additive Stage 1 configuration; existing components/assets retained.");
        }
        public static bool ConfigureScene()
        {
            Directory.CreateDirectory(ItemsPath); AssetDatabase.Refresh();
            var rusty = Item("RustySword", "weapon.rusty-sword", "Rusty Sword", "Ethan's worn starting sword. Attack bonus +0.", ItemKind.Weapon, 1, 0, 0);
            Item("IronSword", "weapon.iron-sword", "Iron Sword", "A reliable iron blade. Attack bonus +2.", ItemKind.Weapon, 1, 2, 0);
            Item("GuardianBlade", "weapon.guardian-blade", "Guardian Blade", "A guardian's heavy blade. Attack bonus +4.", ItemKind.Weapon, 1, 4, 0);
            var potion = Item("HealingPotion", "consumable.healing-potion", "Healing Potion", "Restores up to 30 HP. Close inventory, then Q/Triangle.", ItemKind.Consumable, 9, 0, 30);
            var stage = UnityEngine.Object.FindAnyObjectByType<Stage01Progress>();
            if (stage == null) throw new InvalidOperationException("Stage01Progress required.");
            bool changed = false;
            var rpg = stage.Player.GetComponent<PlayerRpg>();
            if (rpg == null)
            {
                rpg = stage.Player.gameObject.AddComponent<PlayerRpg>(); Assign(rpg, "startingWeapon", rusty); Assign(rpg, "potion", potion); changed = true;
            }
            if (stage.GetComponent<Stage01RpgSession>() == null)
            { Assign(stage.gameObject.AddComponent<Stage01RpgSession>(), "player", rpg); changed = true; }
            foreach (var enemy in UnityEngine.Object.FindObjectsByType<EnemyBrain>())
            {
                if (enemy.GetComponent<EnemyExperienceReward>() != null) continue;
                Assign(enemy.gameObject.AddComponent<EnemyExperienceReward>(), "recipient", rpg); changed = true;
            }
            return changed;
        }
        private static ItemDefinition Item(string name, string id, string title, string description, ItemKind kind, int stack, int attack, int heal)
        {
            string path = ItemsPath + "/" + name + ".asset";
            var item = AssetDatabase.LoadAssetAtPath<ItemDefinition>(path); if (item != null) return item;
            item = ScriptableObject.CreateInstance<ItemDefinition>(); var serialized = new SerializedObject(item);
            serialized.FindProperty("stableId").stringValue = id; serialized.FindProperty("displayName").stringValue = title;
            serialized.FindProperty("description").stringValue = description; serialized.FindProperty("kind").enumValueIndex = (int)kind;
            serialized.FindProperty("maxStack").intValue = stack; serialized.FindProperty("attackBonus").intValue = attack; serialized.FindProperty("healing").intValue = heal;
            serialized.ApplyModifiedPropertiesWithoutUndo(); AssetDatabase.CreateAsset(item, path); return item;
        }
        private static void Assign(UnityEngine.Object obj, string field, UnityEngine.Object value)
        {
            var serialized = new SerializedObject(obj); serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo(); PrefabUtility.RecordPrefabInstancePropertyModifications(obj);
        }
    }
}

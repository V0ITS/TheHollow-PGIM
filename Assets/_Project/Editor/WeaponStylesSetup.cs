using System;
using System.IO;
using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using UnityEditor;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    public static class WeaponStylesSetup
    {
        public const string Root="Assets/_Project/ScriptableObjects/WeaponStyles";
        public static void Run()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Edit Mode required");
            Directory.CreateDirectory(Root);AssetDatabase.Refresh();
            var sword=Style("Sword",WeaponStyle.Sword,"Wide Slash",Strike(1,0,0,.25f,.5f,2.3f,85),Strike(1.8f,0,0,.25f,4,3,160),Vector3.one);
            var great=Style("Greatsword",WeaponStyle.Greatsword,"Charged Cleave",Strike(2.2f,.4f,.1f,.55f,1.15f,2.9f,105),Strike(3.4f,.75f,.12f,.8f,4,3.2f,135),new Vector3(1.7f,1.4f,1.4f));
            var axe=Style("BattleAxe",WeaponStyle.BattleAxe,"Spinning Strike",Strike(1.45f,.18f,.1f,.42f,.8f,2,110),Strike(2.2f,.35f,.18f,.6f,4,2.2f,360),new Vector3(.65f,1.5f,1.1f));
            foreach(string name in new[]{"RustySword","IronSword","GuardianBlade"})
            {
                var item=AssetDatabase.LoadAssetAtPath<ItemDefinition>(RpgStageSetup.ItemsPath+"/"+name+".asset");
                var data=new SerializedObject(item);if(data.FindProperty("weaponStyle").objectReferenceValue==null)
                {data.FindProperty("weaponStyle").objectReferenceValue=sword;data.ApplyModifiedPropertiesWithoutUndo();}
            }
            Item("Greatsword","weapon.demo-greatsword",great);Item("BattleAxe","weapon.demo-battle-axe",axe);
            var player=PrefabUtility.LoadPrefabContents(EthanVisualSetup.PrefabPath);
            try
            {
                if(player.GetComponent<WeaponStyleVisual>()==null)
                {
                    var q=player.GetComponent<QuaterniusPresentation>();
                    foreach(var anchor in new[]{player.transform.Find("VisualRoot/Body/RightArm/WeaponAnchor"),q.sword})
                    {
                        var head=GameObject.CreatePrimitive(PrimitiveType.Cube);head.name="AxeHead";head.transform.SetParent(anchor,false);
                        head.transform.localPosition=new Vector3(.16f,0,.9f);head.transform.localScale=new Vector3(.48f,.09f,.32f);
                        UnityEngine.Object.DestroyImmediate(head.GetComponent<Collider>());head.GetComponent<Renderer>().sharedMaterial=anchor.Find("Blade").GetComponent<Renderer>().sharedMaterial;head.SetActive(false);
                    }
                    player.AddComponent<WeaponStyleVisual>();PrefabUtility.SaveAsPrefabAsset(player,EthanVisualSetup.PrefabPath);
                }
            }
            finally{PrefabUtility.UnloadPrefabContents(player);}
            AssetDatabase.SaveAssets();
        }
        private static WeaponStrike Strike(float m,float w,float a,float r,float cd,float range,float arc)=>new WeaponStrike{multiplier=m,windup=w,active=a,recovery=r,cooldown=cd,range=range,arc=arc};
        private static WeaponStyleDefinition Style(string name,WeaponStyle kind,string heavy,WeaponStrike basic,WeaponStrike special,Vector3 scale)
        {
            string path=Root+"/"+name+".asset";var style=AssetDatabase.LoadAssetAtPath<WeaponStyleDefinition>(path);if(style!=null)return style;
            style=ScriptableObject.CreateInstance<WeaponStyleDefinition>();style.presentation=kind;style.heavyName=heavy;style.basic=basic;style.heavy=special;style.bladeScale=scale;AssetDatabase.CreateAsset(style,path);return style;
        }
        private static void Item(string name,string id,WeaponStyleDefinition style)
        {
            string path=RpgStageSetup.ItemsPath+"/"+name+".asset";if(AssetDatabase.LoadAssetAtPath<ItemDefinition>(path)!=null)return;
            var item=ScriptableObject.CreateInstance<ItemDefinition>();var data=new SerializedObject(item);
            data.FindProperty("stableId").stringValue=id;data.FindProperty("displayName").stringValue=name=="BattleAxe"?"Battle Axe":"Greatsword";
            data.FindProperty("description").stringValue="Demo weapon, ATK bonus +0. "+style.heavyName+". Placeholder visual; use existing attack controls.";
            data.FindProperty("weaponStyle").objectReferenceValue=style;data.ApplyModifiedPropertiesWithoutUndo();AssetDatabase.CreateAsset(item,path);
        }
        [MenuItem("Tools/The Hollow Below/Weapon Styles/Grant Demo Weapons (Play Mode)")]
        public static void Grant()
        {
            if(!Application.isPlaying)throw new InvalidOperationException("Enter a playable stage in Play Mode first");
            var rpg=UnityEngine.Object.FindAnyObjectByType<PlayerRpg>();
            foreach(string name in new[]{"Greatsword","BattleAxe"})
            {
                var item=AssetDatabase.LoadAssetAtPath<ItemDefinition>(RpgStageSetup.ItemsPath+"/"+name+".asset");
                if(rpg.Inventory.Count(item.Id)==0 && !rpg.Inventory.TryAdd(item,1))Debug.LogWarning("Inventory full: "+name);
            }
        }
    }
}

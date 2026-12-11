using System;
using TheHollowBelow.Combat;
using UnityEditor;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    public static class ComboCombatSetup
    {
        public static void RunSword() => Configure("Sword",new[]{
            Step("Forward Slash",1,.1f,.06f,.2f,.3f,2.3f,85,.06f,.22f,.10f,ComboAnimation.ForwardSlash),
            Step("Reverse Slash",1,.12f,.06f,.32f,.55f,2.3f,85,.22f,.22f,.10f,ComboAnimation.ReverseSlash),
            Step("Finisher",1.4f,.20f,.08f,.47f,.80f,2.3f,100,0,0,.12f,ComboAnimation.SwordFinisher,true)});
        public static void Run()
        {
            RunSword();
            Configure("Greatsword",new[]{
                Step("Heavy Slash",2.2f,.4f,.1f,.55f,1.15f,2.9f,105,.65f,.30f,.18f,ComboAnimation.HeavySlash),
                Step("Cross Slash",2.2f,.4f,.1f,.55f,1.15f,2.9f,105,.65f,.30f,.18f,ComboAnimation.CrossSlash),
                Step("Overhead Slam",2.8f,.55f,.12f,.78f,1.50f,2.9f,105,0,0,.20f,ComboAnimation.OverheadSlam,true)});
            Configure("BattleAxe",new[]{
                Step("Diagonal Chop",1.45f,.18f,.1f,.42f,.8f,2,110,.38f,.25f,.13f,ComboAnimation.DiagonalChop),
                Step("Reverse Chop",1.45f,.18f,.1f,.42f,.8f,2,110,.38f,.25f,.13f,ComboAnimation.ReverseChop),
                Step("Sweeping Finisher",1.8f,.28f,.12f,.60f,1.05f,2,140,0,0,.15f,ComboAnimation.SweepingFinisher,true)});
        }
        private static WeaponComboStep Step(string name,float damage,float startup,float active,float recovery,float cooldown,float range,float arc,float buffer,float window,float blend,ComboAnimation animation,bool finisher=false)
            => new WeaponComboStep{name=name,strike=new WeaponStrike{multiplier=damage,windup=startup,active=active,recovery=recovery,cooldown=cooldown,range=range,arc=arc},bufferOpen=buffer,followupWindow=window,blendDuration=blend,animation=animation,finisher=finisher};
        private static void Configure(string name,WeaponComboStep[] steps)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Edit Mode required");
            var style=AssetDatabase.LoadAssetAtPath<WeaponStyleDefinition>(WeaponStylesSetup.Root+"/"+name+".asset");
            if(style==null)throw new InvalidOperationException("Missing baseline weapon style "+name);
            if(style.combo!=null && style.combo.Length>0)return; // Preserve authored data, including unknown edits.
            style.combo=steps;EditorUtility.SetDirty(style);AssetDatabase.SaveAssets();
        }
    }
}

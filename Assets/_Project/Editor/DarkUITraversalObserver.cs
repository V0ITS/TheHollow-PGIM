using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using TheHollowBelow.UI;
using TheHollowBelow.World;
using TheHollowBelow.Combat;
using TheHollowBelow.RPG;
using TheHollowBelow.Memory;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    // Additional UI assertions during the existing continuous route; original gameplay assertions untouched.
    public static class DarkUITraversalObserver
    {
        private static readonly List<string> entries=new List<string>();private static Stage01HUD original;private static int samples;private static string region;
        public static void Reset()
        {
            entries.Clear();original=null;samples=0;region=null;
        }
        public static void Sample()
        {
            var world=UnityEngine.Object.FindAnyObjectByType<ThreeRegionWorld>();if(world==null||!world.Ready||world.Session.Current==null)return;
            var hud=world.hud;if(original==null)original=hud;
            var hp=world.player.GetComponent<Health>();var rpg=world.player.GetComponent<PlayerRpg>();var energy=world.player.GetComponent<EchoEnergy>();
            if(hud!=original||UnityEngine.Object.FindObjectsByType<Stage01HUD>().Length!=1||UnityEngine.Object.FindObjectsByType<AudioListener>().Length!=1||UnityEngine.Object.FindObjectsByType<Camera>().Length!=1||UnityEngine.Object.FindObjectsByType<UnityEngine.InputSystem.PlayerInput>().Length!=1||UnityEngine.Object.FindObjectsByType<MonoBehaviour>().Any(c=>c.GetType().Name=="EventSystem"))throw new Exception("UI15A traversal ownership changed");
            if(hud.HealthText!=hp.CurrentHP+" / "+hp.MaxHP||hud.EnergyText!=energy.Current+" / "+energy.Maximum||hud.PotionText!=rpg.PotionQuantity.ToString()||hud.WeaponText!=rpg.EquippedWeapon.DisplayName||hud.ObjectiveText!=world.Session.Current.Status.ObjectiveText)throw new Exception("UI15A traversal state mismatch");
            if(hud.ExperienceText!=(rpg.AtMaxLevel?"MAX LEVEL":rpg.Experience+" / "+rpg.NextThreshold+" EXP"))throw new Exception("UI15A traversal EXP mismatch");
            for(int i=0;i<rpg.Inventory.Capacity;i++)if(hud.InventorySlotText(i)!=(rpg.Inventory[i].Item==null?"Empty":rpg.Inventory[i].Item.DisplayName+" x"+rpg.Inventory[i].Quantity))throw new Exception("UI15A traversal inventory mismatch");
            samples++;if(region!=world.Session.Current.Id){region=world.Session.Current.Id;entries.Add(region);}
        }
        public static void Complete(string evidence)
        {
            File.WriteAllText(evidence+"/traversal-ui-observations.txt","Actual per-frame runner observer, original HUD identity retained. Samples="+samples+"\n"+string.Join(" -> ",entries));
            if(samples<1000||entries.Count<5||entries.Distinct().Count()!=3)throw new Exception("UI15A traversal observer incomplete");
            Debug.Log("HOLLOW_UI15A_TRAVERSAL_OK: continuous authoritative UI values and unique owners, samples="+samples);
        }
    }
}

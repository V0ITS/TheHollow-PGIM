using System;
using System.Collections;
using System.IO;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using TheHollowBelow.Stage;
using TheHollowBelow.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.LowLevel;

namespace TheHollowBelow.Editor
{
    public static class RpgChecks
    {
        public static void Run()
        {
            var files = Directory.GetFiles("Assets/_Project/Scenes", "*").Concat(Directory.GetFiles(RpgStageSetup.ItemsPath, "*")).ToArray();
            var bytes = files.Select(File.ReadAllBytes).ToArray(); RpgStageSetup.Generate();
            for (int i = 0; i < files.Length; i++) Require(bytes[i].SequenceEqual(File.ReadAllBytes(files[i])), "Setup rerun modified " + files[i]);
            SessionState.SetBool("Hollow.RpgChecks.Run", true); Stage01Checks.Run();
        }
        private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException("RPG_FAILED: " + message); }
        private static void Button(ButtonControl control, bool down)
        {
            using (StateEvent.From(control.device, out var evt)) { control.WriteValueIntoEvent(down ? 1f : 0f, evt); InputSystem.QueueEvent(evt); } InputSystem.Update();
        }
        private static ItemDefinition Item(string name) => AssetDatabase.LoadAssetAtPath<ItemDefinition>(RpgStageSetup.ItemsPath + "/" + name + ".asset");
        public static IEnumerator Gameplay(Keyboard keyboard, Mouse mouse, DualShockGamepad pad)
        {
            var stage = UnityEngine.Object.FindAnyObjectByType<Stage01Progress>(); var player = stage.Player;
            var rpg = player.GetComponent<PlayerRpg>(); var stats = player.GetComponent<PlayerStats>(); var hp = stats.Health;
            var hud = UnityEngine.Object.FindAnyObjectByType<Stage01HUD>();
            var rusty = Item("RustySword"); var iron = Item("IronSword"); var guardian = Item("GuardianBlade"); var potion = Item("HealingPotion");
            var inventory = new Inventory(3);
            Require(!inventory.TryAdd(potion, 0) && !inventory.TryAdd(potion, -1) && !inventory.TryAdd(null, 1), "Invalid additions");
            Require(inventory.TryAdd(potion, 12) && inventory[0].Quantity == 9 && inventory[1].Quantity == 3, "Stack splitting");
            Require(!inventory.TryAdd(potion, int.MaxValue) && inventory.Count(potion.Id) == 12, "Atomic capacity/overflow");
            Require(inventory.TryAdd(iron, 1) && !inventory.TryAdd(guardian, 1), "Non-stack equipment/capacity");
            Require(!inventory.TryRemove(0, 10) && !inventory.TryRemove(-1, 1) && !inventory.TryRemove(0, -1), "Invalid removal");
            Require(inventory.TryRemove(0, 9) && inventory[0].Item == null && inventory.TryAdd(potion, 6) && inventory[1].Quantity == 9, "Remove and fill existing stack first");
            var conflict = UnityEngine.Object.Instantiate(potion); Require(!inventory.TryAdd(conflict, 1), "Duplicate ID definition"); UnityEngine.Object.Destroy(conflict);
            hud.Restart(); yield return null;
            Require(stats.Attack == 10 && hp.MaxHP == 100 && stats.Defense == 5 && rpg.Level == 1 && rpg.Experience == 0, "Level 1 baseline");
            Require(rpg.EquippedWeapon == rusty && rpg.PotionQuantity == 3 && !rpg.Inventory.TryRemove(0, 1), "Starting equipment/protected slot");
            Require(rpg.Inventory.TryAdd(iron, 1) && rpg.Inventory.TryAdd(guardian, 1), "Add future weapons");
            Require(!rpg.TryEquip(1) && !rpg.TryEquip(-1), "Non-weapon equipment");
            Require(rpg.TryEquip(2) && stats.Attack == 12 && rpg.TryEquip(2) && stats.Attack == 12, "Iron equipment/idempotence");
            Require(rpg.TryEquip(3) && stats.Attack == 14 && rpg.TryEquip(0) && stats.Attack == 10, "Guardian and restore Rusty");
            var target = new GameObject("RpgDamageTarget", typeof(Health), typeof(BoxCollider));
            target.transform.position = player.transform.position + Vector3.forward * 1.5f;
            var collider = target.GetComponent<BoxCollider>(); collider.center = Vector3.up * .9f;
            var targetHP = target.GetComponent<Health>(); targetHP.Defense = 2;
            player.transform.rotation = Quaternion.identity; Physics.SyncTransforms();
            player.ResetCombat(); Require(player.TryAttack(false) && targetHP.CurrentHP == 92, "Actual Rusty basic baseline 8");
            player.ResetCombat(); Require(rpg.TryEquip(2) && player.TryAttack(false) && targetHP.CurrentHP == 82, "Actual Iron basic 10");
            player.ResetCombat(); Require(player.TryAttack(true) && targetHP.CurrentHP == 62, "Actual Iron Wide Slash 20");
            UnityEngine.Object.Destroy(target); player.ResetCombat();
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse", keyboard, mouse);
            Button(keyboard.tabKey, true); yield return null; Button(keyboard.tabKey, false); yield return null;
            Require(hud.InventoryOpen && Time.timeScale == 0 && !player.TryAttack(false), "Tab inventory pause");
            hp.ClearInvulnerability(); hp.TakeDamage(20); int count = rpg.PotionQuantity;
            Button(keyboard.qKey, true); yield return null; Button(keyboard.qKey, false); yield return null;
            Require(rpg.PotionQuantity == count && hp.CurrentHP == 80, "Paused Q rejected");
            Button(keyboard.enterKey, true); yield return null; Button(keyboard.enterKey, false); yield return null;
            Require(rpg.EquippedWeapon == rusty, "Inventory Enter equips selected slot");
            Button(keyboard.tabKey, true); yield return null; Button(keyboard.tabKey, false); yield return null;
            Button(keyboard.qKey, true); yield return null;
            Require(hp.CurrentHP == 100 && rpg.PotionQuantity == count - 1, "Q healing clamped and consumed");
            for (int i = 0; i < 5; i++) yield return null;
            Button(keyboard.qKey, false); yield return null;
            Require(!rpg.TryUsePotion() && rpg.PotionQuantity == count - 1, "Full HP no consumption");
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad", pad);
            Button(pad.touchpadButton, true); yield return null; Button(pad.touchpadButton, false); yield return null;
            Require(hud.InventoryOpen && Time.timeScale == 0, "Virtual touchpad inventory");
            for (int i = 0; i < 2; i++) { Button(pad.dpad.down, true); yield return null; Button(pad.dpad.down, false); yield return null; }
            Require(hud.SelectedSlot == 2, "D-pad slot selection");
            Button(pad.buttonSouth, true); yield return null; Button(pad.buttonSouth, false); yield return null;
            Require(rpg.EquippedWeapon == iron && stats.Attack == 12, "Cross equips without dodge");
            Button(pad.buttonEast, true); yield return null; Button(pad.buttonEast, false); yield return null;
            Require(!hud.InventoryOpen && Time.timeScale == 1 && player.State == CombatState.Normal, "Circle close/control restore");
            hp.TakeDamage(45); Button(pad.buttonNorth, true); yield return null; Button(pad.buttonNorth, false); yield return null;
            Require(hp.CurrentHP == 85 && rpg.PotionQuantity == 1, "Triangle potion heals 30");
            hp.TakeDamage(999); Button(pad.buttonNorth, true); yield return null; Button(pad.buttonNorth, false); yield return null;
            Require(rpg.PotionQuantity == 1 && hp.IsDead && !rpg.TryEquip(0), "Dead potion/equip rejected");
            hud.Respawn(); yield return null;
            Require(rpg.EquippedWeapon == iron && rpg.PotionQuantity == 1 && stats.Attack == 12 && hp.CurrentHP == 100, "Respawn inventory/equipment persists");
            var enemies = UnityEngine.Object.FindObjectsByType<EnemyBrain>();
            Require(!rpg.TryReward(enemies[0].Health, 25), "Living enemy reward rejected");
            enemies[0].Health.TakeDamage(999); Require(rpg.Experience == 25 && rpg.Level == 1, "Skeleton death EXP 25");
            Require(!rpg.TryReward(enemies[0].Health, 25), "Duplicate reward rejected");
            enemies[0].ResetEnemy(); enemies[0].Health.TakeDamage(999); Require(rpg.Experience == 25, "Enemy reset does not farm EXP");
            enemies[1].Health.TakeDamage(999);
            Require(rpg.Level == 2 && rpg.Experience == 0 && stats.Attack == 13 && hp.MaxHP == 105 && hp.CurrentHP == 100, "Level-up modest stats without free heal");
            hp.ClearInvulnerability(); hp.TakeDamage(999); hud.Respawn(); yield return null;
            Require(rpg.Level == 2 && rpg.EquippedWeapon == iron && hp.CurrentHP == 105, "Level persists/respawn max HP");
            hp.ClearInvulnerability(); hp.TakeDamage(10); Require(rpg.TryUsePotion() && rpg.PotionQuantity == 0 && hp.CurrentHP == 105, "Last potion");
            yield return null; hp.TakeDamage(10); Require(!rpg.TryUsePotion() && hp.CurrentHP == 95, "Empty inventory no healing");
            hud.Restart(); yield return null;
            Require(rpg.Level == 1 && rpg.Experience == 0 && stats.Attack == 10 && hp.MaxHP == 100 && hp.CurrentHP == 100 && rpg.EquippedWeapon == rusty && rpg.PotionQuantity == 3 && rpg.Inventory.Count(iron.Id) == 0, "Restart entire RPG baseline");
            enemies[0].Health.TakeDamage(999); Require(rpg.Experience == 25, "Restart resets reward eligibility");
            var bigReward = new GameObject("RpgLargeReward", typeof(Health)); bigReward.GetComponent<Health>().TakeDamage(999);
            Require(rpg.TryReward(bigReward.GetComponent<Health>(), int.MaxValue) && rpg.AtMaxLevel && rpg.Level == 5 && rpg.Experience == 0, "Threshold iteration/max-level overflow");
            UnityEngine.Object.Destroy(bigReward); hud.Restart(); yield return null;
            Debug.Log("RPG_PASS: slots/atomic stacks, weapons/actual damage, EXP/dedup/levels, Q/Triangle, Tab/touchpad/D-pad/Cross, pause/death/respawn/restart");
        }
    }
}

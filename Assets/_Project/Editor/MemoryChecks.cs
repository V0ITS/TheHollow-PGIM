using System;
using System.Collections;
using System.IO;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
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
    public static class MemoryChecks
    {
        public static void Run()
        {
            var files = Directory.GetFiles("Assets/_Project/Scenes", "*", SearchOption.AllDirectories)
                .Concat(Directory.GetFiles("Assets/_Project/Prefabs", "*", SearchOption.AllDirectories))
                .Concat(Directory.GetFiles("Assets/_Project/ScriptableObjects", "*", SearchOption.AllDirectories)).ToArray();
            var bytes = files.Select(File.ReadAllBytes).ToArray(); MemoryStageSetup.Generate();
            for (int i = 0; i < files.Length; i++) Require(bytes[i].SequenceEqual(File.ReadAllBytes(files[i])), "Setup modified " + files[i]);
            SessionState.SetBool("Hollow.MemoryChecks.Run", true); RpgChecks.Run();
        }
        private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException("MEMORY_FAILED: " + message); }
        private static void Button(ButtonControl control, bool down)
        {
            using (StateEvent.From(control.device, out var evt)) { control.WriteValueIntoEvent(down ? 1f : 0f, evt); InputSystem.QueueEvent(evt); } InputSystem.Update();
        }
        private static void Position(PlayerCombat player, Vector3 position, float yaw = 0)
        {
            var body = player.GetComponent<CharacterController>(); body.enabled = false;
            player.transform.SetPositionAndRotation(position, Quaternion.Euler(0, yaw, 0)); body.enabled = true;
            player.GetComponent<Health>().ResetHealth(); player.ResetCombat(); Physics.SyncTransforms();
        }
        private static GameObject Box(string name, Vector3 position, Vector3 size)
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Cube); obj.name = name; obj.transform.position = position; obj.transform.localScale = size;
            return obj;
        }
        public static IEnumerator Gameplay(Keyboard keyboard, Mouse mouse, DualShockGamepad pad)
        {
            var stage = UnityEngine.Object.FindAnyObjectByType<Stage01Progress>(); var player = stage.Player;
            var memory = player.GetComponent<PlayerMemory>(); var energy = player.GetComponent<EchoEnergy>();
            var hp = player.GetComponent<Health>(); var parry = player.GetComponent<ParrySystem>();
            var interaction = player.GetComponent<StageInteraction>(); var hud = UnityEngine.Object.FindAnyObjectByType<Stage01HUD>();
            var pickup = UnityEngine.Object.FindAnyObjectByType<MemoryEchoPickup>(); var definition = pickup.Definition;
            hud.Restart(); yield return null;
            Require(memory.Count == 0 && energy.Current == 0 && !energy.CounterUnlocked && !energy.TryCounter(), "Fresh session locked");
            Require(!stage.HasKey && stage.CompletedObjectives == 0, "Optional echo no progression dependency");
            // Temporary Play Mode arena: no scene save and no changes to the stage geometry/AI.
            Vector3 center = new Vector3(100, 0, 100); Vector3 original = pickup.transform.position;
            var floor = Box("MemoryTestFloor", center + Vector3.down * .3f, new Vector3(20, .5f, 20)); pickup.transform.position = center;
            for (int device = 0; device < 2; device++)
            {
                player.GetComponent<PlayerInput>().SwitchCurrentControlScheme(device == 0 ? "KeyboardMouse" : "Gamepad", device == 0 ? new InputDevice[] { keyboard, mouse } : new InputDevice[] { pad });
                for (int direction = 0; direction < 8; direction++)
                {
                    memory.ResetSession(); float yaw = direction * 45;
                    Position(player, center + Quaternion.Euler(0, yaw, 0) * Vector3.forward * 2.4f, yaw);
                    yield return null;
                    interaction.RefreshTarget(); Require(interaction.Current == pickup && pickup.InputPrompt.Contains("[Square]"), "360 prompt " + direction);
                    Button(device == 0 ? keyboard.eKey : pad.buttonWest, true); yield return null;
                    Button(device == 0 ? keyboard.eKey : pad.buttonWest, false); yield return null;
                    Require(memory.Count == 1 && memory.IsCollected(definition.Id) && !pickup.IsAvailable, "360 pickup " + device + ":" + direction);
                    Require(!memory.TryCollect(definition) && !interaction.TryInteract() && memory.Count == 1, "Duplicate collection");
                }
            }
            Require(energy.CounterUnlocked && memory.HasFlag(definition.NarrativeFlag) && stage.Feedback.Contains(definition.DisplayName), "Unlock/flag/feedback");
            var duplicate = UnityEngine.Object.Instantiate(definition);
            Require(!memory.TryCollect(duplicate), "Different object same stable ID rejected"); UnityEngine.Object.Destroy(duplicate);
            memory.ResetSession(); Position(player, center + Vector3.forward * 2.7f); yield return null;
            Require(!interaction.TryInteract(), "Out of range");
            var pickupData = new SerializedObject(pickup); pickupData.FindProperty("interactionRadius").floatValue = 3; pickupData.ApplyModifiedPropertiesWithoutUndo();
            Require(interaction.TryInteract(), "Configurable range"); yield return null;
            pickupData.Update(); pickupData.FindProperty("interactionRadius").floatValue = 2.5f; pickupData.ApplyModifiedPropertiesWithoutUndo();
            memory.ResetSession(); Position(player, center + Vector3.forward * 2); yield return null;
            var wall = Box("MemoryTestWall", center + new Vector3(0, 1, 1), new Vector3(3, 2, .2f)); Physics.SyncTransforms();
            Require(!interaction.TryInteract(), "Wall LOS"); pickup.Interact(); Require(memory.Count == 0, "Direct pickup respects wall");
            UnityEngine.Object.Destroy(wall); yield return null;
            hud.SetPaused(true); Require(!interaction.TryInteract() && !memory.TryCollect(definition), "Paused collection");
            hud.SetPaused(false); yield return null; hp.ClearInvulnerability(); hp.TakeDamage(999);
            Require(!interaction.TryInteract() && !memory.TryCollect(definition), "Dead collection");
            hud.Respawn(); yield return null; Position(player, center + Vector3.forward * 2); yield return null;
            Require(interaction.TryInteract(), "Collection after respawn");
            var lore = UnityEngine.Object.Instantiate(definition); var loreData = new SerializedObject(lore);
            loreData.FindProperty("stableId").stringValue = "test.lore-only"; loreData.FindProperty("category").enumValueIndex = (int)EchoCategory.Lore;
            loreData.FindProperty("abilityUnlockId").stringValue = ""; loreData.FindProperty("narrativeFlag").stringValue = ""; loreData.ApplyModifiedPropertiesWithoutUndo();
            memory.ResetSession(); Require(memory.TryCollect(lore) && !energy.CounterUnlocked && !memory.HasFlag(definition.NarrativeFlag), "Lore-only no ability/flag");
            memory.ResetSession(); Require(memory.TryCollect(definition), "Guardian collected");
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse", keyboard, mouse);
            Button(keyboard.tabKey, true); yield return null; Button(keyboard.tabKey, false); yield return null;
            for (int i = 0; i < 8; i++) { Button(keyboard.downArrowKey, true); yield return null; Button(keyboard.downArrowKey, false); yield return null; }
            Button(keyboard.enterKey, true); yield return null; Button(keyboard.enterKey, false); yield return null;
            Require(hud.InventoryOpen && hud.JournalOpen && hud.JournalText.Contains(definition.Lore) && hud.JournalText.Contains(definition.DisplayName) &&
                hud.JournalText.Contains("Ability Echo") && hud.JournalText.Contains(EchoEnergy.CounterAbility), "Journal navigation/render data");
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad", pad);
            Button(pad.buttonSouth, true); yield return null; Button(pad.buttonSouth, false); yield return null;
            Require(!hud.JournalOpen && hud.InventoryOpen, "Cross journal return");
            Button(pad.buttonSouth, true); yield return null; Button(pad.buttonSouth, false); yield return null;
            Require(hud.JournalOpen, "Cross journal open");
            Button(pad.buttonEast, true); yield return null; Button(pad.buttonEast, false); yield return null;
            Require(!hud.InventoryOpen && Time.timeScale == 1, "Journal close");
            Position(player, center); yield return null;
            var enemy = new GameObject("MemoryTestAttacker", typeof(Health), typeof(BoxCollider)); enemy.transform.position = center + Vector3.forward * 1.5f;
            enemy.GetComponent<BoxCollider>().center = Vector3.up * .9f; enemy.AddComponent<BoxCollider>().center = Vector3.up * .9f;
            var enemyHP = enemy.GetComponent<Health>(); enemyHP.Defense = 2; Physics.SyncTransforms();
            Func<IncomingHit, HitResult> resolve = hit => IncomingHitResolver.Resolve(hit, hp, enemy.transform.position + Vector3.up * .9f);
            Require(parry.TryParry(), "Start failed parry test");
            for (int i = 0; i < 35; i++) yield return null;
            Require(energy.Current == 0 && resolve(new IncomingHit(enemyHP, 10, true)) == HitResult.Damaged && energy.Current == 0, "Failed/late parry no energy");
            Position(player, center); Require(player.TryDodge(), "Dodge start");
            Require(resolve(new IncomingHit(enemyHP, 10, true)) == HitResult.Invulnerable && energy.Current == 0, "Dodge no energy");
            Position(player, center); Require(parry.TryParry(), "Unparryable start");
            Require(resolve(new IncomingHit(enemyHP, 10, false)) == HitResult.Damaged && energy.Current == 0, "Unrelated defense no energy");
            for (int i = 0; i < 5; i++)
            {
                Position(player, center); Require(parry.TryParry(), "Successful parry window");
                var hit = new IncomingHit(enemyHP, 10, true);
                Require(resolve(hit) == HitResult.Parried && energy.Current == Mathf.Min(100, (i + 1) * 25), "Parry award/cap");
                player.ResetCombat(); Require(parry.TryParry() && resolve(hit) == HitResult.Duplicate && energy.Current == Mathf.Min(100, (i + 1) * 25), "Token replay in new window");
            }
            Require(!energy.TryCounter() && energy.Current == 100, "Parry action rejects counter");
            Position(player, center); memory.ResetSession();
            Require(!energy.TryCounter() && energy.Current == 100, "Full energy without unlock rejected");
            Require(memory.TryCollect(definition), "Restore selected ability");
            Require(player.TryDodge() && !energy.TryCounter() && energy.Current == 100, "Dodge action rejects counter");
            Position(player, center); yield return null; hud.SetPaused(true);
            Require(!energy.TryCounter() && energy.Current == 100, "Paused counter no cost"); hud.SetPaused(false); yield return null;
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse", keyboard, mouse);
            Button(keyboard.rKey, true); yield return null;
            Require(energy.Current == 50 && enemyHP.CurrentHP == 82 && player.State == CombatState.Attacking, "R counter shared damage 18/one hit per Health");
            for (int i = 0; i < 20; i++) yield return null;
            Require(energy.Current == 50 && enemyHP.CurrentHP == 82 && !energy.TryCounter(), "Held input/cooldown no double spend");
            Button(keyboard.rKey, false); yield return null;
            for (int i = 0; i < 245; i++) yield return null;
            wall = Box("CounterTestWall", center + new Vector3(0, 1, .75f), new Vector3(3, 2, .15f)); Physics.SyncTransforms();
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad", pad);
            Button(pad.leftTrigger, true); yield return null; Button(pad.leftTrigger, false); yield return null;
            Require(energy.Current == 0 && enemyHP.CurrentHP == 82, "L2 counter wall validation; miss spends resource");
            UnityEngine.Object.Destroy(wall); yield return null; player.ResetCombat();
            for (int i = 0; i < 245; i++) yield return null;
            Require(!energy.TryCounter() && energy.Current == 0, "Insufficient energy");
            Require(parry.TryParry() && resolve(new IncomingHit(enemyHP, 10, true)) == HitResult.Parried && energy.Current == 25, "Energy before death");
            hp.ClearInvulnerability(); hp.TakeDamage(999);
            Require(energy.Current == 0 && !energy.TryCounter() && memory.Count == 1, "Death clears energy preserves memory");
            hud.Respawn(); yield return null; Require(memory.Count == 1 && energy.CounterUnlocked && energy.Current == 0, "Respawn persistence");
            hud.Restart(); yield return null;
            Require(memory.Count == 0 && !energy.CounterUnlocked && !memory.HasFlag(definition.NarrativeFlag) && energy.Current == 0 && pickup.IsAvailable, "Restart clears journal/flags/unlocks/energy restores pickup");
            pickup.transform.position = original; UnityEngine.Object.Destroy(floor); UnityEngine.Object.Destroy(enemy); UnityEngine.Object.Destroy(lore);
            Debug.Log("MEMORY_PASS: 16 directional E/Square pickups, range/LOS/dedup, journal, parry reward/cap/replay, R/L2 counter/damage/wall/cooldown, death/respawn/restart");
        }
    }
}

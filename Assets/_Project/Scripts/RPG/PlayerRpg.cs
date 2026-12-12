using System.Collections.Generic;
using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using UnityEngine;

namespace TheHollowBelow.RPG
{
    [DefaultExecutionOrder(-150)]
    [RequireComponent(typeof(PlayerStats), typeof(PlayerCombat))]
    public sealed class PlayerRpg : MonoBehaviour
    {
        [SerializeField] private ItemDefinition startingWeapon;
        [SerializeField] private ItemDefinition potion;
        [SerializeField, Min(1)] private int inventorySlots = 8;
        [SerializeField, Min(0)] private int startingPotions = 3;
        [SerializeField] private int[] levelThresholds = { 50, 75, 100, 150 };
        [SerializeField, Min(0)] private int attackPerLevel = 1;
        [SerializeField, Min(0)] private int healthPerLevel = 5;
        private PlayerStats stats;
        private PlayerCombat combat;
        private PlayerInputHandler input;
        private int baseAttack, baseHealth, baseDefense, lastPotionFrame = -1;
        private readonly HashSet<Health> rewardedEnemies = new HashSet<Health>();
        private readonly HashSet<string> worldRewards = new HashSet<string>(System.StringComparer.Ordinal);
        public Inventory Inventory { get; private set; }
        public int Experience { get; private set; }
        public int Level => stats.Level;
        public bool AtMaxLevel => Level > levelThresholds.Length;
        public int NextThreshold => AtMaxLevel ? 0 : Mathf.Max(1, levelThresholds[Level - 1]);
        public ItemDefinition EquippedWeapon => Inventory[Inventory.EquippedSlot]?.Item;
        public int PotionQuantity => Inventory.Count(potion.Id);
        public ItemDefinition Potion => potion;
        public sealed class SessionSnapshot
        {
            internal ItemDefinition[] Items;
            internal int[] Quantities;
            internal int Equipped, Level, Experience;
            internal string[] WorldRewards;
        }
        public SessionSnapshot CaptureSession()
        {
            var snapshot = new SessionSnapshot { Items = new ItemDefinition[Inventory.Capacity], Quantities = new int[Inventory.Capacity],
                Equipped = Inventory.EquippedSlot, Level = Level, Experience = Experience, WorldRewards = new List<string>(worldRewards).ToArray() };
            for (int i = 0; i < Inventory.Capacity; i++) { snapshot.Items[i] = Inventory[i].Item; snapshot.Quantities[i] = Inventory[i].Quantity; }
            return snapshot;
        }
        public void RestoreSession(SessionSnapshot snapshot)
        {
            if (snapshot == null || snapshot.Items.Length != Inventory.Capacity) throw new System.InvalidOperationException("Incompatible RPG session snapshot.");
            Inventory.Clear(); rewardedEnemies.Clear(); lastPotionFrame = -1;
            worldRewards.Clear(); if(snapshot.WorldRewards != null)foreach(var id in snapshot.WorldRewards)worldRewards.Add(id);
            for (int i = 0; i < Inventory.Capacity; i++) { Inventory[i].Item = snapshot.Items[i]; Inventory[i].Quantity = snapshot.Quantities[i]; }
            Inventory.EquippedSlot = snapshot.Equipped; stats.Level = snapshot.Level; Experience = snapshot.Experience; ApplyStats();
        }
        private void Awake()
        {
            stats = GetComponent<PlayerStats>(); combat = GetComponent<PlayerCombat>(); input = GetComponent<PlayerInputHandler>();
            baseAttack = stats.Attack; baseHealth = stats.MaxHP; baseDefense = stats.Defense;
            Inventory = new Inventory(inventorySlots); ResetSession();
        }
        private void Update() { if (input.Pressed("Gameplay/UsePotion")) TryUsePotion(); }
        public void ResetSession()
        {
            Inventory.Clear(); rewardedEnemies.Clear(); Experience = 0; stats.Level = 1; lastPotionFrame = -1;
            worldRewards.Clear();
            if (Inventory.TryAdd(startingWeapon, 1)) Inventory.EquippedSlot = 0;
            if (startingPotions > 0 && !Inventory.TryAdd(potion, startingPotions)) Debug.LogError("Starting inventory does not fit.", this);
            ApplyStats();
        }
        private void ApplyStats()
        {
            stats.Attack = baseAttack + (Level - 1) * attackPerLevel + (EquippedWeapon != null ? EquippedWeapon.AttackBonus : 0) + EchoAttackBonus;
            stats.MaxHP = baseHealth + (Level - 1) * healthPerLevel + EchoHealthBonus; stats.Defense = baseDefense;
        }
        // Echo Boon: every recovered memory strengthens Ethan for good (+HP each, +1 attack per two).
        public const int EchoHealth = 6;
        private TheHollowBelow.Memory.PlayerMemory memory;
        public int EchoHealthBonus => memory != null ? memory.Count * EchoHealth : 0;
        public int EchoAttackBonus => memory != null ? memory.Count / 2 : 0;
        private void OnEnable() { memory = GetComponent<TheHollowBelow.Memory.PlayerMemory>(); if (memory != null) memory.OnChanged += MemoryChanged; }
        private void OnDisable() { if (memory != null) memory.OnChanged -= MemoryChanged; }
        private void MemoryChanged()
        {
            if (stats == null) return;
            int before = stats.MaxHP; ApplyStats(); int gain = stats.MaxHP - before;
            if (gain > 0 && !stats.Health.IsDead) stats.Health.Heal(gain);
        }
        public bool TryEquip(int index)
        {
            var slot = Inventory[index];
            if (stats.Health.IsDead || combat.State != CombatState.Normal || slot?.Item == null || slot.Item.Kind != ItemKind.Weapon) return false;
            combat.InvalidateCombo();Inventory.EquippedSlot = index; ApplyStats(); return true;
        }
        public int RefillPotions()
        {
            int missing = startingPotions + TheHollowBelow.Stage.KeeperQuest.PotionBonus - PotionQuantity;
            return missing > 0 && Inventory.TryAdd(potion, missing) ? missing : 0;
        }
        // Presentation hook (Ethan drinks); fired after a potion was actually consumed.
        public event System.Action OnPotionUsed;
        public bool TryUsePotion()
        {
            if (Time.timeScale <= 0 || stats.Health.IsDead || stats.Health.CurrentHP >= stats.MaxHP ||
                combat.State != CombatState.Normal || lastPotionFrame == Time.frameCount || potion.Healing <= 0) return false;
            for (int i = 0; i < Inventory.Capacity; i++)
            {
                if (Inventory[i].Item != potion || !Inventory.TryRemove(i, 1)) continue;
                combat.InvalidateCombo();lastPotionFrame = Time.frameCount; stats.Health.Heal(potion.Healing); OnPotionUsed?.Invoke(); return true;
            }
            return false;
        }
        public bool TryReward(Health enemy, int amount)
        {
            if (enemy == null || enemy == stats.Health || !enemy.IsDead || amount <= 0 || !rewardedEnemies.Add(enemy)) return false;
            return AddExperience(amount);
        }
        public bool TryRewardWorld(string stableId, Health enemy, int amount)
        {
            if(string.IsNullOrWhiteSpace(stableId) || enemy == null || enemy == stats.Health || !enemy.IsDead || amount <= 0 || !worldRewards.Add(stableId))return false;
            return AddExperience(amount);
        }
        // Lost Echoes: experience left where Ethan fell, reclaimable by touching the stain.
        // A foe that rises again at a shrine rest may reward its experience again (bosses never rise).
        public void ReleaseWorldReward(string stableId) { if (!string.IsNullOrEmpty(stableId)) worldRewards.Remove(stableId); }
        public int ForfeitExperience() { int lost = Experience; Experience = 0; return lost; }
        public bool Reclaim(int amount) => amount > 0 && AddExperience(amount);
        private bool AddExperience(int amount)
        {
            long remaining = (long)Experience + amount;
            while (!AtMaxLevel && remaining >= NextThreshold)
            {
                remaining -= NextThreshold; stats.Level++;
            }
            Experience = AtMaxLevel ? 0 : (int)remaining;
            ApplyStats(); return true;
        }
    }
}

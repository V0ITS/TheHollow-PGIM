using System;

namespace TheHollowBelow.RPG
{
    /// <summary>Fixed slots; all-or-nothing mutations. Definitions are immutable shared assets.</summary>
    public sealed class Inventory
    {
        public sealed class Slot
        {
            public ItemDefinition Item { get; internal set; }
            public int Quantity { get; internal set; }
        }
        private readonly Slot[] slots;
        public int Capacity => slots.Length;
        public int EquippedSlot { get; internal set; } = -1;
        public Slot this[int index] => index >= 0 && index < slots.Length ? slots[index] : null;
        public Inventory(int capacity)
        {
            slots = new Slot[Math.Max(1, capacity)];
            for (int i = 0; i < slots.Length; i++) slots[i] = new Slot();
        }
        public int Count(string id)
        {
            int total = 0;
            foreach (var slot in slots) if (slot.Item != null && slot.Item.Id == id) total += slot.Quantity;
            return total;
        }
        public bool TryAdd(ItemDefinition item, int quantity)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.Id) || quantity <= 0) return false;
            long room = 0;
            foreach (var slot in slots)
            {
                // Same ID must always refer to the canonical definition, never conflicting assets.
                if (slot.Item != null && slot.Item.Id == item.Id && slot.Item != item) return false;
                if (slot.Item == null) room += item.MaxStack;
                else if (slot.Item == item) room += item.MaxStack - slot.Quantity;
            }
            if (quantity > room) return false;
            for (int pass = 0; pass < 2 && quantity > 0; pass++) foreach (var slot in slots)
            {
                if (pass == 0 ? slot.Item != item : slot.Item != null) continue;
                int amount = Math.Min(quantity, item.MaxStack - slot.Quantity);
                if (amount <= 0) continue;
                slot.Item = item; slot.Quantity += amount; quantity -= amount;
            }
            return true;
        }
        public bool TryRemove(int index, int quantity)
        {
            var slot = this[index];
            if (slot == null || slot.Item == null || quantity <= 0 || quantity > slot.Quantity || index == EquippedSlot) return false;
            slot.Quantity -= quantity;
            if (slot.Quantity == 0) slot.Item = null;
            return true;
        }
        public void Clear()
        {
            EquippedSlot = -1;
            foreach (var slot in slots) { slot.Item = null; slot.Quantity = 0; }
        }
    }
}

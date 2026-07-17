using System.Collections.Generic;
using Game.Items;
using UnityEngine;

namespace Game.Inventory
{
    // wraps the View's slot list - a generic pool of capacity, not a separate copy
    public class BackpackModel
    {
        private readonly List<BackpackSlot> slots;
        private readonly HashSet<ItemData> uniqueItems;

        // uniqueItems have a visual ItemAttachmentPoint, so only one instance can be stored at a time
        public BackpackModel(List<BackpackSlot> slots, HashSet<ItemData> uniqueItems)
        {
            this.slots = slots;
            this.uniqueItems = uniqueItems;
        }

        public BackpackSlot FindFreeSlot() => slots.Find(x => !x.isOccupied);

        public bool IsFull() => FindFreeSlot() == null;

        // only meaningful for unique items; stackable items can occupy multiple slots
        public bool IsAlreadyStored(ItemData itemData) =>
            uniqueItems.Contains(itemData) && slots.Exists(x => x.isOccupied && x.itemData == itemData);

        public bool CanAcceptItem(ItemData itemData) => !IsFull() && !IsAlreadyStored(itemData);

        // slot identity is just its index into this list - see BackpackSlot
        public BackpackSlot FindSlotById(int slotId) => slotId >= 0 && slotId < slots.Count ? slots[slotId] : null;

        public ItemData GetItemData(int slotId) => FindSlotById(slotId)?.itemData;

        public void Occupy(BackpackSlot slot, GameObject item, ItemData itemData)
        {
            slot.isOccupied = true;
            slot.item = item;
            slot.itemData = itemData;
        }

        public void Vacate(BackpackSlot slot)
        {
            slot.isOccupied = false;
            slot.itemData = null;
            slot.item = null;
        }
    }
}

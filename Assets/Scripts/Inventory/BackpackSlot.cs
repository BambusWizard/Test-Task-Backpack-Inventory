using Game.Items;
using UnityEngine;

namespace Game.Inventory
{
    // one unit of backpack capacity; any item can occupy any free slot
    public class BackpackSlot
    {
        public bool isOccupied;
        public GameObject item;
        public ItemData itemData;
    }
}

using UnityEngine;

namespace Game.Contracts.Signals
{
    public class ItemDragSignal
    {
        public readonly GameObject Item;

        public ItemDragSignal(GameObject item)
        {
            Item = item;
        }
    }
}

using UnityEngine;

namespace Game.Contracts.Signals
{
    public class ItemAddToHandsSignal
    {
        public readonly GameObject Item;

        public ItemAddToHandsSignal(GameObject item)
        {
            Item = item;
        }
    }
}

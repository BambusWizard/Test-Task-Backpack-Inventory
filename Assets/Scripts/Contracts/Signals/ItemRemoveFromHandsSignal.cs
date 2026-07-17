using UnityEngine;

namespace Game.Contracts.Signals
{
    public class ItemRemoveFromHandsSignal
    {
        public readonly GameObject Item;

        public ItemRemoveFromHandsSignal(GameObject item)
        {
            Item = item;
        }
    }
}

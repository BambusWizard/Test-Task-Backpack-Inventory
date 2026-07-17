using UnityEngine;

namespace Game.Contracts.Signals
{
    public class ItemButtonUpSignal
    {
        public readonly GameObject Item;

        public ItemButtonUpSignal(GameObject item)
        {
            Item = item;
        }
    }
}

using System;
using Game.Items;
using UnityEngine;

namespace Game.Inventory
{
    // optional cosmetic slot an item is attached to instead of being stored out of sight
    [Serializable]
    public class ItemAttachmentPoint
    {
        public ItemData itemData;
        public Transform attachmentPoint;
    }
}

using Game.Items;
using UnityEngine;

namespace Game.Inventory
{
    // lets BackpackPresenter be tested against a fake instead of the real BackpackView
    public interface IBackpackAttachmentView
    {
        // attaches visually if itemData's type has a free ItemAttachmentPoint, otherwise stores it out of sight
        void AttachItem(GameObject item, ItemData itemData);

        void DetachItem(GameObject item);

        void RaiseItemAdded(GameObject item);

        void RaiseItemRemoved(GameObject item);
    }
}

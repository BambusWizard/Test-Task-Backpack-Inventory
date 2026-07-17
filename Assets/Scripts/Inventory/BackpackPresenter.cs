using Game.Contracts.Signals;
using Game.Items;
using UnityEngine;
using Zenject;

namespace Game.Inventory
{
    public class BackpackPresenter
    {
        private readonly BackpackModel model;
        private readonly IBackpackAttachmentView view;
        private readonly SignalBus signalBus;

        public BackpackPresenter(BackpackModel model, IBackpackAttachmentView view, SignalBus signalBus)
        {
            this.model = model;
            this.view = view;
            this.signalBus = signalBus;
        }

        public ItemData GetItemData(int slotId) => model.GetItemData(slotId);

        public bool CanAccept(ItemData itemData) => model.CanAcceptItem(itemData);

        public bool IsFull() => model.IsFull();

        public bool IsAlreadyStored(ItemData itemData) => model.IsAlreadyStored(itemData);

        public void TryAddItem(GameObject item)
        {
            if (!item.TryGetComponent<ItemView>(out var itemView))
                return;

            if (!itemView.IsCanBeAttached())
                return;

            var itemData = itemView.GetItemData();

            if (!model.CanAcceptItem(itemData))
                return;

            var slot = model.FindFreeSlot();

            if (slot == null)
                return;

            model.Occupy(slot, item, itemData);
            itemView.BackpackIn();

            signalBus.Fire(new ItemRemoveFromHandsSignal(item));

            view.AttachItem(item, itemData);
            view.RaiseItemAdded(item);
        }

        public void RemoveItem(int slotId)
        {
            var slot = model.FindSlotById(slotId);

            if (slot == null || !slot.isOccupied)
                return;

            var removedItem = slot.item;
            removedItem.GetComponent<ItemView>().BackpackOut();
            view.DetachItem(removedItem);
            model.Vacate(slot);

            signalBus.Fire(new ItemAddToHandsSignal(removedItem));

            view.RaiseItemRemoved(removedItem);
        }
    }
}

using Game.Contracts.Signals;
using UnityEngine;
using Zenject;

namespace Game.Items
{
    public class ItemPresenter
    {
        private readonly GameObject owner;
        private readonly SignalBus signalBus;
        private bool isCanBeInteracted = true;

        public bool IsCanBeAttached { get; private set; }
        public bool IsCanBeInteracted => isCanBeInteracted;

        public ItemPresenter(GameObject owner, SignalBus signalBus)
        {
            this.owner = owner;
            this.signalBus = signalBus;
        }

        public void SetInBackpack(bool isInBackpack)
        {
            isCanBeInteracted = !isInBackpack;
        }

        public void SetCanBeAttached(bool canBeAttached)
        {
            IsCanBeAttached = canBeAttached;
        }

        public void OnItemDrag()
        {
            if (!isCanBeInteracted)
                return;

            signalBus.Fire(new ItemDragSignal(owner));
        }

        public void OnItemButtonUp()
        {
            if (!isCanBeInteracted)
                return;

            signalBus.Fire(new ItemButtonUpSignal(owner));
        }
    }
}

using System.Collections.Generic;
using Game.Contracts.Signals;
using Game.Inventory;
using Game.Items;
using NUnit.Framework;
using UnityEngine;
using Zenject;

namespace Game.Tests.EditMode
{
    public class BackpackPresenterTests
    {
        private class FakeAttachmentView : IBackpackAttachmentView
        {
            public readonly List<GameObject> Attached = new();
            public readonly List<GameObject> Detached = new();
            public readonly List<GameObject> AddedRaised = new();
            public readonly List<GameObject> RemovedRaised = new();

            public void AttachItem(GameObject item, ItemData itemData) => Attached.Add(item);
            public void DetachItem(GameObject item) => Detached.Add(item);
            public void RaiseItemAdded(GameObject item) => AddedRaised.Add(item);
            public void RaiseItemRemoved(GameObject item) => RemovedRaised.Add(item);
        }

        private ItemView itemView;
        private SignalBus signalBus;
        private FakeAttachmentView fakeView;
        private BackpackSlot slot;
        private BackpackPresenter presenter;

        [SetUp]
        public void SetUp()
        {
            itemView = TestFixtures.CreateItemView();
            itemView.HandIn(true); // marks it attachable, same as PlayerPresenter does on pickup

            signalBus = TestFixtures.CreateSignalBus();
            fakeView = new FakeAttachmentView();
            slot = new BackpackSlot();
            var model = new BackpackModel(new List<BackpackSlot> { slot }, new HashSet<ItemData>());
            presenter = new BackpackPresenter(model, fakeView, signalBus);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(itemView.gameObject);
        }

        [Test]
        public void TryAddItem_OccupiesMatchingSlot_AttachesAndFiresSignal()
        {
            ItemRemoveFromHandsSignal received = null;
            signalBus.Subscribe<ItemRemoveFromHandsSignal>(s => received = s);

            presenter.TryAddItem(itemView.gameObject);

            Assert.IsTrue(slot.isOccupied);
            Assert.AreEqual(itemView.gameObject, slot.item);
            CollectionAssert.Contains(fakeView.Attached, itemView.gameObject);
            CollectionAssert.Contains(fakeView.AddedRaised, itemView.gameObject);
            Assert.IsNotNull(received);
        }

        [Test]
        public void TryAddItem_Ignored_WhenItemCannotBeAttached()
        {
            itemView.HandOut();

            presenter.TryAddItem(itemView.gameObject);

            Assert.IsFalse(slot.isOccupied);
            CollectionAssert.IsEmpty(fakeView.Attached);
        }

        [Test]
        public void TryAddItem_AcceptsAnyItem_SlotsAreNotItemGated()
        {
            var otherItem = TestFixtures.CreateItemView("Other Item");
            otherItem.HandIn(true);

            presenter.TryAddItem(otherItem.gameObject);

            Assert.IsTrue(slot.isOccupied);
            Assert.AreEqual(otherItem.gameObject, slot.item);
            CollectionAssert.Contains(fakeView.Attached, otherItem.gameObject);

            Object.DestroyImmediate(otherItem.gameObject);
        }

        [Test]
        public void TryAddItem_Ignored_WhenBackpackIsFull()
        {
            presenter.TryAddItem(itemView.gameObject);

            var secondItem = TestFixtures.CreateItemView("Other Item");
            secondItem.HandIn(true);

            presenter.TryAddItem(secondItem.gameObject);

            CollectionAssert.DoesNotContain(fakeView.Attached, secondItem.gameObject);

            Object.DestroyImmediate(secondItem.gameObject);
        }

        [Test]
        public void TryAddItem_Ignored_WhenUniqueItemAlreadyStored()
        {
            // shares itemView's exact ItemData asset, like two world items referencing the same asset
            var sharedItemData = itemView.GetItemData();

            // two free slots so rejection can only be due to the uniqueness rule, not a full backpack
            var uniqueModel = new BackpackModel(
                new List<BackpackSlot> { new(), new() },
                new HashSet<ItemData> { sharedItemData });
            var uniquePresenter = new BackpackPresenter(uniqueModel, fakeView, signalBus);

            uniquePresenter.TryAddItem(itemView.gameObject);

            var secondPickup = TestFixtures.CreateItemView(sharedItemData);
            secondPickup.HandIn(true);

            uniquePresenter.TryAddItem(secondPickup.gameObject);

            CollectionAssert.Contains(fakeView.Attached, itemView.gameObject);
            CollectionAssert.DoesNotContain(fakeView.Attached, secondPickup.gameObject);

            Object.DestroyImmediate(secondPickup.gameObject);
        }

        [Test]
        public void RemoveItem_VacatesSlot_DetachesAndFiresSignal()
        {
            presenter.TryAddItem(itemView.gameObject);

            ItemAddToHandsSignal received = null;
            signalBus.Subscribe<ItemAddToHandsSignal>(s => received = s);

            presenter.RemoveItem(0); // slot's index in the model's list is its identity now

            Assert.IsFalse(slot.isOccupied);
            CollectionAssert.Contains(fakeView.Detached, itemView.gameObject);
            CollectionAssert.Contains(fakeView.RemovedRaised, itemView.gameObject);
            Assert.IsNotNull(received);
        }
    }
}

using Game.Contracts.Signals;
using Game.Items;
using Game.Player;
using NUnit.Framework;
using UnityEngine;
using Zenject;

namespace Game.Tests.EditMode
{
    public class PlayerPresenterTests
    {
        private ItemView itemView;
        private SignalBus signalBus;
        private PlayerPresenter presenter;

        [SetUp]
        public void SetUp()
        {
            itemView = TestFixtures.CreateItemView();
            signalBus = TestFixtures.CreateSignalBus();
            presenter = new PlayerPresenter(signalBus);
            presenter.Subscribe();
        }

        [TearDown]
        public void TearDown()
        {
            presenter.Unsubscribe();
            Object.DestroyImmediate(itemView.gameObject);
        }

        [Test]
        public void ItemDragSignal_PutsItemIntoDraggingState()
        {
            signalBus.Fire(new ItemDragSignal(itemView.gameObject));

            Assert.AreEqual(HoldingState.Dragging, presenter.model.currentState);
            Assert.AreEqual(itemView.gameObject, presenter.model.itemInHand.item);
        }

        [Test]
        public void ItemAddToHandsSignal_PutsItemIntoHoldingState()
        {
            signalBus.Fire(new ItemAddToHandsSignal(itemView.gameObject));

            Assert.AreEqual(HoldingState.Holding, presenter.model.currentState);
        }

        [Test]
        public void ItemButtonUpSignal_ReleasesHeldItem()
        {
            signalBus.Fire(new ItemAddToHandsSignal(itemView.gameObject));

            signalBus.Fire(new ItemButtonUpSignal(itemView.gameObject));

            Assert.AreEqual(HoldingState.None, presenter.model.currentState);
            Assert.IsNull(presenter.model.itemInHand);
        }

        [Test]
        public void ItemRemoveFromHandsSignal_ReleasesMatchingHeldItem()
        {
            signalBus.Fire(new ItemAddToHandsSignal(itemView.gameObject));

            signalBus.Fire(new ItemRemoveFromHandsSignal(itemView.gameObject));

            Assert.AreEqual(HoldingState.None, presenter.model.currentState);
        }

        [Test]
        public void TryPickUpItem_Ignored_WhenAlreadyHoldingSomething()
        {
            signalBus.Fire(new ItemAddToHandsSignal(itemView.gameObject));
            var other = TestFixtures.CreateItemView();

            presenter.TryPickUpItem(other.gameObject);

            Assert.AreEqual(itemView.gameObject, presenter.model.itemInHand.item);
            Object.DestroyImmediate(other.gameObject);
        }
    }
}

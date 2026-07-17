using Game.Contracts.Signals;
using Game.Items;
using NUnit.Framework;
using UnityEngine;
using Zenject;

namespace Game.Tests.EditMode
{
    public class ItemPresenterTests
    {
        private GameObject owner;
        private SignalBus signalBus;

        [SetUp]
        public void SetUp()
        {
            owner = new GameObject("Item");
            signalBus = TestFixtures.CreateSignalBus();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(owner);
        }

        [Test]
        public void OnItemDrag_FiresItemDragSignal_WithOwner()
        {
            var presenter = new ItemPresenter(owner, signalBus);
            ItemDragSignal received = null;
            signalBus.Subscribe<ItemDragSignal>(s => received = s);

            presenter.OnItemDrag();

            Assert.IsNotNull(received);
            Assert.AreEqual(owner, received.Item);
        }

        [Test]
        public void OnItemDrag_DoesNothing_WhileInBackpack()
        {
            var presenter = new ItemPresenter(owner, signalBus);
            presenter.SetInBackpack(true);

            var fired = false;
            signalBus.Subscribe<ItemDragSignal>(_ => fired = true);

            presenter.OnItemDrag();

            Assert.IsFalse(fired);
        }

        [Test]
        public void OnItemButtonUp_FiresItemButtonUpSignal_WithOwner()
        {
            var presenter = new ItemPresenter(owner, signalBus);
            ItemButtonUpSignal received = null;
            signalBus.Subscribe<ItemButtonUpSignal>(s => received = s);

            presenter.OnItemButtonUp();

            Assert.IsNotNull(received);
            Assert.AreEqual(owner, received.Item);
        }

        [Test]
        public void OnItemButtonUp_DoesNothing_WhileInBackpack()
        {
            var presenter = new ItemPresenter(owner, signalBus);
            presenter.SetInBackpack(true);

            var fired = false;
            signalBus.Subscribe<ItemButtonUpSignal>(_ => fired = true);

            presenter.OnItemButtonUp();

            Assert.IsFalse(fired);
        }

        [Test]
        public void SetCanBeAttached_UpdatesIsCanBeAttached()
        {
            var presenter = new ItemPresenter(owner, signalBus);

            presenter.SetCanBeAttached(true);
            Assert.IsTrue(presenter.IsCanBeAttached);

            presenter.SetCanBeAttached(false);
            Assert.IsFalse(presenter.IsCanBeAttached);
        }
    }
}

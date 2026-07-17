using System;
using System.Reflection;
using Game.Contracts.Signals;
using Game.Items;
using UnityEditor;
using UnityEngine;
using Zenject;

namespace Game.Tests.EditMode
{
    // shared setup for Presenter tests: real SignalBus + a minimal ItemView
    internal static class TestFixtures
    {
        public static SignalBus CreateSignalBus()
        {
            var container = new DiContainer();
            SignalBusInstaller.Install(container);
            container.DeclareSignal<ItemDragSignal>();
            container.DeclareSignal<ItemButtonUpSignal>();
            container.DeclareSignal<ItemAddToHandsSignal>();
            container.DeclareSignal<ItemRemoveFromHandsSignal>();
            return container.Resolve<SignalBus>();
        }

        public static ItemData CreateItemData(string itemName = "Test Item")
        {
            var itemData = ScriptableObject.CreateInstance<ItemData>();
            itemData.itemName = itemName;
            return itemData;
        }

        public static ItemView CreateItemView(string itemName = "Test Item") =>
            CreateItemView(CreateItemData(itemName));

        // shares one ItemData instance across multiple ItemViews, to test uniqueness rules
        public static ItemView CreateItemView(ItemData itemData)
        {
            var go = new GameObject("TestItem");
            var rigidbody = go.AddComponent<Rigidbody>();
            var triggerCollider = go.AddComponent<BoxCollider>();
            var physicsCollider = go.AddComponent<BoxCollider>();

            var itemView = go.AddComponent<ItemView>();

            var serialized = new SerializedObject(itemView);
            serialized.FindProperty("itemData").objectReferenceValue = itemData;
            serialized.FindProperty("rigidbody").objectReferenceValue = rigidbody;
            serialized.FindProperty("triggerCollider").objectReferenceValue = triggerCollider;
            serialized.FindProperty("physicsCollider").objectReferenceValue = physicsCollider;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            // AddComponent doesn't call Awake synchronously in Edit Mode, so force it
            var awakeMethod = typeof(ItemView).GetMethod("Awake", BindingFlags.NonPublic | BindingFlags.Instance)
                ?? throw new MissingMethodException(nameof(ItemView), "Awake");
            awakeMethod.Invoke(itemView, null);

            return itemView;
        }
    }
}

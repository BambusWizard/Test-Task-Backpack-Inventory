using System;
using Game.Contracts;
using Game.Contracts.Signals;
using Game.Items;
using UnityEngine;
using Zenject;

namespace Game.Player
{
    public class PlayerPresenter
    {
        private const float ReleaseItemDelay = 0.5f;

        private readonly SignalBus signalBus;

        public PlayerInventoryModel model { get; } = new ();

        public PlayerPresenter(SignalBus signalBus)
        {
            this.signalBus = signalBus;
        }

        public void Subscribe()
        {
            signalBus.Subscribe<ItemRemoveFromHandsSignal>(OnItemRemoveFromHands);
            signalBus.Subscribe<ItemAddToHandsSignal>(OnItemAddToHands);
            signalBus.Subscribe<ItemButtonUpSignal>(OnItemButtonUp);
            signalBus.Subscribe<ItemDragSignal>(OnItemDrag);
        }

        public void Unsubscribe()
        {
            signalBus.Unsubscribe<ItemRemoveFromHandsSignal>(OnItemRemoveFromHands);
            signalBus.Unsubscribe<ItemAddToHandsSignal>(OnItemAddToHands);
            signalBus.Unsubscribe<ItemButtonUpSignal>(OnItemButtonUp);
            signalBus.Unsubscribe<ItemDragSignal>(OnItemDrag);
        }

        private void OnItemRemoveFromHands(ItemRemoveFromHandsSignal signal)
        {
            if (model.itemInHand != null && model.itemInHand.item == signal.Item)
            {
                ReleaseItem(false);
            }
        }

        private void OnItemAddToHands(ItemAddToHandsSignal signal)
        {
            HoldItem(signal.Item, HoldingState.Holding, true);
        }

        // LMB is drag-only: a plain click that never became a drag does nothing here
        private void OnItemButtonUp(ItemButtonUpSignal signal)
        {
            switch (model.currentState)
            {
                case HoldingState.None:
                    break;
                case HoldingState.Holding:
                    ReleaseItem(false);
                    break;
                case HoldingState.Dragging:
                    ReleaseItem(false);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public void TryPickUpItem(GameObject item)
        {
            if (model.currentState != HoldingState.None)
                return;

            if (!item.TryGetComponent<ItemView>(out var itemView))
                return;

            if (!itemView.IsCanBeInteracted())
                return;

            HoldItem(item, HoldingState.Holding, true);
        }

        public string GetHoverPrompt(GameObject hoverTarget, bool isDragging)
        {
            if (isDragging || hoverTarget == null)
                return null;

            return hoverTarget.TryGetComponent<IHoverPromptProvider>(out var provider)
                ? provider.GetHoverPrompt(model.itemInHand?.item)
                : null;
        }
        
        public InteractionPromptView.CrosshairType GetHoverCrosshair(GameObject hoverTarget, bool isDragging)
        {
            if (isDragging || hoverTarget == null)
                return InteractionPromptView.CrosshairType.Default;

            return hoverTarget.TryGetComponent<IHoverPromptProvider>(out var provider)
                ? InteractionPromptView.CrosshairType.Drag
                : InteractionPromptView.CrosshairType.Default;
        }
        
        private void OnItemDrag(ItemDragSignal signal)
        {
            HoldItem(signal.Item, HoldingState.Dragging, false);
        }

        public void TryReleaseHeldItem()
        {
            if (model.itemInHand != null)
            {
                ReleaseItem(true);
            }
        }

        private void HoldItem(GameObject item, HoldingState state, bool isInHands)
        {
            model.itemInHand = new CachedItem(item);
            model.currentState = state;
            model.itemInHand.itemView.HandIn(isInHands);
        }

        private void ReleaseItem(bool isWaitForDelay)
        {
            if (model.itemInHand == null)
                return;

            // cooldown so the item can't be thrown right after pickup
            if (isWaitForDelay && Time.time < model.itemInHand.timer + ReleaseItemDelay)
                return;

            model.itemInHand.itemView.HandOut();
            model.currentState = HoldingState.None;
            model.itemInHand = null;
        }
    }
}

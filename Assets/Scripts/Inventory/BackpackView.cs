using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Game.Contracts;
using Game.Items;
using UnityEngine;
using UnityEngine.Events;
using Zenject;

namespace Game.Inventory
{
    public class BackpackView : MonoBehaviour, IHoverPromptProvider, IBackpackAttachmentView
    {
        [Header("Settings")]
        [SerializeField] private float attachDuration = 0.2f;
        [SerializeField] private float addPunchScale = 1.1f;
        [SerializeField] private float addPunchDuration = 0.2f;

        [Header("Slots")]
        [SerializeField] private int slotCount = 3;

        [Header("Visual attachment (optional, per ItemData asset)")]
        [SerializeField] private List<ItemAttachmentPoint> itemAttachments = new();

        [Header("References")]
        [SerializeField] private GameObject backpackUIPrefab;
        [SerializeField] private Transform backpackModel;

        [Header("Events")]
        [SerializeField] private UnityEvent<GameObject> OnItemAdd;
        [SerializeField] private UnityEvent<GameObject> OnItemRemove;

        [Inject] private SignalBus signalBus;
        [Inject] private DiContainer container;

        private BackpackUI backpackUI;
        private BackpackPresenter presenter;
        private readonly Dictionary<ItemData, GameObject> occupiedAttachmentPoints = new();

        public int SlotCount => slotCount;

        private void Awake()
        {
            var uniqueItems = itemAttachments.Select(x => x.itemData).ToHashSet();
            var slots = Enumerable.Range(0, slotCount).Select(_ => new BackpackSlot()).ToList();
            presenter = new BackpackPresenter(new BackpackModel(slots, uniqueItems), this, signalBus);
            backpackUI = SpawnUI();
        }

        // spawns its own UI, replacing any stale copy
        private BackpackUI SpawnUI()
        {
            var existing = GetComponentInChildren<BackpackUI>(true);
            if (existing != null)
            {
                Destroy(existing.gameObject);
            }

            var instance = container.InstantiatePrefab(backpackUIPrefab, transform);
            var ui = instance.GetComponent<BackpackUI>();
            ui.Initialize(this);
            return ui;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.isTrigger && other.CompareTag("Interactable"))
            {
                presenter.TryAddItem(other.gameObject);
            }
        }

        public void OpenUI(CachedItem item)
        {
            if (item == null)
            {
                backpackUI.RefreshSlots();
                backpackUI.SetVisibility(true);
                return;
            }

            presenter.TryAddItem(item.item);
        }

        public ItemData GetItem(int slotID)
        {
            return presenter.GetItemData(slotID);
        }

        public void RemoveItem(int slotID)
        {
            presenter.RemoveItem(slotID);
        }

        // attaches to a free ItemAttachmentPoint if one exists for this item, otherwise hides it inside
        public void AttachItem(GameObject item, ItemData itemData)
        {
            var itemTransform = item.transform;
            itemTransform.DOKill();

            var itemView = item.GetComponent<ItemView>();
            var attachmentPoint = FindFreeAttachmentPoint(itemData);

            if (attachmentPoint != null)
            {
                occupiedAttachmentPoints[itemData] = item;
                itemTransform.SetParent(attachmentPoint, true);
                itemTransform.DOLocalMove(Vector3.zero, attachDuration);
                itemTransform.DOLocalRotateQuaternion(Quaternion.identity, attachDuration);
                itemView.SetVisible(true);
            }
            else
            {
                itemTransform.SetParent(transform, true);
                itemTransform.localPosition = Vector3.zero;
                itemView.SetVisible(false);
            }

            PlayAddFeedback();
        }

        private void PlayAddFeedback()
        {
            backpackModel.DOKill();
            backpackModel.DOScale(addPunchScale, addPunchDuration).SetLoops(2, LoopType.Yoyo);
        }

        private Transform FindFreeAttachmentPoint(ItemData itemData)
        {
            if (occupiedAttachmentPoints.ContainsKey(itemData))
                return null;

            return itemAttachments.Find(x => x.itemData == itemData)?.attachmentPoint;
        }

        public void DetachItem(GameObject item)
        {
            var itemTransform = item.transform;
            itemTransform.DOKill();
            itemTransform.SetParent(null, true);

            var itemView = item.GetComponent<ItemView>();
            itemView.SetVisible(true);

            var itemData = itemView.GetItemData();
            if (occupiedAttachmentPoints.TryGetValue(itemData, out var occupant) && occupant == item)
                occupiedAttachmentPoints.Remove(itemData);
        }

        public string GetHoverPrompt(GameObject itemInHand)
        {
            if (itemInHand == null)
                return "[LMB] Открыть";

            if (!itemInHand.TryGetComponent<ItemView>(out var itemView))
                return null;

            var itemData = itemView.GetItemData();

            if (presenter.CanAccept(itemData))
                return "[LMB] Положить";

            if (presenter.IsAlreadyStored(itemData))
                return $"{itemData.itemName} уже в рюкзаке";

            if (presenter.IsFull())
                return "Нет свободного места";

            return null;
        }

        public void RaiseItemAdded(GameObject item) => OnItemAdd.Invoke(item);

        public void RaiseItemRemoved(GameObject item) => OnItemRemove.Invoke(item);
    }
}

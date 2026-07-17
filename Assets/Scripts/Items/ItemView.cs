using Game.Contracts;
using UnityEngine;
using Zenject;

namespace Game.Items
{
    public class ItemView : MonoBehaviour, IHoverPromptProvider
    {
        private const string HandItemLayerName = "Hand Item";

        [Header("Main")]
        [SerializeField] private ItemData itemData;
        [SerializeField] private Rigidbody rigidbody;

        [Header("Colliders")]
        [SerializeField] private Collider triggerCollider;
        [SerializeField] private Collider physicsCollider;

        [Inject] private SignalBus signalBus;

        private ItemPresenter presenter;
        private int defaultLayer;
        private int handItemLayer;

        private void Awake()
        {
            presenter = new ItemPresenter(gameObject, signalBus);
            defaultLayer = gameObject.layer;
            handItemLayer = LayerMask.NameToLayer(HandItemLayerName);
        }

        public bool IsCanBeAttached() => presenter.IsCanBeAttached;

        public bool IsCanBeInteracted() => presenter.IsCanBeInteracted;

        public ItemData GetItemData() => itemData;

        public void BackpackIn()
        {
            presenter.SetInBackpack(true);
            rigidbody.isKinematic = true;
            physicsCollider.enabled = false;
            triggerCollider.enabled = false;
        }

        public void BackpackOut()
        {
            presenter.SetInBackpack(false);
            rigidbody.isKinematic = false;
            physicsCollider.enabled = true;
        }

        public void HandIn(bool isHoldingInHand)
        {
            presenter.SetCanBeAttached(true);
            triggerCollider.enabled = !isHoldingInHand;

            if (isHoldingInHand)
            {
                physicsCollider.enabled = false;
            }

            SetLayer(isHoldingInHand ? handItemLayer : defaultLayer);
        }

        public void HandOut()
        {
            presenter.SetCanBeAttached(false);
            triggerCollider.enabled = false;
            physicsCollider.enabled = true;
            SetLayer(defaultLayer);
        }

        // hides the item when the backpack has no attachment point for it
        public void SetVisible(bool isVisible)
        {
            foreach (var itemRenderer in GetComponentsInChildren<Renderer>(true))
                itemRenderer.enabled = isVisible;
        }

        // held items render on the "Hand Item" camera only, so they don't clip into world geometry
        private void SetLayer(int layer)
        {
            foreach (var itemTransform in GetComponentsInChildren<Transform>(true))
                itemTransform.gameObject.layer = layer;
        }

        public string GetHoverPrompt(GameObject itemInHand) =>
            itemInHand == null && IsCanBeInteracted() ? "[E] Подобрать" : null;

        #region UnityEvents - InteractableObject
        public void OnItemDrag(CachedItem cachedItem)
        {
            // ignore if hand is already holding a different item
            if (cachedItem != null && cachedItem.item != gameObject)
                return;

            presenter.OnItemDrag();
        }

        public void OnItemUp(CachedItem cachedItem)
        {
            if (cachedItem != null && cachedItem.item != gameObject)
                return;

            presenter.OnItemButtonUp();
        }
        #endregion
    }
}

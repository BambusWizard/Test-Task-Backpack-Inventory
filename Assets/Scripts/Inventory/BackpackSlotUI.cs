using Game.Items;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Inventory
{
    // sits on the slot prefab root so EventSystem pointer events bubble up to it directly
    public class BackpackSlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private GameObject selection;
        [SerializeField] private Image icon;

        public int SlotID { get; private set; }
        public CanvasGroup CanvasGroup => canvasGroup;

        private BackpackUI owner;

        public void Initialize(BackpackUI owner, int slotID)
        {
            this.owner = owner;
            SlotID = slotID;

            if (selection != null)
                selection.SetActive(false);
        }

        // itemData is null for an empty slot, which hides the icon
        public void SetItem(ItemData itemData)
        {
            if (icon == null)
                return;

            icon.enabled = itemData != null && itemData.icon != null;
            icon.sprite = itemData?.icon;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (selection != null)
                selection.SetActive(true);

            owner.HandleSlotHoverEnter(SlotID);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (selection != null)
                selection.SetActive(false);

            owner.HandleSlotHoverExit(SlotID);
        }

        public void OnPointerClick(PointerEventData eventData) => owner.HandleSlotClick(SlotID);
    }
}

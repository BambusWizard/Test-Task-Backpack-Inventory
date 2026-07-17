using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Game.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

namespace Game.Inventory
{
    public class BackpackUI : MonoBehaviour
    {
        [Header("Slot generation")]
        [SerializeField] private RectTransform slotsContainer;
        [SerializeField] private GameObject slotPrefab;

        [Header("References")]
        [SerializeField] private Canvas mainCanvas;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TextMeshProUGUI itemName;
        [SerializeField] private TextMeshProUGUI itemWeight;
        [SerializeField] private Image itemIcon;

        [Inject] private ICameraProvider cameraProvider;
        [Inject] private ICursorService cursorService;
        [Inject] private IModalUIStack modalUIStack;

        private BackpackView backpackView;
        private readonly List<BackpackSlotUI> slots = new();
        private readonly List<RaycastResult> raycastResultsBuffer = new();
        private int lastSelectedSlot = -1;
        private Tween tweenUI;
        private bool suppressNextClick;

        public void Initialize(BackpackView view)
        {
            backpackView = view;

            GenerateSlots();

            // force-hide instantly so the prefab can stay visible/editable in Prefab Mode
            canvasGroup.alpha = 0f;
            SetCanvasVisibility(false);
        }

        private void GenerateSlots()
        {
            for (var i = slotsContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(slotsContainer.GetChild(i).gameObject);
            }

            slots.Clear();

            for (var i = 0; i < backpackView.SlotCount; i++)
            {
                var instance = Instantiate(slotPrefab, slotsContainer);
                var slotUI = instance.GetComponent<BackpackSlotUI>();
                slotUI.Initialize(this, i);
                slots.Add(slotUI);
            }
        }

        private void Update()
        {
            FaceActiveCamera();

            if (Input.GetKeyDown(KeyCode.Escape) && modalUIStack.IsTop(this))
            {
                SetVisibility(false);
                return;
            }

            // slots handle their own clicks via EventSystem, this just catches clicks outside them
            if (Input.GetMouseButtonUp(0) && modalUIStack.IsTop(this))
            {
                if (suppressNextClick)
                {
                    suppressNextClick = false;
                }
                else if (!IsPointerOverOwnUI())
                {
                    SetVisibility(false);
                }
            }
        }

        // IsPointerOverGameObject() would match any UI in the scene, so raycast and check it's our own canvas
        private bool IsPointerOverOwnUI()
        {
            if (EventSystem.current == null)
                return false;

            var pointerEventData = new PointerEventData(EventSystem.current) { position = Input.mousePosition };
            raycastResultsBuffer.Clear();
            EventSystem.current.RaycastAll(pointerEventData, raycastResultsBuffer);

            return raycastResultsBuffer.Any(result => result.gameObject.transform.IsChildOf(mainCanvas.transform));
        }

        private void FaceActiveCamera()
        {
            var playerCamera = cameraProvider.Active;
            if (playerCamera == null)
                return;

            if (mainCanvas.worldCamera != playerCamera)
                mainCanvas.worldCamera = playerCamera;

            transform.forward = playerCamera.transform.forward;
        }

        public void RefreshSlots()
        {
            foreach (var slot in slots)
            {
                var itemData = backpackView.GetItem(slot.SlotID);

                slot.CanvasGroup.alpha = itemData != null ? 1f : 0.5f;
                slot.SetItem(itemData);
            }
        }

        public void SetVisibility(bool isActive)
        {
            // already hidden, skip the hide animation
            if (!mainCanvas.enabled && !isActive)
                return;

            if (isActive && !mainCanvas.enabled)
                modalUIStack.Push(this);
            else if (!isActive)
                modalUIStack.Pop(this);

            FaceActiveCamera();

            canvasGroup.alpha = isActive ? 0f : 1f;
            var alpha = isActive ? 1f : 0f;
            var endActive = isActive;

            if (isActive)
            {
                // suppress the click that opened the UI so it doesn't also close it
                suppressNextClick = true;
                cursorService.EnableUIMode();
            }
            else
            {
                cursorService.EnableGameplayMode();
            }

            tweenUI.Kill();
            tweenUI = DOTween.Sequence()
                .AppendCallback(() => SetCanvasVisibility(true))
                .Append(canvasGroup.DOFade(alpha, 0.2f))
                .AppendCallback(() => SetCanvasVisibility(endActive))
                .Play();
        }

        private void SetCanvasVisibility(bool isActive)
        {
            mainCanvas.enabled = isActive;
            enabled = isActive;
        }

        public void HandleSlotHoverEnter(int slotID)
        {
            lastSelectedSlot = slotID;
            var itemData = backpackView.GetItem(slotID);
            if (itemData == null)
            {
                UpdateEmptyUI();
                return;
            }

            itemName.text = $"\"{itemData.itemName}\"";
            itemWeight.text = $"Вес: {itemData.weight:F2}";

            if (itemIcon != null)
            {
                itemIcon.enabled = itemData.icon != null;
                itemIcon.sprite = itemData.icon;
            }
        }

        public void HandleSlotHoverExit(int slotID)
        {
            if (lastSelectedSlot != slotID)
                return;

            lastSelectedSlot = -1;
            UpdateEmptyUI();
        }

        public void HandleSlotClick(int slotID)
        {
            var item = backpackView.GetItem(slotID);
            if (item == null)
                return;

            backpackView.RemoveItem(slotID);
            SetVisibility(false);
        }

        private void UpdateEmptyUI()
        {
            itemName.text = "Выберите предмет";
            itemWeight.text = string.Empty;

            if (itemIcon != null)
            {
                itemIcon.enabled = false;
                itemIcon.sprite = null;
            }
        }
    }
}

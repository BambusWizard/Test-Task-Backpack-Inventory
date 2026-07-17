using Game.Core;
using Game.Items;
using UnityEngine;
using Zenject;

namespace Game.Player
{
    public class PlayerView : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float interactionDistance = 2.5f;
        [SerializeField] private float itemFollowSpeed = 0.3f;

        [Header("Main")]
        [SerializeField] private Transform mainCamera;
        [SerializeField] private Transform dragPoint;
        [SerializeField] private Transform handPoint;

        [Header("UI")]
        [SerializeField] private GameObject interactionPromptPrefab;

        [Inject] private SignalBus signalBus;
        [Inject] private ICameraProvider cameraProvider;

        private PlayerPresenter presenter;
        private Camera mainCameraComponent;
        private InteractionPromptView interactionPrompt;
        private bool isPressedOnSomething;
        private bool isDraggingSomething;
        private InteractableObject pressedObject;
        private GameObject pressedGameObject;

        private void Awake()
        {
            presenter = new PlayerPresenter(signalBus);
            presenter.Subscribe();

            mainCameraComponent = mainCamera.GetComponent<Camera>();
            cameraProvider.Register(mainCameraComponent);

            interactionPrompt = Instantiate(interactionPromptPrefab, mainCamera).GetComponent<InteractionPromptView>();
        }

        private void OnDestroy()
        {
            presenter.Unsubscribe();
            cameraProvider.Unregister(mainCameraComponent);
        }

        private void Update()
        {
            // cursor unlocked means a UI panel is open, don't also interact with the world
            if (Cursor.lockState != CursorLockMode.Locked)
            {
                interactionPrompt.SetVisible(false);
                return;
            }

            interactionPrompt.SetVisible(true);

            var itemInHand = presenter.model.itemInHand;
            var isLookingAtInteractable = IsLookingAtObjectWithTag("Interactable", out var hitInfo);
            var hoverTarget = isLookingAtInteractable ? hitInfo.collider.gameObject : null;

            if (Input.GetKeyDown(KeyCode.E) && hoverTarget != null)
            {
                presenter.TryPickUpItem(hoverTarget);
            }

            if (Input.GetMouseButtonDown(0))
            {
                if (isLookingAtInteractable)
                {
                    pressedGameObject = hoverTarget;
                    pressedObject = hitInfo.collider.GetComponent<InteractableObject>();
                    pressedObject.onButtonDown.Invoke(itemInHand);
                    isPressedOnSomething = true;
                }
                else
                {
                    presenter.TryReleaseHeldItem();
                }
            }

            // drag starts once the player looks away from the pressed object
            if (Input.GetMouseButton(0) && isPressedOnSomething && !isDraggingSomething)
            {
                if (!isLookingAtInteractable || (hoverTarget && hoverTarget != pressedGameObject))
                {
                    pressedObject.onButtonDrag.Invoke(itemInHand);
                    isDraggingSomething = true;
                }
            }

            if (Input.GetMouseButtonUp(0) && isPressedOnSomething)
            {
                isPressedOnSomething = false;
                isDraggingSomething = false;
                pressedObject.onButtonUp.Invoke(itemInHand);
                pressedObject = null;
                pressedGameObject = null;
            }

            interactionPrompt.SetPrompt(presenter.GetHoverPrompt(hoverTarget, isDraggingSomething));
            interactionPrompt.SetCrosshair(presenter.GetHoverCrosshair(hoverTarget, isDraggingSomething));
        }

        private void FixedUpdate()
        {
            var model = presenter.model;

            if (model.currentState == HoldingState.Dragging)
            {
                model.itemInHand.rigidbody.linearVelocity = (dragPoint.position - model.itemInHand.rigidbody.position) * (1 / Time.fixedDeltaTime * itemFollowSpeed);
            }

            if (model.currentState == HoldingState.Holding)
            {
                model.itemInHand.rigidbody.linearVelocity = (handPoint.position - model.itemInHand.rigidbody.position) * (1 / Time.fixedDeltaTime * itemFollowSpeed);
                model.itemInHand.rigidbody.rotation = handPoint.rotation;
            }
        }

        private bool IsLookingAtObjectWithTag(string tagToCompare, out RaycastHit raycastHit)
        {
            raycastHit = new RaycastHit();

            if (Physics.Raycast(mainCamera.position, mainCamera.forward, out var hitInfo, interactionDistance) &&
                hitInfo.collider.CompareTag(tagToCompare))
            {
                raycastHit = hitInfo;
                return true;
            }

            return false;
        }
    }
}

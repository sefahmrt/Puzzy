using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Raycast Settings")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactionDistance = 3.5f;
    [SerializeField] private LayerMask interactableLayer;
    [SerializeField] private LayerMask obstructionLayer;

    public event Action<IInteractable> OnTargetChanged;

    private IInteractable currentTarget;
    private InteractableOutline currentOutline;
    private bool suppressOutlineUntilExit;
    private bool wasLockedLastFrame;

    private void Update()
    {
        if (currentTarget != null && currentTarget.IsLockedInteraction)
        {
            wasLockedLastFrame = true;
            ClearOutline();
            HandleLockedInput();
            return;
        }

        if (wasLockedLastFrame)
        {
            wasLockedLastFrame = false;
            suppressOutlineUntilExit = true;
            currentTarget = null;
            OnTargetChanged?.Invoke(null);
        }

        CheckForInteractable();
        HandleInteractionInput();
    }

    private void CheckForInteractable()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        LayerMask combinedMask = interactableLayer | obstructionLayer;

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance, combinedMask, QueryTriggerInteraction.Ignore))
        {
            int hitLayerMask = 1 << hit.collider.gameObject.layer;
            bool isInteractableLayer = (interactableLayer.value & hitLayerMask) != 0;

            if (isInteractableLayer)
            {
                IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();

                if (interactable != null)
                {
                    if (currentTarget != interactable)
                    {
                        ClearOutline();
                        suppressOutlineUntilExit = false;
                        currentTarget = interactable;

                        InteractableOutline outline = hit.collider.GetComponentInParent<InteractableOutline>();
                        if (outline != null)
                        {
                            currentOutline = outline;
                            currentOutline.SetOutline(true);
                        }

                        OnTargetChanged?.Invoke(currentTarget);
                    }
                    else if (!suppressOutlineUntilExit && currentOutline == null)
                    {
                        InteractableOutline outline = hit.collider.GetComponentInParent<InteractableOutline>();
                        if (outline != null)
                        {
                            currentOutline = outline;
                            currentOutline.SetOutline(true);
                        }
                    }
                    return;
                }
            }
        }

        if (currentTarget != null)
        {
            ClearOutline();
            suppressOutlineUntilExit = false;
            currentTarget = null;
            OnTargetChanged?.Invoke(null);
        }
    }

    private void HandleInteractionInput()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame && currentTarget != null)
        {
            currentTarget.Interact(this);

            if (currentTarget.IsLockedInteraction)
            {
                wasLockedLastFrame = true;
                ClearOutline();
            }

            OnTargetChanged?.Invoke(currentTarget);
        }
    }

    private void HandleLockedInput()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            currentTarget.Interact(this);
            wasLockedLastFrame = false;
            suppressOutlineUntilExit = true;
            OnTargetChanged?.Invoke(currentTarget);
        }
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            currentTarget.SecondaryInteract(this);
            wasLockedLastFrame = false;
            suppressOutlineUntilExit = true;
            OnTargetChanged?.Invoke(currentTarget);
        }
    }

    private void ClearOutline()
    {
        if (currentOutline != null)
        {
            currentOutline.SetOutline(false);
            currentOutline = null;
        }
    }
}
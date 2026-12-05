using System.Collections.Generic;
using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    [Header("Target Mechanism")]
    [SerializeField] private MonoBehaviour targetActivatable;

    [Header("Weight Settings")]
    [SerializeField] private float minimumRequiredMass = 1.5f;
    [SerializeField] private float playerSimulatedMass = 70f;

    [Header("Visual Feedback")]
    [SerializeField] private Transform plateVisual;
    [SerializeField] private float pressDepth = 0.08f;
    [SerializeField] private float pressSpeed = 10f;
    [SerializeField] private Renderer plateRenderer;
    [SerializeField] private Color inactiveColor = Color.red;
    [SerializeField] private Color activeColor = Color.green;

    private IActivatable activatable;
    private readonly HashSet<Collider> validObjectsOnPlate = new HashSet<Collider>();
    private Vector3 initialVisualLocalPos;
    private bool isPressed;

    private void Awake()
    {
        if (targetActivatable != null)
        {
            activatable = targetActivatable as IActivatable;
        }

        if (plateVisual != null)
        {
            initialVisualLocalPos = plateVisual.localPosition;
        }

        UpdateVisualColor(false);
    }

    private void Update()
    {
        if (plateVisual != null)
        {
            Vector3 targetPos = isPressed
                ? initialVisualLocalPos + Vector3.down * pressDepth
                : initialVisualLocalPos;

            plateVisual.localPosition = Vector3.Lerp(plateVisual.localPosition, targetPos, Time.deltaTime * pressSpeed);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger || !HasEnoughWeight(other))
        {
            return;
        }

        bool wasEmpty = validObjectsOnPlate.Count == 0;
        if (validObjectsOnPlate.Add(other) && wasEmpty)
        {
            SetPressedState(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (validObjectsOnPlate.Remove(other) && validObjectsOnPlate.Count == 0)
        {
            SetPressedState(false);
        }
    }

    private bool HasEnoughWeight(Collider other)
    {
        if (other.attachedRigidbody != null)
        {
            return other.attachedRigidbody.mass >= minimumRequiredMass;
        }

        if (other.TryGetComponent(out CharacterController _))
        {
            return playerSimulatedMass >= minimumRequiredMass;
        }

        return false;
    }

    private void SetPressedState(bool pressed)
    {
        isPressed = pressed;
        UpdateVisualColor(pressed);

        if (activatable == null) return;

        if (pressed)
            activatable.Activate();
        else
            activatable.Deactivate();
    }

    private void UpdateVisualColor(bool active)
    {
        if (plateRenderer != null)
        {
            plateRenderer.material.color = active ? activeColor : inactiveColor;
        }
    }
}
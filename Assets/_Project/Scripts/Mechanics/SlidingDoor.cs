using UnityEngine;

public class SlidingDoor : MonoBehaviour, IActivatable
{
    [Header("Movement Settings")]
    [SerializeField] private Vector3 openOffset = new Vector3(0f, 3f, 0f);
    [SerializeField] private float moveSpeed = 4f;

    [Header("Trigger Logic")]
    [SerializeField] private int requiredActivations = 1;

    [Header("Status Light")]
    [SerializeField] private Renderer statusLightRenderer;
    [SerializeField] private Color lockedColor = Color.red;
    [SerializeField] private Color unlockedColor = Color.green;

    private Vector3 closedPosition;
    private Vector3 targetPosition;
    private int currentActivations;

    private void Awake()
    {
        closedPosition = transform.position;
        targetPosition = closedPosition;
        UpdateStatusLight(false);
    }

    private void Update()
    {
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * moveSpeed);
    }

    public void Activate()
    {
        currentActivations++;
        UpdateDoorState();
    }

    public void Deactivate()
    {
        currentActivations = Mathf.Max(0, currentActivations - 1);
        UpdateDoorState();
    }

    private void UpdateDoorState()
    {
        bool isOpen = currentActivations >= requiredActivations;
        targetPosition = isOpen ? closedPosition + openOffset : closedPosition;
        UpdateStatusLight(isOpen);
    }

    private void UpdateStatusLight(bool isOpen)
    {
        if (statusLightRenderer == null) return;

        Color targetColor = isOpen ? unlockedColor : lockedColor;
        statusLightRenderer.material.color = targetColor;

        if (statusLightRenderer.material.HasProperty("_EmissionColor"))
        {
            statusLightRenderer.material.SetColor("_EmissionColor", targetColor * 2f);
        }
    }
}
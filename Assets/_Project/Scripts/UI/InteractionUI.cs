using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InteractionUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInteraction playerInteraction;
    [SerializeField] private Image crosshairImage;
    [SerializeField] private TextMeshProUGUI promptText;

    [Header("Crosshair Style")]
    [SerializeField] private Color normalColor = new Color(1f, 1f, 1f, 0.6f);
    [SerializeField] private Color interactColor = new Color(1f, 0.85f, 0.2f, 1f);
    [SerializeField] private float normalScale = 1f;
    [SerializeField] private float interactScale = 1.6f;

    private void OnEnable()
    {
        playerInteraction.OnTargetChanged += UpdateUI;
    }

    private void OnDisable()
    {
        playerInteraction.OnTargetChanged -= UpdateUI;
    }

    private void Start()
    {
        UpdateUI(null);
    }

    private void UpdateUI(IInteractable target)
    {
        bool hasTarget = target != null;

        crosshairImage.color = hasTarget ? interactColor : normalColor;
        crosshairImage.transform.localScale = Vector3.one * (hasTarget ? interactScale : normalScale);

        if (hasTarget)
        {
            promptText.text = target.InteractionPrompt;
            promptText.gameObject.SetActive(true);
        }
        else
        {
            promptText.gameObject.SetActive(false);
        }
    }
}
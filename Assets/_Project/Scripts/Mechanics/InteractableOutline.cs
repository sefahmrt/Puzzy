using UnityEngine;

public class InteractableOutline : MonoBehaviour
{
    [SerializeField] private GameObject outlineObject;

    private void Awake()
    {
        if (outlineObject != null)
        {
            outlineObject.SetActive(false);
        }
    }

    public void SetOutline(bool active)
    {
        if (outlineObject != null && outlineObject.activeSelf != active)
        {
            outlineObject.SetActive(active);
        }
    }
}
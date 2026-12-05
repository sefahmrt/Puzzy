using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GrabbableObject : MonoBehaviour, IInteractable
{
    [Header("Grab Settings")]
    [SerializeField] private string objectName = "Nesne";
    [SerializeField] private float holdDistance = 2.2f;
    [SerializeField] private float minHoldDistance = 1.15f;
    [SerializeField] private float followSpeed = 20f;
    [SerializeField] private float throwForce = 14f;

    [Header("Collision & Wall Protection")]
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private float castRadius = 0.25f;
    [SerializeField] private float wallOffset = 0.15f;
    [SerializeField] private float maxBreakDistance = 3.5f;

    [Header("Animation Feedback")]
    [SerializeField] private Animator objectAnimator;
    [SerializeField] private string heldBoolParameter = "IsHeld";

    private Rigidbody objectRigidbody;
    private Transform holderCamera;
    private RigidbodyInterpolation defaultInterpolation;
    private int heldParamHash;
    private bool isHeld;

    public string InteractionPrompt => isHeld ? $"{objectName}\nDrop [E]\nThrow [Left Click]" : $"{objectName}\nPick Up [E]";
    public bool IsLockedInteraction => isHeld;

    private void Awake()
    {
        objectRigidbody = GetComponent<Rigidbody>();
        defaultInterpolation = objectRigidbody.interpolation;
        heldParamHash = Animator.StringToHash(heldBoolParameter);
    }

    public void Interact(PlayerInteraction interactor)
    {
        if (isHeld)
        {
            Drop();
        }
        else
        {
            Camera cam = interactor.GetComponentInChildren<Camera>();
            PickUp(cam.transform);
        }
    }

    public void SecondaryInteract(PlayerInteraction interactor)
    {
        if (!isHeld || holderCamera == null)
        {
            return;
        }

        Vector3 throwDirection = holderCamera.forward;
        Drop();
        objectRigidbody.AddForce(throwDirection * throwForce, ForceMode.Impulse);
    }

    private void PickUp(Transform cameraTransform)
    {
        isHeld = true;
        holderCamera = cameraTransform;

        objectRigidbody.useGravity = false;
        objectRigidbody.interpolation = RigidbodyInterpolation.Interpolate;
        objectRigidbody.linearDamping = 10f;
        objectRigidbody.angularDamping = 10f;

        if (objectAnimator != null)
        {
            objectAnimator.SetBool(heldParamHash, true);
        }
    }

    public void Drop()
    {
        if (!isHeld)
        {
            return;
        }

        isHeld = false;
        holderCamera = null;

        objectRigidbody.useGravity = true;
        objectRigidbody.interpolation = defaultInterpolation;
        objectRigidbody.linearDamping = 0.05f;
        objectRigidbody.angularDamping = 0.05f;

        if (objectAnimator != null)
        {
            objectAnimator.SetBool(heldParamHash, false);
        }
    }

    private void FixedUpdate()
    {
        if (!isHeld || holderCamera == null)
        {
            return;
        }

        if (Physics.Linecast(holderCamera.position, objectRigidbody.worldCenterOfMass, wallLayer, QueryTriggerInteraction.Ignore))
        {
            Drop();
            return;
        }

        float currentDistance = holdDistance;
        Ray ray = new Ray(holderCamera.position, holderCamera.forward);

        if (Physics.SphereCast(ray, castRadius, out RaycastHit hit, holdDistance, wallLayer, QueryTriggerInteraction.Ignore))
        {
            currentDistance = Mathf.Max(minHoldDistance, hit.distance - wallOffset);
        }

        Vector3 targetPosition = holderCamera.position + holderCamera.forward * currentDistance;
        Vector3 direction = targetPosition - objectRigidbody.position;

        if (direction.sqrMagnitude > maxBreakDistance * maxBreakDistance)
        {
            Drop();
            return;
        }

        Vector3 desiredVelocity = direction * followSpeed;
        objectRigidbody.linearVelocity = Vector3.Lerp(objectRigidbody.linearVelocity, desiredVelocity, Time.fixedDeltaTime * 25f);
    }
}
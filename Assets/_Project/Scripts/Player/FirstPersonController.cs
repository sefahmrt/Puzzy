using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;
    [SerializeField] private float acceleration = 14f;
    [SerializeField] private float jumpHeight = 1.2f;
    [SerializeField] private float gravity = -20f;

    [Header("Look Settings")]
    [SerializeField] private Transform cameraHolder;
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private float maxLookAngle = 85f;

    private CharacterController characterController;
    private Vector3 currentHorizontalVelocity;
    private Vector3 verticalVelocity;
    private float verticalRotation;
    private bool isCursorLocked = true;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        SetCursorLock(true);
    }

    private void Update()
    {
        HandleCursorToggle();

        if (!isCursorLocked)
        {
            return;
        }

        HandleLook();
        HandleMovement();
    }

    private void HandleLook()
    {
        if (Mouse.current == null)
        {
            return;
        }

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        float horizontalLook = mouseDelta.x * mouseSensitivity;
        transform.Rotate(Vector3.up * horizontalLook);

        verticalRotation -= mouseDelta.y * mouseSensitivity;
        verticalRotation = Mathf.Clamp(verticalRotation, -maxLookAngle, maxLookAngle);
        cameraHolder.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
    }

    private void HandleMovement()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        Vector2 inputVector = Vector2.zero;
        if (Keyboard.current.wKey.isPressed) inputVector.y += 1f;
        if (Keyboard.current.sKey.isPressed) inputVector.y -= 1f;
        if (Keyboard.current.dKey.isPressed) inputVector.x += 1f;
        if (Keyboard.current.aKey.isPressed) inputVector.x -= 1f;

        if (inputVector.sqrMagnitude > 1f)
        {
            inputVector.Normalize();
        }

        bool isSprinting = Keyboard.current.leftShiftKey.isPressed;
        float targetSpeed = isSprinting ? sprintSpeed : walkSpeed;

        Vector3 targetDirection = (transform.right * inputVector.x + transform.forward * inputVector.y) * targetSpeed;
        currentHorizontalVelocity = Vector3.Lerp(currentHorizontalVelocity, targetDirection, acceleration * Time.deltaTime);

        if (characterController.isGrounded && verticalVelocity.y < 0f)
        {
            verticalVelocity.y = -2f;
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame && characterController.isGrounded)
        {
            verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        verticalVelocity.y += gravity * Time.deltaTime;

        Vector3 finalVelocity = currentHorizontalVelocity + verticalVelocity;
        characterController.Move(finalVelocity * Time.deltaTime);
    }

    private void HandleCursorToggle()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            SetCursorLock(!isCursorLocked);
        }
    }

    public void SetCursorLock(bool locked)
    {
        isCursorLocked = locked;
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
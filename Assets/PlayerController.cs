using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    // Input action asset containing the Player action map.
    [Header("Input")]
    public InputActionAsset inputActions;

    // Movement settings.
    [Header("Movement")]
    public float walkSpeed = 2f;
    public float sprintMultiplier = 2f;

    // Look settings.
    [Header("Look")]
    public float lookSensitivity = 1f;
    public Transform cameraTransform;

    private CharacterController characterController;
    private InputAction moveAction;
    private InputAction lookAction;
    private InputAction sprintAction;

    private float verticalRotation = 0f;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();

        if (inputActions == null)
        {
            Debug.LogError("InputActionAsset not assigned on PlayerController.");
            enabled = false;
            return;
        }

        var playerMap = inputActions.FindActionMap("Player");
        if (playerMap == null)
        {
            Debug.LogError("Player action map not found in InputActionAsset.");
            enabled = false;
            return;
        }

        moveAction = playerMap.FindAction("Move");
        if (moveAction == null)
        {
            Debug.LogError("Move action not found in Player action map.");
            enabled = false;
            return;
        }

        lookAction = playerMap.FindAction("Look");
        if (lookAction == null)
        {
            Debug.LogError("Look action not found in Player action map.");
            enabled = false;
            return;
        }

        sprintAction = playerMap.FindAction("Sprint");
        if (sprintAction == null)
        {
            Debug.LogError("Sprint action not found in Player action map.");
            enabled = false;
            return;
        }

        moveAction.Enable();
        lookAction.Enable();
        sprintAction.Enable();
    }

    private void Update()
    {
        HandleMovement();
        HandleLook();
    }

    private void HandleMovement()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();
        Vector3 direction = (transform.forward * input.y + transform.right * input.x).normalized;

        float speed = walkSpeed;
        if (sprintAction.IsPressed())
        {
            speed *= sprintMultiplier;
        }

        // SimpleMove applies gravity automatically.
        characterController.SimpleMove(direction * speed);
    }

    private void HandleLook()
    {
        Vector2 lookDelta = lookAction.ReadValue<Vector2>() * lookSensitivity;

        // Horizontal rotation (player body).
        transform.Rotate(Vector3.up, lookDelta.x);

        // Vertical rotation (camera).
        verticalRotation -= lookDelta.y;
        verticalRotation = Mathf.Clamp(verticalRotation, -80f, 80f);
        if (cameraTransform != null)
        {
            cameraTransform.localEulerAngles = new Vector3(verticalRotation, 0f, 0f);
        }
    }
}

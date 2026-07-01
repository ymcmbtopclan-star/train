using UnityEngine;
using UnityEngine.InputSystem;

// Handles interaction via raycast and calls Interact() on hit objects.
[RequireComponent(typeof(Camera))]
public class PlayerInteraction : MonoBehaviour
{
    [Header("Input")]
    public InputActionAsset inputActions;

    [Header("Interaction Settings")]
    public float interactionDistance = 3f;
    public LayerMask interactableLayerMask = ~0; // Default to everything.

    [Header("References")]
    public Camera playerCamera;

    private InputAction interactAction;

    private void Awake()
    {
        if (inputActions == null)
        {
            Debug.LogError("InputActionAsset not assigned on PlayerInteraction.");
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

        interactAction = playerMap.FindAction("Interact");
        if (interactAction == null)
        {
            Debug.LogError("Interact action not found in Player action map.");
            enabled = false;
            return;
        }

        interactAction.Enable();

        if (playerCamera == null)
        {
            playerCamera = GetComponent<Camera>();
        }
    }

    private void Update()
    {
        // Using performed/triggered to detect interaction.
        if (interactAction.triggered)
        {
            PerformInteraction();
        }
    }

    private void PerformInteraction()
    {
        if (playerCamera == null)
        {
            Debug.LogWarning("PlayerInteraction: No camera assigned for raycast.");
            return;
        }

        Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hitInfo, interactionDistance, interactableLayerMask))
        {
            // Call Interact method on the hit object if it exists.
            // Using SendMessage to avoid requiring a specific interface.
            hitInfo.collider.gameObject.SendMessage("Interact", SendMessageOptions.DontRequireReceiver);
        }
    }
}

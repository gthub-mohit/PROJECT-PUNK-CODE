using UnityEngine;
using Game.Core;

namespace Game.Stubs
{
    // Ye sirf testing ke liye basic white capsule player hai.
    // Jab tak asli player controller ready nahi hota, sab isse apna feature test karenge.
    [RequireComponent(typeof(CharacterController))]
    public class PlayerStub : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float gravity = -9.81f;

        [Header("Mouse Look Settings")]
        [SerializeField] private Transform playerCamera;
        [SerializeField] private float mouseSensitivity = 2f;
        [SerializeField] private float maxLookAngle = 80f;

        [Header("Interaction Settings")]
        [SerializeField] private float interactRange = 2.5f;
        [SerializeField] private LayerMask interactLayer = ~0; // By default sab layers check karega

        private CharacterController controller;
        private float verticalVelocity;
        private float pitch;
        private IInteractable currentTarget;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();

            // Cursor ko screen ke beech mein lock karne ke liye
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            HandleLook();
            HandleMovement();
            HandleInteraction();
        }

        private void HandleLook()
        {
            if (playerCamera == null) return;

            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            // Left-right body ghumana
            transform.Rotate(Vector3.up * mouseX);

            // Up-down sirf camera ghumana (neck clamp ke saath)
            pitch -= mouseY;
            pitch = Mathf.Clamp(pitch, -maxLookAngle, maxLookAngle);
            playerCamera.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private void HandleMovement()
        {
            float moveX = Input.GetAxis("Horizontal");
            float moveZ = Input.GetAxis("Vertical");

            Vector3 move = transform.right * moveX + transform.forward * moveZ;
            controller.Move(move * (moveSpeed * Time.deltaTime));

            // Simple gravity taaki capsule hawa mein na taira rahe
            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;

            verticalVelocity += gravity * Time.deltaTime;
            controller.Move(Vector3.up * (verticalVelocity * Time.deltaTime));
        }

        private void HandleInteraction()
        {
            if (playerCamera == null) return;

            Ray ray = new Ray(playerCamera.position, playerCamera.forward);
            IInteractable foundTarget = null;
            Vector3 hitPoint = Vector3.zero;

            if (Physics.Raycast(ray, out RaycastHit hit, interactRange, interactLayer))
            {
                foundTarget = hit.collider.GetComponentInParent<IInteractable>();
                hitPoint = hit.point;
            }

            // Agar target badla hai, toh event fire karo (Prompt UI ke liye)
            if (foundTarget != currentTarget)
            {
                currentTarget = foundTarget;
                GameEvents.RaiseInteractionTargetChanged(currentTarget);
            }

            // E dabane par interact karo
            if (currentTarget != null && Input.GetKeyDown(KeyCode.E))
            {
                InteractionContext context = new InteractionContext(gameObject, hitPoint);

                if (currentTarget.CanInteract(context))
                {
                    currentTarget.Interact(context);
                    GameEvents.RaiseInteractableUsed(currentTarget, gameObject);
                }
            }
        }
    }
}
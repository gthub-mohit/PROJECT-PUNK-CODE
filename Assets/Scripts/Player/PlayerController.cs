using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        public float walkSpeed = 5f;
        public float sprintSpeed = 9f;
        public float jumpHeight = 2f;
        public float gravity = -20f;

        [Header("Camera")]
        public Transform cameraPivot;
        public float mouseSensitivity = 2f;
        public float minLookAngle = -35f;
        public float maxLookAngle = 60f;

        private CharacterController controller;
        private float verticalVelocity;
        private float xRotation = 0f;

        private void Start()
        {
            controller = GetComponent<CharacterController>();

            // Lock mouse cursor
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            HandleCamera();
            HandleMovement();
        }

        private void HandleCamera()
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            // Rotate player horizontally
            transform.Rotate(Vector3.up * mouseX);

            // Rotate camera vertically
            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, minLookAngle, maxLookAngle);

            cameraPivot.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        }

        private void HandleMovement()
        {
            // Get keyboard input
            float x = Input.GetAxisRaw("Horizontal");
            float z = Input.GetAxisRaw("Vertical");

            // Camera-relative movement
            Vector3 forward = transform.forward;
            Vector3 right = transform.right;

            Vector3 moveDirection = (forward * z + right * x).normalized;

            // Sprint
            float currentSpeed = Input.GetKey(KeyCode.LeftShift)
                ? sprintSpeed
                : walkSpeed;

            // Jump
            if (controller.isGrounded && verticalVelocity < 0)
            {
                verticalVelocity = -2f;
            }

            if (Input.GetKeyDown(KeyCode.Space) && controller.isGrounded)
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }

            // Apply gravity
            verticalVelocity += gravity * Time.deltaTime;

            // Combine horizontal and vertical movement
            Vector3 velocity = moveDirection * currentSpeed;
            velocity.y = verticalVelocity;

            controller.Move(velocity * Time.deltaTime);
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        private void OnDisable()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}

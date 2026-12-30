using UnityEngine;
using Game.Core;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Game.Pickup
{
    public class CubePickup : MonoBehaviour, IInteractable
    {
        [Header("References")]
        [SerializeField] private Rigidbody rb;
        [SerializeField] private Transform holdPoint;

        [Header("Settings")]
        [SerializeField] private float throwForce = 10f;
        [SerializeField] private float interactCooldown = 0.25f;
        [SerializeField] private KeyCode throwKey = KeyCode.Q;
        [SerializeField] private string pickUpPrompt = "Press E to Pick Up";
        [SerializeField] private string dropPrompt = "Press E to Drop | Q to Throw";

        private bool isHeld = false;
        private float nextInteractTime = 0f;

        public string PromptText => isHeld ? dropPrompt : pickUpPrompt;

        private void Awake()
        {
            if (rb == null)
                rb = GetComponent<Rigidbody>();
        }

        private void Update()
        {
            if (IsThrowPressed())
            {
                Debug.Log("Q dabaya! isHeld = " + isHeld);
                if (isHeld)
                {
                    ThrowCube();
                }
            }
        }

        private bool IsThrowPressed()
        {
            bool pressed = false;
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
                pressed = true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(throwKey))
                pressed = true;
#endif
            return pressed;
        }

        public bool CanInteract(InteractionContext context)
        {
            return holdPoint != null && rb != null && Time.time >= nextInteractTime;
        }

        public void Interact(InteractionContext context)
        {
            if (Time.time < nextInteractTime)
                return;

            nextInteractTime = Time.time + interactCooldown;

            if (!isHeld)
                PickUp();
            else
                Drop();
        }

        private void PickUp()
        {
            isHeld = true;
            rb.isKinematic = true;
            rb.useGravity = false;
            transform.SetParent(holdPoint);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
        }

        private void Drop()
        {
            isHeld = false;
            transform.SetParent(null);
            rb.isKinematic = false;
            rb.useGravity = true;
        }

        private void ThrowCube()
        {
            Vector3 throwDir = (holdPoint.forward + Vector3.up * 0.2f).normalized;
            Drop();
            rb.WakeUp();
            rb.AddForce(throwDir * throwForce, ForceMode.Impulse);
            Debug.Log("Cube thrown! Force = " + throwForce);
        }
    }
}
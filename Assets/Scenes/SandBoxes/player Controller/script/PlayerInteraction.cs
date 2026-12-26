
using UnityEngine;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Raycast Settings")]
    public Camera playerCamera;
    public float rayDistance = 10f;
    public float interactDistance = 3f;

    [Header("UI")]
    public TMP_Text interactionPrompt;

    private Interactable currentObject;

    void Start()
    {
        if (interactionPrompt != null)
        {
            interactionPrompt.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        FindInteractable();

        if (currentObject != null && Input.GetKeyDown(KeyCode.E))
        {
            currentObject.Interact();
        }
    }

    void FindInteractable()
    {
        currentObject = null;

        if (playerCamera == null || interactionPrompt == null)
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, rayDistance))
        {
            Interactable obj =
                hit.collider.GetComponentInParent<Interactable>();

            if (obj != null)
            {
                Vector3 closestPoint =
                    hit.collider.ClosestPoint(transform.position);

                float distance =
                    Vector3.Distance(transform.position, closestPoint);

                if (distance <= interactDistance)
                {
                    currentObject = obj;
                }
            }
        }

        interactionPrompt.gameObject.SetActive(
            currentObject != null
        );
    }
}

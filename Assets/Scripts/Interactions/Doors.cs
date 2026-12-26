using UnityEngine;
using Game.Core;

public class Doors : MonoBehaviour , IInteractable
{
    public float openAngle = 90f;
    public float openSpeed = 5f;
    public bool isLocked = false;
    private bool isOpen = false;
    private Quaternion closedRotation;
    private Quaternion openRotation;

    public string PromptText
    {
        get
        {
            if (isLocked) return "Locked";
            if (isOpen) return "Close Door";
            return "Open Door";
        }
    }
    void Start()
    {
        closedRotation = transform.localRotation;
        openRotation = closedRotation * Quaternion.Euler(0f , openAngle , 0f);
    }
    void Update()
    {
        Quaternion target = closedRotation;
        if (isOpen) target = openRotation;
        transform.localRotation = Quaternion.Slerp(transform.localRotation , target , Time.deltaTime * openSpeed);
    }
    public bool CanInteract(InteractionContext Context)
    {
        return !isLocked;
    }
    public void Interact(InteractionContext Context)
    {
        isOpen = !isOpen;
    }
}

using UnityEngine;
using Game.Core;
using TMPro;

public class InteractionPromptUI : MonoBehaviour
{
    public TextMeshProUGUI promptText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (promptText != null) promptText.gameObject.SetActive(false);
    }
    void OnEnable()
    {
        GameEvents.OnInteractionTargetChanged += ShowPrompt;
        GameEvents.OnInteractableUsed += RefreshPrompt;
    }
    void OnDisable()
    {
        GameEvents.OnInteractionTargetChanged -= ShowPrompt;
        GameEvents.OnInteractableUsed -= RefreshPrompt;
    }
    void ShowPrompt(IInteractable target)
    {
        if (promptText  == null) return;
        if (target == null)
        {
            promptText.gameObject.SetActive(false);
        }
        else
        {
            if (target.PromptText == "Locked")
            {
                promptText.text = target.PromptText;
            }
            else
            {
                promptText.text = "[E] " + target.PromptText;
            }
            promptText.gameObject.SetActive(true);
        }
    }
    void RefreshPrompt(IInteractable target , GameObject player)
    {
        ShowPrompt(target);
    }
}

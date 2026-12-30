using UnityEngine;
using Game.Core;
using TMPro;

namespace Game.Interactions
{
    public class InteractionPromptUI : MonoBehaviour
    {
        public TextMeshProUGUI promptText;

        private void Start()
        {
            if (promptText != null) promptText.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            GameEvents.OnInteractionTargetChanged += ShowPrompt;
            GameEvents.OnInteractableUsed += RefreshPrompt;
        }

        private void OnDisable()
        {
            GameEvents.OnInteractionTargetChanged -= ShowPrompt;
            GameEvents.OnInteractableUsed -= RefreshPrompt;
        }

        private void ShowPrompt(IInteractable target)
        {
            if (promptText == null) return;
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

        private void RefreshPrompt(IInteractable target, GameObject player)
        {
            ShowPrompt(target);
        }
    }
}

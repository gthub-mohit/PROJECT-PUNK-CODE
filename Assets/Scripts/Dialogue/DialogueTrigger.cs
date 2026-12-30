using UnityEngine;
using Game.Core;

namespace Game.Dialogue
{
    public class DialogueTrigger : MonoBehaviour, IInteractable
    {
        [Header("Dialogue Settings")]
        [SerializeField] private DialogueSO dialogueData;
        [SerializeField] private DialogueRunner dialogueRunner;

        [Header("Interaction Settings")]
        [SerializeField] private string promptText = "Talk";

        public string PromptText => promptText;

        private void Awake()
        {
            if (dialogueData == null)
            {
                Debug.LogError(
                    $"DialogueTrigger on {gameObject.name}: Dialogue Data is missing!",
                    this
                );
            }

            if (dialogueRunner == null)
            {
                Debug.LogError(
                    $"DialogueTrigger on {gameObject.name}: Dialogue Runner is missing!",
                    this
                );
            }
        }

        public bool CanInteract(InteractionContext context)
        {
            if (dialogueData == null || dialogueRunner == null)
                return false;

            return !dialogueRunner.IsDialogueActive;
        }

        public void Interact(InteractionContext context)
        {
            if (!CanInteract(context))
                return;

            dialogueRunner.StartDialogue(dialogueData);
        }
    }
}

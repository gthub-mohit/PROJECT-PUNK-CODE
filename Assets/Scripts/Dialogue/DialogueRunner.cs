using System;
using UnityEngine;

namespace Game.Dialogue
{
    public class DialogueRunner : MonoBehaviour
    {
        [Header("Dialogue Data")]
        [SerializeField] private DialogueSO currentDialogue;

        private int currentNodeIndex;
        private bool isDialogueActive;
        public bool IsDialogueActive => isDialogueActive;

        // Notifies other scripts when the current dialogue node changes.
        public event Action<DialogueNode> OnNodeChanged;

        // Notifies other scripts when the conversation ends.
        public event Action OnDialogueEnded;

        // Starts a conversation using the supplied DialogueSO asset.
        public void StartDialogue(DialogueSO dialogue)
        {
            if (isDialogueActive)
            {
                Debug.LogWarning("A dialogue is already active!");
                return;
            }

            if (dialogue == null ||
                dialogue.nodes == null ||
                dialogue.nodes.Count == 0)
            {
                Debug.LogError(
                    "Dialogue asset is missing or contains no nodes!"
                );
                return;
            }

            if (dialogue.nodes[0] == null)
            {
                Debug.LogError("The first dialogue node is missing!");
                return;
            }

            currentDialogue = dialogue;
            currentNodeIndex = 0;
            isDialogueActive = true;

            DisplayCurrentNode();
        }

        // Returns the currently active dialogue node.
        private DialogueNode GetCurrentNode()
        {
            if (!isDialogueActive)
            {
                Debug.LogWarning("No dialogue is currently active!");
                return null;
            }

            if (currentDialogue == null ||
                currentDialogue.nodes == null)
            {
                Debug.LogError("Dialogue data is missing!");
                return null;
            }

            if (currentNodeIndex < 0 ||
                currentNodeIndex >= currentDialogue.nodes.Count)
            {
                Debug.LogError("Invalid dialogue node index!");
                return null;
            }

            DialogueNode node = currentDialogue.nodes[currentNodeIndex];

            if (node == null)
            {
                Debug.LogError("Current dialogue node is missing!");
                return null;
            }

            return node;
        }

        // Notifies the UI when a new dialogue node should be displayed.
        private void DisplayCurrentNode()
        {
            DialogueNode node = GetCurrentNode();

            if (node == null)
            {
                EndDialogue();
                return;
            }

            OnNodeChanged?.Invoke(node);
        }

        // Moves to the next node in a linear dialogue path.
        public void ContinueDialogue()
        {
            DialogueNode currentNode = GetCurrentNode();

            if (currentNode == null)
                return;

            if (currentNode.choices != null &&
                currentNode.choices.Count > 0)
            {
                Debug.LogWarning(
                    "This dialogue node has choices. Select a choice instead."
                );

                return;
            }

            if (currentNode.nextNodeIndex == -1)
            {
                EndDialogue();
                return;
            }

            if (currentNode.nextNodeIndex < 0 ||
                currentNode.nextNodeIndex >= currentDialogue.nodes.Count)
            {
                Debug.LogError("Next dialogue node index is invalid!");
                return;
            }

            if (currentDialogue.nodes[currentNode.nextNodeIndex] == null)
            {
                Debug.LogError("The next dialogue node is missing!");
                return;
            }

            currentNodeIndex = currentNode.nextNodeIndex;

            DisplayCurrentNode();
        }

        // Processes the player's selected dialogue choice.
        public void SelectChoice(int choiceIndex)
        {
            DialogueNode currentNode = GetCurrentNode();

            if (currentNode == null)
                return;

            if (currentNode.choices == null ||
                currentNode.choices.Count == 0)
            {
                Debug.LogWarning(
                    "This dialogue node has no choices."
                );

                return;
            }

            if (choiceIndex < 0 ||
                choiceIndex >= currentNode.choices.Count)
            {
                Debug.LogError("Invalid dialogue choice index!");
                return;
            }

            DialogueChoice selectedChoice = currentNode.choices[choiceIndex];

            if (selectedChoice == null)
            {
                Debug.LogError("Selected dialogue choice is missing!");
                return;
            }

            if (selectedChoice.nextNodeIndex == -1)
            {
                EndDialogue();
                return;
            }

            if (selectedChoice.nextNodeIndex < 0 ||
                selectedChoice.nextNodeIndex >= currentDialogue.nodes.Count)
            {
                Debug.LogError(
                    "Selected choice points to an invalid dialogue node!"
                );

                return;
            }

            if (currentDialogue.nodes[selectedChoice.nextNodeIndex] == null)
            {
                Debug.LogError(
                    "Selected choice points to a missing dialogue node!"
                );

                return;
            }

            currentNodeIndex = selectedChoice.nextNodeIndex;

            DisplayCurrentNode();
        }

        // Ends the active conversation and notifies subscribed scripts.
        private void EndDialogue()
        {
            if (!isDialogueActive)
                return;

            currentDialogue = null;
            currentNodeIndex = 0;
            isDialogueActive = false;

            OnDialogueEnded?.Invoke();

            Debug.Log("Dialogue ended.");
        }
    }
}

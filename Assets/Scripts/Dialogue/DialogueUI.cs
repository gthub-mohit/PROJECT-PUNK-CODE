using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Game.Dialogue
{
    public class DialogueUI : MonoBehaviour
    {
        [Header("Dialogue System")]
        [SerializeField] private DialogueRunner dialogueRunner;

        [Header("Dialogue UI References")]
        [SerializeField] private GameObject dialoguePanel;
        [SerializeField] private TMP_Text speakerNameText;
        [SerializeField] private TMP_Text dialogueBodyText;
        [SerializeField] private Button continueButton;

        [Header("Choice UI References")]
        [SerializeField] private Transform choicesContainer;
        [SerializeField] private Button choiceButtonPrefab;

        [Header("Typewriter Settings")]
        [SerializeField] private float typewriterSpeed = 0.03f;

        private Coroutine typewriterCoroutine;

        private bool isTyping;
        private DialogueNode currentNode;

        // --------------------------------------------------
        // INITIALIZATION
        // --------------------------------------------------

        private void Awake()
        {
            if (dialoguePanel != null)
            {
                dialoguePanel.SetActive(false);
            }

            if (continueButton != null)
            {
                continueButton.onClick.AddListener(OnContinueClicked);
            }

            ValidateReferences();
        }

        private void OnEnable()
        {
            SubscribeToDialogueEvents();
        }

        private void OnDisable()
        {
            UnsubscribeFromDialogueEvents();

            StopTypewriter();

            ClearChoiceButtons();
        }

        private void OnDestroy()
        {
            if (continueButton != null)
            {
                continueButton.onClick.RemoveListener(OnContinueClicked);
            }
        }

        // --------------------------------------------------
        // VALIDATION
        // --------------------------------------------------

        private void ValidateReferences()
        {
            if (dialogueRunner == null)
            {
                Debug.LogError(
                    "DialogueUI: DialogueRunner reference is missing!",
                    this
                );
            }

            if (dialoguePanel == null)
            {
                Debug.LogError(
                    "DialogueUI: DialoguePanel reference is missing!",
                    this
                );
            }

            if (speakerNameText == null)
            {
                Debug.LogError(
                    "DialogueUI: SpeakerNameText reference is missing!",
                    this
                );
            }

            if (dialogueBodyText == null)
            {
                Debug.LogError(
                    "DialogueUI: DialogueBodyText reference is missing!",
                    this
                );
            }

            if (continueButton == null)
            {
                Debug.LogWarning(
                    "DialogueUI: ContinueButton reference is missing!",
                    this
                );
            }

            if (choicesContainer == null)
            {
                Debug.LogError(
                    "DialogueUI: ChoicesContainer reference is missing!",
                    this
                );
            }

            if (choiceButtonPrefab == null)
            {
                Debug.LogError(
                    "DialogueUI: ChoiceButtonPrefab reference is missing!",
                    this
                );
            }
        }

        // --------------------------------------------------
        // EVENT SUBSCRIPTIONS
        // --------------------------------------------------

        private void SubscribeToDialogueEvents()
        {
            if (dialogueRunner == null)
                return;

            dialogueRunner.OnNodeChanged += DisplayDialogueNode;
            dialogueRunner.OnDialogueEnded += HideDialogue;
        }

        private void UnsubscribeFromDialogueEvents()
        {
            if (dialogueRunner == null)
                return;

            dialogueRunner.OnNodeChanged -= DisplayDialogueNode;
            dialogueRunner.OnDialogueEnded -= HideDialogue;
        }

        // --------------------------------------------------
        // DISPLAY DIALOGUE
        // --------------------------------------------------

        private void DisplayDialogueNode(DialogueNode node)
        {
            if (node == null)
            {
                Debug.LogError(
                    "DialogueUI: Received a null dialogue node!",
                    this
                );

                return;
            }

            if (dialoguePanel == null ||
                speakerNameText == null ||
                dialogueBodyText == null)
            {
                Debug.LogError(
                    "DialogueUI: Essential UI references are missing!",
                    this
                );

                return;
            }

            // Stop any previous typewriter animation.
            StopTypewriter();

            // Store the new node.
            currentNode = node;

            // Show dialogue panel.
            dialoguePanel.SetActive(true);

            // Display speaker name.
            speakerNameText.text = node.speakerName ?? string.Empty;

            // Clear previous choices.
            ClearChoiceButtons();

            // Set dialogue text.
            dialogueBodyText.text = node.dialogueText ?? string.Empty;

            dialogueBodyText.maxVisibleCharacters = 0;

            // Start typewriter effect.
            typewriterCoroutine = StartCoroutine(TypewriterEffect());
        }

        // --------------------------------------------------
        // TYPEWRITER EFFECT
        // --------------------------------------------------

        private IEnumerator TypewriterEffect()
        {
            isTyping = true;

            dialogueBodyText.ForceMeshUpdate();

            int totalCharacters =
                dialogueBodyText.textInfo.characterCount;

            // Display instantly if speed is zero or negative.
            if (typewriterSpeed <= 0f)
            {
                dialogueBodyText.maxVisibleCharacters =
                    totalCharacters;

                isTyping = false;
                typewriterCoroutine = null;

                UpdateDialogueControls();

                yield break;
            }

            for (int i = 0; i < totalCharacters; i++)
            {
                dialogueBodyText.maxVisibleCharacters = i + 1;

                yield return new WaitForSeconds(typewriterSpeed);
            }

            dialogueBodyText.maxVisibleCharacters =
                totalCharacters;

            isTyping = false;

            typewriterCoroutine = null;

            UpdateDialogueControls();
        }

        // --------------------------------------------------
        // STOP TYPEWRITER
        // --------------------------------------------------

        private void StopTypewriter()
        {
            if (typewriterCoroutine != null)
            {
                StopCoroutine(typewriterCoroutine);

                typewriterCoroutine = null;
            }

            isTyping = false;
        }

        private void FinishTyping()
        {
            StopTypewriter();

            if (dialogueBodyText == null)
                return;

            dialogueBodyText.ForceMeshUpdate();

            dialogueBodyText.maxVisibleCharacters =
                dialogueBodyText.textInfo.characterCount;

            UpdateDialogueControls();
        }

        // --------------------------------------------------
        // CONTINUE BUTTON
        // --------------------------------------------------

        private void OnContinueClicked()
        {
            // First click completes the typewriter effect.
            if (isTyping)
            {
                FinishTyping();
                return;
            }

            if (currentNode == null)
                return;

            if (dialogueRunner == null)
                return;

            // Choices must be selected using choice buttons.
            if (currentNode.choices != null &&
                currentNode.choices.Count > 0)
            {
                return;
            }

            dialogueRunner.ContinueDialogue();
        }

        // --------------------------------------------------
        // UPDATE DIALOGUE CONTROLS
        // --------------------------------------------------

        private void UpdateDialogueControls()
        {
            if (currentNode == null)
                return;

            bool hasChoices =
                currentNode.choices != null &&
                currentNode.choices.Count > 0;

            if (continueButton != null)
            {
                continueButton.gameObject.SetActive(!hasChoices);
            }

            if (hasChoices)
            {
                GenerateChoiceButtons();
            }
        }

        // --------------------------------------------------
        // GENERATE CHOICE BUTTONS
        // --------------------------------------------------

        private void GenerateChoiceButtons()
        {
            if (currentNode == null)
                return;

            if (choicesContainer == null ||
                choiceButtonPrefab == null)
            {
                Debug.LogError(
                    "DialogueUI: Cannot generate choices. " +
                    "Missing choice UI references!",
                    this
                );

                return;
            }

            ClearChoiceButtons();

            for (int i = 0; i < currentNode.choices.Count; i++)
            {
                int choiceIndex = i;

                DialogueChoice choice =
                    currentNode.choices[i];

                // Skip invalid choice entries.
                if (choice == null)
                {
                    Debug.LogWarning(
                        $"DialogueUI: Choice at index {i} is null.",
                        this
                    );

                    continue;
                }

                Button newButton = Instantiate(
                    choiceButtonPrefab,
                    choicesContainer
                );

                TMP_Text buttonText =
                    newButton.GetComponentInChildren<TMP_Text>(true);

                if (buttonText != null)
                {
                    buttonText.text =
                        choice.choiceText ?? string.Empty;
                }
                else
                {
                    Debug.LogWarning(
                        "DialogueUI: Choice button has no TMP text!",
                        newButton
                    );
                }

                newButton.onClick.AddListener(
                    () => OnChoiceSelected(choiceIndex)
                );
            }
        }

        // --------------------------------------------------
        // SELECT CHOICE
        // --------------------------------------------------

        private void OnChoiceSelected(int choiceIndex)
        {
            if (isTyping)
                return;

            if (currentNode == null ||
                dialogueRunner == null)
            {
                return;
            }

            if (currentNode.choices == null ||
                choiceIndex < 0 ||
                choiceIndex >= currentNode.choices.Count)
            {
                Debug.LogWarning(
                    "DialogueUI: Invalid choice selection!",
                    this
                );

                return;
            }

            if (currentNode.choices[choiceIndex] == null)
                return;

            ClearChoiceButtons();

            dialogueRunner.SelectChoice(choiceIndex);
        }

        // --------------------------------------------------
        // CLEAR CHOICE BUTTONS
        // --------------------------------------------------

        private void ClearChoiceButtons()
        {
            if (choicesContainer == null)
                return;

            foreach (Transform child in choicesContainer)
            {
                Destroy(child.gameObject);
            }
        }

        // --------------------------------------------------
        // END DIALOGUE
        // --------------------------------------------------

        private void HideDialogue()
        {
            StopTypewriter();

            currentNode = null;

            ClearChoiceButtons();

            if (continueButton != null)
            {
                continueButton.gameObject.SetActive(false);
            }

            if (dialoguePanel != null)
            {
                dialoguePanel.SetActive(false);
            }
        }
    }
}

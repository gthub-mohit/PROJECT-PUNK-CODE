using UnityEngine;
using Game.Stubs;

namespace Game.Dialogue
{
    public class PlayerControlLock : MonoBehaviour
    {
        [Header("Dialogue References")]
        [SerializeField] private DialogueRunner dialogueRunner;

        [Header("Player Reference")]
        [SerializeField] private PlayerStub playerStub;

        private bool isPlayerLocked;

        private void OnEnable()
        {
            if (dialogueRunner == null)
            {
                Debug.LogError(
                    "PlayerControlLock: DialogueRunner is missing!",
                    this
                );

                return;
            }

            dialogueRunner.OnNodeChanged += LockPlayer;
            dialogueRunner.OnDialogueEnded += UnlockPlayer;

            // Handle the case where this component is enabled
            // while a dialogue is already active.
            if (dialogueRunner.IsDialogueActive)
            {
                LockPlayer(null);
            }
        }

        private void OnDisable()
        {
            if (dialogueRunner != null)
            {
                dialogueRunner.OnNodeChanged -= LockPlayer;
                dialogueRunner.OnDialogueEnded -= UnlockPlayer;
            }

            UnlockPlayer();
        }

        // Disables player controls when dialogue begins.
        private void LockPlayer(DialogueNode node)
        {
            if (isPlayerLocked)
                return;

            if (playerStub == null)
            {
                Debug.LogError(
                    "PlayerControlLock: PlayerStub reference is missing!",
                    this
                );

                return;
            }

            playerStub.enabled = false;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            isPlayerLocked = true;
        }

        // Restores player controls when dialogue ends.
        private void UnlockPlayer()
        {
            if (!isPlayerLocked)
                return;

            if (playerStub != null)
            {
                playerStub.enabled = true;
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            isPlayerLocked = false;
        }
    }
}

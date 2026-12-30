using UnityEngine;

namespace Game.Player
{
    public class Interactable : MonoBehaviour
    {
        public string interactionName = "Test Object";

        public void Interact()
        {
            Debug.Log("SUCCESS! You interacted with: " + interactionName);
        }
    }
}


using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Dialogue
{
    [CreateAssetMenu(fileName = "NewDialogue",
        menuName = "Dialogue/New Dialogue")]
    public class DialogueSO : ScriptableObject
    {
        public List<DialogueNode> nodes = new();
    }

    [Serializable]
    public class DialogueNode
    {
        public string speakerName;

        [TextArea(3, 6)]
        public string dialogueText;

        public int nextNodeIndex = -1;

        public List<DialogueChoice> choices = new();
    }

    [Serializable]
    public class DialogueChoice
    {
        public string choiceText;

        public int nextNodeIndex = -1;
    }
}
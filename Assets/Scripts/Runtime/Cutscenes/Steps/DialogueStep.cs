using System.Collections;
using BranchedDialogues.Runtime.Components;
using BranchedDialogues.Runtime.Core;
using UnityEngine;

namespace Runtime.Cutscenes
{
    [RequireComponent(typeof(DialogueHost))]
    public class DialogueStep : CutsceneStep
    {
        [SerializeField] private DialogueHost m_host;
        [SerializeField] private DialogueSO m_dialogue;

        private void OnValidate() => m_host ??= GetComponent<DialogueHost>();

        public override IEnumerator Execute()
        {
            if (!m_dialogue || !m_host)
            {
                Debug.LogWarning("DialogueStep: Missing reference to DialogueSO or DialogueHost.", this);
                yield break;
            }

            Debug.Log("DialogueStep: started\n", this);

            bool isDialogueOngoing = true;
            void OnDialogueEnding(DialogueHost host, DialogueSO dialogue) => isDialogueOngoing = false;
            DialogueManager.OnDialogueEnding += OnDialogueEnding;

            if (!DialogueManager.TryBeginDialogue(m_dialogue, m_host))
            {
                DialogueManager.OnDialogueEnding -= OnDialogueEnding;
                Debug.LogWarning("DialogueStep: Failed to begin dialogue\n", this);
                yield break;
            }

            while (isDialogueOngoing)
                yield return null;

            DialogueManager.OnDialogueEnding -= OnDialogueEnding;

            Debug.Log("DialogueStep: ended\n", this);
        }
    }
}
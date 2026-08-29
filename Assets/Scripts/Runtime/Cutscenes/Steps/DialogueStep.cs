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

            var isDialogueOngoing = DialogueManager.TryBeginDialogue(m_dialogue, m_host);
            if (!isDialogueOngoing)
            {
                Debug.LogWarning("DialogueStep: Failed to begin dialogue\n", this);
                yield break;
            }

            DialogueManager.OnDialogueEnding += (host, dialogue) =>
            {
                isDialogueOngoing = false;
            };

            while (isDialogueOngoing)
                yield return null;

            Debug.Log("DialogueStep: ended\n", this);
        }
    }
}
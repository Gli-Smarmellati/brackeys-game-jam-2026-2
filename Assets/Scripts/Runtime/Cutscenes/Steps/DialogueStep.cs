using System.Collections;
using BranchedDialogues.Runtime.Components;
using BranchedDialogues.Runtime.Core;
using UnityEngine;

namespace Runtime.Cutscenes
{
    public class DialogueStep : CutsceneStep
    {
        [SerializeField] private DialogueHost m_host;
        [SerializeField] private DialogueSO m_dialogue;

        public override IEnumerator Execute()
        {
            if (m_dialogue == null || m_host == null)
            {
                Debug.LogWarning("DialogueStep: Missing reference to DialogueSO or DialogueHost.", this);
                yield break;
            }

            DialogueManager.TryBeginDialogue(m_dialogue, m_host);

            yield return null;
        }
    }
}
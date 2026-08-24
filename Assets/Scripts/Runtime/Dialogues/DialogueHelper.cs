using BranchedDialogues.Runtime.Components;
using BranchedDialogues.Runtime.Core;
using Izinspector.Runtime.PropertyAttributes.Filters;
using UnityEngine;

namespace Runtime.Dialogues
{
    [AddComponentMenu("Dialogues/Dialogue Helper")]
    [RequireComponent(typeof(DialogueHost))]
    public class DialogueHelper : Interlocutor
    {
        #region Types
        [System.Serializable]
        private sealed class DialogueHolder
        {
            [SerializeField] private DialogueSO m_Dialogue;
            [SerializeField] private DialogueCondition m_Condition;
        }
        #endregion

        #region Public Variables
        [Header("References")]
        [SerializeField] private DialogueHost m_Host;

        [Header("Dialogue")]
        [SerializeField] private DialogueSO m_Dialogue;
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            m_Host ??= GetComponent<DialogueHost>();
        }
        #endregion

        #region Public Methods
        [Button("Play Dialogue")]
        private void PlayDialogue() => DialogueManager.TryBeginDialogue(m_Dialogue, m_Host);

        [Button("Continue Dialogue")]
        private void Continue() => DialogueManager.Continue();
        #endregion

        #region Private Methods
        protected override DialogueSO OnGetDialogue() => m_Dialogue;
        #endregion

        #region Event Methods
        #endregion
    }
}
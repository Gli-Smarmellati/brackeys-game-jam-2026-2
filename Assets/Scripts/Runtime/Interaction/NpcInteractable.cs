using BranchedDialogues.Runtime.Components;
using BranchedDialogues.Runtime.Core;
using UnityEngine;
using UnityEngine.Events;

namespace Runtime.Interaction
{
    [AddComponentMenu("Interaction/Npc Interactable")]
    [RequireComponent(typeof(DialogueHost))]
    public class NpcInteractable : InteractableBase
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private DialogueHost m_Host;
        [SerializeField] private Interlocutor m_Interlocutor;

        [Space]
        public UnityEvent onDialogueStarted;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            m_Host ??= GetComponent<DialogueHost>();
            m_Interlocutor ??= GetComponent<Interlocutor>();
        }
        #endregion

        #region Overrides
        public override bool CanInteract => base.CanInteract && !m_Host.IsChatting;

        protected override void OnInteract(IInteractor interactor)
        {
            DialogueSO dialogue = m_Interlocutor.GetDialogue();

            if (!dialogue)
            {
                Debug.LogWarning($"Couldn't talk to {name}\nNo dialogue available");
                return;
            }

            if (!DialogueManager.TryBeginDialogue(dialogue, m_Host))
                return;

            onDialogueStarted?.Invoke();
        }
        #endregion
    }
}
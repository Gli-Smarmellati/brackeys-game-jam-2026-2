using System.Collections.Generic;
using BranchedDialogues.Runtime.Components;
using BranchedDialogues.Runtime.Core;
using Runtime.Inventory;
using UnityEngine;

namespace Runtime.Interaction
{
    [RequireComponent(typeof(DialogueHost))]
    public class VerifyReportedEvidence : InteractableBase
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private DialogueHost m_DialogueHost;

        [Header("Settings")]
        [SerializeField] private ItemDataSO m_ConditionItem;

        [Space]
        [SerializeField] private DialogueSO m_WinningDialogue;
        [SerializeField] private DialogueSO m_NotEnoughDialouge;

        [Space]
        [SerializeField] private List<ItemDataSO> m_WinningEvidence = new();
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void OnValidate() => m_DialogueHost ??= GetComponent<DialogueHost>();
        #endregion

        #region Overrides
        protected override void OnInteract(IInteractor interactor)
        {
            if (m_ConditionItem && !interactor.Inventory.ContainsItem(m_ConditionItem))
                return;

            foreach (var item in m_WinningEvidence)
            {
                if (!interactor.Inventory.ContainsItem(item))
                {
                    DialogueManager.TryBeginDialogue(m_NotEnoughDialouge, m_DialogueHost);

                    return;
                }
            }

            DialogueManager.TryBeginDialogue(m_WinningDialogue, m_DialogueHost);
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        #endregion
    }
}
using Runtime.Accusation;
using Runtime.Inventory;
using UnityEngine;
using UnityEngine.UI;

namespace Runtime.UI
{
    public class AccusationUIPanel : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private AccusationManager m_AccusationManager;
        [SerializeField] private NotebookHolder m_NotebookHolder;

        [Header("Containers")]
        [SerializeField] private Transform m_NotebookListContainer;
        [SerializeField] private Transform m_PossiblePoolContainer;
        [SerializeField] private Transform m_AccusedPoolContainer;

        [Header("Prefabs")]
        [SerializeField] private NoteUIItem m_NotePrefab;
        [SerializeField] private SuspectUICard m_SuspectCardPrefab;

        [Header("Buttons")]
        [SerializeField] private Button m_AccuseButton;

        private void OnEnable()
        {
            RefreshPanel();
            if (m_AccuseButton)
                m_AccuseButton.onClick.AddListener(OnAccuseButtonClicked);
        }

        private void OnDisable()
        {
            if (m_AccuseButton)
                m_AccuseButton.onClick.RemoveListener(OnAccuseButtonClicked);
        }

        public void RefreshPanel()
        {
            ClearContainers();
            PopulateNotebookNotes();
            PopulateSuspectCards();
        }

        private void ClearContainers()
        {
            foreach (Transform child in m_NotebookListContainer) Destroy(child.gameObject);
            foreach (Transform child in m_PossiblePoolContainer) Destroy(child.gameObject);
            foreach (Transform child in m_AccusedPoolContainer) Destroy(child.gameObject);
        }

        private void PopulateNotebookNotes()
        {
            if (!m_NotebookHolder || !m_NotePrefab) return;

            foreach (ItemDataSO note in m_NotebookHolder.GetNotes())
            {
                NoteUIItem instance = Instantiate(m_NotePrefab, m_NotebookListContainer);
                instance.Setup(note);
            }
        }

        private void PopulateSuspectCards()
        {
            if (!m_AccusationManager || !m_SuspectCardPrefab) return;

            foreach (SuspectSO suspect in m_AccusationManager.AllSuspects)
            {
                Transform targetContainer = m_AccusationManager.IsAccused(suspect)
                    ? m_AccusedPoolContainer
                    : m_PossiblePoolContainer;

                SuspectUICard card = Instantiate(m_SuspectCardPrefab, targetContainer);
                card.Setup(suspect, m_AccusationManager, m_PossiblePoolContainer, m_AccusedPoolContainer);
            }
        }

        private void OnAccuseButtonClicked()
        {
            m_AccusationManager.SubmitAccusation();
        }
    }
}
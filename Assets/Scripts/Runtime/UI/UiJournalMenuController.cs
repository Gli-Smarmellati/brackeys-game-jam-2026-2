using Runtime.Core;
using Runtime.UI.Pages;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Runtime.UI {
    [AddComponentMenu("UI/Journal Menu Controller (UI)")]
    public class UiJournalMenuController : UIBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private UiJournalPage m_JournalPage;
        #endregion

        #region Behaviour Callbacks
        protected override void Awake()
        {
            GameManager.OnGameStateChanged += OnGameStateChanged;

            m_JournalPage.Hide(false);
            m_JournalPage.OnStateChanged += OnPageStateChanged;
        }

        protected override void OnDisable()
        {
            GameManager.OnGameStateChanged -= OnGameStateChanged;
        }
        #endregion

        #region Event Methods
        private void OnGameStateChanged(GameState state, TutorialInfoSO tutorial)
        {
            if (state == GameState.Journal)
                m_JournalPage.Show();
            else if (state != GameState.Tutorial)
                m_JournalPage.Hide();
        }

        private void OnPageStateChanged(bool isVisible)
        {
            if (isVisible)
                return;

            GameManager.Singleton.CloseJournal();
        }
        #endregion
    }
}
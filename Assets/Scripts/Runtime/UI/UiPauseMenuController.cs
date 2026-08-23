// TODO - Relink GameManager
/*using Runtime.Core;
using Runtime.UI.Pages;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Runtime.UI
{
    [AddComponentMenu("UI/Pause Menu Controller (UI)")]
    public class UiPauseMenuController : UIBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private UiPausePage m_PausePage;
        [SerializeField] private UiTutorialPage m_TutorialPage;
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        protected override void Awake()
        {
            GameManager.OnGameStateChanged += OnGameStateChanged;

            m_PausePage.Hide(false);
            m_PausePage.OnStateChanged += OnPageStateChanged;

            m_TutorialPage.Hide(false);
            m_TutorialPage.OnStateChanged += OnPageStateChanged;
        }

        protected override void OnDisable()
        {
            GameManager.OnGameStateChanged -= OnGameStateChanged;
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        private void OnGameStateChanged(GameState state, TutorialInfoSO tutorial)
        {
            if (state == GameState.Paused)
                m_PausePage.Show();
            else if (state == GameState.Tutorial)
            {
                if (!tutorial)
                    return;

                m_TutorialPage.SetInfo(tutorial);
                m_TutorialPage.Show();
            }
            else
            {
                m_PausePage.Hide();
                m_TutorialPage.Hide();
            }
        }

        private void OnPageStateChanged(bool isVisible)
        {
            if (isVisible)
                return;

            GameManager.Singleton.ResumeGame();
        }
        #endregion
    }
}*/
using Izinspector.Runtime.Types;
// using Runtime.Core;
using SmartUI.Runtime.UI;
using SmartUI.Runtime.UI.Components;
using TMPro;
using UnityEngine;

namespace Runtime.UI.Pages
{
    [AddComponentMenu("UI/End Game Page (UI)")]
    public class UiEndGamePage : UiPage
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private UiButton m_RetryButton;
        [SerializeField] private UiButton m_MenuButton;

        [Space]
        [SerializeField] private TMP_Text m_MessageText;

        [Header("Settings")]
        [SerializeField] private SceneReference m_MainMenuScene;
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        protected override void Awake()
        {
            base.Awake();

            m_RetryButton.OnClicked += OnRetry;
            m_MenuButton.OnClicked += OnBackToMenu;

            // TODO - Relink GameManager
            // GameManager.OnGameEnd += OnGameLost;

            gameObject.SetActive(false);
        }

        protected override void OnDestroy()
        {
            // GameManager.OnGameEnd -= OnGameLost;
            base.OnDestroy();
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        private void OnRetry(UiButton caller) => UiLoadingScreen.Singleton.TryLoadScenes(gameObject.scene.name);

        private void OnBackToMenu(UiButton caller) => UiLoadingScreen.Singleton.TryLoadScenes(m_MainMenuScene);

        private void OnGameLost(string loseReason)
        {
            m_MessageText.text = loseReason;
            gameObject.SetActive(true);
            Show();
        }
        #endregion
    }
}
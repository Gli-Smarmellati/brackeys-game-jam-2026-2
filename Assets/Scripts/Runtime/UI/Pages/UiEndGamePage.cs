using Izinspector.Runtime.Types;
using Runtime.Core;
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
        // [SerializeField] private UiButton m_RetryButton;
        [SerializeField] private UiButton m_MenuButton;

        [Space]
        [SerializeField] private TMP_Text m_MessageText;

        [Header("Settings")]
        [SerializeField] private SceneReference m_MainMenuScene;
        [SerializeField] private bool m_StartVisible;
        #endregion

        #region Behaviour Callbacks
        protected override void Awake()
        {
            base.Awake();

            // m_RetryButton.OnClicked += OnRetry;
            m_MenuButton.OnClicked += OnBackToMenu;

            GameManager.OnGameEnd += OnGameLost;

            if (!m_StartVisible)
                gameObject.SetActive(false);
        }

        protected override void OnDestroy()
        {
            GameManager.OnGameEnd -= OnGameLost;
            base.OnDestroy();
        }
        #endregion

        #region Event Methods
        // private void OnRetry(UiButton caller) => UiLoadingScreen.Singleton.TryLoadScenes(gameObject.scene.name);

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
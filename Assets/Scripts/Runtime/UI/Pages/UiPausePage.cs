using Izinspector.Runtime.Types;
using Runtime.Core;
using SmartUI.Runtime.UI;
using SmartUI.Runtime.UI.Components;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Runtime.UI.Pages
{
    [AddComponentMenu("UI/Pause Page (UI)")]
    public class UiPausePage : UiPage
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private UiButton m_ResumeButton;
        [SerializeField] private UiButton m_BackToMenuButton;
        [SerializeField] private UiButton m_RestartButton;
        [SerializeField] private UiButton m_QuitButton;

        [Header("Settings")]
        [SerializeField] private SceneReference m_MainMenuScene;
        #endregion

        #region Behaviour Callbacks
        protected override void Awake()
        {
            base.Awake();

            m_ResumeButton.OnClicked += OnResume;
            m_BackToMenuButton.OnClicked += OnBackToMenu;
            m_RestartButton.OnClicked += OnRestart;
            m_QuitButton.OnClicked += OnQuit;
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            EventSystem.current?.SetSelectedGameObject(null);
            EventSystem.current?.SetSelectedGameObject(m_ResumeButton.gameObject);
        }
        #endregion

        #region Event Methods
        private void OnResume(UiButton caller) => Hide(false);

        private void OnBackToMenu(UiButton caller) => UiLoadingScreen.Singleton?.TryLoadScenes(m_MainMenuScene);

        private void OnRestart(UiButton caller) => UiLoadingScreen.Singleton?.TryLoadScenes(GameManager.Singleton.gameObject.scene.path);

        private void OnQuit(UiButton caller)
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }
        #endregion
    }
}
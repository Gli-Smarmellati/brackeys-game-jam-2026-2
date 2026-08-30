using Izinspector.Runtime.Types;
using Runtime.Core;
using SmartUI.Runtime.UI;
using SmartUI.Runtime.UI.Components;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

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

        private void OnRestart(UiButton caller)
        {
            var subScenes = new string[SceneManager.sceneCount];
            for (var i = 0; i < subScenes.Length; i++)
                subScenes[i] = SceneManager.GetSceneAt(i).path;

            Debug.Log($"Loading:\n- {string.Join("\n- ", subScenes)}\n", this);
            UiLoadingScreen.Singleton?.TryLoadScenes(subScenes[0], null, false, subScenes[1..]);
        }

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
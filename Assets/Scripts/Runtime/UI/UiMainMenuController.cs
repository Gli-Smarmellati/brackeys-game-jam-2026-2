using System.Linq;
using Izinspector.Runtime.Types;
using SmartUI.Runtime.UI;
using SmartUI.Runtime.UI.Components;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Runtime.UI
{
    [AddComponentMenu("UI/Main Menu Controller (UI)")]
    public class UiMainMenuController : UIBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private CanvasGroup m_MainMenuCanvasGroup;
        [SerializeField] private UiButton m_PlayButton;
        [SerializeField] private UiButton m_SettingsButton;
        [SerializeField] private UiButton m_CreditsButton;
        [SerializeField] private UiButton m_QuitButton;

        [Space]
        [SerializeField] private UiPage m_SettingsPage;
        [SerializeField] private UiPage m_CreditsPage;

        [Header("Settings")]
        [SerializeField] private SceneReference m_GamePlayScene;
        [SerializeField] private SceneReference[] m_subScenes;
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        protected override void Awake()
        {
            m_PlayButton.onClickedEvent.AddListener(OnPlay);
            m_SettingsButton.onClickedEvent.AddListener(OnSettings);
            m_CreditsButton.onClickedEvent.AddListener(OnCredits);
            m_QuitButton.onClickedEvent.AddListener(OnQuit);

            m_SettingsPage.OnStateChanged += OnAnyPageStateChange;
            m_CreditsPage.OnStateChanged += OnAnyPageStateChange;
        }

        private void Start()
        {
            m_SettingsPage.Hide(false);
            m_CreditsPage.Hide(false);

            EventSystem.current.SetSelectedGameObject(m_PlayButton.gameObject);
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        private void OnPlay(UiButton _) => UiLoadingScreen.Singleton.TryLoadScenes(m_GamePlayScene, sceneIds: m_subScenes.Select(s => s.Path));

        private void OnSettings(UiButton _) => m_SettingsPage.Show();

        private void OnCredits(UiButton _) => m_CreditsPage.Show();

        private void OnQuit(UiButton _)
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }

        private void OnAnyPageStateChange(bool isVisible) {
            m_MainMenuCanvasGroup.interactable = !isVisible;

            if (!isVisible)
                EventSystem.current.SetSelectedGameObject(m_PlayButton.gameObject);
        }
        #endregion
    }
}
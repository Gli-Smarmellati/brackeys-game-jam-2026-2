using SmartUI.Runtime.UI.Components;
using UnityEngine;

namespace Runtime.UI.Pages {
    [AddComponentMenu("UI/Journal Page (UI)")]
    public class UiJournalPage : UiPage
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private UiButton m_CloseButton;
        #endregion

        #region Behaviour Callbacks
        protected override void Awake()
        {
            base.Awake();

            m_CloseButton.OnClicked += OnClose;
        }
        #endregion

        #region Event Methods
        private void OnClose(UiButton caller) => Hide(false);
        #endregion
    }
}
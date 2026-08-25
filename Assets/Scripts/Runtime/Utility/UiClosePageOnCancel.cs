using Izinspector.Runtime.PropertyAttributes;
using SmartUI.Runtime.UI.Components;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Runtime.Utility {
    [AddComponentMenu("UI/Close Page On Cancel (UI)")]
    [RequireBaseComponent(typeof(UiPage))]
    public class UiClosePageOnCancel : UIBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private UiPage m_Page;
        [SerializeField] private InputAction m_Cancel;
        #endregion

        #region Private Variables
        private bool _didSubmit;
        #endregion

        #region Behaviour Callbacks
#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            m_Page ??= GetComponent<UiPage>();
        }
#endif

        protected override void OnEnable() {
            m_Cancel.started += OnCancelInput;
            m_Cancel.Enable();
        }

        protected override void OnDisable() {
            m_Cancel.started -= OnCancelInput;
            m_Cancel.Disable();
        }
        #endregion

        #region Overrides
        public void OnCancelInput(InputAction.CallbackContext context) => m_Page?.Hide();
        #endregion
    }
}
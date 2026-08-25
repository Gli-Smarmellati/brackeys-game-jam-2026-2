using SmartUI.Runtime.UI.Components;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Runtime.Utility
{
    [AddComponentMenu("Utility/Tab Scroll Gamepad (UI)")]
    [RequireComponent(typeof(UiNavBar))]
    public class UiTabScrollGamepad : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private UiNavBar m_NavBar;

        [Header("Settings")]
        [SerializeField] private InputActionAsset m_Inputs;
        #endregion

        #region Private Variables
        private InputAction _scrollAction;
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
#if UNITY_EDITOR
        private void OnValidate() => m_NavBar ??= GetComponent<UiNavBar>();
#endif

        private void OnEnable()
        {
            _scrollAction = m_Inputs.FindAction("Scroll Tabs");
            _scrollAction.performed += OnScrollInput;
            _scrollAction.Enable();
        }

        private void OnDisable()
        {
            _scrollAction.performed -= OnScrollInput;
            _scrollAction.Disable();
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        private void OnScrollInput(InputAction.CallbackContext ctx)
        {
            var scrollDelta = ctx.ReadValue<float>();
            if (scrollDelta > 0)
                m_NavBar.MoveNext();
            else
                m_NavBar.MovePrev();
        }
        #endregion
    }
}
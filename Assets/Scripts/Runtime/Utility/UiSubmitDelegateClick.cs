using Izinspector.Runtime.PropertyAttributes;
using SmartUI.Runtime.UI.Components;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Runtime.Utility
{
    [AddComponentMenu("UI/Submit Delegate Click (UI)")]
    [RequireBaseComponent(typeof(SmartSelectable))]
    public class UiSubmitDelegateClick : UIBehaviour, ISubmitHandler, ICancelHandler
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private SmartSelectable m_Selectable;
        #endregion

        #region Behaviour Callbacks
#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            m_Selectable ??= GetComponent<SmartSelectable>();
        }
#endif
        #endregion

        #region Overrides
        public void OnSubmit(BaseEventData eventData) {
            var clickEvent = new PointerEventData(EventSystem.current);
            m_Selectable.OnPointerDown(clickEvent);
            // m_Selectable?.Invoke("OnClick", 0f);
        }

        public void OnCancel(BaseEventData eventData) {
            var clickEvent = new PointerEventData(EventSystem.current);
            m_Selectable.OnPointerUp(clickEvent);
            m_Selectable.OnPointerExit(clickEvent);
            m_Selectable?.Invoke("OnClick", 0f);
        }
        #endregion
    }
}
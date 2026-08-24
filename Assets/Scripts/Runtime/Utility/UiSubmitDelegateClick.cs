using Izinspector.Runtime.PropertyAttributes;
using SmartUI.Runtime.UI.Components;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Runtime.Utility
{
    [AddComponentMenu("UI/Submit Delegate Click (UI)")]
    [RequireBaseComponent(typeof(SmartSelectable))]
    public class UiSubmitDelegateClick : UIBehaviour, ISubmitHandler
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
        public void OnSubmit(BaseEventData eventData) => m_Selectable?.Invoke("OnClick", 0f);
        #endregion
    }
}
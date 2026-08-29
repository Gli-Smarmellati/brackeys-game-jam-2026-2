using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Runtime.UI.Elements
{
    [AddComponentMenu("UI/Elements/Select On Hover (UI)")]
    public class UiSelectOnHover : UIBehaviour, IPointerEnterHandler
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Selectable m_Selectable;
        #endregion

        #region Behaviour Callbacks
#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();

            m_Selectable ??= GetComponent<Selectable>();
        }
#endif
        #endregion

        #region Overrides
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (eventData.dragging)
                return;

            if (!m_Selectable.IsInteractable())
                return;

            EventSystem.current.SetSelectedGameObject(m_Selectable.gameObject);
        }
        #endregion
    }
}

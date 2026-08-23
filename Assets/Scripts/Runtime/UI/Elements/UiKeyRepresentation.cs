using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Runtime.UI.Elements
{
    [AddComponentMenu("UI/Key Representation (UI)")]
    public class UiKeyRepresentation : UIBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Image m_KeyToggle;
        #endregion

        #region Behaviour Callbacks
        protected override void Awake() => SetIsOwned(false);
        #endregion

        #region Public Methods
        public void SetIsOwned(bool owned) => m_KeyToggle.enabled = owned;
        #endregion
    }
}
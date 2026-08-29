using UnityEngine;
using UnityEngine.UI;

namespace Runtime.UI.Elements
{
    [AddComponentMenu("UI/Elements/Scroll Resetter (UI)")]
    [RequireComponent(typeof(ScrollRect))]
    public class UiScrollResetter : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private ScrollRect m_ScrollRect;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate() => m_ScrollRect ??= GetComponent<ScrollRect>();

        private void OnEnable()
        {
            Canvas.ForceUpdateCanvases();

            m_ScrollRect.velocity = Vector2.zero;
            m_ScrollRect.verticalNormalizedPosition = 1f;
        }
        #endregion
    }
}

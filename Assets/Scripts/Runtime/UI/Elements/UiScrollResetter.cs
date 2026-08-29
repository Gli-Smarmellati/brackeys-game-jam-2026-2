using System.Collections;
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

        private void OnEnable() => StartCoroutine(SnapToTopCO());
        #endregion

        #region Private Methods
        private IEnumerator SnapToTopCO()
        {
            yield return null;
            SnapToTop();
        }

        private void SnapToTop()
        {
            if (m_ScrollRect.content)
                LayoutRebuilder.ForceRebuildLayoutImmediate(m_ScrollRect.content);

            m_ScrollRect.StopMovement();
            m_ScrollRect.verticalNormalizedPosition = 1f;
        }
        #endregion
    }
}

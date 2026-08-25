using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Runtime.UI.Feedbacks
{
    [AddComponentMenu("UI/Feedbacks/Flash Feedback (UI)")]
    public class UiFlashFeedback : UiSimpleFeedbackBase
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Graphic m_Target;

        [Header("Settings")]
        [SerializeField] private Color m_FlashColor = Color.red;
        [SerializeField] private float m_Duration = 0.3f;
        [SerializeField] private AnimationCurve m_Curve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
        #endregion

        #region Private Variables
        private Color _originalColor;
        #endregion

        #region Behaviour Callbacks
        protected override void Awake()
        {
            base.Awake();
            _originalColor = m_Target.color;
        }
        #endregion

        #region Private Methods
        protected override IEnumerator PlayFeedbackCoroutine(float _)
        {
            var t = 0f;

            while (t < m_Duration)
            {
                t += Time.unscaledDeltaTime;
                m_Target.color = Color.Lerp(_originalColor, m_FlashColor, m_Curve.Evaluate(t / m_Duration));
                yield return null;
            }

            m_Target.color = _originalColor;
        }
        #endregion
    }
}
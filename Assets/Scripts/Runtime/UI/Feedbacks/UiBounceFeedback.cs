using System.Collections;
using UnityEngine;

namespace Runtime.UI.Feedbacks
{
    [AddComponentMenu("UI/Feedbacks/Bounce Feedback (UI)")]
    public class UiBounceFeedback : UiSimpleFeedbackBase
    {
        #region Public Variables
        [Header("Settings")]
        [SerializeField] private float m_TargetScale = 1.2f;
        [SerializeField] private float m_Duration = 0.5f;
        [SerializeField] private AnimationCurve m_Curve = AnimationCurve.Linear(0, 0, 1, 0);
        #endregion

        #region Private Methods
        protected override IEnumerator PlayFeedbackCoroutine(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);

            var t = 0f;
            while (t < m_Duration) {
                t += Time.unscaledDeltaTime;
                var progress = m_Curve.Evaluate(t / m_Duration);
                transform.localScale = Vector3.Lerp(Vector3.one, Vector3.one * m_TargetScale, progress);
                yield return null;
            }

            transform.localScale = Vector3.one;
        }
        #endregion
    }
}
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Runtime.UI.Feedbacks
{
    public abstract class UiSimpleFeedbackBase : UIBehaviour, IUiFeedback
    {
        #region Private Variables
        protected RectTransform rectTransform => (RectTransform)transform;

        private Coroutine _feedbackCoroutine;
        #endregion

        #region Overrides
        public void PlayFeedback(float delay = 0f)
        {
            if (_feedbackCoroutine != null)
                StopCoroutine(_feedbackCoroutine);
            _feedbackCoroutine = StartCoroutine(PlayFeedbackCoroutine(delay));
        }
        #endregion

        #region Private Methods
        protected abstract IEnumerator PlayFeedbackCoroutine(float delay);
        #endregion
    }
}
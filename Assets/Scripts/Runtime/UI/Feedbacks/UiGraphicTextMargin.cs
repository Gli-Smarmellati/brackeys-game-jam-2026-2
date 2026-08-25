using System.Collections;
using SmartUI.Runtime.UI.Components;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Runtime.UI.Feedbacks {
    [AddComponentMenu("UI/Feedbacks/Graphic Text Margin Feedback (UI)")]
    public class UiGraphicTextMargin : Graphic {
        #region Public Variables
        [SerializeField] private TMP_Text m_text;

        [Space]
        [SerializeField] private bool m_animateTransition = true;

        [Space]
        [SerializeField] private RectOffset m_defaultOffset = new();
        [SerializeField] private RectOffset m_hoverOffset = new();
        [SerializeField] private RectOffset m_pressOffset = new();
        #endregion

        #region Private Variables
        private SmartSelectable _selectable;

        private RectOffset _targetOffset;
        private Coroutine _animateCoroutine;
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        public override void CrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha, bool useRGB) {
            base.CrossFadeColor(targetColor, duration, ignoreTimeScale, useAlpha, useRGB);
            var state = targetColor.a switch {
                > 0.9f => m_hoverOffset,
                < 0.1f => m_defaultOffset,
                _ => m_pressOffset,
            };
            HandleStateChange(state, duration);
        }
        #endregion

        #region Overrides
        private void HandleStateChange(RectOffset targetOffset, float duration) {
            if (isActiveAndEnabled && m_animateTransition)
                TransitionRect(targetOffset, duration);
            else
                TransitionRect(targetOffset);
        }
        #endregion

        #region Private Methods
        private void TransitionRect(RectOffset targetOffset, float transitionTime = 0f) {
            if (_animateCoroutine != null)
                StopCoroutine(_animateCoroutine);

            if (!Application.isPlaying)
                return;

            _targetOffset = targetOffset;
            if (transitionTime > 0)
                _animateCoroutine = StartCoroutine(AnimateCO(transitionTime));
            else
                ApplyOffset();
        }

        private IEnumerator AnimateCO(float transitionTime) {
            var initialMargin = m_text.margin;

            var margin = new Vector4 {
                x = _targetOffset.left,
                y = _targetOffset.bottom,
                z = -_targetOffset.right,
                w = -_targetOffset.top,
            };

            var t = 0f;
            while (t < transitionTime) {
                t += Time.unscaledDeltaTime;
                var progress = Mathf.Clamp01(t / transitionTime);
                m_text.margin = Vector4.Lerp(initialMargin, margin, progress);
                yield return null;
            }
            m_text.margin = margin;

            _animateCoroutine = null;
        }

        private void ApplyOffset() {
            var margin = new Vector4 {
                x = _targetOffset.left,
                y = _targetOffset.bottom,
                z = -_targetOffset.right,
                w = -_targetOffset.top,
            };
            m_text.margin = margin;
        }
        #endregion

        #region Event Methods
        #endregion
    }
}
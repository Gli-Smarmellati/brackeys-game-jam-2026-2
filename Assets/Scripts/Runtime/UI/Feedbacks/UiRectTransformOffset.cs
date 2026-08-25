using System.Collections;
using SmartUI.Runtime.Core;
using SmartUI.Runtime.UI.Components;
using SmartUI.Runtime.UI.Feedbacks;
using UnityEngine;

namespace Runtime.UI.Feedbacks {
    [AddComponentMenu("UI/Feedbacks/RectTransform Offset Feedback (UI)")]
    public class UiRectTransformOffset : UiFeedbackBase {
        #region Public Variables
        [SerializeField] private bool m_animateTransition = true;

        [Space]
        [SerializeField] private RectOffset m_defaultOffset = new();
        [SerializeField] private RectOffset m_hoverOffset = new();
        [SerializeField] private RectOffset m_pressOffset = new();
        #endregion

        #region Private Variables
        private RectTransform _rect;

        private SmartSelectable _selectable;
        private UiGenericFeedback.UiGenericSettings _settings;

        private RectOffset _targetOffset;
        private Coroutine _animateCoroutine;
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        protected override void OnAwakened(SmartSelectable target) {
            TryGetComponent(out _rect);
            target.TryGetComponent(out _selectable);

#if UNITY_EDITOR
            if (!UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode)
                return;
#endif

            UiManagerBase.Singleton.GetSettings().TryGetSettingsFor("Generic", out _settings);
        }
        #endregion

        #region Overrides
        protected override void HandleStateChange(PointerStateChange stateChange) {
            var targetOffset = stateChange switch {
                PointerStateChange.Entered or PointerStateChange.Released => m_hoverOffset,
                PointerStateChange.Pressed => m_pressOffset,
                _ => m_defaultOffset
            };

            if (isActiveAndEnabled && m_animateTransition)
                TransitionRect(targetOffset, _settings.GetTransitionTime());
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
            var initialMinOffset = _rect.offsetMin;
            var initialMaxOffset = _rect.offsetMax;

            var minOffset = new Vector2(_targetOffset.left, _targetOffset.bottom);
            var maxOffset = new Vector2(-_targetOffset.right, -_targetOffset.top);

            var t = 0f;
            while (t < transitionTime) {
                t += Time.unscaledDeltaTime;
                var progress = Mathf.Clamp01(t / transitionTime);
                _rect.offsetMin = Vector2.Lerp(initialMinOffset, minOffset, progress);
                _rect.offsetMax = Vector2.Lerp(initialMaxOffset, maxOffset, progress);
                yield return null;
            }
            _rect.offsetMin = minOffset;
            _rect.offsetMax = maxOffset;

            _animateCoroutine = null;
        }

        private void ApplyOffset() {
            _rect.offsetMin = new Vector2(_targetOffset.left, _targetOffset.bottom);
            _rect.offsetMax = new Vector2(-_targetOffset.right, -_targetOffset.top);
        }
        #endregion

        #region Event Methods
        #endregion
    }
}
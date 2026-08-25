using System.Collections;
using SmartUI.Runtime.Core;
using SmartUI.Runtime.UI.Components;
using SmartUI.Runtime.UI.Feedbacks;
using UnityEngine;
using UnityEngine.UI;

namespace Runtime.UI.Feedbacks {
    [AddComponentMenu("UI/Feedbacks/Shadow Offset Feedback (UI)")]
    public class UiShadowOffset : UiFeedbackBase {
        #region Public Variables
        [SerializeField] private bool m_animateTransition = true;

        [Space]
        [SerializeField] private Vector2 m_defaultOffset;
        [SerializeField] private Vector2 m_hoverOffset;
        [SerializeField] private Vector2 m_pressOffset;
        #endregion

        #region Private Variables
        private Shadow _shadow;

        private SmartSelectable _selectable;
        private UiGenericFeedback.UiGenericSettings _settings;

        private Vector2 _targetOffset;
        private Coroutine _animateCoroutine;
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        protected override void OnAwakened(SmartSelectable target) {
            target.TryGetComponent(out _shadow);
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
        private void TransitionRect(Vector2 targetOffset, float transitionTime = 0f) {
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
            var initialOffset = _shadow.effectDistance;

            var t = 0f;
            while (t < transitionTime) {
                t += Time.unscaledDeltaTime;
                var progress = Mathf.Clamp01(t / transitionTime);
                _shadow.effectDistance = Vector2.Lerp(initialOffset, _targetOffset, progress);
                yield return null;
            }
            _shadow.effectDistance = _targetOffset;

            _animateCoroutine = null;
        }

        private void ApplyOffset() => _shadow.effectDistance = _targetOffset;
        #endregion

        #region Event Methods
        #endregion
    }
}
using System.Collections;
using System.Collections.Generic;
using SmartUI.Runtime.Core;
using TMPro;
using UnityEngine;

namespace Runtime.UI.Notifications
{
    [AddComponentMenu("UI/Notifications/Notification (UI)")]
    [RequireComponent(typeof(CanvasGroup))]
    public class UiNotification : UISingleton<UiNotification>
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private CanvasGroup m_CanvasGroup;
        [SerializeField] private TMP_Text m_Label;

        [Header("Settings")]
        [SerializeField] private float m_FadeDuration = 0.35f;
        [SerializeField] private float m_HoldDuration = 3f;
        [SerializeField] private float m_RiseDistance = 25f;
        [SerializeField] private Color m_HighlightColor = new(1f, 0.85f, 0.35f);
        #endregion

        #region Private Variables
        private readonly Queue<(string text, float hold)> _queue = new();
        private Coroutine _routine;
        private RectTransform _rect;
        private Vector2 _basePosition;
        #endregion

        #region Behaviour Callbacks
#if UNITY_EDITOR
        protected override void OnValidate()
        {
            m_CanvasGroup = GetComponent<CanvasGroup>();
        }
#endif

        // UISingleton owns Awake
        protected override void OnAfterAwake()
        {
            _rect = (RectTransform)transform;
            _basePosition = _rect.anchoredPosition;
            m_CanvasGroup.alpha = 0f;
        }
        #endregion

        #region Public Methods
        public void Show(string text) => Show(text, m_HoldDuration);

        public void Show(string text, float holdDuration)
        {
            if (string.IsNullOrWhiteSpace(text))
                return;

            _queue.Enqueue((text, holdDuration));
            _routine ??= StartCoroutine(ProcessQueue());
        }

        // yellow keyword look
        public string Highlight(string text) =>
            $"<color=#{ColorUtility.ToHtmlStringRGB(m_HighlightColor)}>{text}</color>";

        public void Clear()
        {
            _queue.Clear();

            if (_routine != null)
                StopCoroutine(_routine);

            _routine = null;
            m_CanvasGroup.alpha = 0f;
            _rect.anchoredPosition = _basePosition;
        }
        #endregion

        #region Private Methods
        private IEnumerator ProcessQueue()
        {
            while (_queue.Count > 0)
            {
                var (text, hold) = _queue.Dequeue();
                m_Label.text = text;

                yield return Fade(0f, 1f, -m_RiseDistance, 0f);
                yield return new WaitForSecondsRealtime(hold);
                yield return Fade(1f, 0f, 0f, m_RiseDistance);
            }

            _routine = null;
        }

        private IEnumerator Fade(float from, float to, float offsetFrom, float offsetTo)
        {
            var elapsed = 0f;

            while (elapsed < m_FadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                var t = Mathf.SmoothStep(0f, 1f, elapsed / m_FadeDuration);
                m_CanvasGroup.alpha = Mathf.Lerp(from, to, t);
                _rect.anchoredPosition = _basePosition + Vector2.up * Mathf.Lerp(offsetFrom, offsetTo, t);
                yield return null;
            }

            m_CanvasGroup.alpha = to;
            _rect.anchoredPosition = _basePosition + Vector2.up * offsetTo;
        }
        #endregion
    }
}
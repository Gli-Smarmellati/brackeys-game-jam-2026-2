using BranchedDialogues.Runtime.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Runtime.Dialogues
{
    [AddComponentMenu("Dialogues/UI/Choice Clickable (UI)")]
    public class UiChoiceClickable : UiChoice
    {
        [Header("References")]
        [SerializeField] private Image m_ProgressBar;

        [Header("Settings")]
        [SerializeField] private float m_ProgressBarSpeed = 2f;

        private float _time;
        private bool _isPointerDown;

        protected override void Awake()
        {
            base.Awake();

            m_ProgressBar.fillAmount = _time = 0f;
        }

        private void Update()
        {
            if (!_isPointerDown)
                return;

            _time += Time.deltaTime * m_ProgressBarSpeed;
            m_ProgressBar.fillAmount = Mathf.Clamp01(_time);

            if (_time < 1f)
                return;

            OnSubmit(null);
        }

        #region Overrides
        public override void OnPointerDown(PointerEventData eventData)
        {
            base.OnPointerDown(eventData);
            _isPointerDown = true;
        }

        public override void OnPointerUp(PointerEventData eventData)
        {
            base.OnPointerUp(eventData);
            _isPointerDown = false;
            m_ProgressBar.fillAmount = _time = 0f;
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            base.OnPointerExit(eventData);
            _isPointerDown = false;
            m_ProgressBar.fillAmount = _time = 0f;
        }
        #endregion
    }
}
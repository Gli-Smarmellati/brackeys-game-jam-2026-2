using BranchedDialogues.Runtime.Core;
using SmartUI.Runtime.UI.Components;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Runtime.Dialogues
{
    [AddComponentMenu("Dialogues/UI/Choice Clickable (UI)")]
    public class UiChoiceClickable : SmartSelectable, ISubmitHandler, ICancelHandler
    {
        [Header("References")]
        [SerializeField] private Image m_ProgressBar;
        [SerializeField] private TMP_Text m_text;

        [Header("Settings")]
        [SerializeField] private float m_ProgressBarSpeed = 2f;

        public UnityEvent<Choice> onChosen;

        private float _time;
        private bool _isPointerDown;

        #region Properties
        public Choice Choice { get; private set; }
        #endregion

        protected override void OnEnable()
        {
            base.OnEnable();

            _isPointerDown = false;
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

            onChosen?.Invoke(Choice);
        }

        #region Overrides
        public void OnSubmit(BaseEventData eventData) => _isPointerDown = true;

        public void OnCancel(BaseEventData eventData)
        {
            _isPointerDown = false;
            m_ProgressBar.fillAmount = _time = 0f;
        }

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

        #region Public Methods
        public void ShowOption(Choice choice)
        {
            Choice = choice;
            gameObject.SetActive(choice != null);

            if (Choice != null)
                m_text.text = Choice.Text;
        }

        public void HideOption()
        {
            Choice = null;
            gameObject.SetActive(false);
        }
        #endregion
    }
}
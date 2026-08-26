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
        #region Public Variables
        [Header("References")]
        [SerializeField] private Image m_ProgressBar;
        [SerializeField] private TMP_Text m_text;

        [Header("Settings")]
        [SerializeField] private float m_ProgressBarSpeed = 2f;
        [SerializeField] private Color m_HighlightColor = new(0.23f, 0.47f, 0.73f);

        public UnityEvent<Choice> onChosen;
        #endregion

        #region Private Variables
        private float _time;
        private bool _isPointerDown;
        private string _highlightFormat;
        #endregion

        #region Properties
        public Choice Choice { get; private set; }
        #endregion

        #region Behaviour Callbacks
        protected override void Awake()
        {
            base.Awake();

            _highlightFormat = $"<color=#{ColorUtility.ToHtmlStringRGB(m_HighlightColor)}>";
        }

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
        #endregion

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
                m_text.text = Choice.Text.Replace("[", _highlightFormat).Replace("]", "</color>");
        }

        public void HideOption()
        {
            Choice = null;
            gameObject.SetActive(false);
        }
        #endregion
    }
}
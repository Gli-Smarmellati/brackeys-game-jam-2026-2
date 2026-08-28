using System.Collections;
using BranchedDialogues.Runtime.Core;
using Runtime.Dialogues;
using SmartUI.Runtime.UI.Components;
using TextFx;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BranchedDialogues.Runtime.UI
{
    [AddComponentMenu("Dialogues/UI/Dialogue Bubble Dynamic (UI)")]
    public class UiDialogueBubbleDynamic : SmartSelectable, IPointerClickHandler, ISubmitHandler
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Image m_PortraitLeft;
        [SerializeField] private Image m_PortraitRight;

        [Space]
        [SerializeField] private TMP_Text m_SpeakerNameText;
        [SerializeField] private TMP_Text m_Text;
        [SerializeField] private TextFxController m_TextEffect;

        [Header("Settings")]
        [SerializeField] private IdentitySO m_PlayerIdentity;
        [SerializeField] private HorizontalAlignmentOptions m_PlayerTextAlignment;
        [SerializeField] private HorizontalAlignmentOptions m_NormalTextAlignment;

        [Space]
        [SerializeField] private float m_TypingInterval = 0.02f;
        [SerializeField] private Color m_HighlightColor = new(0.23f, 0.47f, 0.73f);
        #endregion

        #region Private Variables
        private RectTransform _rect;
        private RectTransform _parentRect;

        private Camera _camera;

        private ISpeaker _target;

        private string _highlightFormat;

        private Coroutine _typingCoroutine;
        #endregion

        #region Behaviour Callbacks
        protected override void Awake()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
                return;
#endif

            _rect = GetComponent<RectTransform>();
            _parentRect = transform.parent.GetComponent<RectTransform>();

            _highlightFormat = $"<color=#{ColorUtility.ToHtmlStringRGB(m_HighlightColor)}>";
        }

        protected override void Start()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
                return;
#endif

            var canvas = GetComponentInParent<Canvas>();
            _camera = canvas.worldCamera ?? Camera.main;

            DialogueManager.OnSpeechRequested += OnSpeech;
            DialogueManager.OnSpeechDismiss += OnDismissSpeech;

            gameObject.SetActive(false);
        }

        protected override void OnEnable()
        {
            base.OnEnable();

#if UNITY_EDITOR
            if (!Application.isPlaying)
                return;
#endif

            _typingCoroutine = StartCoroutine(TypingCO());

            try
            {
                EventSystem.current?.SetSelectedGameObject(gameObject);
            }
            catch {}
        }

        /*private void Update()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
                return;
#endif

            if (!_target.Transform)
                return;

            var screenPoint = _camera.WorldToScreenPoint(_target.Transform.position + Vector3.up * 2);
            _rect.position = screenPoint;
        }*/

        protected override void OnDestroy()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
                return;
#endif

            DialogueManager.OnSpeechRequested -= OnSpeech;
            DialogueManager.OnSpeechDismiss -= OnDismissSpeech;
        }
        #endregion

        #region Overrides
        public void OnPointerClick(PointerEventData eventData)
        {
            if (!IsInteractable())
                return;

            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            Continue();
        }

        public void OnSubmit(BaseEventData eventData) => Continue();
        #endregion

        #region Public Methods
        public void Continue()
        {
            if (_typingCoroutine != null)
            {
                StopCoroutine(_typingCoroutine);
                _typingCoroutine = null;

                var mod = m_TextEffect.GetModifierGroupAt(0);
                mod.Mask.Start = 1f;
                return;
            }

            DialogueManager.Continue();
        }
        #endregion

        #region Private Methods
        private IEnumerator TypingCO()
        {
            var mod = m_TextEffect.GetModifierGroupAt(0);
            mod.Mask.Start = 0f;

            var totalTime = m_TypingInterval * m_Text.text.Length;
            var interval = new WaitForSeconds(m_TypingInterval);

            var t = 0f;
            while (t < totalTime) {
                t += m_TypingInterval;
                mod.Mask.Start = t / totalTime;
                yield return interval;
            }

            mod.Mask.Start = 1f;

            _typingCoroutine = null;
        }
        #endregion

        #region Event Methods
        private void OnSpeech(ISpeaker chatter, string text)
        {
            _target = chatter;
            m_Text.text = text.Replace("[", _highlightFormat).Replace("]", "</color>");

            if (chatter.Identity is PortrayableIdentity identity)
            {
                var isPlayer = chatter.Identity == m_PlayerIdentity;
                m_PortraitLeft.gameObject.SetActive(!isPlayer);
                m_PortraitRight.gameObject.SetActive(isPlayer);

                identity.TryGetName(out var characterName);
                m_SpeakerNameText.text = characterName;
                m_SpeakerNameText.horizontalAlignment = isPlayer ? m_PlayerTextAlignment : m_NormalTextAlignment;

                var portrait = isPlayer ? m_PortraitRight : m_PortraitLeft;
                portrait.sprite = identity.CurrentPortrait;
            }
            else
            {
                m_SpeakerNameText.gameObject.SetActive(false);
                m_PortraitLeft.gameObject.SetActive(false);
                m_PortraitRight.gameObject.SetActive(false);
            }

            gameObject.SetActive(true);
        }

        private void OnDismissSpeech(ISpeaker speaker)
        {
            if (_target != speaker)
                return;

            _target = null;
            gameObject.SetActive(false);
        }
        #endregion
    }
}
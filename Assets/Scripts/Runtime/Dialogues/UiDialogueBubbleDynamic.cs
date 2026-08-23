using BranchedDialogues.Runtime.Core;
using Runtime.Dialogues;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BranchedDialogues.Runtime.UI
{
    [AddComponentMenu("Dialogues/UI/Dialogue Bubble Dynamic (UI)")]
    public class UiDialogueBubbleDynamic : UIBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Image m_PortraitLeft;
        [SerializeField] private Image m_PortraitRight;

        [Space]
        [SerializeField] private TMP_Text m_Text;

        [Header("Settings")]
        [SerializeField] private IdentitySO m_PlayerIdentity;
        #endregion

        #region Private Variables
        private RectTransform _rect;
        private RectTransform _parentRect;

        private Camera _camera;

        private ISpeaker _target;
        #endregion

        #region Behaviour Callbacks
        protected override void Awake()
        {
            _rect = GetComponent<RectTransform>();
            _parentRect = transform.parent.GetComponent<RectTransform>();
        }

        protected override void Start()
        {
            var canvas = GetComponentInParent<Canvas>();
            _camera = canvas.worldCamera ?? Camera.main;

            DialogueManager.OnSpeechRequested += OnSpeech;
            DialogueManager.OnSpeechDismiss += OnDismissSpeech;

            gameObject.SetActive(false);
        }

        private void Update()
        {
            if (!_target.Transform)
                return;

            var screenPoint = _camera.WorldToScreenPoint(_target.Transform.position + Vector3.up * 2);
            _rect.position = screenPoint;
        }

        protected override void OnDestroy()
        {
            DialogueManager.OnSpeechRequested -= OnSpeech;
            DialogueManager.OnSpeechDismiss -= OnDismissSpeech;
        }
        #endregion

        #region Public Methods
        public void Continue() => DialogueManager.Continue();
        #endregion

        #region Event Methods
        private void OnSpeech(ISpeaker chatter, string text)
        {
            _target = chatter;
            m_Text.text = text;

            if (chatter.Identity is PortrayableIdentity identity)
            {
                var isPlayer = chatter.Identity == m_PlayerIdentity;
                m_PortraitLeft.gameObject.SetActive(!isPlayer);
                m_PortraitRight.gameObject.SetActive(isPlayer);

                var portrait = isPlayer ? m_PortraitRight : m_PortraitLeft;
                portrait.sprite = identity.Portrait;
            }
            else
            {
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
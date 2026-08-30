using System.Collections.Generic;
using BranchedDialogues.Runtime.Core;
using Runtime.Dialogues;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BranchedDialogues.Runtime.UI {
    [AddComponentMenu("Dialogues/UI/Dialogue Choices Better (UI)")]
    public class UiDialogueChoicesBetter : UIBehaviour {
        #region Public Variables
        [SerializeField] private List<UiChoiceClickable> m_choices = new();
        #endregion

        #region Private Variables
        private RectTransform _rect;
        private RectTransform _parentRect;

        private Camera _camera;

        private ISpeaker _target;
        private bool _isSubmitAllowed;
        #endregion

        #region Behaviour Callbacks
        protected override void Awake() {
            _rect = GetComponent<RectTransform>();
            _parentRect = transform.parent.GetComponent<RectTransform>();

            m_choices.ForEach(c => c.onChosen.AddListener(OnOptionChosen));
        }

        protected override void Start() {
            var canvas = GetComponentInParent<Canvas>();
            _camera = canvas.worldCamera ?? Camera.main;

            DialogueManager.OnChoiceRequested += OnChoice;
            DialogueManager.OnChoiceDismiss += OnChoiceDismiss;

            gameObject.SetActive(false);
        }

        /*private void Update() {
            if (!_target.Transform)
                return;

            var screenPoint = RectTransformUtility.WorldToScreenPoint(_camera, _target.Transform.position);
            if (!RectTransformUtility.ScreenPointToWorldPointInRectangle(_parentRect, screenPoint, _camera, out var point))
                return;

            _rect.localPosition = point;
        }*/

        protected override void OnDestroy() {
            DialogueManager.OnChoiceRequested -= OnChoice;
            DialogueManager.OnChoiceDismiss -= OnChoiceDismiss;
        }
        #endregion

        #region Event Methods
        private void OnChoice(ISpeaker speaker, Choice[] choices) {
            _target = speaker;

            var choicesLength = choices.Length;
            for (var i = 0; i < m_choices.Count; i++) {
                if (i >= choicesLength)
                    m_choices[i].HideOption();
                else
                    m_choices[i].ShowOption(choices[i]);
            }

            _isSubmitAllowed = false;

            EventSystem.current.SetSelectedGameObject(m_choices[0].gameObject);
            gameObject.SetActive(true);
        }

        private void OnChoiceDismiss(ISpeaker speaker) => OnProceed();

        private void OnProceed() {
            _target = null;
            gameObject.SetActive(false);
        }

        private void OnOptionChosen(Choice choice) {
            if (!_isSubmitAllowed) {
                _isSubmitAllowed = true;
                return;
            }

            DialogueManager.Choose(choice.Uid);
            OnProceed();
        }
        #endregion
    }
}
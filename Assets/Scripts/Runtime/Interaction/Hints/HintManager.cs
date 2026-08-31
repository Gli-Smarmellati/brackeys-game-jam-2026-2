using BranchedDialogues.Runtime.Components;
using BranchedDialogues.Runtime.Core;
using UnityEngine;
using TMPro;

namespace Runtime.Interaction.Hints
{
    public class HintManager : MonoBehaviour
    {
        public static HintManager Instance { get; private set; }

        [SerializeField] private TextMeshProUGUI hintTextUI;
        [SerializeField] private GameObject hintPanel;
        [SerializeField] private Color highlightColor = new(0.23f, 0.47f, 0.73f);
        [SerializeField] private float defaultDisplayDuration = 4f;

        private bool _dialogueOngoing;
        private string _pendingMessage;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);

            hintPanel.SetActive(false);
        }

        private void OnEnable()
        {
            DialogueManager.OnDialogueStarting += OnDialogueStarting;
            DialogueManager.OnDialogueEnding += OnDialogueEnding;
        }

        private void OnDisable()
        {
            DialogueManager.OnDialogueStarting -= OnDialogueStarting;
            DialogueManager.OnDialogueEnding -= OnDialogueEnding;
        }

        public void ShowHint(string message, float duration = -1f)
        {
            if (string.IsNullOrEmpty(message)) return;

            _pendingMessage = message;

            if (_dialogueOngoing)
                return;

            if (hintPanel != null) hintPanel.SetActive(true);
            if (!hintTextUI)
                return;

            hintTextUI.text = message
                .Replace("[", $"<color=#{ColorUtility.ToHtmlStringRGB(highlightColor)}>")
                .Replace("]", "</color>");
        }

        public void HideHint()
        {
            _pendingMessage = null;

            if (hintPanel != null)
                hintPanel.SetActive(false);
        }

        private void OnDialogueStarting(DialogueHost host, DialogueSO instance)
        {
            _dialogueOngoing = true;

            if (hintPanel != null)
                hintPanel.SetActive(false);
        }

        private void OnDialogueEnding(DialogueHost host, DialogueSO instance)
        {
            _dialogueOngoing = false;

            if (!string.IsNullOrEmpty(_pendingMessage))
                ShowHint(_pendingMessage);
        }
    }
}
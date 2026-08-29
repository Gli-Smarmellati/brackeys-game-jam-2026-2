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

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);

            hintPanel.SetActive(false);
        }

        public void ShowHint(string message, float duration = -1f)
        {
            if (string.IsNullOrEmpty(message)) return;

            if (hintPanel != null) hintPanel.SetActive(true);
            if (!hintTextUI)
                return;

            hintTextUI.text = message
                .Replace("[", $"<color=#{ColorUtility.ToHtmlStringRGB(highlightColor)}>")
                .Replace("]", "</color>");
        }

        public void HideHint()
        {
            if (hintPanel != null)
                hintPanel.SetActive(false);
        }
    }
}
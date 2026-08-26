using System.Collections;
using UnityEngine;
using TMPro;

namespace Runtime.Interaction.Hints
{
    public class HintManager : MonoBehaviour
    {
        public static HintManager Instance { get; private set; }

        [SerializeField] private TextMeshProUGUI hintTextUI;
        [SerializeField] private GameObject hintPanel;
        [SerializeField] private float defaultDisplayDuration = 4f;

        private Coroutine m_HideCoroutine;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        public void ShowHint(string message, float duration = -1f)
        {
            if (string.IsNullOrEmpty(message)) return;

            if (hintPanel != null) hintPanel.SetActive(true);
            if (hintTextUI != null) hintTextUI.text = message;

            if (m_HideCoroutine != null) StopCoroutine(m_HideCoroutine);

            float displayTime = duration > 0 ? duration : defaultDisplayDuration;
            m_HideCoroutine = StartCoroutine(HideAfterDelay(displayTime));
        }

        public void HideHint()
        {
            if (m_HideCoroutine != null) StopCoroutine(m_HideCoroutine);
            if (hintPanel != null) hintPanel.SetActive(false);
        }

        private IEnumerator HideAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            HideHint();
        }
    }
}
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Runtime.Interaction.Hints;

namespace Runtime.Interaction
{
    public class PhonePasswordUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TMP_InputField passwordInputField;
        [SerializeField] private GameObject passwordPanel;
        [SerializeField] private GameObject phoneHomeScreenPanel;
        [SerializeField] private Button submitButton;

        [Header("Settings")]
        [SerializeField] private string correctPassword = "2017";

        private void Awake()
        {
            if (passwordInputField != null)
            {
                passwordInputField.contentType = TMP_InputField.ContentType.Password;
            }
        }

        private void OnEnable()
        {
            if (submitButton != null)
            {
                submitButton.onClick.AddListener(OnSubmitClicked);
            }

            if (passwordInputField != null)
            {
                passwordInputField.onSubmit.AddListener(OnSubmitPassword);
            }
        }

        private void OnDisable()
        {
            if (submitButton != null)
            {
                submitButton.onClick.RemoveListener(OnSubmitClicked);
            }

            if (passwordInputField != null)
            {
                passwordInputField.onSubmit.RemoveListener(OnSubmitPassword);
            }
        }

        public void OnSubmitClicked()
        {
            if (passwordInputField != null)
            {
                OnSubmitPassword(passwordInputField.text);
            }
        }

        public void OnSubmitPassword(string inputPassword)
        {
            if (inputPassword == correctPassword)
            {
                UnlockPhone();
            }
            else
            {
                if (HintManager.Instance != null)
                {
                    HintManager.Instance.ShowHint("That’s not right.\n " +
                        "<i> Maybe there’s a way to get the answer out of " +
                        "<color=#FFCC00> <b> [Eli] </b> </color>.</i>");
                }

                if (passwordInputField != null)
                {
                    passwordInputField.text = string.Empty;
                    passwordInputField.ActivateInputField();
                }
            }
        }

        private void UnlockPhone()
        {
            Debug.Log("Eli's phone unlocked successfully!");

            if (passwordPanel != null)
                passwordPanel.SetActive(false);

            if (phoneHomeScreenPanel != null)
                phoneHomeScreenPanel.SetActive(true);
        }

        public void AddDigit(string digit)
        {
            if (passwordInputField != null)
            {
                passwordInputField.text += digit;
            }
        }

        public void Backspace()
        {
            if (passwordInputField != null && passwordInputField.text.Length > 0)
            {
                passwordInputField.text = passwordInputField.text.Substring(0, passwordInputField.text.Length - 1);
            }
        }

        public void ClearInput()
        {
            if (passwordInputField != null)
            {
                passwordInputField.text = string.Empty;
            }
        }
    }
}
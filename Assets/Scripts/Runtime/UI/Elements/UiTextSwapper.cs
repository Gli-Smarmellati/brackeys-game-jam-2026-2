using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Runtime.UI.Elements
{
    [AddComponentMenu("UI/Elements/Text Swapper")]
    public class UiTextSwapper : UIBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private TMP_Text m_Text;

        [Header("Settings")]
        [SerializeField, TextArea(2, 4)] private string m_TextA;
        [SerializeField, TextArea(2, 4)] private string m_TextB;
        #endregion

        #region Public Methods
        public void SetText(bool b) => m_Text.text = b ? m_TextB : m_TextA;
        #endregion
    }
}
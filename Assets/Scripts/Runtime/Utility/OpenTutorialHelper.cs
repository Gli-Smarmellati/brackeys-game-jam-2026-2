using Runtime.Core;
using Runtime.UI;
using UnityEngine;

namespace Runtime.Utility
{
    [AddComponentMenu("Utility/Open Tutorial Helper")]
    public class OpenTutorialHelper : MonoBehaviour
    {
        #region Public Variables
        [SerializeField] private TutorialInfoSO m_Tutorial;
        [SerializeField] private bool m_OpenOnce = true;
        #endregion

        #region Public Methods
        public void Open()
        {
            GameManager.Singleton.RequestTutorial(m_Tutorial);

            if (m_OpenOnce)
                Destroy(this);
        }
        #endregion
    }
}
using System.Collections;
using Izinspector.Runtime.Types;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Runtime.Core
{
    [AddComponentMenu("Core/Bootstrapper")]
    public class Bootstrapper : MonoBehaviour
    {
        #region Public Variables
        [SerializeField] private SceneReference m_SceneToLoadNext;
        #endregion

        #region Behaviour Callbacks
#if !UNITY_WEBGL
        private IEnumerator Start() {
            yield return null;

            // TODO - Initialize or load data

            SceneManager.LoadScene(m_SceneToLoadNext);
        }
#endif
        #endregion

        #region Public Methods
        public void Boot() => SceneManager.LoadScene(m_SceneToLoadNext);
        #endregion
    }
}
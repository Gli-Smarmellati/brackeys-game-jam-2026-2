using Runtime.Core;
using UnityEngine;

namespace Runtime.Actions
{
    [AddComponentMenu("Actions/Action Completer")]
    public class ActionCompleter : MonoBehaviour
    {
        #region Public Variables
        [Header("Settings")]
        [SerializeField] private Action m_Action;
        #endregion

        #region Public Methods
        public void Complete() => MasterManager.Singleton.Actions.DoAction(m_Action);
        #endregion
    }
}
using System;
using UnityEngine;

namespace Runtime.Nights
{
    public enum ConditionScope
    {
        Ever,
        Today
    }

    [Serializable]
    public class DeathCondition
    {
        #region Public Variables
        [SerializeField] private Action m_action;
        [SerializeField] private bool m_mustBeCompleted = true;
        [SerializeField] private ConditionScope m_scope = ConditionScope.Ever;
        #endregion

        #region Public Methods
        public bool IsMet(ActionManager actions)
        {
            if (!m_action || !actions)
                return false;

            var done = m_scope == ConditionScope.Today
                ? actions.actionsCompletedToday.Contains(m_action)
                : actions.completedActions.Contains(m_action);

            return done == m_mustBeCompleted;
        }

        public string Parse() =>
            $"{(m_mustBeCompleted ? "Did" : "Did not do")} '{(m_action ? m_action.name : "none")}' ({m_scope})";
        #endregion
    }
}
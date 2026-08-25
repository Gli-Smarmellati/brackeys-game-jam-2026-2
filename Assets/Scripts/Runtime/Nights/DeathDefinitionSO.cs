using UnityEngine;

namespace Runtime.Nights
{
    [CreateAssetMenu(menuName = "Data/Death", fileName = "New Death", order = 0)]
    public class DeathDefinitionSO : ScriptableObject
    {
        #region Public Variables
        [field: Header("Settings")]
        [field: SerializeField] public string DisplayName { get; private set; }

        // higher wins when several deaths are valid
        [field: SerializeField] public int Priority { get; private set; }

        [field: SerializeField, TextArea(2, 4)] public string OutroText { get; private set; }

        [Header("Conditions")]
        [SerializeField] private DeathCondition[] m_conditions;
        #endregion

        #region Public Methods
        // no conditions means it's the fallback, always valid
        public bool IsValid(ActionManager actions)
        {
            if (m_conditions == null || m_conditions.Length == 0)
                return true;

            foreach (var condition in m_conditions)
            {
                if (!condition.IsMet(actions))
                    return false;
            }

            return true;
        }
        #endregion
    }
}
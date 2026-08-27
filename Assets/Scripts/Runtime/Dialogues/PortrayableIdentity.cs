using System.Collections.Generic;
using BranchedDialogues.Runtime.Core;
using UnityEngine;

namespace Runtime.Dialogues
{
    [CreateAssetMenu(menuName = "Branched Dialogues", fileName = "New Portrayable Identity", order = 0)]
    public class PortrayableIdentity : IdentitySO
    {
        #region Types
        [System.Serializable]
        private sealed class Expression
        {
            [SerializeField] private string m_Name;
            [SerializeField] private Sprite m_Sprite;

            public string Name => m_Name;
            public Sprite Sprite => m_Sprite;
        }
        #endregion

        #region Public Variables
        [field: SerializeField] public Sprite Portrait { get; private set; }
        [SerializeField] private IdentityKnowledgeSO m_IdentityKnowledge;

        [Space]
        [SerializeField] private List<Expression> m_Expressions = new();
        #endregion

        #region Private Variables
        private Sprite _currentExpression;
        #endregion

        #region Properties
        public Sprite CurrentPortrait => _currentExpression ? _currentExpression : Portrait;
        #endregion

        #region Override
        public override void SoftReset()
        {
            _currentExpression = null;

#if UNITY_EDITOR
            m_IdentityKnowledge?.SoftReset_Editor();
#endif
        }
        #endregion

        #region Public Methods
        public bool TryGetName(out string characterName)
        {
            if (!m_IdentityKnowledge)
            {
                characterName = Name;
                return false;
            }

            characterName = m_IdentityKnowledge.IsKnown ? Name : "Unknown";
            return m_IdentityKnowledge.IsKnown;
        }

        public bool TryGetExpression(string expressionName, out Sprite sprite)
        {
            foreach (Expression expression in m_Expressions)
            {
                if (expression.Name != expressionName)
                    continue;

                sprite = expression.Sprite;
                return true;
            }

            sprite = null;
            return false;
        }

        public void SetExpression(string expressionName)
        {
            if (!TryGetExpression(expressionName, out Sprite sprite))
            {
                Debug.LogWarning($"No expression named '{expressionName}' on {name}");
                return;
            }

            _currentExpression = sprite;
        }
        #endregion
    }
}
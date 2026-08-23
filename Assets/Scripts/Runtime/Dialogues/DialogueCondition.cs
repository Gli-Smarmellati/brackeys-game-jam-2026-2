using UnityEngine;
using VariablesSystem.Runtime.Core;

namespace Runtime.Dialogues
{
    [System.Serializable]
    public abstract class DialogueCondition
    {
        #region Public Variables
        [SerializeField] private VariableResolver m_Variable;
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        #endregion

        #region Public Methods
        public bool Resolve(IVariableUser varUser) => OnResolve(varUser, m_Variable);
        #endregion

        #region Private Methods
        protected abstract bool OnResolve(IVariableUser varUser, VariableResolver resolver);
        #endregion
    }

    [System.Serializable]
    public abstract class DialogueConditionGeneric<T> : DialogueCondition
    {
        #region Public Variables
        [SerializeField] private T m_Value;
        #endregion

        #region Public Methods
        protected override bool OnResolve(IVariableUser varUser, VariableResolver resolver)
        {
            var variable = resolver.Resolve<T>(varUser);

            if (variable == null)
                return false;

            var value = variable.GetValue();
            return value != null && Equals(value, m_Value);
        }
        #endregion
    }

    [System.Serializable]
    public sealed class DialogueBoolCondition : DialogueConditionGeneric<bool> { }

    [System.Serializable]
    public sealed class DialogueIntCondition : DialogueConditionGeneric<int> { }

    [System.Serializable]
    public sealed class DialogueStringCondition : DialogueConditionGeneric<string> { }
}
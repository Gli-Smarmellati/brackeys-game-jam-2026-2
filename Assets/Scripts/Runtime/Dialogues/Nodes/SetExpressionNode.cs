using BranchedDialogues.Runtime.Core;
using TotalGraph.Runtime.Attributes;
using TotalGraph.Runtime.Utility;
using UnityEngine;

namespace Runtime.Dialogues.Nodes
{
    [SearchAs("Expression/Set Expression")]
    [System.Serializable]
    public sealed class SetExpressionNode : DialogueNodeBase
    {
        #region Public Variables
        [SerializeField] private PortrayableIdentity m_Identity;
        [SerializeField] private string m_Expression;
        #endregion

        #region Overrides
#if UNITY_EDITOR
        protected override void OnSetUp()
        {
            base.OnSetUp();

            this.Colorize(k_colorAction);

            AddInput(k_portIn, "In", true, typeof(void));
            AddOutput(k_portOut, "Out", false, typeof(void));
        }
#endif

        protected override void OnExecute() => Continue();

        protected override DialogueNodeBase OnEvaluate()
        {
            m_Identity.SetExpression(m_Expression);
            return GetChildAt(0);
        }
        #endregion
    }
}
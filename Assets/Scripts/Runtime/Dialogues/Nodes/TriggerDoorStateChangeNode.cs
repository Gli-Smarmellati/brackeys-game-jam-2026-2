using BranchedDialogues.Runtime.Core;
using TotalGraph.Runtime.Attributes;
using TotalGraph.Runtime.Utility;
using UnityEngine;

namespace Runtime.Dialogues.Nodes {
    [SearchAs("Events/Set Door State")]
    [System.Serializable]
    public sealed class TriggerDoorStateChangeNode : DialogueNodeBase
    {
        #region Public Variables
        [SerializeField] private string m_DoorId;
        [SerializeField] private bool m_Open = true;
        #endregion

        #region Overrides
#if UNITY_EDITOR
        protected override void OnSetUp()
        {
            base.OnSetUp();
            AddInput(k_portIn, "In", true, typeof(void));
            AddOutput(k_portOut, "Out", false, typeof(void));
            this.Colorize(k_colorBranch);
        }
#endif

        protected override void OnExecute()
        {
            // TODO - To check when the door programmatical open/close system will be implemented...
            Debug.LogWarning("DoorId: " + m_DoorId + $" would have {(m_Open ? "opened" : "closed")}\n", Executor);

            Continue();
        }

        protected override DialogueNodeBase OnEvaluate() => GetChildAt(0);
        #endregion
    }
}
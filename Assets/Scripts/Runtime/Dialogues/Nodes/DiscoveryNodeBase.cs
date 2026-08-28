using BranchedDialogues.Runtime.Core;
using TotalGraph.Runtime.Utility;

namespace Runtime.Dialogues.Nodes
{
    // [SearchAs("Discovery/NODE_NAME")]
    [System.Serializable]
    public abstract class DiscoveryNodeBase : DialogueNodeBase
    {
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

        protected override void OnExecute()
        {
            OnDiscover();
            Continue();
        }

        protected override DialogueNodeBase OnEvaluate() => GetChildAt(0);
        #endregion

        #region Private Methods
        protected abstract void OnDiscover();
        #endregion
    }
}
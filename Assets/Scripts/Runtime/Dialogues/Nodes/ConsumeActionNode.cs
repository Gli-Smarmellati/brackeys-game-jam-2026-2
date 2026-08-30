using BranchedDialogues.Runtime.Core;
using Runtime.Core;
using TotalGraph.Runtime.Attributes;
using TotalGraph.Runtime.Utility;
using UnityEngine;

namespace Runtime.Dialogues.Nodes {
    [SearchAs("Consume Action")]
    [System.Serializable]
    public class ConsumeActionNode : DialogueNodeBase
    {
        #region Overrides
#if UNITY_EDITOR
        protected override void OnSetUp()
        {
            base.OnSetUp();

            this.Colorize(k_colorEnd);

            AddInput(k_portIn, "In", true, typeof(void));
            AddOutput(k_portOut, "Out", false, typeof(void));
        }
#endif

        private bool _didExecute;

        protected override void OnExecute()
        {
            if (_didExecute) {
                Continue();
                return;
            }

            _didExecute = true;
            Debug.Log("Consuming action...\n", Dialogue);
            MasterManager.Singleton.Time.SpendActionsSilent(1);

            if (MasterManager.Singleton.Time.ActionsLeft > 0) {
                Continue();
                return;
            }

            DialogueManager.DismissText();
            DialogueManager.DismissChoices();
            DialogueManager.TryEndDialogue(Dialogue);
        }

        protected override DialogueNodeBase OnEvaluate() => MasterManager.Singleton.Time.ActionsLeft > 0 ? GetChildAt(0) : null;
        #endregion
    }
}
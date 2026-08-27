using BranchedDialogues.Runtime.Core;
using TotalGraph.Runtime.Attributes;
using TotalGraph.Runtime.Utility;
using UnityEngine;

namespace Runtime.Dialogues.Nodes {
    [SearchAs("Events/Teleport")]
    [System.Serializable]
    public sealed class TriggerTeleportNode : DialogueNodeBase
    {
        #region Public Variables
        [SerializeField] private PortrayableIdentity m_Identity;
        [SerializeField] private string m_TeleportPointId;

        [Space]
        [SerializeField] private bool m_WaitForTeleportToFinish;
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
            if (DialogueManager.TryGetSpeaker(m_Identity, out var speaker))
            {
                if (m_WaitForTeleportToFinish)
                {
                    // TODO - To check when teleportation will be implemented... should subscribe the "OnDestinationReached" method
                    speaker.Transform.SendMessage("Teleport", m_TeleportPointId);
                    return;
                }

                // TODO - To check when teleportation will be implemented...
                speaker.Transform.SendMessage("Teleport", m_TeleportPointId);
            }

            Continue();
        }

        protected override DialogueNodeBase OnEvaluate() => GetChildAt(0);
        #endregion
    }
}
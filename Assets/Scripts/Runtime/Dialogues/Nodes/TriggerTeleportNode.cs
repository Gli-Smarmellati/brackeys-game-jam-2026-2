using BranchedDialogues.Runtime.Core;
using Runtime.Teleport;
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

            this.Colorize(k_colorAction);

            AddInput(k_portIn, "In", true, typeof(void));
            AddOutput(k_portOut, "Out", false, typeof(void));
        }
#endif

        protected override void OnExecute()
        {
            if (DialogueManager.TryGetSpeaker(m_Identity, out var speaker))
            {
                if (m_WaitForTeleportToFinish)
                {
                    // TODO - ...should subscribe the "OnDestinationReached" method
                    Teleporter.TryTeleport(speaker.Transform, m_TeleportPointId);
                    return;
                }

                Teleporter.TryTeleport(speaker.Transform, m_TeleportPointId);
            }

            Continue();
        }

        protected override DialogueNodeBase OnEvaluate() => GetChildAt(0);
        #endregion
    }
}
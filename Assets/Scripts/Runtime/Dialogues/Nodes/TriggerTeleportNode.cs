using BranchedDialogues.Runtime.Core;
using Runtime.Core;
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
                if (!speaker.Transform.TryGetComponent(out Teleportable teleportable)) {
                    Continue();
                    return;
                }

                if (m_WaitForTeleportToFinish)
                {
                    teleportable.TryTeleportTo(m_TeleportPointId, OnDestinationReached);
                    return;
                }

                teleportable.TryTeleportTo(m_TeleportPointId, OnDestinationReached);
            }

            Continue();
        }

        protected override DialogueNodeBase OnEvaluate() => GetChildAt(0);
        #endregion

        #region Event Methods
        private void OnDestinationReached() => Continue();
        #endregion
    }
}
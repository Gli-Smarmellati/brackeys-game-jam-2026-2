using BranchedDialogues.Runtime.Core;
using Runtime.Core;
using TotalGraph.Runtime.Attributes;
using TotalGraph.Runtime.Utility;
using UnityEngine;

namespace Runtime.Dialogues.Nodes {
    [SearchAs("Player/Move To Destination")]
    [System.Serializable]
    public sealed class PlayerGoToDestinationNode : DialogueNodeBase
    {
        #region Public Variables
        [SerializeField] private string m_TargetPointId;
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
            var player = GameManager.Singleton.GetPlayer();
            if (player.Movement.TryMoveTo(m_TargetPointId, OnDestinationReached))
                return;

            // If movement fails, fallback to teleportation...
            // TODO - To check when teleportation will be implemented... should subscribe the "OnDestinationReached" method
            player.SendMessage("Teleport", m_TargetPointId);
        }

        protected override DialogueNodeBase OnEvaluate() => GetChildAt(0);
        #endregion

        #region Event Methods
        private void OnDestinationReached() => Continue();
        #endregion
    }
}
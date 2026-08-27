using BranchedDialogues.Runtime.Core;
using Runtime.Core;
using Runtime.Teleport;
using TotalGraph.Runtime.Attributes;
using TotalGraph.Runtime.Utility;
using UnityEngine;

namespace Runtime.Dialogues.Nodes
{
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

            // pathfinding failed so teleport instead - Donags
            if (player.TryGetComponent(out Teleportable teleportable))
            {
                void OnStateChange(TeleportState state)
                {
                    if (state != TeleportState.Completed && state != TeleportState.Failed)
                        return;

                    teleportable.OnTeleportStateChange -= OnStateChange;
                    OnDestinationReached();
                }

                teleportable.OnTeleportStateChange += OnStateChange;
                teleportable.Teleport(m_TargetPointId);
                return;
            }

            Debug.LogWarning("No Teleportable on the player\n");
            OnDestinationReached();
        }

        protected override DialogueNodeBase OnEvaluate() => GetChildAt(0);
        #endregion

        #region Event Methods
        private void OnDestinationReached() => Continue();
        #endregion
    }
}
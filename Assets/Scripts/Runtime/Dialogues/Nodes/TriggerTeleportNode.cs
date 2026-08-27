using BranchedDialogues.Runtime.Core;
using Runtime.Teleport;
using TotalGraph.Runtime.Attributes;
using TotalGraph.Runtime.Utility;
using UnityEngine;

namespace Runtime.Dialogues.Nodes
{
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
                // swapped SendMessage for a direct ref so it warns instead of failing quietly - Donags
                if (speaker.Transform.TryGetComponent(out Teleportable teleportable))
                {
                    if (m_WaitForTeleportToFinish)
                    {
                        // waits for the fade out, move and fade back in before continuing - Donags
                        void OnStateChange(TeleportState state)
                        {
                            if (state != TeleportState.Completed && state != TeleportState.Failed)
                                return;

                            teleportable.OnTeleportStateChange -= OnStateChange;
                            Continue();
                        }

                        teleportable.OnTeleportStateChange += OnStateChange;
                        teleportable.Teleport(m_TeleportPointId);
                        return;
                    }

                    teleportable.Teleport(m_TeleportPointId);
                }
                else
                {
                    Debug.LogWarning($"No Teleportable on {speaker.Transform.name}\n");
                }
            }

            Continue();
        }

        protected override DialogueNodeBase OnEvaluate() => GetChildAt(0);
        #endregion
    }
}
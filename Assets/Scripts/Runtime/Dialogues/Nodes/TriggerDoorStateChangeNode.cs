using BranchedDialogues.Runtime.Core;
using Runtime.Doors;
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

            this.Colorize(k_colorAction);

            AddInput(k_portIn, "In", true, typeof(void));
            AddOutput(k_portOut, "Out", false, typeof(void));
        }
#endif

        protected override void OnExecute()
        {
            if (DoorRegistry.TryGet(m_DoorId, out Door door))
                door.SetOpen(m_Open);
            else
                Debug.LogWarning($"No door found with id '{m_DoorId}'");

            Continue();
        }

        protected override DialogueNodeBase OnEvaluate() => GetChildAt(0);
        #endregion
    }
}
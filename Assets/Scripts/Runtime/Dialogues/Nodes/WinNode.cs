using BranchedDialogues.Runtime.Core;
using Izinspector.Runtime.Types;
using SmartUI.Runtime.UI;
using TotalGraph.Runtime.Attributes;
using TotalGraph.Runtime.Utility;
using UnityEngine;

namespace Runtime.Dialogues.Nodes {
    [SearchAs("Win")]
    [System.Serializable]
    public sealed class WinNode : DialogueNodeBase
    {
        #region Public Variables
        [SerializeField] private SceneReference m_Scene;
        [SerializeField] private string m_Expression;
        #endregion

        #region Overrides
#if UNITY_EDITOR
        protected override void OnSetUp()
        {
            base.OnSetUp();

            this.Colorize(k_colorEnd);

            AddInput(k_portIn, "In", true, typeof(void));
        }
#endif

        protected override void OnExecute()
        {
            Continue();
            UiLoadingScreen.Singleton.TryLoadScenes(m_Scene);
        }

        protected override DialogueNodeBase OnEvaluate() => null;
        #endregion
    }
}
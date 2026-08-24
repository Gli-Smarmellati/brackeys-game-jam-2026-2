using UnityEngine;

namespace Runtime.Utility {
    public class AnimationEventSimple : StateMachineBehaviour
    {
        #region Types
        [System.Flags]
        public enum StatePhase {
            [InspectorName("Don't Trigger")] DontTrigger = 0,
            OnEnter = 1,
            OnExit = 2,
            OnEnterAndExit = ~0
        }
        #endregion

        #region Public Variables
        [SerializeField] private StatePhase m_when = StatePhase.OnEnter;

        [Space]
        [SerializeField] private string m_FunctionName;
        [SerializeField] private string m_StringParameter;
        [SerializeField] private float m_floatParameter;
        [SerializeField] private int m_intParameter;
        [SerializeField] private Object m_ObjectParameter;
        #endregion

        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (!m_when.HasFlag(StatePhase.OnEnter))
                return;

            animator.SendMessage(m_FunctionName, new AnimationEvent
            {
                functionName = m_FunctionName,
                stringParameter = m_StringParameter,
                floatParameter = m_floatParameter,
                intParameter = m_intParameter,
                objectReferenceParameter = m_ObjectParameter
            });
        }

        public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (!m_when.HasFlag(StatePhase.OnExit))
                return;

            animator.SendMessage(m_FunctionName, new AnimationEvent
            {
                functionName = m_FunctionName,
                stringParameter = m_StringParameter,
                floatParameter = m_floatParameter,
                intParameter = m_intParameter,
                objectReferenceParameter = m_ObjectParameter
            });
        }
    }
}
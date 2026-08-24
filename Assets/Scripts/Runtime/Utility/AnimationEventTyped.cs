using System.Reflection;
using UnityEngine;
using UnityEngine.Animations;

namespace Runtime.Utility {
    public class AnimationEventTyped : StateMachineBehaviour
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
        [SerializeField] private string m_ScriptTypeName;
        [SerializeField] private string m_FunctionName;
        [SerializeField] private string m_StringParameter;
        [SerializeField] private float m_floatParameter;
        [SerializeField] private int m_intParameter;
        [SerializeField] private Object m_ObjectParameter;
        #endregion

        #region Private Variables
        private object _target;
        private MethodInfo _methodInfo;
        private bool _hasParam;
        #endregion

        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (_methodInfo == null)
                InitMethodInfo(animator);

            if (!m_when.HasFlag(StatePhase.OnEnter))
                return;

            if (_methodInfo == null)
                return;

            if (!_hasParam)
            {
                _methodInfo.Invoke(_target, null);
                return;
            }

            var evt = new AnimationEvent
            {
                functionName = m_FunctionName,
                stringParameter = m_StringParameter,
                floatParameter = m_floatParameter,
                intParameter = m_intParameter,
                objectReferenceParameter = m_ObjectParameter
            };
            _methodInfo.Invoke(_target, new object[] { evt });
        }

        public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (!m_when.HasFlag(StatePhase.OnExit))
                return;

            if (_methodInfo == null)
                return;

            if (!_hasParam)
            {
                _methodInfo.Invoke(_target, null);
                return;
            }

            var evt = new AnimationEvent
            {
                functionName = m_FunctionName,
                stringParameter = m_StringParameter,
                floatParameter = m_floatParameter,
                intParameter = m_intParameter,
                objectReferenceParameter = m_ObjectParameter
            };
            _methodInfo.Invoke(_target, new object[] { evt });
        }

        #region Private Methods
        private void InitMethodInfo(Animator animator)
        {
            var component = animator.GetComponent(m_ScriptTypeName) as MonoBehaviour;
            if (!component)
            {
                Debug.LogWarning($"'Animation Types Event' won't work because the component of type '{m_ScriptTypeName}' is not attached\n", animator);
                return;
            }

            _target = component;
            _methodInfo = component.GetType().GetMethod(m_FunctionName, BindingFlags.Instance | BindingFlags.Public, null, new System.Type[1] { typeof(AnimationEvent) }, null);

            if (_methodInfo == null) {
                _hasParam = false;
                _methodInfo = component.GetType().GetMethod(m_FunctionName, BindingFlags.Instance | BindingFlags.Public, null, System.Type.EmptyTypes, null);
            }
            else
                _hasParam = true;

            if (_methodInfo == null)
                Debug.LogWarning($"'Animation Types Event' won't work because the method '{m_FunctionName}' was not found\n", animator);
        }
        #endregion
    }
}
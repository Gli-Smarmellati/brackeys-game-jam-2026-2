using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using STOP_MODE = FMOD.Studio.STOP_MODE;

namespace Runtime.Audio
{
    public class AudioLoopController : StateMachineBehaviour
    {
        [SerializeField] private EventReference m_eventReference;
        private EventInstance _eventInstance;
        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo,
            int layerIndex)
        {
            _eventInstance = RuntimeManager.CreateInstance(m_eventReference);
            _eventInstance.set3DAttributes(animator.transform.position.To3DAttributes());
            _eventInstance.start();
            _eventInstance.release();
        }

        public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            _eventInstance.stop(STOP_MODE.ALLOWFADEOUT);
        }
    }
}
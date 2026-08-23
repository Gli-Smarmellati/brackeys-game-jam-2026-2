using FMODUnity;
using UnityEngine;
using FMOD.Studio;
using Izinspector.Runtime.PropertyAttributes;

namespace Runtime.Audio
{
    [AddComponentMenu("Audio/Footsteps Player")]
    public class FootstepsPlayer : MonoBehaviour
    {
        #region Constants
        private const string k_GroundTypeParameterName = "GroundType";
        #endregion

        #region Public Variables
        [SerializeField] private EventReference m_FootstepsSound;
        [SerializeField, EnumOptions(new[]{ "Ground", "Grass", "Chain", "Ladder", "Concrete" })] private string m_DefaultGroundType = "Ground";

        [SerializeField] private bool m_UseOverrideVolume;
        [SerializeField] private float m_OverrideVolume = 1f;
        #endregion

        #region Private Variables
        private EventInstance _event;

        private string _groundType;
        #endregion

        #region Behaviour Callbacks
        private void Awake() => _groundType = m_DefaultGroundType;
        #endregion

        #region Public Methods
        public void OverrideEvent(EventReference eventReference) => m_FootstepsSound = eventReference;

        public void ResetGroundType() => _groundType = m_DefaultGroundType;

        public void ChangeGroundType(string typeId) => _groundType = typeId;

        public void PlayFootstep(AnimationEvent evt)
        {
            _event = RuntimeManager.CreateInstance(m_FootstepsSound);
            _event.setParameterByNameWithLabel(k_GroundTypeParameterName, _groundType);
            if (m_UseOverrideVolume)
                _event.setVolume(m_OverrideVolume * evt.floatParameter);
            _event.set3DAttributes(transform.position.To3DAttributes());
            _event.start();
            _event.release();
        }
        #endregion
    }
}
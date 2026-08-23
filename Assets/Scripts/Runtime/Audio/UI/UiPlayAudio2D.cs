using FMODUnity;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Runtime.Audio
{
    [AddComponentMenu("Audio/Play Audio 2D (UI)")]
    public class UiPlayAudio2D : UIBehaviour
    {
        #region Public Variables
        [SerializeField] private EventReference m_Sfx;
        #endregion

        #region Public Methods
        public void PlayAudio() => RuntimeManager.PlayOneShot(m_Sfx);
        #endregion
    }
}
using UnityEngine;

namespace Runtime.Audio
{
    [AddComponentMenu("Audio/Music Scene Controller")]
    public class MusicSceneController : MonoBehaviour
    {
        #region Public Variables
        [SerializeField] private SoundTrack m_Track;
        #endregion

        #region Behaviour Callbacks
        private void Start() => ManageAudio();
        #endregion
        
        #region Private Methods
        private void ManageAudio() {
            if (MusicManager.Singleton)
                MusicManager.Singleton.RequestSoundtrack(m_Track);
            else
                Debug.LogWarning($"Couldn't start soundtrack '{m_Track}'\n'{nameof(MusicManager)}' instance was not set\n", this);
        }
        #endregion
    }
}
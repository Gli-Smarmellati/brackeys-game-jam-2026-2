using System.Collections.Generic;
using FMOD.Studio;
using FMODUnity;
using Izinspector.Runtime.Types;
using JetBrains.Annotations;
using UnityEngine;

namespace Runtime.Audio
{
    [PublicAPI]
    public enum SoundTrack
    {
        [InspectorName("No Music")] None = -1,
        [InspectorName("Menu OST")] OST_MENU = 0,
        [InspectorName("Main OST")] OST_01 = 1,
        [InspectorName("Main OST Hard")] OST_01_HARD = 2,
        [InspectorName("Main OST Soft")] OST_01_SOFT = 3,
    }
    
    [System.Serializable]
    public class MusicTrack
    {
        [field: SerializeField] public EventReference EventReference { get; private set; }
        [field: SerializeField] public SoundTrack MusicStatement { get; private set; }

        [System.NonSerialized] public EventInstance MusicInstance;
    }

    public class MusicManager : SingletonBehaviour<MusicManager>
    {
        #region Public Variables
        [Header("Music Tracks")]
        [SerializeField] private bool m_AllowRestarting;
        [SerializeField] private List<MusicTrack> m_MusicTracks;
        #endregion

        #region Private Variables
        private SoundTrack _currentSoundTrack = SoundTrack.None;
        #endregion

        #region Public Methods
        public void RequestSoundtrack(SoundTrack soundTrack) => ChangeSoundtrack(soundTrack);
        #endregion

        #region Private Methods
        private void ChangeSoundtrack(SoundTrack soundTrack)
        {
            if (soundTrack == _currentSoundTrack && !m_AllowRestarting)
                return;

            foreach (var music in m_MusicTracks)
            {
                if (music.MusicStatement == soundTrack)
                {
                    StartPlayback(ref music.MusicInstance, music.EventReference);
                    continue;
                }

                StopPlayback(ref music.MusicInstance);
            }

            _currentSoundTrack = soundTrack;
        }

        private static bool IsPlaying(ref EventInstance instance)
        {
            instance.getPlaybackState(out var state);
            return state != PLAYBACK_STATE.STOPPED;
        }
        
        private static void StartPlayback(ref EventInstance audioToPlay, EventReference path)
        {
            if (audioToPlay.isValid() && IsPlaying(ref audioToPlay))
                return;

            audioToPlay = RuntimeManager.CreateInstance(path);
            audioToPlay.start();
            audioToPlay.release();
        }

        private static void StopPlayback(ref EventInstance instance)
        {
            if (!instance.isValid() && !IsPlaying(ref instance))
                return;

            instance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        }
        #endregion
    }
}
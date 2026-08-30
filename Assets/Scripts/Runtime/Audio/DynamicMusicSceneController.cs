using System;
using System.Collections.Generic;
using Izinspector.Runtime.Types;
using UnityEngine;

namespace Runtime.Audio {
    [AddComponentMenu("Audio/Dynamic Music Scene Controller")]
    public class DynamicMusicSceneController : SingletonBehaviour<DynamicMusicSceneController>
    {
        #region Types
        [Serializable]
        private sealed class DailyTrack
        {
            [field: SerializeField] public int Day { get; set; }
            [field: SerializeField] public SoundTrack Track { get; set; }
        }
        #endregion

        #region Public Variables
        [SerializeField] private bool m_AutoStart;

        [Space]
        [SerializeField] private SoundTrack m_DefaultTrack;
        [SerializeField] private List<DailyTrack> m_DailyTracks = new();
        #endregion

        #region Private Variables
        private bool _willChangeTrack;
        #endregion

        #region Public Methods
        public void StopCurrentMusic(int nextDay)
        {
            var track = m_DailyTracks.FindLast(t => t.Day == nextDay);
            if (track == null)
                return;

            MusicManager.Singleton?.RequestSoundtrack(SoundTrack.None);
            _willChangeTrack = true;
        }

        public void PlayProperMusic(int day)
        {
            if (!_willChangeTrack)
                return;

            _willChangeTrack = false;

            var track = m_DailyTracks.FindLast(t => t.Day <= day);
            if (track != null)
                MusicManager.Singleton?.RequestSoundtrack(track.Track);
            else if (LogWarning())
                Debug.LogWarning($"No soundtrack found for day {day}\n", this);
        }
        #endregion
    }
}
using System.Collections;
using System.Collections.Generic;
using Runtime.Core;
using UnityEngine;

namespace Runtime.Audio {
    [AddComponentMenu("Audio/Dynamic Music Scene Controller")]
    public class DynamicMusicSceneController : MonoBehaviour
    {
        #region Types
        [System.Serializable]
        private sealed class DailyTrack
        {
            [field: SerializeField] public int Day { get; set; }
            [field: SerializeField] public SoundTrack Track { get; set; }
        }
        #endregion

        #region Public Variables
        [SerializeField] private SoundTrack m_DefaultTrack;
        [SerializeField] private List<DailyTrack> m_DailyTracks = new();
        #endregion

        #region Behaviour Callbacks
        private IEnumerator Start()
        {
            PlayTrack(m_DefaultTrack);

            yield return null;

            while (!MasterManager.Singleton)
                yield return null;

            MasterManager.Singleton.Time.OnDayChanged += OnDayChanged;
        }

        private void OnDestroy() {
            if (!MasterManager.Singleton)
                return;

            MasterManager.Singleton.Time.OnDayChanged -= OnDayChanged;
        }
        #endregion

        #region Private Methods
        private void PlayTrack(SoundTrack track)
        {
            if (MusicManager.Singleton)
                MusicManager.Singleton.RequestSoundtrack(track);
            else
                Debug.LogWarning($"Couldn't start soundtrack '{track}'\n'{nameof(MusicManager)}' instance was not set\n", this);
        }
        #endregion

        #region Event Methods
        private void OnDayChanged(int totalDays, int currentDay, string actionDetail)
        {
            var track = m_DailyTracks.FindLast(t => t.Day <= currentDay);
            if (track != null)
                PlayTrack(track.Track);
        }
        #endregion
    }
}
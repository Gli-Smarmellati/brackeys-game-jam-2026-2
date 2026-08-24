using FMOD;
using FMOD.Studio;
using FMODUnity;
using Izinspector.Runtime.Types;
using UnityEngine;
using Debug = UnityEngine.Debug;
using STOP_MODE = FMOD.Studio.STOP_MODE;

namespace Runtime.Audio
{
    [AddComponentMenu("Audio/Audio Manager")]
    public class AudioManager : SingletonBehaviour<AudioManager>
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private AudioSettingsSO m_audioSettings;

        [Header("Settings")]
        [SerializeField] private bool m_Use;
        #endregion

        #region Private Variables
        private EventInstance _snapshotInstance;
        #endregion

        #region Behaviour Callbacks
        protected override void OnAwaken()
        {
            if (!m_Use)
                return;

            SetBusVolume(m_audioSettings.GetDefaultVolumeFor(Bus.Main));
            SetBusVolume(m_audioSettings.GetDefaultVolumeFor(Bus.Music), Bus.Music);
            SetBusVolume(m_audioSettings.GetDefaultVolumeFor(Bus.SFX), Bus.SFX);
        }
        #endregion

        #region Private Methods
        private void SetBusPausedInternal(Bus busId, bool paused)
        {
            if (!m_Use)
                return;

            if (!m_audioSettings.TryGetBusName(busId, out var busName))
            {
                if (LogWarning())
                    Debug.LogWarning($"[AUDIO] Failed to pause\nBus '{busId}' is not valid\n", this);
                return;
            }

            var bus = RuntimeManager.GetBus(busName);
            if (bus.isValid())
                bus.setPaused(paused);
            else if (LogWarning())
                Debug.LogWarning($"[AUDIO] Failed to pause\nBus '{busName}' is not valid\n", this);
        }
        #endregion

        #region Public Methods
        public float GetBusVolume(Bus busId)
        {
            if (!m_Use)
                return 1;

            if (!m_audioSettings.TryGetBusName(busId, out var busName))
            {
                if (LogWarning())
                    Debug.LogWarning($"[AUDIO] Failed to get volume\nBus '{busId}' is not valid, returning 1\n", this);
                return 1;
            }

            var bus = RuntimeManager.GetBus(busName);
            if (bus.isValid() && bus.getVolume(out var volume) == RESULT.OK)
                return volume;

            if (LogWarning())
                Debug.LogWarning($"[AUDIO] Failed to get volume\nBus '{busName}' is not valid, returning 1\n", this);
            return 1;
        }

        public bool TryGetBusVolume(Bus busId, out float volume)
        {
            volume = -1;

            if (!m_Use)
                return false;

            if (!m_audioSettings.TryGetBusName(busId, out var busName))
            {
                if (LogWarning())
                    Debug.LogWarning($"[AUDIO] Failed to get volume\nBus '{busId}' is not valid\n", this);
                return false;
            }

            var bus = RuntimeManager.GetBus(busName);
            if (bus.isValid() && bus.getVolume(out volume) == RESULT.OK)
                return true;

            if (LogWarning())
                Debug.LogWarning($"[AUDIO] Failed to get volume\nBus '{busName}' is not valid\n", this);
            return false;
        }

        public void SetBusVolume(float volume, Bus busId = Bus.Main)
        {
            if (!m_Use)
                return;

            if (!m_audioSettings.TryGetBusName(busId, out var busName))
            {
                if (LogWarning())
                    Debug.LogWarning($"[AUDIO] Failed to change volume\nBus '{busId}' is not valid\n", this);
                return;
            }

            var bus = RuntimeManager.GetBus(busName);
            if (bus.isValid())
                bus.setVolume(Mathf.Clamp01(volume));
            else if (LogWarning())
                Debug.LogWarning($"[AUDIO] Failed to change volume\nBus '{busName}' is not valid\n", this);
        }

        public void SetSnapshot(Snapshot snapshotId)
        {
            if (!m_Use)
                return;

            var snap = snapshotId switch
            {
                Snapshot.Pause => "snapshot:/Pause",
                _ => null
            };

            if (_snapshotInstance.isValid())
            {
                _snapshotInstance.stop(STOP_MODE.ALLOWFADEOUT);
                _snapshotInstance.release();
            }

            if (string.IsNullOrWhiteSpace(snap))
                return;

            _snapshotInstance = RuntimeManager.CreateInstance(snap);
            _snapshotInstance.start();
        }

        public void PauseBus(Bus busId) => SetBusPausedInternal(busId, true);

        public void ResumeBus(Bus busId) => SetBusPausedInternal(busId, false);
        #endregion
    }
}
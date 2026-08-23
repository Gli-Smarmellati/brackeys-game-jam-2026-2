using Izinspector.Runtime.PropertyAttributes;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Runtime.Audio
{
    [AddComponentMenu("Audio/Pause Audio On Show (UI)")]
    public class UiPauseAudioOnShow : UIBehaviour
    {
        #region Types
        private enum Mode {
            DisableBus,
            ApplySnapshot
        }
        #endregion

        #region Public Variables
        [SerializeField] private Mode m_Mode = Mode.ApplySnapshot;
        [ShowIf(nameof(IsBusMode))]
        [SerializeField] private string m_BusName;
        [ShowIf(nameof(IsSnapshotMode))]
        [SerializeField] private Snapshot m_Snapshot = Snapshot.Pause;
        #endregion

        #region Behaviour Callbacks
        protected override void OnEnable() => AudioManager.Singleton?.SetSnapshot(m_Snapshot);

        protected override void OnDisable() => AudioManager.Singleton?.SetSnapshot(Snapshot.None);
        #endregion

        #region Private Methods
        private bool IsBusMode() => m_Mode == Mode.DisableBus;

        private bool IsSnapshotMode() => m_Mode == Mode.ApplySnapshot;
        #endregion
    }
}
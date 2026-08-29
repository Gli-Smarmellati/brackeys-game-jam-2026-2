using BranchedDialogues.Runtime.Components;
using BranchedDialogues.Runtime.Core;
using Izinspector.Runtime.PropertyAttributes;
using Runtime.Audio;
using UnityEngine;

namespace Runtime.Dialogues
{
    [AddComponentMenu("Audio/Pause Audio On Dialogue (UI)")]
    public class PauseAudioOnDialogue : MonoBehaviour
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
        private void OnEnable()
        {
            DialogueManager.OnDialogueStarting += OnDialogueStarting;
            DialogueManager.OnDialogueEnding += OnDialogueEndinge;
        }

        private void OnDisable()
        {
            DialogueManager.OnDialogueStarting -= OnDialogueStarting;
            DialogueManager.OnDialogueEnding -= OnDialogueEndinge;
        }
        #endregion

        #region Private Methods
        private bool IsBusMode() => m_Mode == Mode.DisableBus;

        private bool IsSnapshotMode() => m_Mode == Mode.ApplySnapshot;
        #endregion

        #region Event Methods
        private void OnDialogueStarting(DialogueHost host, DialogueSO instance) => AudioManager.Singleton?.SetSnapshot(m_Snapshot);

        private void OnDialogueEndinge(DialogueHost host, DialogueSO instance) => AudioManager.Singleton?.SetSnapshot(Snapshot.None);
        #endregion
    }
}
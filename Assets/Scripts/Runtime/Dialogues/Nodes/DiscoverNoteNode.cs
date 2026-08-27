using Runtime.Core;
using Runtime.Inventory;
using TotalGraph.Runtime.Attributes;
using UnityEngine;

namespace Runtime.Dialogues.Nodes {
    [SearchAs("Discovery/Discover Clue (Note)")]
    [System.Serializable]
    public class DiscoverNoteNode : DiscoveryNodeBase
    {
        #region Public Variables
        [SerializeField] private ItemDataSO m_note;
        #endregion

        #region Overrides
        protected override void OnDiscover()
        {
            var player = GameManager.Singleton.GetPlayer();
            player?.Notebook.TakeNote(m_note);
        }
        #endregion
    }
}
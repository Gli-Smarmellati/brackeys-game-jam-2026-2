using Runtime.Core;
using Runtime.Inventory;
using TotalGraph.Runtime.Attributes;
using UnityEngine;

namespace Runtime.Dialogues.Nodes {
    [SearchAs("Discovery/Obtain Item (Note)")]
    [System.Serializable]
    public class ObtainItemNode : DiscoveryNodeBase
    {
        #region Public Variables
        [SerializeField] private ItemDataSO m_item;
        #endregion

        #region Overrides
        protected override void OnDiscover()
        {
            var player = GameManager.Singleton.GetPlayer();
            player?.Inventory.TryAddItem(m_item);
        }
        #endregion
    }
}
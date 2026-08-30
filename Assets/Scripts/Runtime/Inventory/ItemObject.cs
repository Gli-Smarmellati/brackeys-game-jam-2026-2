using Runtime.Core;
using UnityEngine;

namespace Runtime.Inventory
{
    [AddComponentMenu("Inventory/Item Object")]
    public class ItemObject : MonoBehaviour
    {
        #region Public Variables
        [Header("Settings")]
        [SerializeField] private ItemDataSO m_ItemData;
        #endregion

        #region Public Methods
        public ItemDataSO GetItemData() => m_ItemData;

        // TODO - Link interaction for collecting item
        public void Collect(InventoryHolder inventory)
        {
            if (!inventory.TryAddItem(m_ItemData))
            {
                Debug.LogWarning($"Couldn't collect item {m_ItemData?.GetName()} on inventory {inventory?.name}\n", this);
                return;
            }

            Destroy(gameObject);
        }
        #endregion
    }
}
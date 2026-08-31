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

        #region Behaviour Callbacks
        private void Start()
        {
            if (!MasterManager.Singleton)
                return;

            MasterManager.Singleton.Time.OnDayChanged += OnDayChanged;
        }

        private void OnDestroy()
        {
            if (!MasterManager.Singleton)
                return;

            MasterManager.Singleton.Time.OnDayChanged -= OnDayChanged;
        }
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

            gameObject.SetActive(false);
            // Destroy(gameObject);
        }
        #endregion

        #region Event Methods
        private void OnDayChanged(int totalDays, int currentDay, string actionDetail)
        {
            if (!m_ItemData.IsOfType(ItemType.Tool))
                return;

            gameObject.SetActive(true);
        }
        #endregion
    }
}
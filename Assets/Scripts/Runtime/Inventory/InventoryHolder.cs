using System.Collections.Generic;
using JetBrains.Annotations;
using Runtime.UI.Notifications;
using UnityEngine;

namespace Runtime.Inventory
{
    [AddComponentMenu("Inventory/Inventory Holder")]
    [PublicAPI]
    public class InventoryHolder : MonoBehaviour
    {
        #region Public Variables
        [Header("Settings")]
        [SerializeField] private List<InventoryAutoCrafterSO> m_AutoCrafters = new();
        [SerializeField] private List<ItemDataSO> m_Items = new();

        [Space]
        [SerializeField] private string m_ItemObtainedNotification = "{0} was added to your inventory";
        #endregion

        #region Properties
        public int Count => m_Items.Count;
        #endregion

        #region Behaviour Callbacks
        private void Start() => AnalyzeAutoCrafting();
        #endregion

        #region Public Methods
        /// <summary>
        /// Tries to add the given item to the inventory.
        /// </summary>
        /// <param name="item">The item to add.</param>
        /// <returns><b>True</b> if the item was successfully added, <b>false</b> otherwise.</returns>
        public bool TryAddItem(ItemDataSO item)
        {
            if (!item)
                return false;

            if (ContainsItem(item))
            {
                Debug.LogWarning($"Item {item.GetName()} was already in inventory\n", this);
                return false;
            }

            PopNotification(item);

            m_Items.Add(item);
            AnalyzeAutoCrafting();
            return true;
        }

        /// <summary>
        /// Calls <see cref="TryAddItem"/> for each of the given items.
        /// </summary>
        /// <param name="items">The items to add.</param>
        public void TryAddMany(List<ItemDataSO> items)
        {
            foreach (var item in items)
                TryAddItem(item);
        }

        /// <summary>
        /// Tries to remove the given item from the inventory.
        /// </summary>
        /// <param name="item">The item to remove.</param>
        /// <returns><b>True</b> if the item was successfully removed, <b>false</b> otherwise.</returns>
        public bool TryTakeItem(ItemDataSO item)
        {
            if (!ContainsItem(item))
                return false;

            m_Items.Remove(item);
            return true;
        }

        /// <summary>
        /// Removes all non-permanent items from the inventory.
        /// </summary>
        public void PurgeNonPermanentItems() => m_Items.RemoveAll(item => item && !item.IsPermanent);

        /// <summary>
        /// Whether the inventory contains the given item.
        /// </summary>
        /// <param name="item">The item to check for.</param>
        /// <returns><b>True</b> if the inventory contains the item, <b>false</b> otherwise.</returns>
        public bool ContainsItem(ItemDataSO item) => m_Items.Contains(item);

        /// <summary>
        /// Returns all items in the inventory that are <b>not</b> notes.
        /// </summary>
        /// <returns>All non-note items in the inventory.</returns>
        public List<ItemDataSO> GetItems() => m_Items.FindAll(i => !i.IsOfType(ItemType.Note));

        /// <summary>
        /// Returns all items in the inventory that are of the specified type.
        /// </summary>
        /// <param name="typeFilter">The type of items to fetch.</param>
        /// <returns>All items in the inventory that are of the specified type.</returns>
        public List<ItemDataSO> GetItemsOfType(ItemType typeFilter) => m_Items.FindAll(i => i.IsOfType(typeFilter));
        #endregion

        #region Private Methods
        private void AnalyzeAutoCrafting()
        {
            for (var i = 0; i < m_AutoCrafters.Count; i++)
            {
                var autoCrafter = m_AutoCrafters[i];
                if (!autoCrafter.Evaluate(this))
                    continue;

                m_AutoCrafters.RemoveAt(i);
                --i;
            }
        }

        private void PopNotification(ItemDataSO item)
        {
            if (string.IsNullOrWhiteSpace(m_ItemObtainedNotification))
                return;

            var itemName = item.Type switch {
                ItemType.Note => $"A {GameNotifications.Highlight("note")}",
                ItemType.Evidence => $"New {GameNotifications.Highlight("evidence")}",
                _ => GameNotifications.Highlight(item.GetName())
            };
            GameNotifications.Show(string.Format(m_ItemObtainedNotification, itemName));
        }
        #endregion
    }
}
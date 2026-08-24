using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

namespace Runtime.Inventory
{
    [AddComponentMenu("Inventory/Inventory")]
    [PublicAPI]
    public class Inventory : MonoBehaviour
    {
        #region Public Variables
        [Header("Settings")]
        [SerializeField] private List<ItemDataSO> m_Items = new();
        #endregion

        #region Public Methods
        public bool TryAddItem(ItemDataSO item)
        {
            if (ContainsItem(item))
            {
                Debug.LogWarning($"Item {item?.GetName()} was already in inventory\n", this);
                return false;
            }

            m_Items.Add(item);
            return true;
        }

        public bool TryTakeItem(ItemDataSO item)
        {
            if (!ContainsItem(item))
                return false;

            m_Items.Remove(item);
            return true;
        }

        public bool ContainsItem(ItemDataSO item) => m_Items.Contains(item);

        public List<ItemDataSO> GetItems() => m_Items;

        public List<ItemDataSO> GetItemsOfType(ItemType typeFilter) => m_Items.FindAll(i => i.IsOfType(typeFilter));
        #endregion
    }
}
using System.Collections.Generic;
using UnityEngine;

namespace Runtime.Inventory
{
    [CreateAssetMenu(menuName = "Data/Auto Crafter", fileName = "New Auto Crafter", order = 0)]
    public class InventoryAutoCrafterSO : ScriptableObject
    {
        #region Public Variables
        [SerializeField] private List<ItemDataSO> m_ComposedItems = new();
        [SerializeField] private List<ItemDataSO> m_RequiredItems = new();
        [SerializeField] private bool m_KeepItems;
        #endregion

        #region Public Methods
        public bool Evaluate(InventoryHolder inventory)
        {
            foreach (var item in m_RequiredItems)
            {
                if (!inventory.ContainsItem(item))
                    return false;
            }

            if (!m_KeepItems)
            {
                foreach (var item in m_RequiredItems)
                    inventory.TryTakeItem(item);
            }

            foreach (var item in m_ComposedItems)
                inventory.TryAddItem(item);

            return true;
        }
        #endregion
    }
}
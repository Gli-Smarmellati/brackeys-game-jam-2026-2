using System;
using UnityEngine;

namespace Runtime.Inventory
{
    [System.Flags]
    public enum ItemType
    {
        None = 0,
        Tool = 1,
        Note = 2,
        Evidence = 4,
        Any = ~0
    }

    [CreateAssetMenu(menuName = "Data/Item", fileName = "New Item Data", order = 0)]
    public class ItemDataSO : ScriptableObject, IComparable<ItemDataSO>, IEquatable<ItemDataSO>
    {
        #region Public Variables
        [Header("Settings")]
        [SerializeField] private Sprite m_ItemIcon;
        [SerializeField] private string m_ItemName;
        [TextArea(2, 4)]
        [SerializeField] private string m_ItemDescription;

        [Space]
        [SerializeField] private ItemType m_ItemType = ItemType.Tool;
        [SerializeField] private bool m_IsPermanent;
        #endregion

        #region Properties
        public bool IsPermanent => m_ItemType == ItemType.Note || m_IsPermanent;
        #endregion

        #region Overrides
        public int CompareTo(ItemDataSO other)
        {
            if (other == null) return 1;
            return string.CompareOrdinal(m_ItemName, other.m_ItemName);
        }

        public bool Equals(ItemDataSO other)
        {
            if (other == null) return false;
            return string.Equals(m_ItemName, other.m_ItemName, StringComparison.Ordinal);
        }

        public override bool Equals(object obj) => Equals(obj as ItemDataSO);

        public override int GetHashCode() => m_ItemName != null ? m_ItemName.GetHashCode() : 0;
        #endregion

        #region Public Methods
        public Sprite GetIcon() => m_ItemIcon;
        public string GetName() => m_ItemName;
        public string GetDescription() => m_ItemDescription;

        public void GetAll(out Sprite itemIcon, out string itemName, out string itemDescription)
        {
            itemIcon = m_ItemIcon;
            itemName = m_ItemName;
            itemDescription = m_ItemDescription;
        }

        public bool IsOfType(ItemType itemType) => itemType.HasFlag(m_ItemType);
        #endregion
    }
}
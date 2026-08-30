using System.Collections.Generic;
using UnityEngine;

namespace Runtime.Inventory
{
    [AddComponentMenu("Inventory/Notebook")]
    [RequireComponent(typeof(InventoryHolder))]
    public class NotebookHolder : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private InventoryHolder m_Inventory;

        [Header("Settings")]
        [SerializeField] private List<ItemDataSO> m_StartingNotes = new();
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void OnValidate() => m_Inventory ??= GetComponent<InventoryHolder>();

        private void Awake() => m_Inventory.TryAddMany(m_StartingNotes);
        #endregion

        #region Public Methods
        public bool ContainsNote(ItemDataSO item) => m_Inventory.ContainsItem(item);

        /// <summary>
        /// Tries to add the given note to the notebook.
        /// </summary>
        /// <param name="item">The note to add.</param>
        /// <returns><b>True</b> if the note was successfully added, <b>false</b> otherwise.</returns>
        public bool TakeNote(ItemDataSO item)
        {
            if (!item)
            {
                Debug.LogError($"Couldn't take note: item is not assigned\n", this);
                return false;
            }

            if (!item.IsOfType(ItemType.Note))
            {
                Debug.LogWarning($"Couldn't take note: item is not of type {ItemType.Note}\n", this);
                return false;
            }

            return m_Inventory.TryAddItem(item);
        }

        /// <summary>
        /// Returns all notes in the notebook.
        /// </summary>
        /// <returns>A list of all notes in the notebook.</returns>
        public List<ItemDataSO> GetNotes() => m_Inventory.GetItemsOfType(ItemType.Note);
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        #endregion
    }
}
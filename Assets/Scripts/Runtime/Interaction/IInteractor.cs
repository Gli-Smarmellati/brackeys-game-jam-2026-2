using Runtime.Inventory;
using UnityEngine;

namespace Runtime.Interaction
{
    public interface IInteractor
    {
        #region Properties
        public Vector3 Position { get; }
        public Transform Transform { get; }
        public InventoryHolder Inventory { get; }
        public NotebookHolder Notebook { get; }
        #endregion
    }
}
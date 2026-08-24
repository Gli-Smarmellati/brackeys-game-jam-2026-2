using Runtime.Inventory;
using UnityEngine;

namespace Runtime.Interaction
{
    [AddComponentMenu("Interaction/Player Interactor")]
    public class PlayerInteractor : MonoBehaviour, IInteractor
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private InventoryHolder m_Inventory;
        [SerializeField] private NotebookHolder m_Notebook;
        #endregion

        #region Properties
        public Vector3 Position => transform.position;
        public Transform Transform => transform;
        public InventoryHolder Inventory => m_Inventory;
        public NotebookHolder Notebook => m_Notebook;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            m_Inventory ??= GetComponent<InventoryHolder>();
            m_Notebook ??= GetComponent<NotebookHolder>();
        }
        #endregion
    }
}
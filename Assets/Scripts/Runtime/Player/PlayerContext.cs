using BranchedDialogues.Runtime.Components;
using Runtime.Inventory;
using UnityEngine;

namespace Runtime.Player
{
    [AddComponentMenu("Player/Player Context")]
    public class PlayerContext : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [field: SerializeField] public InventoryHolder Inventory { get; private set; }
        [field: SerializeField] public NotebookHolder Notebook { get; private set; }
        [field: SerializeField] public Identifiable Identifiable { get; private set; }
        [field: SerializeField] public PlayerMovement Movement { get; private set; }
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            Inventory ??= GetComponent<InventoryHolder>();
            Notebook ??= GetComponent<NotebookHolder>();
            Identifiable ??= GetComponent<Identifiable>();
            Movement ??= GetComponent<PlayerMovement>();
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        #endregion
    }
}
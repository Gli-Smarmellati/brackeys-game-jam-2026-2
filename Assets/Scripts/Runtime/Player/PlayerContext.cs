using Runtime.Inventory;
using UnityEngine;

namespace Runtime.Player
{
    [AddComponentMenu("Player/Player Context")]
    public class PlayerContext : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [field: SerializeField] public Inventory.Inventory Inventory { get; private set; }
        [field: SerializeField] public Notebook Notebook { get; private set; }
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            Inventory ??= GetComponent<Inventory.Inventory>();
            Notebook ??= GetComponent<Notebook>();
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
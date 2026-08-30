using Runtime.Core;
using Runtime.Inventory;
using UnityEngine;
using UnityEngine.Events;

namespace Runtime.Interaction
{
    [AddComponentMenu("Interaction/Collectable Prop")]
    [RequireComponent(typeof(ItemObject))]
    public class CollectableProp : InteractableBase
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private ItemObject m_ItemObject;

        [Space]
        public UnityEvent onCollected;
        #endregion

        private MasterManager masterManager;

        #region Behaviour Callbacks
        private void OnValidate() => m_ItemObject ??= GetComponent<ItemObject>();
        #endregion

        #region Overrides
        protected override void OnInteract(IInteractor interactor)
        {
            var inventory = interactor.Inventory;
            if (inventory.ContainsItem(m_ItemObject.GetItemData()))
                return;

            onCollected?.Invoke();

            if (masterManager == null)
            {
                masterManager = GameObject.FindGameObjectWithTag("MasterManager").GetComponent<MasterManager>();
            }

            masterManager.Time.SpendActions(1);

            m_ItemObject.Collect(inventory);
            gameObject.SetActive(false);
        }
        #endregion
    }
}
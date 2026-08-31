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
        [SerializeField] private ItemDataSO m_ConditionalItem;
        [SerializeField] private ItemObject m_ItemObject;

        [Space]
        [SerializeField] private bool m_DontConsumeAction;
        public UnityEvent onCollected;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate() => m_ItemObject ??= GetComponent<ItemObject>();
        #endregion

        #region Overrides
        protected override void OnInteract(IInteractor interactor)
        {
            if (m_ConditionalItem && !interactor.Inventory.ContainsItem(m_ConditionalItem))
                return;

            var inventory = interactor.Inventory;
            if (inventory.ContainsItem(m_ItemObject.GetItemData()))
                return;

            onCollected?.Invoke();

            if (!m_DontConsumeAction)
                MasterManager.Singleton.Time.SpendActions(1);

            m_ItemObject.Collect(inventory);
        }
        #endregion
    }
}
using Runtime.Core;
using Runtime.Inventory;
using UnityEngine;
using UnityEngine.Events;

namespace Runtime.Interaction
{
    [AddComponentMenu("Interaction/Inspectable Prop")]
    public class InspectableProp : InteractableBase
    {
        #region Public Variables
        [Header("Settings")]
        [SerializeField] private ItemDataSO m_ConditionalItem;
        [SerializeField] private ItemDataSO m_Note;
        [SerializeField] private bool m_InspectOnce = true;

        [Space]
        public UnityEvent onInspected;
        #endregion

        #region Private Variables
        private bool _inspected;
        private MasterManager _masterManager;
        #endregion

        #region Overrides
        public override bool CanInteract => base.CanInteract && (!m_InspectOnce || !_inspected);

        protected override void OnInteract(IInteractor interactor)
        {
            if (m_ConditionalItem && !interactor.Inventory.ContainsItem(m_ConditionalItem))
                return;

            if (!interactor.Notebook.TakeNote(m_Note))
                return;

            _masterManager.GetComponent<TimeManager>().SpendActions(1);

            _inspected = true;
            onInspected?.Invoke();
        }
        #endregion

        private void Start()
        {
            _masterManager = GameObject.FindGameObjectWithTag("MasterManager").GetComponent<MasterManager>();
        }
    }
}
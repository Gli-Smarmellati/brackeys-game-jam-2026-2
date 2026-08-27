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
        [SerializeField] private ItemDataSO m_Note;
        [SerializeField] private bool m_InspectOnce = true;

        [Space]
        public UnityEvent onInspected;
        #endregion

        #region Private Variables
        private bool _inspected;
        #endregion

        #region Overrides
        public override bool CanInteract => base.CanInteract && (!m_InspectOnce || !_inspected);

        protected override void OnInteract(IInteractor interactor)
        {
            if (!interactor.Notebook.TakeNote(m_Note))
                return;

            _inspected = true;
            onInspected?.Invoke();
        }
        #endregion
    }
}
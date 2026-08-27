using Runtime.Doors;
using UnityEngine;

namespace Runtime.Interaction
{
    [AddComponentMenu("Interaction/Door Interactable")]
    [RequireComponent(typeof(Door))]
    public class DoorInteractable : InteractableBase
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Door m_Door;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate() => m_Door ??= GetComponent<Door>();
        #endregion

        #region Overrides
        protected override void OnInteract(IInteractor interactor) => m_Door.Toggle();
        #endregion
    }
}
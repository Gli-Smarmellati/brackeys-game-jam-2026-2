using System;
using UnityEngine;

namespace Runtime.Interaction
{
    public interface IInteractable
    {
        #region Properties
        public int Priority => 0;

        public bool CanInteract => true;

        public Vector3 Position { get; }
        #endregion

        #region Events
        public event Action<IInteractable> OnVanish;
        #endregion

        #region Public Methods
        public void Interact(IInteractor interactor);

        public void Focus() { }
        public void Unfocus() { }
        #endregion
    }
}
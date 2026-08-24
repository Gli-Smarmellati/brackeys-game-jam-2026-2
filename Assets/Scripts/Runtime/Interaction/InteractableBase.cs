using System;
using UnityEngine;

namespace Runtime.Interaction
{
    public abstract class InteractableBase : MonoBehaviour, IInteractable
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private GameObject m_Highlight;

        [Header("Settings")]
        [SerializeField] private int m_Priority;

        public event Action<IInteractable> OnVanish;
        #endregion

        #region Behaviour Callbacks
        protected virtual void Awake() => SetHighlight(false);

        protected virtual void OnDisable()
        {
            Unfocus();
            OnVanish?.Invoke(this);
        }
        #endregion

        #region Overrides
        public int Priority => m_Priority;

        public virtual bool CanInteract => isActiveAndEnabled;

        public Vector3 Position => transform.position;

        public void Interact(IInteractor interactor)
        {
            if (!CanInteract)
                return;

            OnInteract(interactor);
        }

        public void Focus()
        {
            SetHighlight(true);
            OnFocus();
        }

        public void Unfocus()
        {
            SetHighlight(false);
            OnUnfocus();
        }
        #endregion

        #region Private Methods
        protected abstract void OnInteract(IInteractor interactor);

        protected virtual void OnFocus() { }

        protected virtual void OnUnfocus() { }

        private void SetHighlight(bool value)
        {
            if (m_Highlight)
                m_Highlight.SetActive(value);
        }
        #endregion
    }
}

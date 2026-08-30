using System;
using Runtime.Core;
using Runtime.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Runtime.Interaction
{
    public abstract class InteractableBase : MonoBehaviour, IInteractable
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private GameObject m_Highlight;

        [Header("Settings")]
        [SerializeField] private int m_Priority;

        public UnityEvent<bool> onHighlightChanged;

        public event Action<IInteractable> OnVanish;
        #endregion

        #region Private Variables
        private bool _wasActive;
        #endregion

        #region Behaviour Callbacks
        protected virtual void Awake()
        {
            GameManager.OnGameStateChanged += OnGameStateChanged;
            SetHighlight(false);
            _wasActive = enabled;
        }

        protected virtual void OnDisable()
        {
            Unfocus();
            OnVanish?.Invoke(this);
        }

        private void OnDestroy()
        {
            GameManager.OnGameStateChanged -= OnGameStateChanged;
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
            onHighlightChanged?.Invoke(true);
        }

        public void Unfocus()
        {
            SetHighlight(false);
            OnUnfocus();
            onHighlightChanged?.Invoke(false);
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

        #region Event Methods
        private void OnGameStateChanged(GameState state, TutorialInfoSO tutorial)
        {
            switch (state)
            {
                case GameState.Playing:
                    enabled = _wasActive;
                    break;
                default:
                    _wasActive = enabled;
                    enabled = false;
                    break;
            }
        }
        #endregion
    }
}
using System.Collections.Generic;
using Runtime.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Runtime.Interaction
{
    [AddComponentMenu("Interaction/Interaction Controller")]
    public class InteractionController : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private InputActionAsset m_InputActions;

        [Header("Settings")]
        [SerializeField] private string m_InteractActionName = "Interact";
        #endregion

        #region Private Variables
        private IInteractor _interactor;
        private InputAction _interactAction;
        private IInteractable _focused;

        private readonly List<IInteractable> _interactables = new();
        #endregion

        #region Behaviour Callbacks
        private void Awake()
        {
            _interactor = GetComponentInParent<IInteractor>();
            _interactAction = m_InputActions.FindAction(m_InteractActionName);
            _interactAction.performed += OnInteractInput;
        }

        private void OnEnable() => _interactAction.Enable();

        private void Update() => RefreshFocus();

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out IInteractable interactable))
            {
                Register(interactable);
                return;
            }

            interactable = other.GetComponentInParent<IInteractable>();
            if (interactable != null)
                Register(interactable);
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent(out IInteractable interactable))
            {
                Unregister(interactable);
                return;
            }

            interactable = other.GetComponentInParent<IInteractable>();
            if (interactable != null)
                Unregister(interactable);
        }

        private void OnDisable()
        {
            _interactAction.Disable();
            _focused?.Unfocus();
            _focused = null;
        }

        private void OnDestroy() => _interactAction.performed -= OnInteractInput;
        #endregion

        #region Private Methods
        private void Register(IInteractable interactable)
        {
            if (_interactables.Contains(interactable))
                return;

            _interactables.Add(interactable);
            interactable.OnVanish += OnInteractableVanish;
        }

        private void Unregister(IInteractable interactable)
        {
            if (!_interactables.Remove(interactable))
                return;

            interactable.OnVanish -= OnInteractableVanish;

            if (_focused != interactable)
                return;

            interactable.Unfocus();
            _focused = null;
        }

        private void RefreshFocus()
        {
            IInteractable best = FindBest();

            if (best == _focused)
                return;

            _focused?.Unfocus();
            _focused = best;
            _focused?.Focus();
        }

        private IInteractable FindBest()
        {
            IInteractable best = null;
            float bestSqrDistance = 0;

            Vector3 origin = _interactor.Position;

            foreach (IInteractable candidate in _interactables)
            {
                if (!candidate.CanInteract)
                    continue;

                float sqrDistance = (candidate.Position - origin).sqrMagnitude;

                if (best != null)
                {
                    if ((candidate.Priority < best.Priority)
                        || (candidate.Priority == best.Priority && sqrDistance >= bestSqrDistance))
                        continue;
                }

                best = candidate;
                bestSqrDistance = sqrDistance;
            }

            return best;
        }
        #endregion

        #region Event Methods
        private void OnInteractInput(InputAction.CallbackContext context)
        {
            if (GameManager.Singleton && GameManager.Singleton.State != GameState.Playing)
                return;

            if (_focused == null || !_focused.CanInteract)
                return;

            _focused.Interact(_interactor);
        }

        private void OnInteractableVanish(IInteractable interactable) => Unregister(interactable);
        #endregion
    }
}
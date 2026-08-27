using SmartUI.Runtime.UI.Components;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Runtime.UI.Elements {
    [AddComponentMenu("UI/Elements/Scroll View (UI)")]
    [RequireComponent(typeof(ScrollRect))]
    public class UiScrollView : SmartSelectable {
        #region Public Variables
        #endregion

        #region Private Variables
        private ScrollRect _scrollRect;
        private float _scrollInput;
        private InputSystemUIInputModule _module;
        private GameObject _lastSelectedGameObject;

        private static InputAction _scrollViewAction;
        #endregion

        #region Properties
        public ScrollRect ScrollRect => _scrollRect;
        #endregion

        #region Behaviour Callbacks
        protected override void Awake()
        {
            base.Awake();

            _scrollRect = GetComponent<ScrollRect>();
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            if (!Application.isPlaying)
                return;

            if (EventSystem.current == null || EventSystem.current.currentInputModule is not InputSystemUIInputModule module)
                return;

            _module = module;
            if (_module.move != null && _module.move.action != null)
                _module.move.action.performed += OnMoveInput;

            Debug.Log($"Module: {_module.actionsAsset.name}\n", this);
            _scrollViewAction ??= _module.actionsAsset?.FindActionMap("UI")?.FindAction("ScrollView");
            if (_scrollViewAction == null)
                return;

            _scrollViewAction.started += OnScrollInput;
            _scrollViewAction.performed += OnScrollInput;
            _scrollViewAction.canceled += OnScrollInput;
        }

        private void Update()
        {
            if (_scrollRect == null || _scrollRect.content == null)
                return;

            if (Mathf.Approximately(_scrollInput, 0f))
                return;

            var contentHeight = _scrollRect.content.rect.height;
            if (contentHeight <= 0f)
                return;

            var normalizedDelta = _scrollInput / contentHeight;
            _scrollRect.verticalNormalizedPosition = Mathf.Clamp01(_scrollRect.verticalNormalizedPosition + normalizedDelta * _scrollRect.scrollSensitivity);
        }

        private void LateUpdate()
        {
            if (EventSystem.current == null || !_scrollRect || !_scrollRect.content)
                return;

            var selected = EventSystem.current.currentSelectedGameObject;
            if (selected != _lastSelectedGameObject)
            {
                _lastSelectedGameObject = selected;
                if (selected && selected != gameObject && selected != _scrollRect.content.gameObject && selected.transform.IsChildOf(_scrollRect.content))
                {
                    FocusOn(selected.transform as RectTransform);
                }
            }
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            if (_module != null && _module.move != null && _module.move.action != null)
                _module.move.action.performed -= OnMoveInput;

            if (_scrollViewAction == null)
                return;

            _scrollViewAction.started -= OnScrollInput;
            _scrollViewAction.performed -= OnScrollInput;
            _scrollViewAction.canceled -= OnScrollInput;
        }
        #endregion

        #region Public Methods
        public void FocusOn(RectTransform target)
        {
            if (!target || !_scrollRect || !_scrollRect.content)
                return;

            var viewport = _scrollRect.viewport != null ? _scrollRect.viewport : (RectTransform)_scrollRect.transform;
            if (!viewport)
                return;

            Vector3[] targetCorners = new Vector3[4];
            target.GetWorldCorners(targetCorners);

            Vector3 targetMin = viewport.InverseTransformPoint(targetCorners[0]);
            Vector3 targetMax = targetMin;
            for (int i = 1; i < 4; i++)
            {
                Vector3 corner = viewport.InverseTransformPoint(targetCorners[i]);
                targetMin = Vector3.Min(targetMin, corner);
                targetMax = Vector3.Max(targetMax, corner);
            }

            Rect viewRect = viewport.rect;
            Vector2 offset = Vector2.zero;

            if (_scrollRect.vertical)
            {
                if (targetMin.y < viewRect.yMin)
                {
                    offset.y = viewRect.yMin - targetMin.y;
                }
                else if (targetMax.y > viewRect.yMax)
                {
                    offset.y = viewRect.yMax - targetMax.y;
                }

                if (targetMax.y - targetMin.y > viewRect.height)
                {
                    offset.y = viewRect.yMax - targetMax.y;
                }
            }

            if (_scrollRect.horizontal)
            {
                if (targetMin.x < viewRect.xMin)
                {
                    offset.x = viewRect.xMin - targetMin.x;
                }
                else if (targetMax.x > viewRect.xMax)
                {
                    offset.x = viewRect.xMax - targetMax.x;
                }

                if (targetMax.x - targetMin.x > viewRect.width)
                {
                    offset.x = viewRect.xMin - targetMin.x;
                }
            }

            if (offset != Vector2.zero)
            {
                _scrollRect.StopMovement();

                Vector3 worldDelta = viewport.TransformVector(offset);
                Vector3 contentDelta = _scrollRect.content.parent != null
                    ? _scrollRect.content.parent.InverseTransformVector(worldDelta)
                    : worldDelta;

                _scrollRect.content.anchoredPosition += (Vector2)contentDelta;

                if (_scrollRect.vertical)
                    _scrollRect.verticalNormalizedPosition = Mathf.Clamp01(_scrollRect.verticalNormalizedPosition);

                if (_scrollRect.horizontal)
                    _scrollRect.horizontalNormalizedPosition = Mathf.Clamp01(_scrollRect.horizontalNormalizedPosition);
            }
        }
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        private void OnScrollInput(InputAction.CallbackContext context)
        {
            if (EventSystem.current != null)
            {
                var selected = EventSystem.current.currentSelectedGameObject;
                if (selected != null && selected != gameObject)
                {
                    if (_scrollRect && _scrollRect.content && !selected.transform.IsChildOf(_scrollRect.content))
                        return;
                }
            }

            _scrollInput = context.ReadValue<float>();
        }

        private void OnMoveInput(InputAction.CallbackContext _)
        {
            if (EventSystem.current == null)
                return;

            var selected = EventSystem.current.currentSelectedGameObject;
            if (!selected)
                return;

            if (selected == gameObject || !_scrollRect || !_scrollRect.content || selected == _scrollRect.content.gameObject || !selected.transform.IsChildOf(_scrollRect.content))
                return;

            FocusOn(selected.transform as RectTransform);
        }
        #endregion
    }
}
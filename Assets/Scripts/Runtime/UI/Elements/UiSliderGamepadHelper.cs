using System.Collections;
using FMODUnity;
using SmartUI.Runtime.UI.Components;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Runtime.UI.Elements {
    [AddComponentMenu("UI/Elements/Slider Gamepad Helper (UI)")]
    [RequireComponent(typeof(UiSliderLabeled))]
    public class UiSliderGamepadHelper : UIBehaviour {
        #region Public Variables
        [Header("References")]
        [SerializeField] private UiSliderLabeled m_Slider;

        [Header("Settings")]
        [SerializeField] private InputActionAsset m_Inputs;
        [SerializeField] private float m_Sensitivity = 0.05f;
        [SerializeField] private float m_Interval = 0.1f;

        [Space]
        [SerializeField] private EventReference m_SoundFx;
        #endregion

        #region Private Variables
        private InputAction _sliderValueAction;

        private Coroutine _scrollCoroutine;
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
#if UNITY_EDITOR
        protected override void OnValidate() => m_Slider ??= GetComponent<UiSliderLabeled>();
#endif
        #endregion

        #region Overrides
        protected override void OnEnable() {
            base.OnEnable();
            _sliderValueAction = m_Inputs.FindAction("Slider Value");
            _sliderValueAction.started += OnSliderValue;
            _sliderValueAction.canceled += OnSliderValue;
            _sliderValueAction.Enable();
        }

        protected override void OnDisable() {
            base.OnDisable();

            _sliderValueAction.started -= OnSliderValue;
            _sliderValueAction.canceled -= OnSliderValue;

            StopAllCoroutines();
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        private IEnumerator ScrollCO() {
            var sel = EventSystem.current.currentSelectedGameObject;
            if (sel != m_Slider.gameObject)
                yield break;

            Step();

            yield return new WaitForSecondsRealtime(0.6f);
            var interval = new WaitForSecondsRealtime(m_Interval);

            while (true) {
                sel = EventSystem.current.currentSelectedGameObject;
                if (sel != m_Slider.gameObject)
                    yield break;

                Step();

                yield return interval;
            }
        }

        private void Step() {
            float previous = m_Slider.Value;
            float scroll = _sliderValueAction.ReadValue<float>() * m_Sensitivity;

            m_Slider.SetValue(previous + scroll);

            if (Mathf.Approximately(previous, m_Slider.Value))
                return;

            if (!m_SoundFx.IsNull)
                RuntimeManager.PlayOneShot(m_SoundFx);
        }
        #endregion

        #region Event Methods
        private void OnSliderValue(InputAction.CallbackContext context) {
            if (_scrollCoroutine != null)
                StopCoroutine(_scrollCoroutine);

            if (!context.started)
                return;

            _scrollCoroutine = StartCoroutine(ScrollCO());
        }
        #endregion
    }
}
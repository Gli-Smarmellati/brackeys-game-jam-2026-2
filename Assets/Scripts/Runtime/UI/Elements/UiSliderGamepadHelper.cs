using System.Collections;
using FMODUnity;
using SmartUI.Runtime.UI.Components;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Runtime.UI.Elements {
    [AddComponentMenu("UI/Elements/Slider Gamepad Helper (UI)")]
    [RequireComponent(typeof(UiSliderLabeled))]
    public class UiSliderGamepadHelper : UIBehaviour {
        #region Public Variables
        [Header("References")]
        [SerializeField] private UiSliderLabeled m_Slider;

        [Header("Settings")]
        [SerializeField] private InputActionAsset m_Inputs;
        [SerializeField] private float m_Sensitivity = 0.01f;
        [SerializeField] private float m_Interval = 0.05f;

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
            _sliderValueAction.started -= OnSliderValue;
            _sliderValueAction.canceled -= OnSliderValue;
            _sliderValueAction.Disable();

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

            var input = _sliderValueAction.ReadValue<float>();
            var scroll = input * m_Sensitivity;
            var val = m_Slider.Value + scroll;
            m_Slider.SetValue(val);
            if (!m_SoundFx.IsNull)
                RuntimeManager.PlayOneShot(m_SoundFx);

            yield return new WaitForSecondsRealtime(0.6f);
            var interval = new WaitForSecondsRealtime(m_Interval);

            while (true) {
                sel = EventSystem.current.currentSelectedGameObject;
                if (sel != m_Slider.gameObject)
                    yield break;

                input = _sliderValueAction.ReadValue<float>();
                scroll = input * m_Sensitivity;
                val = m_Slider.Value + scroll;
                m_Slider.SetValue(val);

                if (!m_SoundFx.IsNull)
                    RuntimeManager.PlayOneShot(m_SoundFx);

                yield return interval;
            }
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
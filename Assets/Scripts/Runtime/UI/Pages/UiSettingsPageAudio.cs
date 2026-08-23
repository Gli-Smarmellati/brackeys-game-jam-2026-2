// TODO - Relink AudioManager
/*using Runtime.Audio;
using SmartUI.Runtime.UI.Components;
using UnityEngine;

namespace Runtime.UI.Pages {
    [AddComponentMenu("UI/Settings/Audio Settings Page (UI)")]
    public class UiSettingsPageAudio : UiPage
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private UiSlider m_MainVolumeSlider;
        [SerializeField] private UiSlider m_MusicVolumeSlider;
        [SerializeField] private UiSlider m_SfxVolumeSlider;
        #endregion

        #region Behaviour Callbacks
        protected override void Awake()
        {
            base.Awake();

            m_MainVolumeSlider.OnValueChanged += OnMainVolumeChanged;
            m_MusicVolumeSlider.OnValueChanged += OnMusicVolumeChanged;
            m_SfxVolumeSlider.OnValueChanged += OnSfxVolumeChanged;
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            if (!AudioManager.Singleton)
                return;

            m_MainVolumeSlider.SetDefaultValue(AudioManager.Singleton.GetBusVolume(Bus.Main), DefaultValueApplyMode.Silently);
            m_MusicVolumeSlider.SetDefaultValue(AudioManager.Singleton.GetBusVolume(Bus.Music), DefaultValueApplyMode.Silently);
            m_SfxVolumeSlider.SetDefaultValue(AudioManager.Singleton.GetBusVolume(Bus.SFX), DefaultValueApplyMode.Silently);
        }
        #endregion

        #region Event Methods
        private void OnMainVolumeChanged(UiSlider caller, float value, bool silent)
        {
            if (silent)
                return;

            AudioManager.Singleton.SetBusVolume(value);
        }

        private void OnMusicVolumeChanged(UiSlider caller, float value, bool silent)
        {
            if (silent)
                return;

            AudioManager.Singleton.SetBusVolume(value, Bus.Music);
        }

        private void OnSfxVolumeChanged(UiSlider caller, float value, bool silent)
        {
            if (silent)
                return;

            AudioManager.Singleton.SetBusVolume(value, Bus.SFX);
        }
        #endregion
    }
}*/
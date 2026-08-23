using UnityEngine;

namespace Runtime.Audio
{
    public enum Bus
    {
        Main,
        Music,
        SFX
    }

    public enum Snapshot {
        None,
        Pause
    }

    [CreateAssetMenu(fileName = "New Audio Settings", menuName = "Audio/Audio Settings")]
    public sealed class AudioSettingsSO : ScriptableObject
    {
        #region Types
        [System.Serializable]
        private struct Volume
        {
            [field: SerializeField] public string Name { get; set; }
            [field: SerializeField, Range(0, 1)] public float DefaultValue { get; set; }

            public Volume(string name, float defaultValue)
            {
                Name = name;
                DefaultValue = defaultValue;
            }
        }
        #endregion

        #region Public Variables
        [Header("Buses")]
        [SerializeField] private string m_MainBusName = "bus:/Main";
        [SerializeField] private string m_MusicBusName = "bus:/Main/Music";
        [SerializeField] private string m_SfxBusName = "bus:/Main/Sfx";

        [Header("Volumes")]
        [SerializeField] private Volume m_MainBusVolume = new Volume("mainBusVolume", 1);
        [SerializeField] private Volume m_MusicBusVolume = new Volume("musicBusVolume", 1);
        [SerializeField] private Volume m_SfxBusVolume = new Volume("sfxBusVolume", 1);
        #endregion

        #region Public Methods
        public bool TryGetBusName(Bus bus, out string busName)
        {
            busName = bus switch
            {
                Bus.Main => m_MainBusName,
                Bus.Music => m_MusicBusName,
                Bus.SFX => m_SfxBusName,
                _ => null
            };

            return busName != null;
        }

        public float GetDefaultVolumeFor(Bus busId) => busId switch
        {
            Bus.Main => m_MainBusVolume.DefaultValue,
            Bus.Music => m_MusicBusVolume.DefaultValue,
            Bus.SFX => m_SfxBusVolume.DefaultValue,
            _ => 0f
        };
        #endregion
    }
}
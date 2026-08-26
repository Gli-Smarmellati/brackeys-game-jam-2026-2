using Runtime.Interaction.Hints;
using System.Collections.Generic;
using UnityEngine;

namespace Runtime.Flags
{
    public class FlagManager : MonoBehaviour
    {
        public static FlagManager Instance { get; private set; }

        private readonly Dictionary<GameFlagSO, bool> m_Flags = new();

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        public bool GetFlag(GameFlagSO flag)
        {
            if (flag == null) return false;
            return m_Flags.TryGetValue(flag, out bool value) && value;
        }

        public void SetFlag(GameFlagSO flag, bool value)
        {
            if (flag == null) return;
            m_Flags[flag] = value;
            Debug.Log($"Flag '{flag.name}' set to: {value}");
        }
    }
}
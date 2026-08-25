using UnityEngine;

namespace Runtime.Nights
{
    [CreateAssetMenu(menuName = "Data/Night", fileName = "New Night", order = 1)]
    public class NightDefinitionSO : ScriptableObject
    {
        #region Public Variables
        [field: Header("Settings")]
        [field: SerializeField] public int NightNumber { get; private set; } = 1;

        [field: SerializeField, TextArea(2, 4)] public string OpeningText { get; private set; }

        // shown after the opener, before the player can explore
        [field: SerializeField, TextArea(2, 4)] public string ForcedEventText { get; private set; }
        #endregion

        #region Properties
        public bool HasForcedEvent => !string.IsNullOrWhiteSpace(ForcedEventText);
        #endregion
    }
}
using UnityEngine;

namespace Runtime.Interaction.Hints
{
    [CreateAssetMenu(fileName = "NewFlag", menuName = "Hints System/Game Flag Asset")]
    public class GameFlagSO : ScriptableObject
    {
        public string flagName;
    }
}


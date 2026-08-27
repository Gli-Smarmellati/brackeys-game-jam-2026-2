using System.Collections.Generic;
using Runtime.Inventory;
using UnityEngine;

namespace Runtime.Accusation
{
    [CreateAssetMenu(fileName = "NewSuspect", menuName = "Deduction/Suspect")]
    public class SuspectSO : ScriptableObject
    {
        public string SuspectName;
        public Sprite Portrait;
        public bool IsGuilty;
    
        [Tooltip("The specific evidence items that incriminate this suspect.")]
        public List<ItemDataSO> ValidEvidence = new();
    }

}
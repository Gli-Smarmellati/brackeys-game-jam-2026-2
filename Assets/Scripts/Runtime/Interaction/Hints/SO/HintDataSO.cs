using System;
using System.Collections.Generic;
using Runtime.Core;
using UnityEngine;
using Runtime.Inventory;
using Runtime.Flags;

namespace Runtime.Interaction.Hints
{
    [CreateAssetMenu(fileName = "NewHintData", menuName = "Hints System/Hint Data")]
    public class HintDataSO : ScriptableObject
    {
        [Serializable]
        public struct Rule
        {
            [TextArea(2, 4)] public string hintMessage;

            [Header("Inventory Requirement")]
            public ItemDataSO requiredItem;
            public bool mustHaveItem;

            [Header("State/Progress Requirement")]
            public GameFlagSO requiredFlag;
            public bool expectedFlagState;
        }

        public List<Rule> rules = new();
        [TextArea(2, 4)] public string fallbackHintMessage; 

        public string GetValidHint()
        {
            foreach (var rule in rules)
            {
                if (IsRuleValid(rule))
                    return rule.hintMessage;
            }
            return fallbackHintMessage;
        }

        private bool IsRuleValid(Rule rule)
        {
            bool hasCondition = false;

            if (rule.requiredItem != null)
            {
                hasCondition = true;
                var inventory = GameManager.Singleton?.GetPlayer()?.Inventory;
                if (!inventory) return false;
                if (inventory.ContainsItem(rule.requiredItem) != rule.mustHaveItem)
                    return false;
            }

            if (rule.requiredFlag != null)
            {
                hasCondition = true;
                if (FlagManager.Instance == null) return false;
                if (FlagManager.Instance.GetFlag(rule.requiredFlag) != rule.expectedFlagState)
                    return false;
            }

            return hasCondition;
        }
    }
}
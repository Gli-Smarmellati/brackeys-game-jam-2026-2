using Runtime.Inventory;
using System;
using UnityEngine;

[Serializable]
public class ActionEffect
{
    // TODO add variable types (paolo?)
    public enum EffectType
    {
        Dialogue, // trigger dialogue
        Knowledge, // gain suspicion (notebook)
        Item, // gain item (inventory)
        Tool, // + actions left
        Murder, // trigger next day
    }

    public EffectType type;
    public ItemDataSO itemData;
}

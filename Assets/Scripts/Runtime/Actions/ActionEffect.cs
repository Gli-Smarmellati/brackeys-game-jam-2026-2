using Runtime.Inventory;
using System;
using UnityEngine;

[Serializable]
public class ActionEffect
{
    public enum EffectType
    {
        Knowledge, // gain suspicion (notebook)
        Item, // gain item (inventory)
        Murder, // trigger next day
    }

    public EffectType type;
    public ItemDataSO itemData;
}

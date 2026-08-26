using Runtime.Inventory;
using System;
using UnityEngine;

[Serializable]
public class Prerequisite
{
    public Action.PrerequisiteType type;

    [HideInInspector]
    public Action action;

    [HideInInspector]
    public ItemDataSO item;

    [HideInInspector]
    public int requiredDay;

    public string Parse()
    {
        switch (type)
        {
            case Action.PrerequisiteType.ActionCompleted:
                return $"Action required: {action.name}";
            case Action.PrerequisiteType.CurrentDay:
                return $"Current day required: {requiredDay}";
            case Action.PrerequisiteType.ActionNotCompleted:
                return $"Action not completed: {action.name}";
            case Action.PrerequisiteType.ItemInInventory:
                return $"Item required: {item.name}";
            case Action.PrerequisiteType.NoteInNotebook:
                return $"Note required: {item.name}";
            default:
                return "Unknown prerequisite";
        }
    }
}
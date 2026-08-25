using System;
using UnityEngine;

[Serializable]
public class Prerequisite
{
    public Action.PrerequisiteType type;

    [HideInInspector]
    public Action action;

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
            default:
                return "Unknown prerequisite";
        }
    }
}
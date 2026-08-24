using JetBrains.Annotations;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ActionManager : MonoBehaviour
{
    [SerializeField] private TimeManager timeManager;
    public List<Action> completedActions;

    private bool IsActionCompleted(Action action)
    {
        if (completedActions.Contains(action))
        {
            return true;
        }

        return false;
    }

    private bool IsActionDoable(Action action)
    {
        if (timeManager.GetTimeLeft() < action.timeCost)
        {
            return false;
        }

        if (action.prerequisites != null && action.prerequisites.Length > 0)
        {
            foreach (var prereq in action.prerequisites)
            {
                if (!IsActionCompleted(prereq))
                {
                    return false;
                }
            }
        }

        return true;
    }

    private void DoAction(Action action)
    {
        if (IsActionDoable(action))
        {
            completedActions.Add(action);
            timeManager.SpendTime(action.timeCost);
            Debug.Log($"Action {action.name} completed.");
        }
        else
        {
            Debug.Log($"Action {action.name} failed to complete.");
        }
    }
}

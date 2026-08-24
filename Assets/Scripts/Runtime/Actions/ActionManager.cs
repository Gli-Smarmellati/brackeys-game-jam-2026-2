using JetBrains.Annotations;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ActionManager : MonoBehaviour
{
    public List<Action> completedActions;
    [SerializeField] private TimeManager timeManager;

    private bool IsActionCompleted(Action action) => completedActions.Contains(action);

    private bool IsActionDoable(Action action)
    {
        if (IsActionCompleted(action) && !action.repeatable)
        {
            Debug.Log($"Action {action.name} is not doable because it has already been completed and is not repeatable.");
            return false;
        }

        if (timeManager.GetTimeLeft() < action.timeCost)
        {
            Debug.Log($"Action {action.name} is not doable because there is not enough time left.");
            return false;
        }

        if (action.prerequisites != null && action.prerequisites.Length > 0)
        {
            foreach (var prereq in action.prerequisites)
            {
                if (!IsActionCompleted(prereq))
                {
                    Debug.Log($"Action {action.name} is not doable because prerequisite {prereq.name} is not completed.");
                    return false;
                }
            }
        }

        return true;
    }

    public void DoAction(Action action)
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

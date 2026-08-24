using System.Collections.Generic;
using UnityEngine;

public class ActionManager : MonoBehaviour
{
    public List<Action> completedActions = new();
    public List<Action> actionsCompletedToday = new();

    [SerializeField] private TimeManager timeManager;

    private bool IsActionCompleted(Action action) => completedActions.Contains(action);
    private bool IsActionCompletedToday(Action action) => actionsCompletedToday.Contains(action);

    private bool IsActionDoable(Action action)
    {
        // repeatability
        switch (action.repeatability)
        {
            case Action.Repeatability.OneTime:
                if (IsActionCompleted(action))
                {
                    Debug.Log(
                        $"Action {action.name} is not doable because it has already been completed."
                    );

                    return false;
                }

                break;
            case Action.Repeatability.OncePerDay:
                if (IsActionCompletedToday(action))
                {
                    Debug.Log(
                        $"Action {action.name} is not doable because it has already been completed today."
                    );

                    return false;
                }

                break;
            case Action.Repeatability.NoLimit:
                break;
        }

        // time
        if (timeManager.TimeLeft < action.timeCost)
        {
            Debug.Log(
                $"Action {action.name} is not doable because there is not enough time left."
            );

            return false;
        }

        // prereqs
        if (action.prerequisites != null)
        {
            foreach (Prerequisite prerequisite in action.prerequisites)
            {
                if (!IsPrerequisiteMet(prerequisite))
                {
                    Debug.Log(
                        $"Action {action.name} is not doable because Prerequisite '{prerequisite.Parse()}' has not been met."
                    );

                    return false;
                }
            }
        }

        return true;
    }


    private bool IsPrerequisiteMet(Prerequisite prerequisite)
    {
        switch (prerequisite.type)
        {
            case Action.PrerequisiteType.ActionCompleted:
                if (prerequisite.action == null)
                {
                    Debug.LogWarning("ActionCompleted prerequisite has no Action assigned.");

                    return false;
                }

                return IsActionCompleted(prerequisite.action);
            case Action.PrerequisiteType.CurrentDay:
                return timeManager.CurrentDay >= prerequisite.requiredDay;
            default:
                Debug.LogWarning($"Unknown prerequisite type: {prerequisite.type}");

                return false;
        }
    }


    public void DoAction(Action action)
    {
        if (!IsActionDoable(action))
        {
            Debug.Log($"Action {action.name} failed to complete.");
            return;
        }

        completedActions.Add(action);
        actionsCompletedToday.Add(action);

        timeManager.SpendTime(action.timeCost);

        Debug.Log($"Action {action.name} completed.");
    }

    public void NewDay()
    {
        actionsCompletedToday.Clear();

        Debug.Log("ActionManager initialised new day.");
    }
}
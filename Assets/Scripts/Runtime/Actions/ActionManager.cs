using System.Collections.Generic;
using UnityEngine;

public class ActionManager : MonoBehaviour
{
    // TODO fill out ExecuteEffect() (paolo?)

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
        if (timeManager.ActionsLeft < action.cost)
        {
            Debug.Log(
                $"Action {action.name} is not doable because there are not enough actions left."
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
        // todo implement executeeffect in here.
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

        timeManager.SpendActions(action.cost);

        Debug.Log($"Action {action.name} completed.");
    }

    public void OnNewDay()
    {
        actionsCompletedToday.Clear();

        Debug.Log("ActionManager initialised new day.");
    }

    private void ExecuteEffect(ActionEffect effect)
    {
        switch (effect.type)
        {
            case ActionEffect.EffectType.Dialogue:
                break;
            case ActionEffect.EffectType.Knowledge:
                break;
            case ActionEffect.EffectType.Item:
                break;
            case ActionEffect.EffectType.Tool:
                break;
            case ActionEffect.EffectType.Murder:
                break;
        }
    }
}
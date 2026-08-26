using Runtime.Core;
using Runtime.Nights;
using Runtime.Player;
using System.Collections.Generic;
using UnityEngine;

public class ActionManager : MonoBehaviour
{
    // TODO fill out ExecuteEffect() (paolo?)

    public List<Action> completedActions = new();
    public List<Action> actionsCompletedToday = new();

    [SerializeField] private GameManager gameManager;
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private NightManager nightManager;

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
        PlayerContext playerContext = gameManager.GetPlayer();

        switch (prerequisite.type)
        {
            case Action.PrerequisiteType.ActionCompleted:
                if (prerequisite.action == null)
                {
                    Debug.LogWarning("ActionCompleted prerequisite has no Action assigned.");

                    return false;
                }

                return IsActionCompletedToday(prerequisite.action);
            case Action.PrerequisiteType.CurrentDay:
                return timeManager.CurrentDay >= prerequisite.requiredDay;
            case Action.PrerequisiteType.ActionNotCompleted:
                if (prerequisite.action == null)
                {
                    Debug.LogWarning("ActionNotCompleted prerequisite has no Action assigned.");
                    return false;
                }
                return !IsActionCompletedToday(prerequisite.action);
            case Action.PrerequisiteType.ItemInInventory:
                if (prerequisite.item == null)
                {
                    Debug.LogWarning("ItemInInventory prerequisite has no Item assigned.");
                    return false;
                }
                return playerContext.Inventory.ContainsItem(prerequisite.item);
            case Action.PrerequisiteType.NoteInNotebook:
                if (prerequisite.item == null)
                {
                    Debug.LogWarning("NoteInNotebook prerequisite has no Item assigned.");
                    return false;
                }
                return playerContext.Notebook.ContainsNote(prerequisite.item);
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

        ExecuteEachEffect(action);

        timeManager.SpendActions(action.cost);

        Debug.Log($"Action {action.name} completed. Actions left today: {timeManager.ActionsLeft}");
    }

    public void OnNewDay()
    {
        actionsCompletedToday.Clear();

        var player = gameManager != null ? gameManager.GetPlayer() : null;
        if (player?.Inventory != null)
        {
            player.Inventory.PurgeNonPermanentItems();
        }
        else
        {
            Debug.LogWarning("ActionManager: Could not purge inventory on new day. " +
                "Reference to GameManager, Player, or Inventory is missing.", this);
        }

        Debug.Log("ActionManager initialised new day.");
    }

    private void ExecuteEachEffect(Action action)
    {
        foreach (ActionEffect effect in action.effects)
        {
            if (!ExecuteEffect(effect))
            {
                Debug.LogWarning($"Effect {effect.type} of Action {action.name} failed to execute. Skipping effect activation.");
            }
        }
    }

    private bool ExecuteEffect(ActionEffect effect)
    {
        PlayerContext playerContext = gameManager.GetPlayer();

        switch (effect.type)
        {
            case ActionEffect.EffectType.Knowledge:
                return playerContext.Notebook.TakeNode(effect.itemData);
            case ActionEffect.EffectType.Item:
                return playerContext.Inventory.TryAddItem(effect.itemData);
            case ActionEffect.EffectType.Murder:
                timeManager.SpendActions(99); // trigger OnActionsDepleted

                return true;
            default:
                return false;
        }
    }
}
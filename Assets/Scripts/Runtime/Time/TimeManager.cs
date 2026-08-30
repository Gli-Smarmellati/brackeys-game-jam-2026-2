using BranchedDialogues.Runtime.Core;
using Izinspector.Runtime.PropertyAttributes.Filters;
using UnityEngine;

public delegate void ActionConsumptionEventHandler(int prevActions, int currentActions, string actionDetail = null);
public delegate void DayChangeEventHandler(int totalDays, int currentDay, string actionDetail = null);

public class TimeManager : MonoBehaviour
{
    public int MaxActions = 5;
    public int MaxDays = 5;
    public int ActionsLeft { get; private set; }
    public int CurrentDay { get; private set; }

    [SerializeField] private ActionManager actionManager;

    // NightManager hooks this to run the death + loop - Donags
    public event System.Action OnActionsDepleted;
    public event ActionConsumptionEventHandler OnActionsConsumed;
    public event DayChangeEventHandler OnDayChanged;

    private void Awake()
    {
        ActionsLeft = MaxActions;
        CurrentDay = 0;
    }

    private void Start()
    {
        OnActionsConsumed?.Invoke(ActionsLeft, ActionsLeft);
        OnDayChanged?.Invoke(MaxDays, CurrentDay);
    }

    public void ResetTimeLeft()
    {
        ActionsLeft = MaxActions;
        OnActionsConsumed?.Invoke(ActionsLeft, ActionsLeft);
    }

    public void SpendActions(int actionsSpent)
    {
        var prevActions = ActionsLeft;
        ActionsLeft -= actionsSpent;
        OnActionsConsumed?.Invoke(prevActions, ActionsLeft);

        if (ActionsLeft <= 0)
        {
            ActionsLeft = 0;

            // Donags
            OnActionsDepleted?.Invoke();
        }
    }

    public void SpendActionsSilent(int actionsSpent)
    {
        var prevActions = ActionsLeft;
        ActionsLeft -= actionsSpent;
        OnActionsConsumed?.Invoke(prevActions, ActionsLeft);

        if (ActionsLeft <= 0)
            ActionsLeft = 0;

        DialogueManager.OnDialogueStateChanged -= OnDialogueStateChanged;
        DialogueManager.OnDialogueStateChanged += OnDialogueStateChanged;
    }

    public void RecoverSilentActions()
    {
        if (ActionsLeft <= 0)
            OnActionsDepleted?.Invoke();
    }

    public void AdvanceDay()
    {
        CurrentDay++;
        OnDayChanged?.Invoke(MaxDays, CurrentDay);
        Debug.Log("TimeManager starting new day, new CurrentDay: " + CurrentDay);

        ResetTimeLeft();
        actionManager.OnNewDay();
    }

    private void OnDialogueStateChanged(bool entering)
    {
        if (entering)
            return;

        DialogueManager.OnDialogueStateChanged -= OnDialogueStateChanged;
        RecoverSilentActions();
    }

    [Button("Spend Action")]
    private void ConsumeAction_Internal() => SpendActions(1);

}
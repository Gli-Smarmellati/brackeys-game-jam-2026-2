using Izinspector.Runtime.PropertyAttributes.Filters;
using UnityEngine;

public delegate void ActionConsumptionEventHandler(int prevActions, int currentActions, string actionDetail = null);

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
    public event ActionConsumptionEventHandler OnDayChanged;

    private void Awake()
    {
        ActionsLeft = MaxActions;
        CurrentDay = 0;
    }

    private void Start()
    {
        OnActionsConsumed?.Invoke(ActionsLeft, ActionsLeft);
        OnDayChanged?.Invoke(CurrentDay, CurrentDay);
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

    public void AdvanceDay()
    {
        var prevDay = CurrentDay;
        CurrentDay++;
        OnDayChanged?.Invoke(prevDay, CurrentDay);
        Debug.Log("TimeManager starting new day, new CurrentDay: " + CurrentDay);

        ResetTimeLeft();
        actionManager.OnNewDay();
    }

    [Button("Spend Action")]
    private void ConsumeAction_Internal() => SpendActions(1);
}
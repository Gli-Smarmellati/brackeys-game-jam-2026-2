using NUnit.Framework;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public int MaxActions = 5;
    public int MaxDays = 5;
    public int ActionsLeft { get; private set; }
    public int CurrentDay { get; private set; }

    [SerializeField] private ActionManager actionManager;

    // NightManager hooks this to run the death + loop - Donags
    public event System.Action OnActionsDepleted;

    private void Awake()
    {
        ActionsLeft = MaxActions;
        CurrentDay = 1;
    }

    public void ResetTimeLeft()
    {
        ActionsLeft = MaxActions;
    }

    public void SpendActions(int actionsSpent)
    {
        ActionsLeft -= actionsSpent;

        if (ActionsLeft <= 0)
        {
            ActionsLeft = 0;

            // Donags
            OnActionsDepleted?.Invoke();
        }
    }

    public void AdvanceDay()
    {
        CurrentDay++;
        Debug.Log("TimeManager starting new day, new CurrentDay: " + CurrentDay);

        ResetTimeLeft();
        actionManager.OnNewDay();
    }
}
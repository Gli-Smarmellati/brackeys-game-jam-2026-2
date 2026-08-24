using NUnit.Framework;
using UnityEngine;

public class TimeManager : MonoBehaviour
{

    public float MaxTime = 5f;
    public int MaxDays = 5;
    public float TimeLeft { get; private set; }
    public int CurrentDay { get; private set; }

    [SerializeField] private ActionManager actionManager;

    private void Awake()
    {
        TimeLeft = MaxTime;
        CurrentDay = 1;
    }

    public void ResetTimeLeft()
    {
        TimeLeft = MaxTime;
    }

    public void SpendTime(float timeSpent)
    {
        TimeLeft -= timeSpent;
        if (TimeLeft < 0)
        {
            TimeLeft = 0;
            StartNewDay();
        }
    }

    public void StartNewDay()
    {
        CurrentDay++;
        ResetTimeLeft();
        actionManager.NewDay();
    }
}

using NUnit.Framework;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public float MaxTime = 5f;
    private float TimeLeft;

    private void Awake()
    {
        TimeLeft = MaxTime;
    }

    public float GetTimeLeft()
    {
        return TimeLeft;
    }

    public void SpendTime(float timeSpent)
    {
        TimeLeft -= timeSpent;
        if (TimeLeft < 0)
        {
            TimeLeft = 0;
        }
    }
}

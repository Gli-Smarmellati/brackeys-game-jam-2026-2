using System;
using UnityEngine;

[CreateAssetMenu(fileName = "New Action", menuName = "Action")]
public class Action : ScriptableObject
{
    public float timeCost;
    public bool repeatable;
    public Action[] prerequisites;

    // For debugging
    public void PrintDetails()
    {
        Debug.Log($"Action Name: {name}");
        Debug.Log($"Time Cost: {timeCost}");
        Debug.Log($"Repeatable: {repeatable}");
        if (prerequisites != null && prerequisites.Length > 0)
        {
            Debug.Log("Prerequisites:");
            foreach (var prerequisite in prerequisites)
            {
                Debug.Log($"- {prerequisite.name}");
            }
        }
        else
        {
            Debug.Log("No prerequisites.");
        }
    }
}

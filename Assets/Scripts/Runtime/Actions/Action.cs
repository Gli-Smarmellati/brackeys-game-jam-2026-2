using UnityEngine;

[CreateAssetMenu(fileName = "New Action", menuName = "Action")]
public class Action : ScriptableObject
{
    public enum Repeatability
    {
        OncePerDay,
        NoLimit,
        OneTime
    }

    public enum PrerequisiteType
    {
        ActionCompleted,
        CurrentDay,
        ActionNotCompleted,
        ItemInInventory,
        NoteInNotebook,
    }

    public int cost;
    public Repeatability repeatability;

    public ActionEffect[] effects;
    public Prerequisite[] prerequisites;

    public void PrintDetails()
    {
        Debug.Log($"Action Name: {name}");
        Debug.Log($"Action Cost: {cost}");
        Debug.Log($"Repeatability: {repeatability}");

        if (prerequisites != null && prerequisites.Length > 0)
        {
            Debug.Log("Prerequisites:");

            foreach (var prerequisite in prerequisites)
            {
                Debug.Log($"- {prerequisite}");
            }
        }
        else
        {
            Debug.Log("No prerequisites.");
        }
    }
}
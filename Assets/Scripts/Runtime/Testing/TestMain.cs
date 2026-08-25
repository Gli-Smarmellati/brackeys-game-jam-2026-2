using Runtime.Player;
using UnityEngine;

public class TestMain : MonoBehaviour
{
    public ActionManager actionManager;
    public TimeManager timeManager;
    public PlayerContext playerContext;

    [SerializeField] private Action findPhone;
    [SerializeField] private Action hackPhone;
    [SerializeField] private Action messageContact;

    void Start()
    {
        for (int i = 0; i < 3; i++)
        {
            // reverse to check if prereqs and time left works properly
            Debug.Log($"Actions left: {timeManager.ActionsLeft}");
            actionManager.DoAction(messageContact);
            actionManager.DoAction(hackPhone);
            actionManager.DoAction(findPhone);

            Debug.Log("--- End of Day ---");
            timeManager.AdvanceDay();

            Debug.Log(playerContext.Inventory.GetItems());
            Debug.Log(playerContext.Notebook.GetNotes());
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

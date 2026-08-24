using UnityEngine;

public class TestMain : MonoBehaviour
{
    public ActionManager actionManager;
    public TimeManager timeManager;

    [SerializeField] private Action findPhone;
    [SerializeField] private Action hackPhone;
    [SerializeField] private Action messageContact;

    void Start()
    {
        for (int i = 0; i < 2; i++)
        {
            // reverse to check if prereqs and time left works properly
            Debug.Log($"Time left: {timeManager.TimeLeft}");
            actionManager.DoAction(messageContact);
            actionManager.DoAction(hackPhone);
            actionManager.DoAction(findPhone);

            timeManager.StartNewDay();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

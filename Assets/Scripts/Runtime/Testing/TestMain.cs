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
    [SerializeField] private Action sayAccident;
    [SerializeField] private Action triggerMurder;

    public Action[] actionsToTest;

    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // reversed messageContact and findPhone to check if prereqs and time left works properly
            Debug.Log($"Actions left: {timeManager.ActionsLeft}");

            foreach (Action action in actionsToTest)
            {
                actionManager.DoAction(action);
            }
        }
    }
}

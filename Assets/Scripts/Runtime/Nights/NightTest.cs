using UnityEngine;
using UnityEngine.InputSystem;

namespace Runtime.Nights
{
    public class NightTest : MonoBehaviour
    {
        [SerializeField] private TimeManager m_timeManager;
        [SerializeField] private ActionManager m_actionManager;
        [SerializeField] private Action m_actionToDo;

        private void Update()
        {
            // spend one action
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                m_timeManager.SpendActions(1);
                Debug.Log($"Spent 1. Day {m_timeManager.CurrentDay}, left {m_timeManager.ActionsLeft}");
            }

            // do whatever action is in the slot
            if (Keyboard.current.eKey.wasPressedThisFrame && m_actionToDo)
                m_actionManager.DoAction(m_actionToDo);

            if (Keyboard.current.tabKey.wasPressedThisFrame)
                Debug.Log($"Day {m_timeManager.CurrentDay}, actions left {m_timeManager.ActionsLeft}");
        }
    }
}
using UnityEngine;
using UnityEngine.InputSystem;

namespace Runtime.Teleport
{
    public class TeleportTest : MonoBehaviour
    {
        [SerializeField] private Teleportable m_Target;
        [SerializeField] private string m_WaypointA;
        [SerializeField] private string m_WaypointB;

        private void Update()
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame)
                m_Target.Teleport(m_WaypointA);

            if (Keyboard.current.digit2Key.wasPressedThisFrame)
                m_Target.Teleport(m_WaypointB);
        }
    }
}
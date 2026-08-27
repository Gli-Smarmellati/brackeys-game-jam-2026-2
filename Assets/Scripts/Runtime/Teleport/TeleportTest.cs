using UnityEngine;
using UnityEngine.InputSystem;

namespace Runtime.Teleport
{
    public class TeleportTest : MonoBehaviour
    {
        [SerializeField] private Transform m_Target;
        [SerializeField] private string m_WaypointA;
        [SerializeField] private string m_WaypointB;

        private void Update()
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame)
                Teleporter.TryTeleport(m_Target, m_WaypointA);

            if (Keyboard.current.digit2Key.wasPressedThisFrame)
                Teleporter.TryTeleport(m_Target, m_WaypointB);
        }
    }
}
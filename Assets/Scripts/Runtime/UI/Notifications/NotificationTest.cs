using Runtime.UI.Notifications;
using UnityEngine;
using UnityEngine.InputSystem;

public class NotificationTest : MonoBehaviour
{
    private void Update()
    {
        if (Keyboard.current.nKey.wasPressedThisFrame)
            GameNotifications.Show($"My best bet is to {GameNotifications.Highlight("cut through the house")}.");
    }
}
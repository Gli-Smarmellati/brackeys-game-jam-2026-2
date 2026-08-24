using JetBrains.Annotations;
using UnityEngine;

namespace Runtime.UI.Notifications
{
    /// <summary>
    /// Entry point for showing in-game notifications.
    /// </summary>
    [PublicAPI]
    public static class GameNotifications
    {
        #region Public Methods
        public static void Show(string message) =>
            UiNotification.Singleton?.Show(message);

        public static void Show(string message, float duration) =>
            UiNotification.Singleton?.Show(message, duration);

        public static string Highlight(string text) =>
            UiNotification.Singleton != null ? UiNotification.Singleton.Highlight(text) : text;
        #endregion
    }
}
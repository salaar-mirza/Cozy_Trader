using UnityEngine;

namespace Core.Events
{
    public enum NotificationType
    {
        Info,       // Blue/White (Tutorials, Greetings)
        Success,    // Green (Bought Item, Quest Complete)
        Error       // Red (Inventory Full, No Gold)
    }

    public struct ShowNotificationEvent : IGameEvent
    {
        public readonly string Message;
        public readonly NotificationType Type;

        public ShowNotificationEvent(string message, NotificationType type = NotificationType.Info)
        {
            Message = message;
            Type = type;
        }
    }
}
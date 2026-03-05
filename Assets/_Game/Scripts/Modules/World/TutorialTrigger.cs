using UnityEngine;
using Core.Events;

namespace Modules.World
{
    [RequireComponent(typeof(Collider2D))]
    public class TutorialTrigger : MonoBehaviour
    {
        [TextArea]
        [SerializeField] private string _message = "Welcome!";
        [SerializeField] private NotificationType _type = NotificationType.Info;
        [SerializeField] private bool _oneTimeOnly = true;

        private bool _hasTriggered = false;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_oneTimeOnly && _hasTriggered) return;

            if (other.CompareTag("Player")) // Simple check is fine for tutorial zones
            {
                EventBus<ShowNotificationEvent>.Publish(new ShowNotificationEvent(_message, _type));
                _hasTriggered = true;
                
                // Optional: Disable object to save physics checks
                if (_oneTimeOnly) gameObject.SetActive(false);
            }
        }
    }
}
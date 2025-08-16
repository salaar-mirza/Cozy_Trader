using UnityEngine;
using UnityEngine.UI;
using ServiceLocator.Events;

namespace ServiceLocator.UI
{
    public class UiService : MonoBehaviour
    {

        private EventService eventService;

        // Instead of constructor, use Init
        public void Init(EventService eventService)
        {
            this.eventService = eventService;

            if (eventService == null)
            {
                Debug.LogError("EventService is not assigned in UiService.");
                return;
            }

            // Subscribe to event
       


            // Hook Unity Button to invoke event
          
            
        }

 

        private void OnDestroy()
        {
            // Always unsubscribe to prevent memory leaks
            if (eventService != null)
            { }
               

        }
    }
}

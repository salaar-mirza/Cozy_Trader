using UnityEngine;
using ServiceLocator.Events;
using ServiceLocator.UI;

namespace ServiceLocator.Main
{
    public class ServiceLocator : MonoBehaviour
    {
        public static ServiceLocator Instance;

        public EventService eventService;
        public UiService uiService; // Assigned in inspector (drag UiService here)

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);


            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            CreateServices();
            InitServices();
        }

        private void CreateServices()
        {
            if (eventService == null)
                eventService = new EventService();
            //if (uiService == null)
            //    uiService = new UiService(); // Ensure UiService is assigned in the scene

            // uiService is already assigned in inspector, no need to FindObjectOfType
        }

        private void InitServices()
        {
            if (uiService != null)
                uiService.Init(eventService);
            else
                Debug.LogError("UiService reference not assigned in ServiceLocator!");
        }
    }
}
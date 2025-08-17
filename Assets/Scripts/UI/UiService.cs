using UnityEngine;
using UnityEngine.UI;
using ServiceLocator.Events;

namespace ServiceLocator.UI
{
    public class UiService : MonoBehaviour
    {

        private EventService eventService;

        [Header("Enter Shop")]
        [SerializeField] private GameObject basePanel;
        [SerializeField] private Button enterShopButton;
        [SerializeField] private Button exitShopButton;
        public void Init(EventService eventService)
        {
            this.eventService = eventService;

            if (eventService == null)
            {
                Debug.LogError("EventService is not assigned in UiService.");
                return;
            }

            // Subscribe to event
             eventService.OnEnterButtonClicked.AddListener(OpenBasePanel);
             eventService.OnExitButtonClicked.AddListener(CloseBasePanel);


            // Hook Unity Button to invoke event
            if(enterShopButton == null || exitShopButton == null)
            {
                Debug.LogError("Enter or Exit Shop Button is not assigned in UiService.");
                return;
            }
            enterShopButton.onClick.AddListener(() =>
            {
                eventService.OnEnterButtonClicked.InvokeEvent();
                Debug.Log("Enter button clicked, opening shop panel.");
            });


            exitShopButton.onClick.AddListener(() =>
            {
                eventService.OnExitButtonClicked.InvokeEvent();
                Debug.Log("Exit button clicked, closing shop panel.");
            });

        }

        
        public void Update()
        {
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                if (basePanel != null)
                {
                    basePanel.SetActive(!basePanel.activeSelf);
                    if (basePanel.activeSelf)
                    {
                        enterShopButton.gameObject.SetActive(false); // Hide the enter button when the panel is open
                    }
                    else
                    {
                        enterShopButton.gameObject.SetActive(true); // Show the enter button when the panel is closed
                    }
                }


            }

        }

        private void OpenBasePanel()
        {
            if (basePanel != null)
            {
                basePanel.SetActive(true);
                enterShopButton.gameObject.SetActive(false); // Hide the enter button when the panel is open
            }
            else
            {
                Debug.LogError("Shop Inventory Panel is not assigned.");
            }
            Debug.Log("Shop Inventory Panel opened.");
        }

        private void CloseBasePanel()
        {
            if (basePanel != null)
            {
                basePanel.SetActive(false);
                enterShopButton.gameObject.SetActive(true); // Show the enter button when the panel is closed
            }
            else
            {
                Debug.LogError("Shop Inventory Panel is not assigned.");
            }
            Debug.Log("Shop Inventory Panel closed.");
        }



        private void OnDestroy()
        {
            // Always unsubscribe to prevent memory leaks
            if (eventService != null)
            {
                enterShopButton.onClick.RemoveAllListeners();
                exitShopButton.onClick.RemoveAllListeners();
            }
               

        }
    }
}

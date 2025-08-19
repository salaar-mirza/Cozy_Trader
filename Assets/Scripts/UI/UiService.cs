using UnityEngine;
using UnityEngine.UI;
using ServiceLocator.Events;
using TMPro;

namespace ServiceLocator.UI
{
    public class UiService : MonoBehaviour
    {

        private EventService eventService;

        [Header("Enter Shop")]
        [SerializeField] private GameObject basePanel;
        [SerializeField] private Button enterShopButton;
        [SerializeField] private Button exitShopButton;

        [Header("TogglePanels")]
        [SerializeField] private GameObject shopPanel;
        [SerializeField] private GameObject inventoryPanel;
        [SerializeField] private GameObject baseDiscription;
        [SerializeField] private Button togglePanelButton_1;
        [SerializeField] private TMP_Text headerText;
        [SerializeField] private Button togglePanelButton_2;
        [SerializeField] private Button shopRefreshButton;
        [SerializeField] private Button gatherResourcesButton;
        //item Discription panel

        [SerializeField] private TMP_Text proceedText;
        [SerializeField] private Button proceedButton;
        [SerializeField] private Button buyButton;
        [SerializeField] private Button sellButton;
        [SerializeField] private TMP_Text buyingPriceText;
        [SerializeField] private TMP_Text sellingPriceText;

        [SerializeField] private GameObject itemDescriptionPanel_1;
        [SerializeField] private GameObject itemDescriptionPanel_2;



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
            eventService.OnTogglePanelButtonClicked.AddListener(ToggleBtwPanels);
             eventService.OnProceedButtonClicked.AddListener(ProceedToBuyOrSell);


            // Hook Unity Button to invoke event

            // Enter and Exit Shop 
            if (enterShopButton == null || exitShopButton == null)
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

            // Toggle Panels

            togglePanelButton_1.onClick.AddListener(() =>
            {
                eventService.OnTogglePanelButtonClicked.InvokeEvent();
                Debug.Log("Toggle Panel Button 1 clicked, toggling between shop and inventory panels.");
            });

            togglePanelButton_2.onClick.AddListener(() =>
            {
                eventService.OnTogglePanelButtonClicked.InvokeEvent();
                Debug.Log("Toggle Panel Button 2 clicked, toggling between shop and inventory panels.");
            });

            // Proceed to Buy or Sell
            proceedButton.onClick.AddListener(() =>
            {
                eventService.OnProceedButtonClicked.InvokeEvent();
                Debug.Log("Buy button clicked, proceeding to buy item.");
            });

        }

        private void Start()
        {
            // Initialize the base panel to be inactive at the start
            if (basePanel != null)
            {
                basePanel.SetActive(false);
            }
            else
            {
                Debug.LogError("Shop Inventory Panel is not assigned.");
            }
            // Initialize item description panels to be inactive at the start
            if (baseDiscription != null)
            {
               baseDiscription.SetActive(false);
            }
            else
            {
                Debug.LogError("Item Description Panels are not assigned.");
            }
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



        private void ToggleBtwPanels()
        {
            if (shopPanel != null && inventoryPanel != null)
            {
                bool isShopActive = shopPanel.activeSelf;
                shopPanel.SetActive(!isShopActive);
                shopRefreshButton.gameObject.SetActive(!isShopActive); // Show/Hide refresh button based on shop panel state
                buyButton.gameObject.SetActive(!isShopActive); // Show/Hide buy button based on shop panel state
                buyingPriceText.gameObject.SetActive(!isShopActive); // Show/Hide buying price text based on shop panel state
                proceedText.text = isShopActive ? "Sell Item" : "Buy Item"; // Change proceed text based on active panel

                inventoryPanel.SetActive(isShopActive);
                gatherResourcesButton.gameObject.SetActive(isShopActive); // Show/Hide gather resources button based on inventory panel state
                sellButton.gameObject.SetActive(isShopActive); // Show/Hide sell button based on inventory panel state
                sellingPriceText.gameObject.SetActive(isShopActive); // Show/Hide selling price text based on inventory panel state

                headerText.text = isShopActive ? "Inventory" : "Shop"; // Change header text based on active panel



            }
            else
            {
                Debug.LogError("Shop or Inventory Panel is not assigned.");
            }

            baseDiscription.SetActive(false); // Hide the base description when toggling panels
        }

        private void ProceedToBuyOrSell()
        {
           itemDescriptionPanel_1.SetActive(false); // Hide the first item description panel
           itemDescriptionPanel_2.SetActive(true); // Show the second item description panel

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

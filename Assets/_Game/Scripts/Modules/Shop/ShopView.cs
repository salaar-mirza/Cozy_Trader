using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Core.Events;
using Core.Services;
using Modules.Inventory;
using Core.Data;
using System.Collections.Generic;
using System.Linq;
using Modules.Economy;

namespace Modules.Shop
{
    public class ShopView : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private ShopConfigSO _defaultShopConfig; // For testing

        [Header("UI References")]
        [SerializeField] private Transform _gridContent;
        [SerializeField] private ItemSlotView _slotPrefab;
        [SerializeField] private Button _closeButton;
        
        [Header("Tabs")]
        [SerializeField] private Button _tabShop;
        [SerializeField] private Button _tabInventory;

        [Header("Filters")]
        [SerializeField] private Button _filterAllButton;
        [SerializeField] private Button _filterWeaponsButton;
        [SerializeField] private Button _filterPotionsButton;
        [SerializeField] private Button _filterArmorButton;
        [SerializeField] private Button _filterResourcesButton;
        
        [Header("Details Panel")]
        [SerializeField] private GameObject _detailsPanel;
        [SerializeField] private Image _detailsIcon;
        [SerializeField] private TextMeshProUGUI _detailsName;
        [SerializeField] private TextMeshProUGUI _detailsDescription;
        [SerializeField] private TextMeshProUGUI _rarityText;
        [SerializeField] private TextMeshProUGUI _detailsStats; // Price & Weight
        
        [Header("Action Panel")]
        [SerializeField] private Button _buyButton;
        [SerializeField] private Button _increaseQuantityButton;
        [SerializeField] private Button _decreaseQuantityButton;
        [SerializeField] private TextMeshProUGUI _quantityText;
        [SerializeField] private TextMeshProUGUI _totalCostText;
        // Note: InventoryView has _actionPreviewText, here we use _totalCostText for similar purpose

        [Header("Popup")]
        [SerializeField] private GameObject _popupPanel;
        [SerializeField] private TextMeshProUGUI _popupText;
        [SerializeField] private Button _popupCloseButton;

        [Header("HUD Info")]
        [SerializeField] private TextMeshProUGUI _weightText;
        [SerializeField] private TextMeshProUGUI _goldText;

        private ShopController _controller;
        private InventoryService _inventoryService;
        private EconomyService _economyService;
        private ItemDataSO _selectedItem;
        private int _currentActionQuantity = 1;
        private bool _isShopTabActive = true;
        private ItemCategory _currentFilter = ItemCategory.None;

        /*private void Awake()
        {
            _controller = new ShopController();
            if (_defaultShopConfig != null)
            {
                _controller.SetShop(_defaultShopConfig);
            }
        }*/

        private void Start()
        {
            // 1. Initialize Controller (Logic)
            _controller = new ShopController();
            if (_defaultShopConfig != null)
            {
                _controller.SetShop(_defaultShopConfig);
            }
 
            // 2. Get Services (Dependencies)
            _inventoryService = GameService.Get<InventoryService>();
            _economyService = GameService.Get<EconomyService>();
            // 3. Safety Check
            if (_inventoryService == null || _economyService == null) return;

            // Setup Buttons
            if (_closeButton != null) _closeButton.onClick.AddListener(() => gameObject.SetActive(false));
            if (_tabShop != null) _tabShop.onClick.AddListener(() => SwitchTab(true));
            if (_tabInventory != null) _tabInventory.onClick.AddListener(() => SwitchTab(false));
            
            // Setup Filters
            if (_filterAllButton != null) _filterAllButton.onClick.AddListener(() => SetFilter(ItemCategory.None));
            if (_filterWeaponsButton != null) _filterWeaponsButton.onClick.AddListener(() => SetFilter(ItemCategory.Weapon));
            if (_filterPotionsButton != null) _filterPotionsButton.onClick.AddListener(() => SetFilter(ItemCategory.Potion));
            if (_filterArmorButton != null) _filterArmorButton.onClick.AddListener(() => SetFilter(ItemCategory.Armor));
            if (_filterResourcesButton != null) _filterResourcesButton.onClick.AddListener(() => SetFilter(ItemCategory.Resource));
            
            if (_buyButton != null) _buyButton.onClick.AddListener(OnBuyClicked);
            if (_increaseQuantityButton != null) _increaseQuantityButton.onClick.AddListener(OnIncreaseQuantity);
            if (_decreaseQuantityButton != null) _decreaseQuantityButton.onClick.AddListener(OnDecreaseQuantity);
            
            if (_popupCloseButton != null) _popupCloseButton.onClick.AddListener(() => _popupPanel.SetActive(false));

            // Initial State
            if (_popupPanel != null) _popupPanel.SetActive(false);
            
            // Update HUD initially
            if (_inventoryService != null) UpdateHUD(_inventoryService.CurrentWeight, _inventoryService.MaxWeight);
            if (_economyService != null) UpdateGold(_economyService.GetAmount(CurrencyType.Gold));

            SwitchTab(true);
        }

        private void OnEnable()
        {
            EventBus<TransactionFailedEvent>.Subscribe(OnTransactionFailed);
            EventBus<ItemBoughtEvent>.Subscribe(OnItemBought);
            EventBus<WeightChangedEvent>.Subscribe(OnWeightChanged);
            EventBus<CurrencyChangedEvent>.Subscribe(OnCurrencyChanged);
        }

        private void OnDisable()
        {
            EventBus<TransactionFailedEvent>.Unsubscribe(OnTransactionFailed);
            EventBus<ItemBoughtEvent>.Unsubscribe(OnItemBought);
            EventBus<WeightChangedEvent>.Unsubscribe(OnWeightChanged);
            EventBus<CurrencyChangedEvent>.Unsubscribe(OnCurrencyChanged);
        }

        // --- Event Handlers ---

        private void OnTransactionFailed(TransactionFailedEvent evt)
        {
            ShowPopup(evt.Reason);
        }

        private void OnItemBought(ItemBoughtEvent evt)
        {
            ShowPopup($"Successfully bought {evt.Quantity}x {evt.Item.Name}!");
            // Refresh UI if needed (e.g. if we are in Inventory tab)
            if (!_isShopTabActive) RedrawGrid();
        }

        private void OnWeightChanged(WeightChangedEvent evt) => UpdateHUD(evt.CurrentWeight, evt.MaxWeight);

        private void OnCurrencyChanged(CurrencyChangedEvent evt)
        {
            if (evt.Type == CurrencyType.Gold) UpdateGold(evt.NewAmount);
        }

        // --- Logic ---

        private void SwitchTab(bool isShop)
        {
            _isShopTabActive = isShop;

            // Visuals
            UpdateTabVisuals(_tabShop, isShop);
            UpdateTabVisuals(_tabInventory, !isShop);

            // Update Filters based on the new tab
            UpdateFilterButtons();

            // Logic
            RedrawGrid();
            
            // Reset Details
            if (_detailsPanel != null) _detailsPanel.SetActive(false);
            _selectedItem = null;
        }
        
        private void UpdateTabVisuals(Button tabButton, bool isActive)
        {
            if (tabButton != null)
            {
                // Scale: Active is slightly bigger (1.1x)
                tabButton.transform.localScale = isActive ? new Vector3(1.1f, 1.1f, 1f) : Vector3.one;

                // Color: Active is White (Normal), Inactive is Gray (Dimmed)
                var img = tabButton.GetComponent<Image>();
                if (img != null) img.color = isActive ? Color.white : Color.gray;
            }
        }

        private void SetFilter(ItemCategory category)
        {
            _currentFilter = category;
            RedrawGrid();
        }

        private void UpdateFilterButtons()
        {
            // If in Inventory, show all. If in Shop, show only what's available.
            bool showAll = !_isShopTabActive;

            // Helper to check if a category exists in the current shop
            bool HasCategory(ItemCategory cat)
            {
                if (showAll) return true;
                var shop = _controller.GetCurrentShop();
                return shop != null && shop.itemsForSale.Any(i => i.Category == cat);
            }

            // Always show "All" button
            if (_filterAllButton != null) _filterAllButton.gameObject.SetActive(true);

            // Conditionally show others
            if (_filterWeaponsButton != null)
                _filterWeaponsButton.gameObject.SetActive(HasCategory(ItemCategory.Weapon));
            if (_filterPotionsButton != null)
                _filterPotionsButton.gameObject.SetActive(HasCategory(ItemCategory.Potion));
            if (_filterArmorButton != null) _filterArmorButton.gameObject.SetActive(HasCategory(ItemCategory.Armor));
            if (_filterResourcesButton != null)
                _filterResourcesButton.gameObject.SetActive(HasCategory(ItemCategory.Resource));
        }

        private void RedrawGrid()
        {
            // Clear
            foreach (Transform child in _gridContent) Destroy(child.gameObject);

            if (_isShopTabActive)
            {
                // Show Shop Stock
                var shop = _controller.GetCurrentShop();
                if (shop != null && shop.itemsForSale != null)
                {
                    var itemsToDisplay = shop.itemsForSale.AsEnumerable();
                     
                    if (_currentFilter != ItemCategory.None) itemsToDisplay = itemsToDisplay.Where(i => i.Category == _currentFilter);
 
                    foreach (var itemData in itemsToDisplay)
                    {
                        // Create a temporary InventoryItem wrapper for the slot view
                        // In a real shop, stock might be limited, but here it's infinite.
                        var tempItem = new InventoryItem(itemData, 1); 
                        var slot = Instantiate(_slotPrefab, _gridContent);
                        slot.Initialize(tempItem, (i) => OnItemSelected(i.Data));
                    }
                }
            }
            else
            {
                // Show Player Inventory (Read Only)
                if (_inventoryService != null)
                {
                    var itemsToDisplay = _inventoryService.Items.AsEnumerable();
 
                    if (_currentFilter != ItemCategory.None) itemsToDisplay = itemsToDisplay.Where(i => i.Data.Category == _currentFilter);
 
                    foreach (var item in itemsToDisplay)
                    {
                        var slot = Instantiate(_slotPrefab, _gridContent);
                        slot.Initialize(item, (i) => OnItemSelected(i.Data));
                    }
                }
            }
        }

        private void OnItemSelected(ItemDataSO itemData)
        {
            _selectedItem = itemData;
            _currentActionQuantity = 1;

            if (_detailsPanel != null)
            {
                _detailsPanel.SetActive(true);
                _detailsIcon.sprite = itemData.Icon;
                _detailsName.text = itemData.Name;
                _detailsDescription.text = itemData.Description;
                
                // Visibility Logic: Only show Action controls if in Shop Tab
                bool showActions = _isShopTabActive;

                if (_buyButton != null) 
                {
                    _buyButton.gameObject.SetActive(showActions);
                    _buyButton.interactable = showActions;
                }

                if (_increaseQuantityButton != null) _increaseQuantityButton.gameObject.SetActive(showActions);
                if (_decreaseQuantityButton != null) _decreaseQuantityButton.gameObject.SetActive(showActions);
                if (_quantityText != null) _quantityText.gameObject.SetActive(showActions);
                if (_totalCostText != null) _totalCostText.gameObject.SetActive(showActions);

                UpdateDetailsUI();
            }
        }

        private void OnIncreaseQuantity()
        {
            _currentActionQuantity++;
            UpdateDetailsUI();
        }

        private void OnDecreaseQuantity()
        {
            if (_currentActionQuantity > 1) _currentActionQuantity--;
            UpdateDetailsUI();
        }

        private void UpdateDetailsUI()
        {
            if (_selectedItem == null) return;

            if (_quantityText != null) _quantityText.text = _currentActionQuantity.ToString();
            
            int totalCost = _selectedItem.BasePrice * _currentActionQuantity;
            float totalWeight = _selectedItem.Weight * _currentActionQuantity;

            if (_detailsStats != null)
            {
                _detailsStats.text = $"Price: {totalCost} G\nWeight: {totalWeight:F1} kg";
            }
            
            // Update the cost preview text if it exists
            if (_totalCostText != null)
            {
                _totalCostText.text = $"Total: {totalCost} G";
            }
        }

        private void OnBuyClicked()
        {
            if (_selectedItem == null) return;
            _controller.TryBuyItem(_selectedItem, _currentActionQuantity);
        }

        private void UpdateHUD(float current, float max)
        {
            if (_weightText != null)
                _weightText.text = $"{current:F1} / {max:F1} kg";
        }

        private void UpdateGold(int amount)
        {
            if (_goldText != null)
                _goldText.text = $"{amount} G";
        }

        private void ShowPopup(string message)
        {
            if (_popupPanel != null)
            {
                _popupPanel.SetActive(true);
                if (_popupText != null) _popupText.text = message;
            }
            else
            {
                Debug.Log($"[Shop Popup] {message}");
            }
        }
    }
}
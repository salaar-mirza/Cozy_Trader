using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Core.Events;
using Core.Services;
using Modules.Inventory;
using Core.Data;
using System.Collections.Generic;
using System.Linq;
using Modules.Audio;
using Modules.Economy;
using Modules.Player;

namespace Modules.Shop
{
    public class ShopView : MonoBehaviour
    {
        // --- Serialized Fields ---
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
        [SerializeField] private Button _filterScrollsButton;
        [SerializeField] private Button _filterArmorButton;
        [SerializeField] private Button _filterResourcesButton;
        
        [Header("Details Panel")]
        [SerializeField] private GameObject _detailsPanel;
        [SerializeField] private Image _detailsBackground;
        [SerializeField] private Image _detailsIcon;
        [SerializeField] private Button _detailsIconButton;
        [SerializeField] private TextMeshProUGUI _detailsName;
        [SerializeField] private TextMeshProUGUI _detailsDescription;
        [SerializeField] private TextMeshProUGUI _rarityText;
        [SerializeField] private TextMeshProUGUI _detailsStats; // Price & Weight
        
        [Header("Details Panel Visuals")]
        [SerializeField] private Sprite _commonDetailSprite;
        [SerializeField] private Sprite _rareDetailSprite;
        [SerializeField] private Sprite _epicDetailSprite;
        [SerializeField] private Sprite _legendaryDetailSprite;

        [Header("Action Panel")]
        [SerializeField] private Button _buyButton;
        [SerializeField] private GameObject _quantityContainer; // Parent of +, -, and count text
        [SerializeField] private Button _increaseQuantityButton;
        [SerializeField] private Button _decreaseQuantityButton;
        [SerializeField] private TextMeshProUGUI _quantityText;
        [SerializeField] private TextMeshProUGUI _totalCostText;
        // Note: InventoryView has _actionPreviewText, here we use _totalCostText for similar purpose

        [Header("HUD Info")]
        [SerializeField] private TextMeshProUGUI _weightText;
        [SerializeField] private TextMeshProUGUI _goldText;

        // --- Private Fields ---
        private ShopController _controller;
        private InventoryService _inventoryService;
        private EconomyService _economyService;
        private InputService _inputService;
        private AudioService _audioService;
        private ItemDataSO _selectedItem;
        private int _currentActionQuantity = 1;
        private bool _isShopTabActive = true;
        private ItemCategory _currentFilter = ItemCategory.None;
        private bool _isInspecting = false;
        private readonly List<ItemSlotView> _spawnedSlots = new List<ItemSlotView>();

        // --- Unity Lifecycle ---
        private void Awake()
        {
            // Get dependencies in Awake so they are ready before OnEnable/Events fire
            _controller = GameService.Get<ShopController>();
            _inventoryService = GameService.Get<InventoryService>();
            _economyService = GameService.Get<EconomyService>();
            _inputService = GameService.Get<InputService>();
            _audioService = GameService.Get<AudioService>();
        }

        private void Start()
        {
            
            // Setup Buttons
            if (_closeButton != null) _closeButton.onClick.AddListener(() => gameObject.SetActive(false));
            if (_tabShop != null) _tabShop.onClick.AddListener(() => SwitchTab(true));
            if (_tabInventory != null) _tabInventory.onClick.AddListener(() => SwitchTab(false));
            
            // Setup Filters
            if (_filterAllButton != null) _filterAllButton.onClick.AddListener(() => SetFilter(ItemCategory.None));
            if (_filterWeaponsButton != null) _filterWeaponsButton.onClick.AddListener(() => SetFilter(ItemCategory.Weapon));
            if (_filterPotionsButton != null) _filterPotionsButton.onClick.AddListener(() => SetFilter(ItemCategory.Potion));
            if (_filterScrollsButton != null) _filterScrollsButton.onClick.AddListener(() => SetFilter(ItemCategory.Scroll));
            if (_filterArmorButton != null) _filterArmorButton.onClick.AddListener(() => SetFilter(ItemCategory.Armor));
            if (_filterResourcesButton != null) _filterResourcesButton.onClick.AddListener(() => SetFilter(ItemCategory.Resource));
            
            if (_buyButton != null) _buyButton.onClick.AddListener(OnBuyClicked);
            if (_increaseQuantityButton != null) _increaseQuantityButton.onClick.AddListener(OnIncreaseQuantity);
            if (_decreaseQuantityButton != null) _decreaseQuantityButton.onClick.AddListener(OnDecreaseQuantity);
            
            if (_detailsIconButton != null) _detailsIconButton.onClick.AddListener(ToggleInspectMode);

            // Update HUD initially
            if (_inventoryService != null) UpdateHUD(_inventoryService.CurrentWeight, _inventoryService.MaxWeight);
            if (_economyService != null) UpdateGold(_economyService.GetAmount(CurrencyType.Gold));

            SwitchTab(true);
        }

        private void OnEnable()
        {
            EventBus<WeightChangedEvent>.Subscribe(OnWeightChanged);
            EventBus<CurrencyChangedEvent>.Subscribe(OnCurrencyChanged);
            EventBus<OpenShopEvent>.Subscribe(OnShopOpen);
            EventBus<ItemBoughtEvent>.Subscribe(OnItemBought);
            
            // Freeze player movement when the shop is open
            if (_inputService != null) _inputService.SetMovementEnabled(false);
        }

        private void OnDisable()
        {
            EventBus<WeightChangedEvent>.Unsubscribe(OnWeightChanged);
            EventBus<CurrencyChangedEvent>.Unsubscribe(OnCurrencyChanged);
            EventBus<OpenShopEvent>.Unsubscribe(OnShopOpen);
            EventBus<ItemBoughtEvent>.Unsubscribe(OnItemBought);
            
            // Unfreeze player movement when the shop closes
            if (_inputService != null) _inputService.SetMovementEnabled(true);
        }

        // --- UI Event Handlers (Buttons) ---
        private void SwitchTab(bool isShop)
        {
            _isShopTabActive = isShop;
            
            _audioService?.PlaySFX(SoundID.SFX_UI_Click);

            // Visuals
            UpdateTabVisuals(_tabShop, isShop);
            UpdateTabVisuals(_tabInventory, !isShop);

            // Update Filters based on the new tab
            UpdateFilterButtons();

            // Logic
            RedrawGrid();
            
            // Reset inspect mode first, while the panel is still visible
            if (_isInspecting)
            {
                ToggleInspectMode();
            }
            
            // Then hide the panel and clear the selection
            if (_detailsPanel != null) _detailsPanel.SetActive(false);
            _selectedItem = null;
        }
        
        private void SetFilter(ItemCategory category)
        {
            _currentFilter = category;
            _audioService?.PlaySFX(SoundID.SFX_UI_Click);
            RedrawGrid();
        }

        private void OnIncreaseQuantity()
        {
            _currentActionQuantity++;
            _audioService?.PlaySFX(SoundID.SFX_UI_Click);
            UpdateDetailsUI();
        }

        private void OnDecreaseQuantity()
        {
            if (_currentActionQuantity > 1) _currentActionQuantity--;
            _audioService?.PlaySFX(SoundID.SFX_UI_Click);
            UpdateDetailsUI();
        }

        private void OnBuyClicked()
        {
            if (_selectedItem == null) return;
            
            bool success = _controller.TryBuyItem(_selectedItem, _currentActionQuantity);
            if (success)
            {
                _audioService?.PlaySFX(SoundID.SFX_UI_Success);
            }
            else
            {
                _audioService?.PlaySFX(SoundID.SFX_UI_Error);
            }
        }

        private void ToggleInspectMode()
        {
            _isInspecting = !_isInspecting;
            
            _audioService?.PlaySFX(SoundID.SFX_UI_Click);

            // Toggle visibility of details
            if (_detailsDescription != null) _detailsDescription.gameObject.SetActive(!_isInspecting);
            if (_detailsStats != null) _detailsStats.gameObject.SetActive(!_isInspecting);
            
            // Toggle Action Panel elements
            if (_totalCostText != null) _totalCostText.gameObject.SetActive(!_isInspecting);

            // Resize Icon
            float targetSize = _isInspecting ? 500f : 200f;

            if (_detailsIcon != null)
            {
                _detailsIcon.rectTransform.sizeDelta = new Vector2(targetSize, targetSize);
            }

            var layoutElement = _detailsIcon.GetComponentInParent<LayoutElement>();
            if (layoutElement != null)
            {
                layoutElement.minHeight = targetSize;
                layoutElement.preferredHeight = targetSize;
                layoutElement.minWidth = targetSize;
                layoutElement.preferredWidth = targetSize;
                
                LayoutRebuilder.ForceRebuildLayoutImmediate(_detailsPanel.GetComponent<RectTransform>());
            }
            
            UpdateButtonVisibility();
        }

        // --- Core UI Logic ---
        private void RedrawGrid()
        {
            // 1. Hide existing slots instead of destroying them to save GC allocations
            foreach (var slot in _spawnedSlots)
            {
                slot.gameObject.SetActive(false);
            }
            int activeSlotIndex = 0;

            if (_isShopTabActive)
            {
                // Show Shop Stock
                var shop = _controller.GetCurrentShop();
                if (shop != null && shop.itemsForSale != null)
                {
                    var itemsToDisplay = shop.itemsForSale.AsEnumerable();
                     
                    if (_currentFilter != ItemCategory.None) itemsToDisplay = itemsToDisplay.Where(i => i.Category == _currentFilter);
 
                    // Sort by Rarity Descending (Legendary -> Common), then by Category
                    itemsToDisplay = itemsToDisplay.OrderByDescending(i => i.Rarity).ThenBy(i => i.Category);

                    foreach (var itemData in itemsToDisplay)
                    {
                        // Create a temporary InventoryItem wrapper for the slot view
                        // In a real shop, stock might be limited, but here it's infinite.
                        var tempItem = new InventoryItem(itemData, 1); 
                        if (activeSlotIndex < _spawnedSlots.Count)
                        {
                            var slot = _spawnedSlots[activeSlotIndex];
                            slot.gameObject.SetActive(true);
                            slot.Initialize(tempItem, (i) => OnItemSelected(i.Data));
                        }
                        else
                        {
                            var slot = Instantiate(_slotPrefab, _gridContent);
                            slot.Initialize(tempItem, (i) => OnItemSelected(i.Data)); // Pass ItemDataSO on click
                            _spawnedSlots.Add(slot);
                        }
                        activeSlotIndex++;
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
 
                    // Sort by Rarity Descending (Legendary -> Common), then by Category
                    itemsToDisplay = itemsToDisplay.OrderByDescending(i => i.Data.Rarity).ThenBy(i => i.Data.Category);

                    foreach (var item in itemsToDisplay)
                    {
                        if (activeSlotIndex < _spawnedSlots.Count)
                        {
                            var slot = _spawnedSlots[activeSlotIndex];
                            slot.gameObject.SetActive(true);
                            slot.Initialize(item, (i) => OnItemSelected(i.Data));
                        }
                        else
                        {
                            var slot = Instantiate(_slotPrefab, _gridContent);
                            slot.Initialize(item, (i) => OnItemSelected(i.Data)); // Pass ItemDataSO on click
                            _spawnedSlots.Add(slot);
                        }
                        activeSlotIndex++;
                    }
                }
            }
        }

        private void OnItemSelected(ItemDataSO itemData)
        {
            bool isSameItem = _selectedItem == itemData;
            _selectedItem = itemData;
            _currentActionQuantity = 1;
            
            if(!isSameItem) _audioService?.PlaySFX(SoundID.SFX_UI_Click);

            // Update visual selection for all slots
            foreach (var slot in _spawnedSlots)
            {
                if (slot != null && slot.CurrentItem != null)
                {
                    slot.SetSelected(slot.CurrentItem.Data == itemData);
                }
            }

            if (_detailsPanel != null)
            {
                _detailsPanel.SetActive(true);
                _detailsIcon.sprite = itemData.Icon;
                _detailsName.text = itemData.Name;
                _detailsDescription.text = itemData.Description;
                if (_rarityText != null) _rarityText.text = itemData.Rarity.ToString();
                
                if (_detailsBackground != null)
                {
                    _detailsBackground.sprite = GetRarityDetailSprite(itemData.Rarity);
                }

                UpdateButtonVisibility();
                UpdateDetailsUI();
            }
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
                if (_isShopTabActive)
                {
                    _totalCostText.text = $"Buy {_currentActionQuantity}x {_selectedItem.Name} (-{totalCost} G)";
                }
                else
                {
                    // In Inventory Tab: Show owned amount info instead of buy cost
                    // We need to find out how many we own to show the total weight
                    int ownedCount = 0;
                    if (_inventoryService != null)
                    {
                        // Find the item in the inventory list
                        var inventoryItem = _inventoryService.Items.FirstOrDefault(i => i.Data == _selectedItem);
                        if (inventoryItem != null) ownedCount = inventoryItem.Quantity;
                    }

                    float totalOwnedWeight = _selectedItem.Weight * ownedCount;
                    _totalCostText.text = $"Owned: {ownedCount}x (Weight: {totalOwnedWeight:F1} kg)";
                }
            }
        }

        private void UpdateButtonVisibility()
        {
            if (_selectedItem == null) return;

            // If inspecting, hide action buttons
            if (_isInspecting)
            {
                if (_buyButton != null) _buyButton.gameObject.SetActive(false);
                if (_quantityContainer != null) _quantityContainer.SetActive(false);
                return;
            }

            // Otherwise, show based on Tab (Shop vs Inventory)
            if (_isShopTabActive)
            {
                if (_buyButton != null) 
                {
                    _buyButton.gameObject.SetActive(true);
                    _buyButton.interactable = true;
                }
                if (_quantityContainer != null) _quantityContainer.SetActive(true);
            }
            else
            {
                if (_buyButton != null) _buyButton.gameObject.SetActive(false);
                if (_quantityContainer != null) _quantityContainer.SetActive(false);
            }
        }

        private void UpdateTabVisuals(Button tabButton, bool isActive)
        {
            if (tabButton != null)
            {
                tabButton.transform.localScale = isActive ? new Vector3(1.1f, 1.1f, 1f) : Vector3.one;
                var img = tabButton.GetComponent<Image>();
                if (img != null) img.color = isActive ? Color.white : Color.gray;
            }
        }

        private void UpdateFilterButtons()
        {
            bool showAll = !_isShopTabActive;

            bool HasCategory(ItemCategory cat)
            {
                if (showAll) return true;
                var shop = _controller.GetCurrentShop();
                return shop != null && shop.itemsForSale.Any(i => i.Category == cat);
            }

            if (_filterAllButton != null) _filterAllButton.gameObject.SetActive(true);
            if (_filterWeaponsButton != null) _filterWeaponsButton.gameObject.SetActive(HasCategory(ItemCategory.Weapon));
            if (_filterPotionsButton != null) _filterPotionsButton.gameObject.SetActive(HasCategory(ItemCategory.Potion));
            if (_filterScrollsButton != null) _filterScrollsButton.gameObject.SetActive(HasCategory(ItemCategory.Scroll));
            if (_filterArmorButton != null) _filterArmorButton.gameObject.SetActive(HasCategory(ItemCategory.Armor));
            if (_filterResourcesButton != null) _filterResourcesButton.gameObject.SetActive(HasCategory(ItemCategory.Resource));
        }

        // --- Helper Methods ---
        private void UpdateHUD(float current, float max)
        {
            if (_weightText != null) _weightText.text = $"{current:F1} / {max:F1} kg";
        }

        private void UpdateGold(int amount)
        {
            if (_goldText != null) _goldText.text = $"{amount} G";
        }

        private Sprite GetRarityDetailSprite(ItemRarity rarity)
        {
            switch (rarity)
            {
                case ItemRarity.Common: return _commonDetailSprite;
                case ItemRarity.Rare: return _rareDetailSprite;
                case ItemRarity.Epic: return _epicDetailSprite;
                case ItemRarity.Legendary: return _legendaryDetailSprite;
                default: return _commonDetailSprite;
            }
        }

        // --- Event Handlers (EventBus) ---
        private void OnWeightChanged(WeightChangedEvent evt) => UpdateHUD(evt.CurrentWeight, evt.MaxWeight);

        private void OnCurrencyChanged(CurrencyChangedEvent evt)
        {
            if (evt.Type == CurrencyType.Gold) UpdateGold(evt.NewAmount);
        }

        private void OnShopOpen(OpenShopEvent evt)
        {
            _controller.LoadShop(evt.ShopID);
            SwitchTab(true); 
            RedrawGrid();
            _audioService?.PlaySFX(SoundID.SFX_UI_Click);
        }
        
        private void OnItemBought(ItemBoughtEvent evt)
        {
            RedrawGrid();
        }
    }
}
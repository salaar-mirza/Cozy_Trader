using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Core.Events;
using Core.Services;
using System.Collections.Generic;
using Modules.Economy;
using Core.Data;
using System.Linq;
using Modules.Player;

namespace Modules.Inventory
{
    public class InventoryView : MonoBehaviour
    {
        [Header("Grid Configuration")]
        [SerializeField] private Transform _gridContent;
        [SerializeField] private ItemSlotView _slotPrefab;
        [SerializeField] private Button _closeButton;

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
        [SerializeField] private TextMeshProUGUI _detailsStats;
        [SerializeField] private TextMeshProUGUI _detailsRarityText;
        
        [Header("Details Panel Visuals")]
        [SerializeField] private Sprite _commonDetailSprite;
        [SerializeField] private Sprite _rareDetailSprite;
        [SerializeField] private Sprite _epicDetailSprite;
        [SerializeField] private Sprite _legendaryDetailSprite;

        [Header("Action Panel")]
        [SerializeField] private Button _dropButton;
        [SerializeField] private Button _sellButton;
        [SerializeField] private Button _increaseQuantityButton;
        [SerializeField] private Button _decreaseQuantityButton;
        [SerializeField] private TextMeshProUGUI _quantityText;
        [SerializeField] private TextMeshProUGUI _actionPreviewText; // "Dropping 5kg"

        [Header("HUD Info")]
        [SerializeField] private TextMeshProUGUI _weightText;
        [SerializeField] private TextMeshProUGUI _goldText;

        [Header("Debug / Testing")]
        [SerializeField] private bool _isAtShippingBin;

        private InventoryService _inventoryService;
        private EconomyService _economyService;
        private InputService _inputService;
        private AudioService _audioService;
        private InventoryItem _selectedItem;
        private int _currentActionQuantity;
        private bool _isInspecting = false;

        // State tracking for filters
        private ItemCategory _currentFilterCategory = ItemCategory.None;
        private bool _currentSortByRarity = true;
        private readonly List<ItemSlotView> _spawnedSlots = new List<ItemSlotView>();

        private void Awake()
        {
            // Get services in Awake. Since this script might be on a disabled GameObject,
            // Awake will run right before OnEnable the first time it is activated.
            _inventoryService = GameService.Get<Modules.Inventory.InventoryService>();
            _economyService = GameService.Get<Modules.Economy.EconomyService>();
            _inputService = GameService.Get<InputService>();
            _audioService = GameService.Get<AudioService>();
        }

        private void OnDestroy()
        {
            // Event subscriptions are now handled in OnEnable/OnDisable to avoid dangling references
            // when the object is destroyed.
        }

        private void Start()
        {

            // Setup Buttons
            if (_closeButton != null) _closeButton.onClick.AddListener(() => gameObject.SetActive(false));
            if (_dropButton != null) _dropButton.onClick.AddListener(OnDropClicked);
            if (_sellButton != null) _sellButton.onClick.AddListener(OnSellClicked);
            if (_increaseQuantityButton != null) _increaseQuantityButton.onClick.AddListener(OnIncreaseQuantity);
            if (_decreaseQuantityButton != null) _decreaseQuantityButton.onClick.AddListener(OnDecreaseQuantity);
            
            // Setup Filters
            // "All" sorts by Rarity Descending (Legendary -> Common)
            if (_filterAllButton != null) _filterAllButton.onClick.AddListener(() => SetFilter(ItemCategory.None, true));
            
            if (_filterWeaponsButton != null) _filterWeaponsButton.onClick.AddListener(() => SetFilter(ItemCategory.Weapon));
            if (_filterPotionsButton != null) _filterPotionsButton.onClick.AddListener(() => SetFilter(ItemCategory.Potion));
            if (_filterScrollsButton != null) _filterScrollsButton.onClick.AddListener(() => SetFilter(ItemCategory.Scroll));
            if (_filterArmorButton != null) _filterArmorButton.onClick.AddListener(() => SetFilter(ItemCategory.Armor));
            if (_filterResourcesButton != null) _filterResourcesButton.onClick.AddListener(() => SetFilter(ItemCategory.Resource));
            // Setup Inspect Mode
            if (_detailsIconButton != null) _detailsIconButton.onClick.AddListener(ToggleInspectMode);

            // Initial Render
            RedrawGrid();
            
            UpdateHUD(_inventoryService.CurrentWeight, _inventoryService.MaxWeight);
            UpdateGold(_economyService.GetAmount(CurrencyType.Gold));

            // Hide details initially
            if (_detailsPanel != null) _detailsPanel.SetActive(false);
        }

        private void OnEnable()
        {
           // if (_inventoryService == null) return; // Don't subscribe if not initialized
            EventBus<InventoryUpdatedEvent>.Subscribe(OnInventoryUpdated);
            EventBus<WeightChangedEvent>.Subscribe(OnWeightChanged);
            EventBus<CurrencyChangedEvent>.Subscribe(OnCurrencyChanged);
            EventBus<OpenShippingBinEvent>.Subscribe(OnShippingBinOpened);
            
            // Reset to "All" view when opening
            RedrawGrid();
            // If no item is selected (e.g., on first open), clear the details panel to its default state.
            if (_selectedItem == null)
            {
                ClearDetailsPanel();
            }
            
            // Freeze Input via Service
            if (_inputService != null) 
                _inputService.SetMovementEnabled(false);
            
            // Refresh on Open (Fix for Stale Data)
            if (_inventoryService != null) UpdateHUD(_inventoryService.CurrentWeight, _inventoryService.MaxWeight);
            if (_economyService != null) UpdateGold(_economyService.GetAmount(CurrencyType.Gold));
            _audioService?.PlaySFX(SoundID.SFX_UI_Click);
        }

        private void OnDisable()
        {
            if (_inventoryService == null) return; // No need to unsubscribe if we never subscribed
            EventBus<InventoryUpdatedEvent>.Unsubscribe(OnInventoryUpdated);
            EventBus<WeightChangedEvent>.Unsubscribe(OnWeightChanged);
            EventBus<CurrencyChangedEvent>.Unsubscribe(OnCurrencyChanged);
            EventBus<OpenShippingBinEvent>.Unsubscribe(OnShippingBinOpened);
            
            // Reset Bin State on close
            _isAtShippingBin = false;

            // Unfreeze Input via Service
            if (_inputService != null) 
                _inputService.SetMovementEnabled(true);
        }

        // --- Event Handlers ---

        // When inventory updates, refresh the current view (defaulting to All for safety, or we could track state)
        private void OnInventoryUpdated(InventoryUpdatedEvent evt)
        {
            if(_inventoryService != null)  RedrawGrid();
        }

        private void OnShippingBinOpened(OpenShippingBinEvent evt)
        {
            _isAtShippingBin = true;
            // Refresh grid to update button visibility (Show Sell, Hide Drop)
            RedrawGrid(); 
        }
       

        private void OnWeightChanged(WeightChangedEvent evt) => UpdateHUD(evt.CurrentWeight, evt.MaxWeight);

        private void OnCurrencyChanged(CurrencyChangedEvent evt)
        {
            if (evt.Type == CurrencyType.Gold) UpdateGold(evt.NewAmount);
        }

        // --- UI Logic ---

        private void SetFilter(ItemCategory category, bool sortByRarity = false)
        {
            _currentFilterCategory = category;
            _currentSortByRarity = sortByRarity;
            _audioService?.PlaySFX(SoundID.SFX_UI_Click);
            RedrawGrid();
        }

        private void RedrawGrid()
        {
            // Safety check: If services aren't loaded yet, don't try to draw.
            if (_inventoryService == null) return;

            // Store a reference to what was selected before we rebuild the UI
            ItemDataSO previouslySelectedItemData = _selectedItem?.Data;
         

            // 1. Clear existing slots
            _spawnedSlots.Clear();
            foreach (Transform child in _gridContent)
            {
                Destroy(child.gameObject);
            }

            // 2. Filter and Sort Data
            var itemsToDisplay = _inventoryService.Items.AsEnumerable();

            // Filter
            if (_currentFilterCategory != ItemCategory.None)
            {
                itemsToDisplay = itemsToDisplay.Where(i => i.Data.Category == _currentFilterCategory);
            }

            // Sort
            if (_currentSortByRarity)
            {
                // Order: Legendary (High Enum) -> Common (Low Enum)
                // Then by Category to keep similar items together
                itemsToDisplay = itemsToDisplay
                    .OrderByDescending(i => i.Data.Rarity)
                    .ThenBy(i => i.Data.Category);
            }

            // 3. Spawn new slots
            foreach (var item in itemsToDisplay)
            {
                var slot = Instantiate(_slotPrefab, _gridContent);
                slot.Initialize(item, OnItemSelected);
                _spawnedSlots.Add(slot);
            }

            // 4. After redrawing, try to re-select the item that was previously selected.
            // This handles cases where a stack's quantity changes but the item still exists.
            var itemToReselect = _inventoryService.Items.FirstOrDefault(i => i.Data == previouslySelectedItemData);
            if (itemToReselect != null)
            {
                OnItemSelected(itemToReselect);
            }
            else
            {
                // If the item is truly gone, clear the details panel.
                ClearDetailsPanel();
            }
        }

        private void OnItemSelected(InventoryItem item)
        {
            // Check if we are refreshing the currently selected item
            bool isSameItem = _selectedItem == item;
            _selectedItem = item;

            if (!isSameItem)
            {
                _audioService?.PlaySFX(SoundID.SFX_UI_Click);
            }
            
            // Update visual selection for all slots
            foreach (var slot in _spawnedSlots)
            {
                // Ensure we are comparing the same item reference
                if (slot != null) 
                {
                    slot.SetSelected(slot.CurrentItem == item);
                }
            }

            if (_detailsPanel != null)
            {
                UpdateButtonVisibility();
                  
                if (_detailsBackground != null)
                {
                    // Set the background sprite based on the item's rarity
                    _detailsBackground.sprite = GetRarityDetailSprite(item.Data.Rarity);
                }

                _detailsPanel.SetActive(true);
                _detailsIcon.sprite = item.Data.Icon;
                _detailsName.text = item.Data.Name;
                _detailsDescription.text = item.Data.Description;
                _detailsRarityText.text = item.Data.Rarity.ToString();
                
                // In our inventory, we care about the SELL value.
                _detailsStats.text = $"Weight: {item.Data.Weight}kg\nSell Value: {item.Data.SellPrice}g";
            }

            // Quantity Logic
            if (isSameItem)
            {
                // If we are refreshing the same item, keep the quantity but clamp it to the new max.
                // This prevents the number from resetting to 1 annoyingly, or "disappearing" if clamped to 1.
                _currentActionQuantity = Mathf.Clamp(_currentActionQuantity, 1, item.Quantity);
            }
            else
            {
                // New item selected, reset to 1
                _currentActionQuantity = 1;
            }
            
            UpdateActionPanel();
        }

        private void OnDropClicked()
        {
            if (_selectedItem == null) return;

            // Just perform the action. The OnInventoryUpdated event will trigger RedrawGrid,
            // which will then handle clearing the details panel if the item is gone.
            _inventoryService.TryRemoveItem(_selectedItem.Data, _currentActionQuantity);
            _audioService?.PlaySFX(SoundID.SFX_UI_Success);
        }

        private void OnSellClicked()
        {
            if (_selectedItem == null) return;

            // 1. Calculate Value
            int totalValue = _selectedItem.Data.SellPrice * _currentActionQuantity;

            // 2. Add Gold
            _economyService.AddCurrency(CurrencyType.Gold, totalValue);

            // 3. Remove Item
            _inventoryService.TryRemoveItem(_selectedItem.Data, _currentActionQuantity);
            _audioService?.PlaySFX(SoundID.SFX_UI_Success);
        }
        
        private void ToggleInspectMode()
        {
            _isInspecting = !_isInspecting;
 
            // Toggle visibility of details
            if (_detailsDescription != null) _detailsDescription.gameObject.SetActive(!_isInspecting);
            if (_detailsStats != null) _detailsStats.gameObject.SetActive(!_isInspecting);
             
            // Toggle Action Panel elements
            if (_quantityText != null) _quantityText.transform.parent.gameObject.SetActive(!_isInspecting); // Assuming parent is Container_Quantity
            if (_actionPreviewText != null) _actionPreviewText.gameObject.SetActive(!_isInspecting);

            // Resize Icon (This depends on your layout, usually LayoutElement minHeight)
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
                
                // Force layout rebuild to apply changes immediately
                LayoutRebuilder.ForceRebuildLayoutImmediate(_detailsPanel.GetComponent<RectTransform>());
            }
            _audioService?.PlaySFX(SoundID.SFX_UI_Click);
            UpdateButtonVisibility();
        }
        
    
 
    private void UpdateButtonVisibility()
    {
        if (_selectedItem == null) return;
 
        // If inspecting, hide all action buttons
        if (_isInspecting)
        {
            if (_dropButton != null) _dropButton.gameObject.SetActive(false);
            if (_sellButton != null) _sellButton.gameObject.SetActive(false);
            return;
        }
 
        // Otherwise, show based on context (Bin vs Inventory)
        if (_isAtShippingBin)
        {
            if (_dropButton != null) _dropButton.gameObject.SetActive(false);
            bool isResource = _selectedItem.Data.Category == ItemCategory.Resource;
            if (_sellButton != null) 
            {
                _sellButton.gameObject.SetActive(isResource);
                _sellButton.interactable = true;
            }
        }
        else
        {
            if (_sellButton != null) _sellButton.gameObject.SetActive(false);
            if (_dropButton != null) 
            {
                _dropButton.gameObject.SetActive(true);
                _dropButton.interactable = true;
            }
        }
    }
        

        private void OnIncreaseQuantity()
        {
            if (_selectedItem == null) return;
            if (_currentActionQuantity < _selectedItem.Quantity)
            {
                _currentActionQuantity++;
                _audioService.PlaySFX(SoundID.SFX_UI_Click);
                UpdateActionPanel();
            }
        }

        private void OnDecreaseQuantity()
        {
            if (_selectedItem == null) return;
            if (_currentActionQuantity > 1)
            {
                _currentActionQuantity--;
                _audioService.PlaySFX(SoundID.SFX_UI_Click);
                UpdateActionPanel();
            }
        }

        private void UpdateActionPanel()
        {
            if (_selectedItem == null) return;

            // 1. Update the Number Text
            if (_quantityText != null) _quantityText.text = _currentActionQuantity.ToString();

            // 2. Button Validation (Disable if limit reached)
            if (_increaseQuantityButton != null) _increaseQuantityButton.interactable = _currentActionQuantity < _selectedItem.Quantity;
            if (_decreaseQuantityButton != null) _decreaseQuantityButton.interactable = _currentActionQuantity > 1;

            // 3. Live Preview of the action's consequence
            if (_actionPreviewText != null)
            {
                float totalWeight = _selectedItem.Data.Weight * _currentActionQuantity;

                if (_isAtShippingBin && _selectedItem.Data.Category == ItemCategory.Resource)
                {
                    int totalValue = _selectedItem.Data.SellPrice * _currentActionQuantity;
                    _actionPreviewText.text = $"Sell {_currentActionQuantity}x {_selectedItem.Data.Name} (+{totalValue} G) (-{totalWeight:F1}kg)";
                }
                else
                {
                    _actionPreviewText.text = $"Drop {_currentActionQuantity}x {_selectedItem.Data.Name} (-{totalWeight:F1}kg)";
                }
            }
        }

        private void ClearDetailsPanel()
        {
            _selectedItem = null;
            
            if (_isInspecting)
            {
                ToggleInspectMode();
            }
            
            if (_detailsPanel == null) return;

            // We keep the panel visible but clear its content to a default state.
            _detailsIcon.sprite = null;
            _detailsName.text = "Select an Item";
            if (_detailsBackground != null)
            {
                // Revert to the default/common background when no item is selected
                _detailsBackground.sprite = _commonDetailSprite;
            }
            _detailsDescription.text = "";
            _detailsRarityText.text = "";
            _detailsStats.text = "";

            if (_dropButton != null) _dropButton.interactable = false;
            if (_sellButton != null) _sellButton.gameObject.SetActive(false);
            if (_increaseQuantityButton != null) _increaseQuantityButton.interactable = false;
            if (_decreaseQuantityButton != null) _decreaseQuantityButton.interactable = false;
            if (_quantityText != null) _quantityText.text = "";
            if (_actionPreviewText != null) _actionPreviewText.text = "";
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
    }
}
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
        // --- Serialized Fields ---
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
        [SerializeField] private TextMeshProUGUI _actionPreviewText;

        [Header("HUD Info")]
        [SerializeField] private TextMeshProUGUI _weightText;
        [SerializeField] private TextMeshProUGUI _goldText;

        [Header("Debug / Testing")]
        [SerializeField] private bool _isAtShippingBin;

        // --- Private Fields ---
        private InventoryService _inventoryService;
        private EconomyService _economyService;
        private InputService _inputService;
        private AudioService _audioService;
        private InventoryItem _selectedItem;
        private int _currentActionQuantity;
        private bool _isInspecting = false;

        private ItemCategory _currentFilterCategory = ItemCategory.None;
        private bool _currentSortByRarity = true;
        private readonly List<ItemSlotView> _spawnedSlots = new List<ItemSlotView>();

        // --- Unity Lifecycle ---
        private void Awake()
        {
            _inventoryService = GameService.Get<Modules.Inventory.InventoryService>();
            _economyService = GameService.Get<Modules.Economy.EconomyService>();
            _inputService = GameService.Get<InputService>();
            _audioService = GameService.Get<AudioService>();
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
            if (_filterAllButton != null) _filterAllButton.onClick.AddListener(() => SetFilter(ItemCategory.None, true));
            if (_filterWeaponsButton != null) _filterWeaponsButton.onClick.AddListener(() => SetFilter(ItemCategory.Weapon));
            if (_filterPotionsButton != null) _filterPotionsButton.onClick.AddListener(() => SetFilter(ItemCategory.Potion));
            if (_filterScrollsButton != null) _filterScrollsButton.onClick.AddListener(() => SetFilter(ItemCategory.Scroll));
            if (_filterArmorButton != null) _filterArmorButton.onClick.AddListener(() => SetFilter(ItemCategory.Armor));
            if (_filterResourcesButton != null) _filterResourcesButton.onClick.AddListener(() => SetFilter(ItemCategory.Resource));
            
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
            EventBus<InventoryUpdatedEvent>.Subscribe(OnInventoryUpdated);
            EventBus<WeightChangedEvent>.Subscribe(OnWeightChanged);
            EventBus<CurrencyChangedEvent>.Subscribe(OnCurrencyChanged);
            EventBus<OpenShippingBinEvent>.Subscribe(OnShippingBinOpened);
            
            RedrawGrid();
            
            if (_selectedItem == null)
            {
                ClearDetailsPanel();
            }
            
            if (_inputService != null) 
                _inputService.SetMovementEnabled(false);
            
            if (_inventoryService != null) UpdateHUD(_inventoryService.CurrentWeight, _inventoryService.MaxWeight);
            if (_economyService != null) UpdateGold(_economyService.GetAmount(CurrencyType.Gold));
            _audioService?.PlaySFX(SoundID.SFX_UI_Click);
        }

        private void OnDisable()
        {
            if (_inventoryService == null) return;
            EventBus<InventoryUpdatedEvent>.Unsubscribe(OnInventoryUpdated);
            EventBus<WeightChangedEvent>.Unsubscribe(OnWeightChanged);
            EventBus<CurrencyChangedEvent>.Unsubscribe(OnCurrencyChanged);
            EventBus<OpenShippingBinEvent>.Unsubscribe(OnShippingBinOpened);
            
            _isAtShippingBin = false;

            if (_inputService != null) 
                _inputService.SetMovementEnabled(true);
        }

        private void OnDestroy()
        {
            // Subscriptions handled cleanly in OnEnable/OnDisable
        }

        // --- UI Event Handlers (Buttons) ---
        private void SetFilter(ItemCategory category, bool sortByRarity = false)
        {
            _currentFilterCategory = category;
            _currentSortByRarity = sortByRarity;
            _audioService?.PlaySFX(SoundID.SFX_UI_Click);
            RedrawGrid();
        }

        private void OnDropClicked()
        {
            if (_selectedItem == null) return;
            _inventoryService.TryRemoveItem(_selectedItem.Data, _currentActionQuantity);
            _audioService?.PlaySFX(SoundID.SFX_UI_Success);
        }

        private void OnSellClicked()
        {
            if (_selectedItem == null) return;
            int totalValue = _selectedItem.Data.SellPrice * _currentActionQuantity;
            _economyService.AddCurrency(CurrencyType.Gold, totalValue);
            _inventoryService.TryRemoveItem(_selectedItem.Data, _currentActionQuantity);
            _audioService?.PlaySFX(SoundID.SFX_UI_Success);
        }

        private void OnIncreaseQuantity()
        {
            if (_selectedItem == null) return;
            if (_currentActionQuantity < _selectedItem.Quantity)
            {
                _currentActionQuantity++;
                _audioService?.PlaySFX(SoundID.SFX_UI_Click);
                UpdateActionPanel();
            }
        }

        private void OnDecreaseQuantity()
        {
            if (_selectedItem == null) return;
            if (_currentActionQuantity > 1)
            {
                _currentActionQuantity--;
                _audioService?.PlaySFX(SoundID.SFX_UI_Click);
                UpdateActionPanel();
            }
        }

        private void ToggleInspectMode()
        {
            _isInspecting = !_isInspecting;
 
            // Toggle visibility of details
            if (_detailsDescription != null) _detailsDescription.gameObject.SetActive(!_isInspecting);
            if (_detailsStats != null) _detailsStats.gameObject.SetActive(!_isInspecting);
             
            if (_quantityText != null) _quantityText.transform.parent.gameObject.SetActive(!_isInspecting); 
            if (_actionPreviewText != null) _actionPreviewText.gameObject.SetActive(!_isInspecting);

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
            _audioService?.PlaySFX(SoundID.SFX_UI_Click);
            UpdateButtonVisibility();
        }
        
        // --- Core UI Logic ---
        private void RedrawGrid()
        {
            if (_inventoryService == null) return;

            ItemDataSO previouslySelectedItemData = _selectedItem?.Data;

            foreach (var slot in _spawnedSlots)
            {
                slot.gameObject.SetActive(false);
            }
            
            int activeSlotIndex = 0;
            var itemsToDisplay = _inventoryService.Items.AsEnumerable();

            if (_currentFilterCategory != ItemCategory.None)
            {
                itemsToDisplay = itemsToDisplay.Where(i => i.Data.Category == _currentFilterCategory);
            }

            if (_currentSortByRarity)
            {
                itemsToDisplay = itemsToDisplay
                    .OrderByDescending(i => i.Data.Rarity)
                    .ThenBy(i => i.Data.Category);
            }

            foreach (var item in itemsToDisplay)
            {
                if (activeSlotIndex < _spawnedSlots.Count)
                {
                    var slot = _spawnedSlots[activeSlotIndex];
                    slot.gameObject.SetActive(true);
                    slot.Initialize(item, OnItemSelected);
                }
                else
                {
                    var slot = Instantiate(_slotPrefab, _gridContent);
                    slot.Initialize(item, OnItemSelected);
                    _spawnedSlots.Add(slot);
                }
                activeSlotIndex++;
            }

            var itemToReselect = _inventoryService.Items.FirstOrDefault(i => i.Data == previouslySelectedItemData);
            if (itemToReselect != null)
            {
                OnItemSelected(itemToReselect);
            }
            else
            {
                ClearDetailsPanel();
            }
        }

        private void OnItemSelected(InventoryItem item)
        {
            bool isSameItem = _selectedItem == item;
            _selectedItem = item;

            if (!isSameItem)
            {
                _audioService?.PlaySFX(SoundID.SFX_UI_Click);
            }
            
            foreach (var slot in _spawnedSlots)
            {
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
                    _detailsBackground.sprite = GetRarityDetailSprite(item.Data.Rarity);
                }

                _detailsPanel.SetActive(true);
                _detailsIcon.sprite = item.Data.Icon;
                _detailsName.text = item.Data.Name;
                _detailsDescription.text = item.Data.Description;
                _detailsRarityText.text = item.Data.Rarity.ToString();
                _detailsStats.text = $"Weight: {item.Data.Weight}kg\nSell Value: {item.Data.SellPrice}g";
            }

            if (isSameItem)
            {
                _currentActionQuantity = Mathf.Clamp(_currentActionQuantity, 1, item.Quantity);
            }
            else
            {
                _currentActionQuantity = 1;
            }
            
            UpdateActionPanel();
        }

    private void UpdateButtonVisibility()
    {
        if (_selectedItem == null) return;
 
        if (_isInspecting)
        {
            if (_dropButton != null) _dropButton.gameObject.SetActive(false);
            if (_sellButton != null) _sellButton.gameObject.SetActive(false);
            return;
        }
 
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

        private void UpdateActionPanel()
        {
            if (_selectedItem == null) return;

            if (_quantityText != null) _quantityText.text = _currentActionQuantity.ToString();

            if (_increaseQuantityButton != null) _increaseQuantityButton.interactable = _currentActionQuantity < _selectedItem.Quantity;
            if (_decreaseQuantityButton != null) _decreaseQuantityButton.interactable = _currentActionQuantity > 1;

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

            _detailsIcon.sprite = null;
            _detailsName.text = "Select an Item";
            if (_detailsBackground != null)
            {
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

        // --- Helpers ---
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

        // --- Event Handlers (EventBus) ---
        private void OnInventoryUpdated(InventoryUpdatedEvent evt)
        {
            if(_inventoryService != null) RedrawGrid();
        }

        private void OnShippingBinOpened(OpenShippingBinEvent evt)
        {
            _isAtShippingBin = true;
            RedrawGrid(); 
        }
       
        private void OnWeightChanged(WeightChangedEvent evt) => UpdateHUD(evt.CurrentWeight, evt.MaxWeight);

        private void OnCurrencyChanged(CurrencyChangedEvent evt)
        {
            if (evt.Type == CurrencyType.Gold) UpdateGold(evt.NewAmount);
        }
    }
}
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using Core.Data;

namespace Modules.Inventory
{
    public class ItemSlotView : MonoBehaviour
    {
        [Header("Core Components")]
        [SerializeField] private Button _button;
        [SerializeField] private Image _iconImage;
        [SerializeField] private Image _backgroundImage;   // The "Table Cloth" layer
        [SerializeField] private Image _frameImage;        // The "Plate" layer
        [SerializeField] private GameObject _selectionOutline; // Optional visual

        [Header("Quantity Display")]
        [SerializeField] private GameObject _quantityRoot; // Parent to toggle visibility
        [SerializeField] private Image _quantityBG;        // Background to color
        [SerializeField] private TextMeshProUGUI _quantityText;

        [Header("Name Display")]
        [SerializeField] private GameObject _nameRoot;     // Parent to toggle visibility
        [SerializeField] private Image _nameBG;            // Background to color
        [SerializeField] private TextMeshProUGUI _nameText;

        [Header("Rarity Visuals")]
        [SerializeField] private Sprite _commonSprite;
        [SerializeField] private Sprite _rareSprite;
        [SerializeField] private Sprite _epicSprite;
        [SerializeField] private Sprite _legendarySprite;

        public InventoryItem CurrentItem { get; private set; }
        private Action<InventoryItem> _onClicked;

        public void Initialize(InventoryItem item, Action<InventoryItem> onClicked)
        {
            CurrentItem = item;
            _onClicked = onClicked;

            // 1. Setup Icon
            _iconImage.sprite = item.Data.Icon;
            
            // 2. Setup Name (Optional)
            if (_nameText != null) _nameText.text = item.Data.Name;
            if (_nameRoot != null) _nameRoot.SetActive(true);

            // 3. Setup Quantity
            bool hasQuantity = item.Quantity > 1;
            if (_quantityRoot != null) _quantityRoot.SetActive(hasQuantity);
            if (_quantityText != null) _quantityText.text = item.Quantity.ToString();

            // 4. Apply Rarity Background (The Table Cloth)
            if (_backgroundImage != null)
            {
                _backgroundImage.sprite = GetRaritySprite(item.Data.Rarity);
            }
            
            // 5. Button Logic
            _button.onClick.RemoveAllListeners();
            _button.onClick.AddListener(() => _onClicked?.Invoke(CurrentItem));
            
            // Reset selection visual
            SetSelected(false);
        }

        public void SetSelected(bool isSelected)
        {
            if (_selectionOutline != null) _selectionOutline.SetActive(isSelected);
        }

        private Sprite GetRaritySprite(ItemRarity rarity)
        {
            switch (rarity)
            {
                case ItemRarity.Common: return _commonSprite;
                case ItemRarity.Rare: return _rareSprite;
                case ItemRarity.Epic: return _epicSprite;
                case ItemRarity.Legendary: return _legendarySprite;
                default: return _commonSprite;
            }
        }
    }
}
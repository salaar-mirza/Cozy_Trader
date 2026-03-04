using UnityEngine;
using Core.Data;

namespace Modules.Inventory
{
    [CreateAssetMenu(fileName = "NewItem", menuName = "RPG/Inventory/Item Data")]
    public class ItemDataSO : ScriptableObject
    {
        [Header("General Info")]
        public string ID;
        public string Name;
        [TextArea] public string Description;
        public Sprite Icon;

        [Header("Type & Rarity")]
        public ItemCategory Category;
        public ItemRarity Rarity;

        [Header("Economy & Physics")]
        [Tooltip("Weight in kg")]
        public float Weight;
        public int BasePrice;
        public CurrencyType PriceCurrency = CurrencyType.Gold;
        
        [Tooltip("The sell price will be the BasePrice multiplied by this value.")]
        [Range(0f, 1f)] public float SellPriceModifier = 0.25f;
        public int SellPrice => Mathf.Max(1, Mathf.FloorToInt(BasePrice * SellPriceModifier));

        [Header("Stacking Logic")]
        public bool IsStackable;
        [Tooltip("Max quantity in a single slot. Ignored if IsStackable is false.")]
        public int MaxStackSize = 1;

        // Helper to validate data in Inspector
        private void OnValidate()
        {
            if (ID == "") ID = System.Guid.NewGuid().ToString();
            if (!IsStackable) MaxStackSize = 1;
            if (Weight < 0) Weight = 0;
            if (BasePrice < 0) BasePrice = 0;
        }
    }
}
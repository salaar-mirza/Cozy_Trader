using System.Collections.Generic;
using Core.Data;
using Modules.Inventory;
using UnityEngine;

namespace Modules.Shop
{
    public enum ShopCategory
    {
        GeneralStore,
        Blacksmith,
        Alchemist
    }

    [CreateAssetMenu(fileName = "NewShopConfig", menuName = "RPG/Shop/Shop Config")]
    public class ShopConfigSO : ScriptableObject
    {
        [Header("Shop Configuration")]
        public string shopName;
        public ShopID ShopId;
        public ShopCategory shopCategory;

        [Header("Stock")]
        public List<ItemDataSO> itemsForSale;

        /// <summary>
        /// This runs in the editor whenever you change a value in the Inspector.
        /// It acts as a safety guard to ensure data consistency.
        /// </summary>
        private void OnValidate()
        {
            if (itemsForSale == null) return;

            // Iterate backwards to safely remove items while looping
            for (int i = itemsForSale.Count - 1; i >= 0; i--)
            {
                var item = itemsForSale[i];
                if (item == null) continue;

                bool isValid = true;
                switch (shopCategory)
                {
                    case ShopCategory.Blacksmith:
                        isValid = (item.Category == ItemCategory.Weapon || item.Category == ItemCategory.Armor);
                        break;
                    case ShopCategory.Alchemist:
                        isValid = (item.Category == ItemCategory.Potion || item.Category == ItemCategory.Scroll || item.Category == ItemCategory.Resource);
                        break;
                }

                if (!isValid)
                {
                    Debug.LogWarning($"Removed '{item.Name}' from '{shopName}' config. Its category '{item.Category}' is not allowed in a '{shopCategory}' shop.");
                    itemsForSale.RemoveAt(i);
                }
            }
        }
    }
}
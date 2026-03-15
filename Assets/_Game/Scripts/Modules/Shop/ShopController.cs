using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Core.Services;
using Core.Events;
using Modules.Inventory;
using Modules.Economy;
using Core.Data;

namespace Modules.Shop
{
    public class ShopController : IService
    {
        // --- Private Fields ---
        private readonly List<ShopConfigSO> _allShops;
        private readonly EconomyService _economyService;
        private readonly InventoryService _inventoryService;
        private ShopConfigSO _currentShop;

        // --- Public Properties ---
        public ShopID CurrentShopID => _currentShop != null ? _currentShop.ShopId : ShopID.None;

        // --- Constructor ---
        public ShopController(List<ShopConfigSO> allShops, InventoryService inventory, EconomyService economy)
        {
            _allShops = allShops;
            _inventoryService = inventory;
            _economyService = economy;
            Initialize();
        }

        // --- Public Methods ---
        public void LoadShop(ShopID shopId)
        {
            var config = _allShops.FirstOrDefault(s => s.ShopId == shopId);
            if (config != null)
            {
                _currentShop = config;
            }
        }

        public ShopConfigSO GetCurrentShop() => _currentShop;
        
        public List<ItemDataSO> GetShopItems() => _currentShop != null ? _currentShop.itemsForSale : new List<ItemDataSO>();
        
        public string GetShopName() => _currentShop != null ? _currentShop.shopName : "Shop";

        public bool TryBuyItem(ItemDataSO item, int quantity)
        {
            if (item == null || quantity <= 0) return false;

            // 1. Calculate Costs
            int totalCost = item.BasePrice * quantity;
            float totalWeight = item.Weight * quantity;

            // 2. Check Economy (Gold)
            int currentGold = _economyService.GetAmount(CurrencyType.Gold);
            if (currentGold < totalCost)
            {
                int missingGold = totalCost - currentGold;
                EventBus<TransactionFailedEvent>.Publish(new TransactionFailedEvent(
                    $"Not enough Gold! You need {missingGold} more G."
                ));
                return false;
            }

            // 3. Check Inventory (Weight)
            if (!_inventoryService.CanAddItem(item, quantity))
            {
                float currentWeight = _inventoryService.CurrentWeight;
                float maxWeight = _inventoryService.MaxWeight;
                float projectedWeight = currentWeight + totalWeight;
                float excessWeight = projectedWeight - maxWeight;

                EventBus<TransactionFailedEvent>.Publish(new TransactionFailedEvent(
                    $"Inventory Full! You are over capacity by {excessWeight:F1} kg."
                ));
                return false;
            }

            // 4. Execute Transaction
            // Deduct Gold
            _economyService.TrySpendCurrency(CurrencyType.Gold, totalCost);
            
            // Add Item
            _inventoryService.TryAddItem(item, quantity);

            // Notify UI
            EventBus<ItemBoughtEvent>.Publish(new ItemBoughtEvent(item, quantity));
            return true;
        }

        // --- Private Methods ---
        private void Initialize()
        {
            // Any future setup logic goes here
        }
    }
}
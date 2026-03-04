using Core.Services;
using Core.Events;
using Modules.Inventory;
using Modules.Economy;
using Core.Data;
using UnityEngine;

namespace Modules.Shop
{
    public class ShopController
    {
        private readonly InventoryService _inventoryService;
        private readonly EconomyService _economyService;
        private ShopConfigSO _currentShop;

        public ShopController()
        {
            _inventoryService = GameService.Get<InventoryService>();
            _economyService = GameService.Get<EconomyService>();
        }

        public void SetShop(ShopConfigSO shop)
        {
            _currentShop = shop;
        }

        public ShopConfigSO GetCurrentShop() => _currentShop;

        public void TryBuyItem(ItemDataSO item, int quantity)
        {
            if (item == null || quantity <= 0) return;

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
                return;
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
                return;
            }

            // 4. Execute Transaction
            // Deduct Gold
            _economyService.TrySpendCurrency(CurrencyType.Gold, totalCost);
            
            // Add Item
            _inventoryService.TryAddItem(item, quantity);

            // Notify UI
            EventBus<ItemBoughtEvent>.Publish(new ItemBoughtEvent(item, quantity));
        }
    }
}
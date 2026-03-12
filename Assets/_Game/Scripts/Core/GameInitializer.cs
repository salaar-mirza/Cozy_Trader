using UnityEngine;
using Core.Services;
using Modules.Economy;
using Modules.Inventory;
using Modules.Shop;
using Core.Data;

namespace Core
{
    public class GameInitializer : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private ShopServiceConfig _shopConfig;
        [SerializeField] private InputService _inputService;
        [SerializeField] private ItemDataSO _startingSword;
        [SerializeField] private int _startingGold = 500;

        private void Awake()
        {
            // --- 1. Create Services (Pure C#) ---
            var economyService = new EconomyService();
            var inventoryService = new InventoryService();
            
            var shopController = new ShopController(_shopConfig.AllShops, inventoryService, economyService);

            // --- 2. Register Services ---
            GameService.Register(economyService);
            GameService.Register(inventoryService);
            GameService.Register(shopController);
            GameService.Register(_inputService);


            Debug.Log("--- All Services Initialized ---");

            // --- 3. Set Initial Game State ---
            economyService.AddCurrency(CurrencyType.Gold, _startingGold);

            if (_startingSword != null)
            {
                inventoryService.TryAddItem(_startingSword, 1);
            }
        }

        private void OnDestroy()
        {
            GameService.Clear();
        }
    }
}
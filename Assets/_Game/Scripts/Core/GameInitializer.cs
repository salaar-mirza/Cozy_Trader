using UnityEngine;
using Core.Data;
using Core.Services;
using Modules.Economy;
using Modules.Inventory;
using Modules.Shop;

namespace Core
{
    public class GameInitializer : MonoBehaviour
    {
        // --- Serialized Fields ---
        [Header("Configuration")]
        [SerializeField] private ShopServiceConfig _shopConfig;
        [SerializeField] private InputService _inputService;
        [SerializeField] private AudioService _audioService;
        [SerializeField] private ItemDataSO _startingSword;
        [SerializeField] private int _startingGold = 500;

        // --- Unity Lifecycle ---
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
            GameService.Register(_audioService);

            // --- 3. Set Initial Game State ---
            economyService.AddCurrency(CurrencyType.Gold, _startingGold);

            if (_startingSword != null)
            {
                inventoryService.TryAddItem(_startingSword, 1);
            }
            
            // Start background music if desired
            _audioService.PlayMusic(SoundID.BGM_Home);
        }

        private void OnDestroy()
        {
            GameService.Clear();
        }
    }
}
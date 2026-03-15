using UnityEngine;
using Core.Services;
using Modules.Inventory;
using Modules.World;
using Core.Events;
using Modules.Shop;
using Core.Data;

namespace Modules.Player
{
    [RequireComponent(typeof(Collider2D))]
    public class PlayerInteractor : MonoBehaviour
    {
        private InventoryService _inventoryService;
        private AudioService _audioService;

        private void Start()
        {
            _inventoryService = GameService.Get<InventoryService>();
            _audioService = GameService.Get<AudioService>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Check if the object is collectable
            if (other.TryGetComponent<ICollectable>(out var collectable))
            {
                HandleCollection(collectable);
            }
        }

        private void HandleCollection(ICollectable collectable)
        {
            if (_inventoryService.TryAddItem(collectable.ItemData, collectable.Quantity))
            {
                // If successfully added to inventory, tell the object it has been collected.
                collectable.OnCollected();
                _audioService?.PlaySFX(SoundID.SFX_Item_Pickup);
            }
            else
            {
                EventBus<TransactionFailedEvent>.Publish(new TransactionFailedEvent("Inventory Full! Cannot collect."));
                _audioService?.PlaySFX(SoundID.SFX_UI_Error);
            }
        }
    }
}
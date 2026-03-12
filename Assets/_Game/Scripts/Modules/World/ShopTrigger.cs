using UnityEngine;
using Core.Data;
using Core.Events;
using Modules.Player;
using Modules.Shop;
using Core.Services;

namespace Modules.World
{
    [RequireComponent(typeof(Collider2D))]
    public class ShopTrigger : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private ShopID _shopToOpen;
        [SerializeField] private GameObject _shopPanel;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                // 1. Open the UI Panel FIRST (so it enables and subscribes to events)
                if (_shopPanel != null) _shopPanel.SetActive(true);

                // 2. Tell the System which shop to load
                EventBus<OpenShopEvent>.Publish(new OpenShopEvent(_shopToOpen));

                // 3. Freeze Input via Service
                GameService.Get<InputService>()?.SetMovementEnabled(false);
            }
        }
    }
}
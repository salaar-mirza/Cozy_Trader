using UnityEngine;
using Core.Events;
using Core.Services;
using Modules.Inventory;
using Modules.Player;

namespace Modules.World
{
    [RequireComponent(typeof(Collider2D))]
    public class ShippingBinTrigger : MonoBehaviour
    {
        [SerializeField] private GameObject _inventoryPanel;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                // 1. Open the UI Panel FIRST (so OnEnable runs and subscribes)
                if (_inventoryPanel != null) _inventoryPanel.SetActive(true);
 
                // 2. Tell the Inventory we are at the bin
                EventBus<OpenShippingBinEvent>.Publish(new OpenShippingBinEvent());
                
                // 3. Freeze Player
                other.GetComponent<InputService>()?.SetMovementEnabled(false);
            }
        }
    }
}
using UnityEngine;
using System;
using Modules.Inventory;

namespace Modules.World
{
    [RequireComponent(typeof(Collider2D))]
    public class CollectableResource : MonoBehaviour, ICollectable
    {
        [SerializeField] private ItemDataSO _itemData;
        [SerializeField] private int _quantity = 1;

        private Action<CollectableResource> _onCollectedCallback;

        // Interface Implementation
        public ItemDataSO ItemData => _itemData;
        public int Quantity => _quantity;

        // Updated to allow optional data injection.
        // This makes the class testable (we can inject dummy data) 
        // and flexible (we can reuse one prefab for Wood, Iron, Gold).
        public void Initialize(Action<CollectableResource> returnToPoolCallback, ItemDataSO data = null, int quantity = 1)
        {
            _onCollectedCallback = returnToPoolCallback;
            
            // If data is provided (by Spawner or Test), override the Inspector defaults
            if (data != null)
            {
                _itemData = data;
                _quantity = quantity;
            }
        }

        public void OnCollected()
        {
            // Return to pool
            _onCollectedCallback?.Invoke(this);
        }
    }
}
using Core.Services;
using Core.Events;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Modules.Economy;
using Core.Data;

namespace Modules.Inventory
{
    public class InventoryService : IService, System.IDisposable
    {
        // --- Public Properties ---
        public List<InventoryItem> Items { get; private set; } = new List<InventoryItem>();
        public float MaxWeight { get; private set; } = 50f;
        public float CurrentWeight { get; private set; }

        // --- Private Fields & Constants ---
        private const float GOLD_WEIGHT_PER_UNIT = 0.001f; 
        private int _currentGold = 0;

        // --- Constructor & Lifecycle ---
        public InventoryService()
        {
            Initialize();
        }

        public void Dispose()
        {
            EventBus<CurrencyChangedEvent>.Unsubscribe(OnCurrencyChanged);
        }

        // --- Public Methods ---
        public bool CanAddItem(ItemDataSO item, int quantity)
        {
            float projectedWeight = CurrentWeight + (item.Weight * quantity);
            return projectedWeight <= MaxWeight;
        }

        public bool TryAddItem(ItemDataSO item, int quantity)
        {
            if (!CanAddItem(item, quantity)) return false;

            int remaining = quantity;

            if (item.IsStackable)
            {
                // 1. Fill existing stacks first
                foreach (var existing in Items.Where(i => i.Data == item && i.Quantity < item.MaxStackSize))
                {
                    int space = item.MaxStackSize - existing.Quantity;
                    int toAdd = Mathf.Min(space, remaining);
                    
                    existing.Quantity += toAdd;
                    remaining -= toAdd;
                    
                    if (remaining <= 0) break;
                }
                
                // 2. Create new stacks for remaining
                while (remaining > 0)
                {
                    int toAdd = Mathf.Min(remaining, item.MaxStackSize);
                    Items.Add(new InventoryItem(item, toAdd));
                    remaining -= toAdd;
                }
            }
            else
            {
                // Non-stackable: add separate entries
                for (int i = 0; i < quantity; i++)
                {
                    Items.Add(new InventoryItem(item, 1));
                }
            }

            RecalculateWeight();
            EventBus<InventoryUpdatedEvent>.Publish(new InventoryUpdatedEvent());
            return true;
        }

        public bool TryRemoveItem(ItemDataSO item, int quantity)
        {
            int totalOwned = GetItemCount(item);
            if (totalOwned < quantity) return false;

            int remainingToRemove = quantity;

            // Iterate backwards to safely remove
            for (int i = Items.Count - 1; i >= 0; i--)
            {
                if (Items[i].Data == item)
                {
                    if (Items[i].Quantity >= remainingToRemove)
                    {
                        Items[i].Quantity -= remainingToRemove;
                        remainingToRemove = 0;
                        if (Items[i].Quantity <= 0) Items.RemoveAt(i);
                        break;
                    }
                    else
                    {
                        remainingToRemove -= Items[i].Quantity;
                        Items.RemoveAt(i);
                    }
                }
            }

            RecalculateWeight();
            EventBus<InventoryUpdatedEvent>.Publish(new InventoryUpdatedEvent());
            return true;
        }

        public int GetItemCount(ItemDataSO item)
        {
            return Items.Where(i => i.Data == item).Sum(i => i.Quantity);
        }

        public void UpgradeCapacity(float amount)
        {
            MaxWeight += amount;
            RecalculateWeight();
        }

        // --- Private Methods ---
        private void Initialize()
        {
            EventBus<CurrencyChangedEvent>.Subscribe(OnCurrencyChanged);
        }

        private void RecalculateWeight()
        {
            float itemWeight = Items.Sum(i => i.Data.Weight * i.Quantity);
            float goldWeight = _currentGold * GOLD_WEIGHT_PER_UNIT;
            
            CurrentWeight = itemWeight + goldWeight;
            
            EventBus<WeightChangedEvent>.Publish(new WeightChangedEvent(CurrentWeight, MaxWeight));
        }

        // --- Event Handlers ---
        private void OnCurrencyChanged(CurrencyChangedEvent evt)
        {
            if (evt.Type == CurrencyType.Gold)
            {
                _currentGold = evt.NewAmount;
                RecalculateWeight();
            }
        }
    }
}
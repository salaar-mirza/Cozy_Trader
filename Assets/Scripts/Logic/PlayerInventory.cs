// Scripts/Logic/PlayerInventory.cs
using System;
using System.Collections.Generic;
using System.Linq;

public sealed class PlayerInventory
{
    // events
    public event Action onInventoryChanged;
    public event Action<int> onCoinsChanged;

    // private state
    private readonly List<InventorySlot> _slots = new List<InventorySlot>();
    private int _coins;
    private float _maxWeight;

    // public read-only
    public int coins => _coins;
    public float maxWeight => _maxWeight;
    public float currentWeight => _slots.Sum(s => s.item.weight * s.quantity);
    public IReadOnlyList<InventorySlot> slotsReadOnly => _slots;

    // init
    public void initialize(int startingCoins, float capacity)
    {
        _coins = Math.Max(0, startingCoins);
        _maxWeight = Math.Max(0f, capacity);
        raiseCoinsChanged();
        raiseInventoryChanged();
    }

    // coins
    public ValidationResult tryAddCoins(int amount)
    {
        if (amount <= 0) return ValidationResult.fail("Amount must be positive.");
        _coins += amount;
        raiseCoinsChanged();
        return ValidationResult.ok();
    }

    public ValidationResult tryDeductCoins(int amount)
    {
        if (amount <= 0) return ValidationResult.fail("Amount must be positive.");
        if (_coins < amount) return ValidationResult.fail("Not enough coins.");
        _coins -= amount;
        raiseCoinsChanged();
        return ValidationResult.ok();
    }

    // queries
    public bool hasItem(ItemData item) => getSlot(item) != null && getSlot(item)!.quantity > 0;

    public int getQuantity(ItemData item)
    {
        var slot = getSlot(item);
        return slot?.quantity ?? 0;
    }

    // add/remove/sell
    public ValidationResult tryAddItem(ItemData item, int quantity)
    {
        if (item == null) return ValidationResult.fail("Invalid item.");
        if (quantity <= 0) return ValidationResult.fail("Quantity must be at least 1.");

        if (!item.isPlayerStackable && hasItem(item))
            return ValidationResult.fail("This item is not stackable and already exists.");

        float addWeight = item.weight * quantity;
        if (currentWeight + addWeight > _maxWeight)
            return ValidationResult.fail("Inventory over capacity.");

        var slot = getSlot(item);
        if (slot == null)
        {
            slot = new InventorySlot(item, 0);
            _slots.Add(slot);
        }

        if (item.isPlayerStackable)
        {
            int canAccept = Math.Max(0, item.maxStack - slot.quantity);
            if (canAccept <= 0) return ValidationResult.fail("Stack is full.");

            int toAdd = Math.Min(canAccept, quantity);
            slot.add(toAdd);

            if (toAdd < quantity)
            {
                raiseInventoryChanged();
                return ValidationResult.fail($"Only {toAdd} added due to stack limit.");
            }

            raiseInventoryChanged();
            return ValidationResult.ok();
        }
        else
        {
            if (quantity != 1) return ValidationResult.fail("Non-stackable items can only be added in quantity of 1.");
            slot.add(1);
            raiseInventoryChanged();
            return ValidationResult.ok();
        }
    }

    public ValidationResult tryRemoveItem(ItemData item, int quantity)
    {
        if (item == null) return ValidationResult.fail("Invalid item.");
        if (quantity <= 0) return ValidationResult.fail("Quantity must be at least 1.");

        var slot = getSlot(item);
        if (slot == null || slot.quantity < quantity)
            return ValidationResult.fail("Not enough quantity to remove.");

        slot.remove(quantity);
        if (slot.quantity <= 0) _slots.Remove(slot);

        raiseInventoryChanged();
        return ValidationResult.ok();
    }

    public ValidationResult trySellItem(ItemData item, int quantity)
    {
        var check = validateSell(item, quantity);
        if (!check.isValid) return check;

        var removed = tryRemoveItem(item, quantity);
        if (!removed.isValid) return removed;

        int revenue = item.sellingPrice * quantity;
        var coinsRes = tryAddCoins(revenue);
        if (!coinsRes.isValid)
        {
            // rollback (best-effort)
            tryAddItem(item, quantity);
            return coinsRes;
        }
        return ValidationResult.ok();
    }

    public ValidationResult validateSell(ItemData item, int quantity)
    {
        if (item == null) return ValidationResult.fail("Invalid item.");
        if (quantity <= 0) return ValidationResult.fail("Quantity must be at least 1.");
        if (getQuantity(item) < quantity) return ValidationResult.fail("Not enough quantity to sell.");
        return ValidationResult.ok();
    }

    // helpers for UI calculations
    public int maxAddableByWeight(ItemData item)
    {
        if (item == null || item.weight <= 0f) return int.MaxValue;
        float remaining = _maxWeight - currentWeight;
        if (remaining <= 0f) return 0;
        return (int)Math.Floor(remaining / item.weight);
    }

    public int maxAddableByStack(ItemData item)
    {
        if (item == null) return 0;
        if (!item.isPlayerStackable) return hasItem(item) ? 0 : 1;

        var slot = getSlot(item);
        if (slot == null) return item.maxStack;
        return Math.Max(0, item.maxStack - slot.quantity);
    }

    // internals
    private InventorySlot getSlot(ItemData item)
    {
        return _slots.FirstOrDefault(s => s.item == item);
    }

    private void raiseInventoryChanged() => onInventoryChanged?.Invoke();
    private void raiseCoinsChanged() => onCoinsChanged?.Invoke(_coins);
}

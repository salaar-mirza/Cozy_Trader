// Scripts/Data/InventorySlot.cs
using UnityEngine;

public class InventorySlot
{
    // public (lowerCamelCase as requested)
    public ItemData item { get; private set; }
    public int quantity { get; private set; }

    public InventorySlot(ItemData item, int quantity = 0)
    {
        if (item == null)
        {
            Debug.LogError("InventorySlot: item cannot be null.");
            return;
        }
        if (quantity < 0)
        {
            Debug.LogWarning("InventorySlot: negative initial quantity; clamping to 0.");
            quantity = 0;
        }

        this.item = item;
        this.quantity = 0; // enforce rules via add()
        if (quantity > 0) add(quantity);
    }

    // Adds while enforcing stack rules and guards
    public void add(int amount)
    {
        if (amount <= 0)
        {
            Debug.LogWarning("InventorySlot.add: amount must be > 0.");
            return;
        }

        if (!item.isPlayerStackable)
        {
            // Non-stackable: allow only exactly one
            if (quantity >= 1)
            {
                Debug.LogWarning("InventorySlot.add: non-stackable already present.");
                return;
            }
            if (amount != 1)
            {
                Debug.LogWarning("InventorySlot.add: non-stackable items can only add exactly 1.");
            }
            quantity = 1;
            return;
        }

        // Stackable: clamp to maxStack
        int max = Mathf.Max(0, item.maxStack);
        int newQty = quantity + amount;
        if (newQty > max)
        {
            int accepted = Mathf.Max(0, max - quantity);
            if (accepted <= 0)
            {
                Debug.LogWarning("InventorySlot.add: stack already full.");
                return;
            }
            quantity += accepted;
            Debug.Log($"InventorySlot.add: clamped; accepted {accepted} to reach max {max}.");
            return;
        }

        quantity = newQty;
    }

    // Removes with guards and non-negative clamp
    public void remove(int amount)
    {
        if (amount <= 0)
        {
            Debug.LogWarning("InventorySlot.remove: amount must be > 0.");
            return;
        }
        if (quantity <= 0)
        {
            Debug.LogWarning("InventorySlot.remove: nothing to remove.");
            return;
        }

        quantity -= amount;
        if (quantity < 0) quantity = 0;
    }

    // Quick check for UI (e.g., enable/disable + button)
    public bool canAdd(int amount)
    {
        if (amount <= 0) return false;

        if (!item.isPlayerStackable)
            return quantity == 0 && amount == 1;

        int max = Mathf.Max(0, item.maxStack);
        return quantity + amount <= max;
    }
}

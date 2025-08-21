// Scripts/Data/ShopStockEntry.cs
using UnityEngine;

public class ShopStockEntry
{
    public ItemData item { get; private set; }
    public int remainingStock { get; private set; }

    public ShopStockEntry(ItemData item, int initialStock)
    {
        if (item == null)
        {
            Debug.LogError("ShopStockEntry: item cannot be null.");
            return;
        }
        if (initialStock < 0)
        {
            Debug.LogWarning("ShopStockEntry: negative initial stock; clamping to 0.");
            initialStock = 0;
        }

        this.item = item;
        remainingStock = initialStock;
    }

    public bool hasStock(int quantity)
    {
        return quantity > 0 && remainingStock >= quantity;
    }

    public void reduce(int quantity)
    {
        if (quantity <= 0)
        {
            Debug.LogWarning("ShopStockEntry.reduce: quantity must be > 0.");
            return;
        }
        if (remainingStock < quantity)
        {
            Debug.LogWarning($"ShopStockEntry.reduce: not enough stock. Have {remainingStock}, tried {quantity}.");
            return; // guard: never go negative
        }
        remainingStock -= quantity;
    }

    public void increase(int quantity)
    {
        if (quantity <= 0)
        {
            Debug.LogWarning("ShopStockEntry.increase: quantity must be > 0.");
            return;
        }
        remainingStock += quantity;
    }
}

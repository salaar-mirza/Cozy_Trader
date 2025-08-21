// Scripts/Logic/ShopInventory.cs
using System;
using System.Collections.Generic;
using System.Linq;

public sealed class ShopInventory
{
    // event
    public event Action onShopChanged;

    // state
    private readonly List<ShopStockEntry> _stock = new List<ShopStockEntry>();
    private IReadOnlyList<ItemData> _itemPool = Array.Empty<ItemData>();
    private int _itemsPerRefresh = 10;
    private readonly System.Random _rng = new System.Random();

    // read-only
    public IReadOnlyList<ShopStockEntry> currentStock => _stock;

    // init
    public void initialize(IReadOnlyList<ItemData> itemPool, int itemsPerRefresh = 10)
    {
        _itemPool = itemPool ?? Array.Empty<ItemData>();
        _itemsPerRefresh = Math.Max(1, itemsPerRefresh);
    }

    // full reload
    public void refreshShop()
    {
        _stock.Clear();

        if (_itemPool.Count == 0)
        {
            raiseChanged();
            return;
        }

        var selection = _itemPool.OrderBy(_ => _rng.Next()).Take(_itemsPerRefresh);
        foreach (var it in selection)
        {
            int qty = defaultStockFor(it);
            if (qty > 0) _stock.Add(new ShopStockEntry(it, qty));
        }

        mergeDuplicates();
        raiseChanged();
    }

    // purchase
    public ValidationResult tryBuyItem(PlayerInventory player, ItemData item, int quantity, TransactionValidator validator = null)
    {
        if (player == null || item == null) return ValidationResult.fail("Invalid player or item.");
        if (quantity <= 0) return ValidationResult.fail("Quantity must be at least 1.");

        var entry = _stock.FirstOrDefault(s => s.item == item);
        if (entry == null) return ValidationResult.fail("Item not found in shop.");

        validator ??= new TransactionValidator();
        var check = validator.validatePurchase(player, this, item, quantity);
        if (!check.isValid) return check;

        // cost
        int totalCost = item.buyingPrice * quantity;

        // Deduct coins first to avoid complex rollbacks
        var coinRes = player.tryDeductCoins(totalCost);
        if (!coinRes.isValid) return coinRes;

        // Reduce stock (guarded)
        entry.reduce(quantity);

        // Add to player
        var addRes = player.tryAddItem(item, quantity);
        if (!addRes.isValid)
        {
            // rollback: restore coins and stock
            player.tryAddCoins(totalCost);
            entry.increase(quantity);
            return addRes;
        }

        // Remove entry if empty
        if (entry.remainingStock == 0) _stock.Remove(entry);

        raiseChanged();
        return ValidationResult.ok();
    }

    public int getStock(ItemData item)
    {
        var e = _stock.FirstOrDefault(s => s.item == item);
        return e?.remainingStock ?? 0;
    }

    internal bool hasStock(ItemData item, int qty)
    {
        var e = _stock.FirstOrDefault(s => s.item == item);
        return e != null && e.hasStock(qty);
    }

    // helpers
    private void mergeDuplicates()
    {
        if (_stock.Count <= 1) return;
        var groups = _stock.GroupBy(s => s.item).ToList();
        if (groups.Count == _stock.Count) return;

        _stock.Clear();
        foreach (var g in groups)
        {
            int sum = g.Sum(x => x.remainingStock);
            _stock.Add(new ShopStockEntry(g.Key, sum));
        }
    }

    private int defaultStockFor(ItemData item)
    {
        switch (item.itemRarity)
        {
            case ItemRarity.Common: return randRange(5, 10);
            case ItemRarity.Rare: return randRange(3, 5);
            case ItemRarity.Epic: return randRange(1, 3);
            default: return randRange(2, 4);
        }
    }

    private int randRange(int minInclusive, int maxInclusive)
    {
        if (minInclusive > maxInclusive) (minInclusive, maxInclusive) = (maxInclusive, minInclusive);
        return _rng.Next(minInclusive, maxInclusive + 1);
    }

    private void raiseChanged() => onShopChanged?.Invoke();
}

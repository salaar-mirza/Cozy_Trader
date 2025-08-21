// Scripts/Tests/Sandbox_LogicSmokeTest.cs
// - Starts with more coins for success paths
// - Ensures stackable/non-stackable intent
// - Logs shop stock after each refresh
// - Includes capacity and stack-limit edge tests
// - Keeps each test independent and readable

using UnityEngine;
using System.Collections.Generic;
using System;

public class Sandbox_LogicSmokeTest : MonoBehaviour
{
    [Header("Assign ItemData assets")]
    public ItemData wood;      // stackable (e.g., RES001)
    public ItemData sword;     // non-stackable (e.g., WPN002)
    [Tooltip("Optional: add more items to see refresh variety")]
    public List<ItemData> extraItems = new List<ItemData>();

    [Header("Player & Shop config")]
    [Min(1)] public int startingCoins = 1000;
    [Min(0)] public float capacity = 50f;
    [Min(1)] public int itemsPerRefresh = 6;
    [Min(1)] public int refreshAttemptsForSeeding = 5;

    private PlayerInventory player;
    private ShopInventory shop;
    private TransactionValidator validator;

    private void Start()
    {
        Debug.Log("=== Sandbox Logic Smoke Test (Revised) START ===");

        // Basic checks
        if (wood == null || sword == null)
        {
            Debug.LogError("Assign Wood (stackable) and Sword (non-stackable) ItemData in the Inspector.");
            return;
        }

        // Assert intended flags (does not modify assets; just logs if mismatch)
        assertItemFlags();

        // Build pool
        var pool = new List<ItemData> { wood, sword };
        if (extraItems != null && extraItems.Count > 0) pool.AddRange(extraItems);

        // Instantiate logic
        player = new PlayerInventory();
        player.initialize(startingCoins: startingCoins, capacity: capacity);
        player.onCoinsChanged += c => Debug.Log($"[Player] Coins: {c}");
        player.onInventoryChanged += () => Debug.Log($"[Player] Inventory changed. Weight={player.currentWeight:F1}/{player.maxWeight:F1}");

        shop = new ShopInventory();
        shop.initialize(pool, itemsPerRefresh);
        shop.onShopChanged += () =>
        {
            Debug.Log($"[Shop] Changed. Entries={shop.currentStock.Count}");
            logCurrentStock();
        };

        validator = new TransactionValidator();

        // Populate
        shop.refreshShop();

        // Ensure wood & sword are present for deterministic tests
        ensurePresentWithRefresh(wood);
        ensurePresentWithRefresh(sword);

        // Execute tests
        test_BuyStackableWithinLimits();
        test_BuyStackableBeyondCoins();
        test_BuyNonStackableTwice();
        test_SellFlow();
        test_CapacityEdge();
        test_StackLimitEdge();
        test_StockRemovalOnZero();

        Debug.Log("=== Sandbox Logic Smoke Test (Revised) END ===");
    }

    private void test_StockRemovalOnZero()
    {
        Debug.Log("Test: Stock removal on zero");
        if (shop.getStock(wood) <= 0)
        {
            Debug.LogWarning("SKIP: No wood stock available.");
            return;
        }

        // Ensure enough coins to buy all stock
        int stock = shop.getStock(wood);
        player.tryAddCoins(wood.buyingPrice * stock);

        // Buy all stock
        var res = shop.tryBuyItem(player, wood, stock, validator);
        if (!res.isValid)
        {
            Debug.LogError($"FAIL: Could not buy all stock -> {res.errorMessage}");
            return;
        }

        // Verify stock is removed
        Debug.Log(shop.getStock(wood) == 0
            ? "PASS: Stock removed when quantity reached zero"
            : "FAIL: Stock still present after buying all items");
    }

    private void assertItemFlags()
    {
        if (!wood.isPlayerStackable)
            Debug.LogWarning($"[Config] {wood.name} expected stackable for tests, but isPlayerStackable=false.");

        if (sword.isPlayerStackable)
            Debug.LogWarning($"[Config] {sword.name} expected non-stackable for tests, but isPlayerStackable=true.");

        if (wood.maxStack < 10)
            Debug.LogWarning($"[Config] {wood.name} maxStack is {wood.maxStack}. Consider >=10 for stack tests.");
    }

    private void logCurrentStock()
    {
        foreach (var entry in shop.currentStock)
        {
            if (entry == null || entry.item == null) continue;
            Debug.Log($"[Shop] {entry.item.name} stock={entry.remainingStock}, buy={entry.item.buyingPrice}, weight={entry.item.weight}");
        }
    }

    private void ensurePresentWithRefresh(ItemData item)
    {
        int attempts = 0;
        while (shop.getStock(item) == 0 && attempts < refreshAttemptsForSeeding)
        {
            shop.refreshShop();
            attempts++;
        }

        if (shop.getStock(item) == 0)
        {
            Debug.LogWarning($"[Test] Could not ensure presence of {item.name} after {attempts} refresh attempts. Related tests may skip.");
        }
    }

    private void test_BuyStackableWithinLimits()
    {
        Debug.Log("Test: Buy stackable within limits");
        if (shop.getStock(wood) < 3)
        {
            Debug.LogWarning("SKIP: Not enough wood in shop.");
            return;
        }

        int want = 3;
        int startCoins = player.coins;
        int cost = wood.buyingPrice * want;

        var res = shop.tryBuyItem(player, wood, want, validator);
        if (!res.isValid)
        {
            Debug.LogError($"FAIL: Expected success buying {want} {wood.name}. Error: {res.errorMessage}");
            return;
        }

        bool pass = player.getQuantity(wood) >= want &&
                    player.coins == startCoins - cost &&
                    shop.getStock(wood) >= 0;

        Debug.Log(pass ? "PASS: Buy stackable within limits" : "FAIL: State mismatch after purchase");
    }

    private void test_BuyStackableBeyondCoins()
    {
        Debug.Log("Test: Buy stackable beyond coins");
        int price = Mathf.Max(1, wood.buyingPrice);
        int maxAffordable = player.coins / price;
        int attempt = maxAffordable + 5;

        // Ensure shop has at least 'attempt' stock, otherwise test the intent with available stock + extra
        int stock = shop.getStock(wood);
        if (stock < attempt)
        {
            attempt = stock + 5; // still beyond coins in most cases; test remains meaningful
        }

        var res = shop.tryBuyItem(player, wood, attempt, validator);
        Debug.Log(res.isValid
            ? "FAIL: Expected not-enough-coins, but purchase succeeded."
            : $"PASS: Rejected as expected -> {res.errorMessage}");
    }

    private void test_BuyNonStackableTwice()
    {
        Debug.Log("Test: Buy non-stackable twice");
        if (shop.getStock(sword) <= 0)
        {
            Debug.LogWarning("SKIP: No sword stock available.");
            return;
        }

        // Ensure we can afford one sword for the first purchase
        int need = sword.buyingPrice - player.coins;
        if (need > 0) player.tryAddCoins(need + 10);

        var first = shop.tryBuyItem(player, sword, 1, validator);
        if (!first.isValid)
        {
            Debug.LogWarning($"First sword purchase failed (afford/capacity): {first.errorMessage}");
            return;
        }

        var second = shop.tryBuyItem(player, sword, 1, validator);
        Debug.Log(second.isValid
            ? "FAIL: Non-stackable allowed duplicate purchase."
            : $"PASS: Duplicate correctly rejected -> {second.errorMessage}");
    }

    private void test_SellFlow()
    {
        Debug.Log("Test: Sell flow (sell some wood)");
        int owned = player.getQuantity(wood);
        if (owned < 1)
        {
            Debug.LogWarning("SKIP: No wood owned to sell.");
            return;
        }

        int sellQty = Mathf.Min(2, owned);
        int expectedCoins = player.coins + wood.sellingPrice * sellQty;

        var res = player.trySellItem(wood, sellQty);
        if (!res.isValid)
        {
            Debug.LogError($"FAIL: Sell failed unexpectedly -> {res.errorMessage}");
            return;
        }

        Debug.Log(player.coins == expectedCoins
            ? "PASS: Coins increased correctly after selling"
            : $"FAIL: Coins mismatch. Expected {expectedCoins}, got {player.coins}");
    }

    private void test_CapacityEdge()
    {
        Debug.Log("Test: Capacity edge (heavy item should fail when overweight)");
        // Temporarily reduce capacity to simulate edge quickly
        // We can't change player.maxWeight directly (read-only), so simulate by filling with wood
        int fillQty = player.maxAddableByWeight(wood);
        if (fillQty > 0)
        {
            // Ensure enough coins to add
            player.tryAddCoins(wood.buyingPrice * fillQty);
            // Ensure shop has enough wood
            ensurePresentWithRefresh(wood);
            int buyQty = Mathf.Min(fillQty, shop.getStock(wood));
            if (buyQty > 0) shop.tryBuyItem(player, wood, buyQty, validator);
        }

        // Now attempt to buy sword which likely pushes over capacity if weight is high
        if (shop.getStock(sword) > 0)
        {
            var res = shop.tryBuyItem(player, sword, 1, validator);
            if (res.isValid)
                Debug.Log("INFO: Capacity test may not have reached edge (weights/prices allow it).");
            else
                Debug.Log($"PASS (if overweight): {res.errorMessage}");
        }
        else
        {
            Debug.Log("SKIP: No sword in shop for capacity edge test.");
        }
    }

    private void test_StackLimitEdge()
    {
        Debug.Log("Test: Stack limit edge");
        if (!wood.isPlayerStackable)
        {
            Debug.Log("SKIP: Wood not stackable.");
            return;
        }

        // Try to fill to max stack
        int headroom = player.maxAddableByStack(wood);
        if (headroom <= 0)
        {
            Debug.Log("INFO: Wood stack already full; attempting one more to expect rejection.");
            var res = shop.tryBuyItem(player, wood, 1, validator);
            Debug.Log(res.isValid ? "FAIL: Exceeded stack limit but allowed." : $"PASS: Rejected -> {res.errorMessage}");
            return;
        }
    
      


    // Ensure coins and stock
    player.tryAddCoins(wood.buyingPrice * headroom);
        ensurePresentWithRefresh(wood);
        int buyQty = Mathf.Min(headroom, shop.getStock(wood));
        if (buyQty > 0) shop.tryBuyItem(player, wood, buyQty, validator);

        // Now try one extra beyond stack
        var extra = shop.tryBuyItem(player, wood, 1, validator);
        Debug.Log(extra.isValid ? "FAIL: Exceeded stack limit but allowed." : $"PASS: Rejected as expected -> {extra.errorMessage}");
    }
}

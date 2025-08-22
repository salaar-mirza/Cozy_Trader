// Scripts/Logic/GameContext.cs
// Central runtime context. 
using UnityEngine;
using System.Collections.Generic;

public class GameContext : MonoBehaviour
{
    [Header("Item pool (drag ItemData assets here)")]
    public List<ItemData> itemPool = new List<ItemData>();

    [Header("Player")]
    public int startingCoins = 1000;
    public float maxInventoryWeight = 50f;

    [Header("Shop")]
    public int itemsPerRefresh = 10;

    [HideInInspector] public PlayerInventory player;
    [HideInInspector] public ShopInventory shop;

    private void Awake()
    {
        player = new PlayerInventory();
        player.initialize(startingCoins, maxInventoryWeight);

        shop = new ShopInventory();
        shop.initialize(itemPool, itemsPerRefresh);
    }

    private void Start()
    {
        shop.refreshShop();
    }
}

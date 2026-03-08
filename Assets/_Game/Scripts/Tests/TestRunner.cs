using UnityEngine;
using Modules.Inventory;
using Core.Services;
using Modules.Economy;
using Core.Data;

public class TestRunner : MonoBehaviour
{
    public ItemDataSO TestItem;
    public ItemDataSO TestItem2;
    public ItemDataSO TestItem3;

    private void Awake()
    {
        // 1. Register Services
        var economy = new EconomyService();
        var inventory = new InventoryService();
        
        GameService.Register<EconomyService>(economy);
        GameService.Register<InventoryService>(inventory);

        Debug.Log("--- Services Registered ---");

        // 2. Add Gold
        Debug.Log("Adding 1000 Gold...");
        economy.AddCurrency(CurrencyType.Gold, 1000);

        // 3. Add Item
        if (TestItem != null)
        {
            Debug.Log($"Adding 5 {TestItem.Name}...");
            bool success = inventory.TryAddItem(TestItem, 5);
            Debug.Log($"Item Added: {success}. Total Weight: {inventory.CurrentWeight}");
        }
        else
        {
            Debug.LogWarning("Assign a TestItem in the Inspector!");
        }  
        
        if (TestItem2 != null)
        {
            Debug.Log($"Adding 5 {TestItem2.Name}...");
            bool success = inventory.TryAddItem(TestItem2, 1);
            Debug.Log($"Item Added: {success}. Total Weight: {inventory.CurrentWeight}");
        }
        else
        {
            Debug.LogWarning("Assign a TestItem in the Inspector!");
        }  
        
        if (TestItem3 != null)
        {
            Debug.Log($"Adding 5 {TestItem3.Name}...");
            bool success = inventory.TryAddItem(TestItem3, 1);
            Debug.Log($"Item Added: {success}. Total Weight: {inventory.CurrentWeight}");
        }
        else
        {
            Debug.LogWarning("Assign a TestItem in the Inspector!");
        }
    }
    
    private void OnDestroy()
    {
        // Clean up services
        if (GameService.Get<InventoryService>() is System.IDisposable disposableInv)
            disposableInv.Dispose();
            
        GameService.Clear();
    }
}
using System;

namespace Modules.Inventory
{
    [Serializable]
    public class InventoryItem
    {
        public ItemDataSO Data;
        public int Quantity;

        public InventoryItem(ItemDataSO data, int quantity)
        {
            Data = data;
            Quantity = quantity;
        }
    }
}
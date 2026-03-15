using Core.Events;
using Modules.Inventory;
using Core.Data;

namespace Modules.Shop
{
    // --- Event Structs ---
    public struct ItemBoughtEvent : IGameEvent
    {
        public readonly ItemDataSO Item;
        public readonly int Quantity;

        public ItemBoughtEvent(ItemDataSO item, int quantity)
        {
            Item = item;
            Quantity = quantity;
        }
    }

    public struct TransactionFailedEvent : IGameEvent
    {
        public readonly string Reason;

        public TransactionFailedEvent(string reason)
        {
            Reason = reason;
        }
    }
    
    public struct OpenShopEvent : IGameEvent
    {
        public readonly ShopID ShopID;
 
        public OpenShopEvent(ShopID shopID)
        {
            ShopID = shopID;
        }
    }
}
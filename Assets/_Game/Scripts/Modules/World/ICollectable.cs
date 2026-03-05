using Modules.Inventory;

namespace Modules.World
{
    public interface ICollectable
    {
        ItemDataSO ItemData { get; }
        int Quantity { get; }
        void OnCollected();
    }
}
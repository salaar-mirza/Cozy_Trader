using Core.Events;

namespace Modules.Inventory
{
    public struct WeightChangedEvent : IGameEvent
    {
        public readonly float CurrentWeight;
        public readonly float MaxWeight;

        public WeightChangedEvent(float current, float max)
        {
            CurrentWeight = current;
            MaxWeight = max;
        }
    }

    public struct InventoryUpdatedEvent : IGameEvent
    {
        // Empty struct, just a signal to refresh the UI
    }

    public struct OpenShippingBinEvent : IGameEvent
    {
    }
}
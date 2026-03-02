using Core.Events;
using Core.Data;

namespace Modules.Economy
{
    public struct CurrencyChangedEvent : IGameEvent
    {
        public readonly CurrencyType Type;
        public readonly int NewAmount;

        public CurrencyChangedEvent(CurrencyType type, int newAmount)
        {
            Type = type;
            NewAmount = newAmount;
        }
    }
}
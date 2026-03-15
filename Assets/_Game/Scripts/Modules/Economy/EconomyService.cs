using Core.Services;
using Core.Events;
using Core.Data;
using System.Collections.Generic;

namespace Modules.Economy
{
    public class EconomyService : IService
    {
        // --- Private Fields ---
        private Dictionary<CurrencyType, int> _currencies = new Dictionary<CurrencyType, int>();

        // --- Constructor ---
        public EconomyService()
        {
            Initialize();
        }

        // --- Public Methods ---
        public int GetAmount(CurrencyType type)
        {
            return _currencies.ContainsKey(type) ? _currencies[type] : 0;
        }

        public void AddCurrency(CurrencyType type, int amount)
        {
            if (amount < 0) return;
            
            if (!_currencies.ContainsKey(type)) _currencies[type] = 0;
            _currencies[type] += amount;

            EventBus<CurrencyChangedEvent>.Publish(new CurrencyChangedEvent(type, _currencies[type]));
        }

        public bool TrySpendCurrency(CurrencyType type, int amount)
        {
            if (amount < 0) return false;
            if (!_currencies.ContainsKey(type)) return false;

            if (_currencies[type] >= amount)
            {
                _currencies[type] -= amount;
                EventBus<CurrencyChangedEvent>.Publish(new CurrencyChangedEvent(type, _currencies[type]));
                return true;
            }
            return false;
        }

        // --- Private Methods ---
        private void Initialize()
        {
            _currencies[CurrencyType.Gold] = 0;
            _currencies[CurrencyType.Gems] = 0;
        }
    }
}
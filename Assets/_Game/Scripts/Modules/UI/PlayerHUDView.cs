using UnityEngine;
using TMPro;
using Core.Events;
using Core.Services;
using Modules.Economy;
using Core.Data;

namespace Modules.UI
{
    public class PlayerHUDView : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI _goldText;

        private void Start()
        {
            // Get the initial amount on startup
            var economyService = GameService.Get<EconomyService>();
            if (economyService != null)
            {
                UpdateGold(economyService.GetAmount(CurrencyType.Gold));
            }
        }

        private void OnEnable()
        {
            EventBus<CurrencyChangedEvent>.Subscribe(OnCurrencyChanged);
        }

        private void OnDisable()
        {
            EventBus<CurrencyChangedEvent>.Unsubscribe(OnCurrencyChanged);
        }

        private void OnCurrencyChanged(CurrencyChangedEvent evt)
        {
            if (evt.Type == CurrencyType.Gold)
            {
                UpdateGold(evt.NewAmount);
            }
        }

        private void UpdateGold(int amount)
        {
            if (_goldText != null)
                _goldText.text = $"{amount}";
        }
    }
}
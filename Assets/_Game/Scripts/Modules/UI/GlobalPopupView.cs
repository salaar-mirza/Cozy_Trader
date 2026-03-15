using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Core.Events;
using Modules.Shop;

namespace Modules.UI
{
    public class GlobalPopupView : MonoBehaviour
    {
        // --- Serialized Fields ---
        [Header("UI References")]
        [SerializeField] private GameObject _popupPanel;
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private Image _headerBackground;
        [SerializeField] private TextMeshProUGUI _popupText;
        [SerializeField] private Button _closeButton;

        // --- Unity Lifecycle ---
        private void OnEnable()
        {
            EventBus<TransactionFailedEvent>.Subscribe(OnTransactionFailed);
            EventBus<ItemBoughtEvent>.Subscribe(OnItemBought);
            EventBus<ShowNotificationEvent>.Subscribe(OnNotification);
        }

        private void Start()
        {
            if (_closeButton != null) _closeButton.onClick.AddListener(HidePopup);
            HidePopup();
        }

        private void OnDisable()
        {
            EventBus<TransactionFailedEvent>.Unsubscribe(OnTransactionFailed);
            EventBus<ItemBoughtEvent>.Unsubscribe(OnItemBought);
            EventBus<ShowNotificationEvent>.Unsubscribe(OnNotification);
        }

        // --- Private Methods ---
        private void ShowPopup(string title, string message, Color headerColor)
        {
            if (_popupPanel != null)
            {
                _popupPanel.SetActive(true);
                
                if (_titleText != null) _titleText.text = title;
                if (_popupText != null) _popupText.text = message;
                if (_headerBackground != null) _headerBackground.color = headerColor;
            }
        }

        private void HidePopup()
        {
            if (_popupPanel != null) _popupPanel.SetActive(false);
        }

        // --- Event Handlers (EventBus) ---
        private void OnTransactionFailed(TransactionFailedEvent evt)
        {
            ShowPopup("Alert", evt.Reason, new Color(1f, 0.4f, 0.4f)); // Reddish
        }

        private void OnItemBought(ItemBoughtEvent evt)
        {
            ShowPopup("Success", $"Purchased {evt.Quantity}x {evt.Item.Name}", new Color(0.4f, 0.8f, 0.4f)); // Greenish
        }

        private void OnNotification(ShowNotificationEvent evt)
        {
            Color color = Color.white;
            string title = "Info";

            switch (evt.Type)
            {
                case NotificationType.Error:
                    color = new Color(1f, 0.4f, 0.4f); // Red
                    title = "Error";
                    break;
                case NotificationType.Success:
                    color = new Color(0.4f, 0.8f, 0.4f); // Green
                    title = "Success";
                    break;
                default:
                    color = new Color(0.4f, 0.6f, 1f); // Blue
                    title = "Guide";
                    break;
            }

            ShowPopup(title, evt.Message, color);
        }
    }
}
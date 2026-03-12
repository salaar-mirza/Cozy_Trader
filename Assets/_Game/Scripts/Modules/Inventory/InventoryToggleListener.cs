using UnityEngine;
using Core.Services;

namespace Modules.Inventory
{
    public class InventoryToggleListener : MonoBehaviour
    {
        [SerializeField] private GameObject _inventoryPanel;
        private InputService _inputService;

        private void Start()
        {
            _inputService = GameService.Get<InputService>();
            if (_inputService != null)
            {
                _inputService.OnToggleInventory += OnToggle;
                _inputService.OnCloseUI += OnClose;
            }
        }

        private void OnDestroy()
        {
            if (_inputService != null)
            {
                _inputService.OnToggleInventory -= OnToggle;
                _inputService.OnCloseUI -= OnClose;
            }
        }

        private void OnToggle()
        {
            if (_inventoryPanel != null)
            {
                bool isActive = _inventoryPanel.activeSelf;
                _inventoryPanel.SetActive(!isActive);
            }
        }

        private void OnClose()
        {
            if (_inventoryPanel != null && _inventoryPanel.activeSelf)
            {
                _inventoryPanel.SetActive(false);
            }
        }
    }
}
using UnityEngine;

namespace Modules.Inventory
{
    public class InventoryInput : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject _inventoryPanel;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                if (_inventoryPanel != null)
                {
                    _inventoryPanel.SetActive(!_inventoryPanel.activeSelf);
                }
            }
        }
    }
}
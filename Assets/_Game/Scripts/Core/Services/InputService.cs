using System;
using UnityEngine;

namespace Core.Services
{
    public class InputService : MonoBehaviour, IService
    {
        public event Action OnToggleInventory;
        public event Action OnCloseUI;

        public Vector2 MovementInput { get; private set; }
        
        private bool _isMovementEnabled = true;

        // Global switch to freeze/unfreeze player input
        public void SetMovementEnabled(bool enabled)
        {
            _isMovementEnabled = enabled;
            if (!enabled) MovementInput = Vector2.zero;
        }

        private void Update()
        {
            // 1. UI Toggles
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                OnToggleInventory?.Invoke();
                Debug.Log("OnToggleInventory");
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                OnCloseUI?.Invoke();
            }

            // 2. Movement Calculation
            if (_isMovementEnabled)
            {
                float x = Input.GetAxisRaw("Horizontal");
                float y = Input.GetAxisRaw("Vertical");
                MovementInput = new Vector2(x, y).normalized;
            }
            else
            {
                MovementInput = Vector2.zero;
            }
        }
    }
}
using System;
using UnityEngine;

namespace Core.Services
{
    public class InputService : MonoBehaviour, IService
    {
        public event Action OnToggleInventory;
        public event Action OnCloseUI;

        public Vector2 MovementInput { get; private set; }

        [Header(("Mobile UI"))]
        [SerializeField] private GameObject _mobileControlsContainer;

        private bool _isMovementEnabled = true;
        private Vector2 _virtualInput;

        // Global switch to freeze/unfreeze player input
        public void SetMovementEnabled(bool enabled)
        {
            _isMovementEnabled = enabled;
            if (!enabled)
            {
                MovementInput = Vector2.zero;
                _virtualInput = Vector2.zero; // Reset to prevent sticking
            }
             
            // Toggle the mobile buttons on/off based on if we can move
            if (_mobileControlsContainer != null)
            {
                _mobileControlsContainer.SetActive(enabled);
            }
        }
         
        public void AddVirtualInput(Vector2 direction) => _virtualInput += direction;
        public void RemoveVirtualInput(Vector2 direction) => _virtualInput -= direction;
        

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
                    
                // Combine physical keyboard input with virtual on-screen input
                Vector2 combinedInput = new Vector2(x, y) + _virtualInput;
                MovementInput = combinedInput.normalized;
            }
            else
            {
                MovementInput = Vector2.zero;
            }
        }
    }
}
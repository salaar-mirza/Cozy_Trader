using System;
using UnityEngine;

namespace Core.Services
{
    public class InputService : MonoBehaviour, IService
    {
        // --- Public Events & Properties ---
        public event Action OnToggleInventory;
        public event Action OnCloseUI;

        public Vector2 MovementInput { get; private set; }

        // --- Serialized Fields ---
        [Header("Mobile UI")]
        [SerializeField] private GameObject _mobileControlsContainer;

        // --- Private Fields ---
        private bool _isMovementEnabled = true;
        private Vector2 _virtualInput;

        // --- Unity Lifecycle ---
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                OnToggleInventory?.Invoke();
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                OnCloseUI?.Invoke();
            }

            if (_isMovementEnabled)
            {
                float x = Input.GetAxisRaw("Horizontal");
                float y = Input.GetAxisRaw("Vertical");
                    
                Vector2 combinedInput = new Vector2(x, y) + _virtualInput;
                MovementInput = combinedInput.normalized;
            }
            else
            {
                MovementInput = Vector2.zero;
            }
        }

        // --- Public Methods ---
        public void SetMovementEnabled(bool enabled)
        {
            _isMovementEnabled = enabled;
            if (!enabled)
            {
                MovementInput = Vector2.zero;
                _virtualInput = Vector2.zero; 
            }
             
            if (_mobileControlsContainer != null)
            {
                _mobileControlsContainer.SetActive(enabled);
            }
        }
         
        public void AddVirtualInput(Vector2 direction) => _virtualInput += direction;
        
        public void RemoveVirtualInput(Vector2 direction) => _virtualInput -= direction;
    }
}
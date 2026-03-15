using UnityEngine;
using Core.Services;

namespace Modules.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        // --- Serialized Fields ---
        [Header("Settings")]
        [SerializeField] private float _moveSpeed = 5f;

        // --- Private Fields ---
        private Rigidbody2D _rb;
        private Vector2 _movementInput;
        private InputService _inputService;

        // --- Unity Lifecycle ---
        private void Start()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale = 0f; // Top-down, no gravity
            _rb.freezeRotation = true; // Prevent spinning
            _inputService = GameService.Get<InputService>();
        }

        private void Update()
        {
            if (_inputService != null)
            {
                _movementInput = _inputService.MovementInput;
            }
        }

        private void FixedUpdate()
        {
            _rb.velocity = _movementInput * _moveSpeed;
        }
    }
}
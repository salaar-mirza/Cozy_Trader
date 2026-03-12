using UnityEngine;
using Core.Services;

namespace Modules.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float _moveSpeed = 5f;

        private Rigidbody2D _rb;
        private Vector2 _movementInput;
        private InputService _inputService;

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

        // Note: SetMovementEnabled logic is now handled inside InputService.
        // InputService.MovementInput will return Vector2.zero if movement is disabled.
    }
}
using UnityEngine;

namespace Modules.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float _moveSpeed = 5f;

        private Rigidbody2D _rb;
        private Vector2 _movementInput;
        private bool _canMove = true;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale = 0f; // Top-down, no gravity
            _rb.freezeRotation = true; // Prevent spinning
        }

        private void Update()
        {
            if (!_canMove)
            {
                _movementInput = Vector2.zero;
                return;
            }

            float x = Input.GetAxisRaw("Horizontal");
            float y = Input.GetAxisRaw("Vertical");
            _movementInput = new Vector2(x, y).normalized;
        }

        private void FixedUpdate()
        {
            _rb.velocity = _movementInput * _moveSpeed;
        }

        public void SetMovementEnabled(bool isEnabled)
        {
            _canMove = isEnabled;
            if (!isEnabled) _rb.velocity = Vector2.zero;
        }
    }
}
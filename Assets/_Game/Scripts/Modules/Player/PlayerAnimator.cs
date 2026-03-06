using UnityEngine;

namespace Modules.Player
{
    public class PlayerAnimator : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Rigidbody2D _rb;
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField] private Animator _animator;
        [SerializeField] private Transform _visualsTransform; // Assign the Child 'Visuals' object here

        [Header("Settings")]
        [SerializeField] private float _bobSpeed = 10f;
        [SerializeField] private float _bobAmount = 0.05f;
        [SerializeField] private float _tiltAmount = 5f;

        // Hashing parameter names is more performant than using strings every frame.
        private readonly int _hashHorizontal = Animator.StringToHash("Horizontal");
        private readonly int _hashVertical = Animator.StringToHash("Vertical");
        private readonly int _hashSpeed = Animator.StringToHash("Speed");

        // To remember the last direction for correct idle state
        private float _lastHorizontal;
        private float _lastVertical;

        private float _defaultY;
        private float _timer;

        private void Awake()
        {
            if (_visualsTransform != null)
                _defaultY = _visualsTransform.localPosition.y;
        }

        private void Update()
        {
            if (_rb == null || _animator == null || _visualsTransform == null) return;

            Vector2 velocity = _rb.velocity;
            float speed = velocity.magnitude;

            // If moving, update the direction. If not, use the last known direction for idle.
            if (speed > 0.1f)
            {
                _lastHorizontal = velocity.x;
                _lastVertical = velocity.y;
            }

            // Set the parameters for the Animator Controller
            // We use the raw velocity values to determine the primary direction.
            _animator.SetFloat(_hashHorizontal, _lastHorizontal);
            _animator.SetFloat(_hashVertical, _lastVertical);
            _animator.SetFloat(_hashSpeed, speed);

            // Handle Bobbing & Tilting (Procedural Animation)
            if (speed > 0.1f)
            {
                _timer += Time.deltaTime * _bobSpeed;
                
                // Bob Up and Down (Sin Wave)
                float newY = _defaultY + Mathf.Abs(Mathf.Sin(_timer)) * _bobAmount;
                
                // Tilt Left and Right (Cos Wave)
                float rotZ = Mathf.Cos(_timer) * _tiltAmount;

                _visualsTransform.localPosition = new Vector3(_visualsTransform.localPosition.x, newY, 0);
                _visualsTransform.localRotation = Quaternion.Euler(0, 0, rotZ);
            }
            else
            {
                // Reset to Idle position smoothly
                _timer = 0;
                _visualsTransform.localPosition = Vector3.Lerp(_visualsTransform.localPosition, new Vector3(_visualsTransform.localPosition.x, _defaultY, 0), Time.deltaTime * 10f);
                _visualsTransform.localRotation = Quaternion.Lerp(_visualsTransform.localRotation, Quaternion.identity, Time.deltaTime * 10f);
            }
        }
    }
}
using System.Collections;
using UnityEngine;

namespace Modules.World
{
    public class FloatingObject : MonoBehaviour
    {
        // --- Serialized Fields ---
        [Header("Animation Settings")]
        [SerializeField] private float _jumpHeight = 0.5f;
        [SerializeField] private float _duration = 0.6f;
        [SerializeField] private float _interval = 4f;

        [Header("Shadow Settings")]
        [SerializeField] private Transform _shadowTransform;
        [SerializeField] private Vector3 _minShadowScale = new Vector3(0.5f, 0.5f, 1f);
        [SerializeField] private Vector3 _maxShadowScale = Vector3.one;
        
        // --- Private Fields ---
        private Vector3 _initialLocalPos;
        private Quaternion _initialLocalRot;

        // --- Unity Lifecycle ---
        private void Awake()
        {
            _initialLocalPos = transform.localPosition;
            _initialLocalRot = transform.localRotation;
        }

        private void OnEnable()
        {
            // Reset position/rotation in case it was mid-animation when disabled
            transform.localPosition = _initialLocalPos;
            transform.localRotation = _initialLocalRot;
            
            StartCoroutine(AnimationLoop());
        }

        // --- Private Methods ---
        private IEnumerator AnimationLoop()
        {
            // Random start delay so items don't all jump in perfect unison
            yield return new WaitForSeconds(Random.Range(0f, 2f));

            while (true)
            {
                yield return new WaitForSeconds(_interval);

                float timer = 0f;
                while (timer < _duration)
                {
                    timer += Time.deltaTime;
                    float t = timer / _duration;

                    // Jump Logic: Parabola (0 -> 1 -> 0) using Sin(Pi * t)
                    float height = Mathf.Sin(t * Mathf.PI) * _jumpHeight;
                    transform.localPosition = _initialLocalPos + Vector3.up * height;

                    if (_shadowTransform != null)
                    {
                        // When height is max, t_shadow is 0 (min scale). When height is 0, t_shadow is 1 (max scale).
                        // Clamp to ensure it never goes below 0 or above 1 due to floating point errors
                        float ratio = Mathf.Clamp01(height / _jumpHeight);
                        float t_shadow = 1f - ratio;
                        _shadowTransform.localScale = Vector3.Lerp(_minShadowScale, _maxShadowScale, t_shadow);
                    }

                    // Spin Logic: Rotate 360 around Y axis (Coin flip effect)
                    float angle = Mathf.Lerp(0f, 360f, t);
                    transform.localRotation = Quaternion.Euler(0f, angle, 0f);

                    yield return null;
                }

                // Ensure we land exactly where we started
                transform.localPosition = _initialLocalPos;
                transform.localRotation = _initialLocalRot;
                if (_shadowTransform != null)
                {
                    _shadowTransform.localScale = _maxShadowScale;
                }
            }
        }
    }
}
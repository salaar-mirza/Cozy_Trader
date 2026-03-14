using UnityEngine;
using UnityEngine.EventSystems;

namespace Core.Services
{
    public class VirtualButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [Tooltip("The direction this button represents (e.g., Up is 0, 1)")]
        [SerializeField] private Vector2 _direction;
        
        private InputService _inputService;
        private bool _isPressed;

        private void Start()
        {
            _inputService = GameService.Get<InputService>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _isPressed = true;
            _inputService?.AddVirtualInput(_direction);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            ReleaseButton();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            // Ensures the player doesn't get stuck moving if they drag their finger off the button
            ReleaseButton();
        }

        private void ReleaseButton()
        {
            if (_isPressed)
            {
                _isPressed = false;
                _inputService?.RemoveVirtualInput(_direction);
            }
        }
    }
}
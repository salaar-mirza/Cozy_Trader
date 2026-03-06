using UnityEngine;

namespace Modules.World
{
    [RequireComponent(typeof(Collider2D))]
    public class TeleportTrigger : MonoBehaviour
    {
        [Header("Destination")]
        [Tooltip("Where the Player should appear in the new room.")]
        [SerializeField] private Transform _playerSpawnPoint;

        [Tooltip("The Camera Zone for the new room.")]
        [SerializeField] private CameraZone _targetCameraZone;

        private CameraController _cameraController;

        private void Start()
        {
            // Find the camera controller in the scene
            if (Camera.main != null)
            {
                _cameraController = Camera.main.GetComponent<CameraController>();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                // 1. Move Player
                other.transform.position = _playerSpawnPoint.position;

                // 2. Move Camera
                if (_cameraController != null && _targetCameraZone != null)
                {
                    _cameraController.TransitionToZone(_targetCameraZone);
                }
            }
        }
    }
}
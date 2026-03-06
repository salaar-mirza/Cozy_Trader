using UnityEngine;

namespace Modules.World
{
    [RequireComponent(typeof(Camera))]
    public class CameraController : MonoBehaviour
    {
        private Camera _cam;

        private void Awake()
        {
            _cam = GetComponent<Camera>();
        }

        public void TransitionToZone(CameraZone zone)
        {
            if (zone == null) return;

            // 1. Move Camera to the zone's center (keeping Z at -10 to see 2D objects)
            Vector3 newPos = zone.transform.position;
            newPos.z = -10f; 
            transform.position = newPos;

            // 2. Adjust Size (Allows zooming in for small rooms like houses)
            _cam.orthographicSize = zone.CameraSize;
        }
    }
}
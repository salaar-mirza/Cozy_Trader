using UnityEngine;
using Core.Data;

namespace Modules.World
{
    public class CameraZone : MonoBehaviour
    {
        [Tooltip("The Orthographic Size for the camera in this zone. Default is 5.4 for 1080p at 100 PPU.")]
        public float CameraSize = 5.4f; 
        
        [Tooltip("The background music to play when entering this zone.")]
        public SoundID BackgroundMusicID = SoundID.None;

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.cyan;
            // Draw a wire frame representing the 16:9 aspect ratio at the given size
            // Height = Size * 2
            float height = CameraSize * 2;
            float width = height * (16f / 9f);
            
            Gizmos.DrawWireCube(transform.position, new Vector3(width, height, 0));
        }
    }
}
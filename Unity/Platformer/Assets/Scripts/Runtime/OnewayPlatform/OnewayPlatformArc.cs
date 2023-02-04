using UnityEngine;

namespace Platformer
{
    public class OnewayPlatformArc : MonoBehaviour
    {
        public const float DefaultSurfaceArc = 180;
        public const float DefaultSurfaceArcHalfZ = 0;
    
        [SerializeField]
        private float surfaceArc = DefaultSurfaceArc;
    
        private float surfaceArcHalfZ;
    
        private void Awake()
        {
            surfaceArcHalfZ = Mathf.Cos(surfaceArc * 0.5f * Mathf.Deg2Rad);
        }
    
        public float GetSurfaceArc()
        {
            return surfaceArc;
        }
    
        public float GetSurfaceArcZ()
        {
            return surfaceArcHalfZ;
        }
    
        public static bool CheckLandingArc(Vector3 direction, Vector3 up, float arcZ)
        {
            return Vector3.Dot(direction, up) >= arcZ;
        }
    }
}

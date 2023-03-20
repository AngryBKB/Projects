using UnityEngine;

namespace Platformer
{
    public struct WaterInfo
    {
        public Collider collider;
        public float submergence;
        public float prevSubmergence;
    
        public void Clear()
        {
            collider = null;
            submergence = 0;
            prevSubmergence = 0;
        }
    }
}

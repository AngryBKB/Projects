using UnityEngine;

namespace Platformer
{
    public struct LedgeInfo
    {
        public bool isStable;
        public Vector3 normal;
        public Vector3 ledgeDirection;
        public float ledgeDistance;
        public bool isInLedge;
    }
}

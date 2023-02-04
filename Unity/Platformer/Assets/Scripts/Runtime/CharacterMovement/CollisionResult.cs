using UnityEngine;

namespace Platformer
{
    public struct CollisionResult
    {
        public Collider collider;
        public Vector3 normal;
        public Vector3 point;
        public bool isStable;
        public Vector3 velocity;
        public Vector3 otherVelocity;
    }
}

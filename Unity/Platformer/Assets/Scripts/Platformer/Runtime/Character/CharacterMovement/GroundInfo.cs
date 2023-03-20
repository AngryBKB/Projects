using UnityEngine;

namespace Platformer
{
    public struct GroundInfo
    {
        public bool isOnGround;
        public bool isStableGround;
        public Vector3 point;
        public float distance;
        public Vector3 normal;
        public Collider collider;
        
        public Rigidbody platform;
        public Vector3 localPosition;
        public Quaternion rotation;
        public Vector3 velocity;
        
        public bool isInLedge;
        public float ledgeDistance;
        public Vector3 ledgeDirection;
    
        public void SetFrom(in RaycastHit raycastHit)
        {
            point = raycastHit.point;
            distance = raycastHit.distance;
            normal = raycastHit.normal;
            collider = raycastHit.collider;
            isOnGround = collider != null;
        }
    
        public void SetLedgeInfo(in LedgeInfo info)
        {
            isStableGround = info.isStable;
            normal = info.normal;
            isInLedge = info.isInLedge;
            ledgeDistance = info.ledgeDistance;
            ledgeDirection = info.ledgeDirection;
        }
    
        public void Clear()
        {
            isOnGround = false;
            isStableGround = false;
            point = Vector3.zero;
            distance = 0;
            normal = Vector3.zero;
            collider = null;
            platform = null;
            localPosition = Vector3.zero;
            rotation = Quaternion.identity;
            velocity = Vector3.zero;
            isInLedge = false;
            ledgeDistance = 0;
            ledgeDirection = Vector3.zero;
        }
    }
}

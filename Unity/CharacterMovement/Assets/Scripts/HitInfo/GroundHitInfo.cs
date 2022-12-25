using UnityEngine;

public struct GroundHitInfo
{
    public bool isOnGround;
    public bool isOnStableGround;
    public Vector3 point;
    public Vector3 normal;
    public float distance;
    public Collider collider;

    public void SetFrom(RaycastHit raycastHit)
    {
        point = raycastHit.point;
        normal = raycastHit.normal;
        distance = raycastHit.distance;
        collider = raycastHit.collider;
        isOnGround = collider != null;
    }

    public void Clear()
    {
        isOnGround = false;
        isOnStableGround = false;
        point = Vector3.zero;
        normal = Vector3.zero;
        distance = 0;
        collider = null;
    }
}
using UnityEngine;

public struct GroundHitInfo
{
    public bool isOnGround;
    public bool isStableGround;
    public Vector3 point;
    public Vector3 normal;
    public float distance;
    public Collider collider;
    
    public bool isOnLedgeEmptySide;
    public bool isStableInLedgeDistance;
    public Vector3 ledgeDirection;

    public void SetFrom(in RaycastHit raycastHit)
    {
        point = raycastHit.point;
        normal = raycastHit.normal;
        distance = raycastHit.distance;
        collider = raycastHit.collider;
        isOnGround = collider != null;
    }

    public void SetStepLedgeInfo(in StepLedgeHitInfo info)
    {
        isStableGround = info.isStable;
        normal = info.normal;
        isOnLedgeEmptySide = info.isOnLedgeEmptySide;
        isStableInLedgeDistance = info.isStableInDistance;
        ledgeDirection = info.ledgeDirection;
    }

    public void Clear()
    {
        isOnGround = false;
        isStableGround = false;
        point = Vector3.zero;
        normal = Vector3.zero;
        distance = 0;
        collider = null;
        isOnLedgeEmptySide = false;
        isStableInLedgeDistance = false;
        ledgeDirection = Vector3.zero;
    }
}
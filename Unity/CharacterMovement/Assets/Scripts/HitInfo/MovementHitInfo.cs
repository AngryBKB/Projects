using UnityEngine;

public struct MovementHitInfo
{
    public bool isOnGround;
    public bool isStableGround;
    public Vector3 normal;
    public bool isOnLedgeEmptySide;
    public Vector3 ledgeDirection;

    public void SetFrom(in RaycastHit hit)
    {
        normal = hit.normal;
        isOnGround = true;
    }
    
    public void SetLedgeInfo(in LedgeHitInfo info)
    {
        isStableGround = info.isStable;
        isOnLedgeEmptySide = info.isOnLedgeEmptySide;
        ledgeDirection = info.direction;
    }

    public void Clear()
    {
        isOnGround = false;
        isStableGround = false;
        normal = Vector3.zero;
        isOnLedgeEmptySide = false;
        ledgeDirection = Vector3.zero;
    }
}
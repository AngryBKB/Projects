using UnityEngine;

public struct MovementHitInfo
{
    public bool isOnGround;
    public bool isStableGround;
    public Vector3 normal;
    public bool isOnStep;
    public bool isOnLedgeEmptySide;
    public Vector3 ledgeDirection;

    public void SetFrom(in RaycastHit hit)
    {
        normal = hit.normal;
        isOnGround = true;
    }
    
    public void SetStepLedgeInfo(in StepLedgeHitInfo info)
    {
        isStableGround = info.isStable;
        isOnStep = info.isOnStep;
        isOnLedgeEmptySide = info.isOnLedgeEmptySide;
        ledgeDirection = info.ledgeDirection;
    }

    public void Clear()
    {
        isOnGround = false;
        isStableGround = false;
        normal = Vector3.zero;
        isOnStep = false;
        isOnLedgeEmptySide = false;
        ledgeDirection = Vector3.zero;
    }
}
using UnityEngine;

public struct StepLedgeHitInfo
{
    public bool isStable;
    public Vector3 normal;
    public Vector3 ledgeDirection;
    public float ledgeDistance;
    public bool isStableInDistance;
    public bool isOnLedgeEmptySide;
    public bool isOnStep;
    public float stepHeight;
    public Vector3 stepPoint;
}
using UnityEngine;

public struct LedgeHitInfo
{
    public bool isStable;
    public Vector3 normal;
    public Vector3 direction;
    public float ledgeDistance;
    public bool isStableInDistance;
    public bool isOnLedgeEmptySide;
}
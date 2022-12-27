using UnityEngine;

public struct MovementHitInfo
{
    public bool isOnGround;
    public bool isStableGround;
    public Vector3 normal;

    public void SetFrom(RaycastHit hit)
    {
        normal = hit.normal;
        isOnGround = true;
    }

    public void Clear()
    {
        isOnGround = false;
        isStableGround = false;
        normal = Vector3.zero;
    }
}
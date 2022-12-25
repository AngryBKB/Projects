using UnityEngine;

public struct MovementHitInfo
{
    public bool isOnGround;
    public bool isOnStableGround;
    public Vector3 normal;
    public float hitTime;
    public Collider collider;

    public void SetFrom(RaycastHit hit)
    {
        normal = hit.normal;
        isOnGround = true;
        collider = hit.collider;
    }

    public void Clear()
    {
        isOnGround = false;
        isOnStableGround = false;
        normal = Vector3.zero;
        hitTime = 0;
    }
}
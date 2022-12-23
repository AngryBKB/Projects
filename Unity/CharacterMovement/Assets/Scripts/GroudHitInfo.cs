using UnityEngine;

public struct GroudHitInfo
{
    public bool isOnGround { get; private set; }
    public Vector3 point { get; private set; }
    public Vector3 normal { get; private set; }
    public float distance { get; private set; }
    public Collider collider { get; private set; }
    public Rigidbody rigidbody { get; private set; }

    public void SetFrom(RaycastHit raycastHit)
    {
        point = raycastHit.point;
        normal = raycastHit.normal;
        distance = raycastHit.distance;
        collider = raycastHit.collider;
        rigidbody = raycastHit.rigidbody;
        isOnGround = collider != null;
    }

    public void Clear()
    {
        isOnGround = false;
        point = Vector3.zero;
        normal = Vector3.zero;
        distance = 0;
        collider = null;
        rigidbody = null;
    }
}
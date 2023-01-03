using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PhysicsMover : PhysicsSimulator
{
    protected Rigidbody cachedRigidbody;
    
    public override int priority
    {
        get
        {
            return 100;
        }
    }

    protected virtual void Start()
    {
        cachedRigidbody = GetComponent<Rigidbody>();
        cachedRigidbody.useGravity = false;
        cachedRigidbody.isKinematic = true;
        cachedRigidbody.angularDrag = 0;
    }

    public virtual Vector3 velocity { get; protected set; }
    public virtual Vector3 angularVelocity { get; protected set; }
    
    protected void UpdateVelocity(Vector3 deltaPosition, float deltaTime)
    {
        velocity = deltaPosition / deltaTime;
    }
    
    protected void UpdateAngularVelocity(Vector3 deltaRotation, float deltaTime)
    {
        angularVelocity = deltaRotation * (Mathf.Deg2Rad / deltaTime);
    }

    protected void UpdateVelocity(Vector3 deltaPosition, Vector3 deltaRotation, float deltaTime)
    {
        velocity = deltaPosition / deltaTime;
        angularVelocity = deltaRotation * (Mathf.Deg2Rad / deltaTime);
    }
}
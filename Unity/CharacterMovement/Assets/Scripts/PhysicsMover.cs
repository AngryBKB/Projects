using UnityEngine;

public class PhysicsMover : PhysicsSimulator
{
    public override int priority
    {
        get
        {
            return 100;
        }
    }
    
    public virtual Vector3 velocity { get; protected set; }
    public virtual Vector3 angularVelocity { get; protected set; }
    
    protected void UpdateVelocity(Vector3 deltaPosition, Quaternion deltaRotation, float deltaTime)
    {
        velocity = deltaPosition / deltaTime;
        angularVelocity = Mathf.Deg2Rad / deltaTime * deltaRotation.eulerAngles;
    }
}
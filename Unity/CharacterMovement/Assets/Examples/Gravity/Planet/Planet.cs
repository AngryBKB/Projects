using UnityEngine;

public class Planet : PhysicsMover
{
    [SerializeField]
    private Vector3 orbitAxis = Vector3.forward;
    
    [SerializeField]
    private float orbitSpeed = 2;

    private CharacterMovement movement;

    public override int priority
    {
        get
        {
            return 200;
        }
    }

    public override void Simulate()
    {
        var deltaRotation = orbitAxis.normalized * (deltaTime * orbitSpeed);
        cachedRigidbody.rotation *= Quaternion.Euler(deltaRotation);
        UpdateAngularVelocity(deltaRotation);
    }

    public Vector3 GetPosition()
    {
        return cachedRigidbody.position;
    }
}
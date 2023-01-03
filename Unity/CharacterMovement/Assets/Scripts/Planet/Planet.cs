using UnityEngine;

public class Planet : PhysicsMover
{
    [SerializeField]
    private float gravityStrength = 20;
    [SerializeField]
    private Vector3 orbitAxis = Vector3.forward;
    [SerializeField]
    private float orbitSpeed = 2;
    
    private Vector3 savedGravity;
    private CharacterMovement movement;

    public override int priority
    {
        get
        {
            return 200;
        }
    }

    public override void Simulate(float deltaTime)
    {
        var deltaRotation = orbitAxis.normalized * (deltaTime * orbitSpeed);
        cachedRigidbody.rotation *= Quaternion.Euler(deltaRotation);
        UpdateAngularVelocity(deltaRotation, deltaTime);
        
        if (movement != null)
        {
            movement.SetGravity((cachedRigidbody.position - movement.GetRigidbody().position).normalized * gravityStrength);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (movement == null)
        {
            movement = other.GetComponent<CharacterMovement>();
            if (movement != null)
            {
                savedGravity = movement.GetGravity();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        var otherMovement = other.GetComponent<CharacterMovement>();
        if (otherMovement != null && otherMovement == movement)
        {
            otherMovement.SetGravity(savedGravity);
            movement = null;
        }
    }
}
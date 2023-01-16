using UnityEngine;

public class GravityZone : PhysicsVolume
{
    [SerializeField]
    protected float strength = 9.81f;
    
    [SerializeField]
    protected Vector3 direction = Vector3.down;
    
    public virtual Vector3 GetGravity(Vector3 position)
    {
        return direction * strength;
    }

    public virtual float GetGravityStrength(Vector3 position)
    {
        return strength;
    }

    public virtual Vector3 GetGravityDirection(Vector3 position)
    {
        return direction;
    }

    protected override void OnTriggerEnter(Collider other)
    {
        var gravity = other.GetComponent<Gravity>();
        if (gravity != null)
        {
            gravity.RegisterGravityZone(this);
        }
    }

    protected override void OnTriggerExit(Collider other)
    {
        var gravity = other.GetComponent<Gravity>();
        if (gravity != null)
        {
            gravity.UnregisterGravityZone(this);
        }
    }
}
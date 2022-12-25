using UnityEngine;

public class PhysicsSimulator : MonoBehaviour
{
    public virtual int priority
    {
        get
        {
            return 0;
        }
    }
    
    protected virtual void OnEnable()
    {
        PhysicsSimulateSystem.EnsureCreation();
        PhysicsSimulateSystem.RegisterPhysicsSimulator(this);
    }

    public virtual void Simulate(float deltaTime)
    {
        
    }

    public virtual void LateSimulate(float deltaTime)
    {
        
    }

    protected virtual void OnDisable()
    {
        PhysicsSimulateSystem.UnregisterPhysicsSimulator(this);
    }
}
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

    protected float deltaTime;
    
    protected virtual void OnEnable()
    {
        PhysicsSimulateSystem.RegisterPhysicsSimulator(this);
    }

    public void SetDeltaTime(float newDeltaTime)
    {
        deltaTime = newDeltaTime;
    }

    public virtual void Simulate()
    {
        
    }

    public virtual void LateSimulate()
    {
        
    }

    protected virtual void OnDisable()
    {
        PhysicsSimulateSystem.UnregisterPhysicsSimulator(this);
    }
}
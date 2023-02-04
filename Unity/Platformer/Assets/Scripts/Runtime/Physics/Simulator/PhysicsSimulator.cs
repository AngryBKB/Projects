using UnityEngine;

namespace Platformer
{
    public class PhysicsSimulator : MonoBehaviour, ISimulator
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
            PhysicsSimulateSystem.Register(this);
        }
    
        public virtual void Simulate(float deltaTime)
        {
            
        }
    
        protected virtual void OnDisable()
        {
            PhysicsSimulateSystem.Unregister(this);
        }
    }
}

using UnityEngine;

namespace Platformer
{
    public class PhysicsLateSimulator: MonoBehaviour, ILateSimulator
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
    
        public virtual void LateSimulate(float deltaTime)
        {
            
        }
    
        protected virtual void OnDisable()
        {
            PhysicsSimulateSystem.Unregister(this);
        }
    }
}

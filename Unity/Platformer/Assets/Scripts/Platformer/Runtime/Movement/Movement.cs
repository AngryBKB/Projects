using UnityEngine;

namespace Platformer
{
    public class Movement : PhysicsLateSimulator
    {
        protected Vector3 velocity;
    
        protected virtual void Awake()
        {
            
        }
    
        protected virtual void OnDestroy()
        {
            
        }
        
        public virtual void SetPosition(Vector3 position)
        {
            transform.position = position;
        }
        
        public virtual Vector3 GetPosition()
        {
            return transform.position;
        }
    
        public virtual void SetVelocity(Vector3 newVelocity)
        {
            velocity = newVelocity;
        }
    
        public virtual Vector3 GetVelocity()
        {
            return velocity;
        }
    
        public void RedirectionVelocity(Vector3 direction)
        {
            velocity = direction * Vector3.Magnitude(velocity);
        }
    }
}

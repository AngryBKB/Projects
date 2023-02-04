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
    
        public void SetVelocity(Vector3 newVelocity)
        {
            velocity = newVelocity;
        }
    
        public Vector3 GetVelocity()
        {
            return velocity;
        }
    
        public void RedirectionVelocity(Vector3 direction)
        {
            velocity = direction * velocity.magnitude;
        }
    }
}

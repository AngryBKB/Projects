using UnityEngine;

namespace Platformer
{
    public class Movement : MonoBehaviour
    {
        protected Vector3 velocity;

        public virtual Vector3 Position
        {
            get
            {
                return transform.position;
            }
            set
            {
                transform.position = value;
            }
        }

        public virtual Vector3 Velocity
        {
            get
            {
                return velocity;
            }
            set
            {
                velocity = value;
            }
        }
    
        protected virtual void Awake()
        {
            
        }

        public virtual void Move(float deltaTime)
        {
            
        }
    
        protected virtual void OnDestroy()
        {
            
        }
        
        // public virtual void SetPosition(Vector3 position)
        // {
        //     transform.position = position;
        // }
        //
        // public virtual Vector3 GetPosition()
        // {
        //     return transform.position;
        // }
        //
        // public virtual void SetVelocity(Vector3 newVelocity)
        // {
        //     velocity = newVelocity;
        // }
        //
        // public virtual Vector3 GetVelocity()
        // {
        //     return velocity;
        // }
    
        public void RedirectionVelocity(Vector3 direction)
        {
            velocity = direction * Vector3.Magnitude(velocity);
        }
    }
}

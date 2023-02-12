using UnityEngine;

namespace Platformer
{
    [DisallowMultipleComponent]
    public class Movement : MonoBehaviour
    {
        protected Vector3 velocity;

        protected virtual void Awake()
        {
            
        }

        protected virtual void Start()
        {
            
        }

        public virtual void Move(float deltaTime)
        {
            
        }
    
        protected virtual void OnDestroy()
        {
            
        }
        
        public virtual void SetPosition(Vector3 value)
        {
            transform.position = value;
        }
        
        public virtual Vector3 GetPosition()
        {
            return transform.position;
        }
        
        public virtual void SetVelocity(Vector3 value)
        {
            velocity = value;
        }
        
        public virtual Vector3 GetVelocity()
        {
            return velocity;
        }
    
        public void OrientVelocity(Vector3 direction)
        {
            var sqrMagnitude = Vector3.SqrMagnitude(velocity);
            if (Math.IsNotZero(sqrMagnitude))
            {
                velocity = direction * Mathf.Sqrt(sqrMagnitude);
            }
        }
    }
}

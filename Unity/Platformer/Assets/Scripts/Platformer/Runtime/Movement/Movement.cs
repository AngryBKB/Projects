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
        
        public virtual Vector3 GetPosition()
        {
            return transform.position;
        }
        
        public virtual void SetPosition(Vector3 value)
        {
            transform.position = value;
        }

        public virtual Quaternion GetRotation()
        {
            return transform.rotation;
        }

        public virtual void SetRotation(Quaternion value)
        {
            transform.rotation = value;
        }

        public virtual Vector3 GetVelocity()
        {
            return velocity;
        }

        public virtual float GetSpeed()
        {
            return Vector3.Magnitude(velocity);
        }
        
        public virtual void SetVelocity(Vector3 value)
        {
            velocity = value;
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

using UnityEngine;

namespace Platformer
{
    [DisallowMultipleComponent]
    public class Movement : MonoBehaviour
    {
        protected Vector3 velocity;
        protected Vector3 prevVelocity;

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

        public virtual void SetPositionAndRotation(Vector3 position, Quaternion rotation)
        {
            transform.SetPositionAndRotation(position, rotation);
        }

        public virtual Vector3 GetVelocity()
        {
            return velocity;
        }

        public virtual Vector3 GetPrevVelocity()
        {
            return prevVelocity;
        }

        public virtual float GetSpeed()
        {
            return Vector3.Magnitude(velocity);
        }
        
        public virtual float GetLateralSpeed()
        {
            return Vector3.Magnitude(Vector3.ProjectOnPlane(velocity, Vector3.up));
        }
        
        public virtual void SetVelocity(Vector3 value)
        {
            velocity = value;
        }

        public virtual void RequestMove(Vector3 moveVelocity)
        {
            velocity = moveVelocity;
        }

        public virtual void StopMovement()
        {
            velocity = Vector3.zero;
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

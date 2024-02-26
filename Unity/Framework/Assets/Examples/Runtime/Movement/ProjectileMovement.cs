using UnityEngine;

namespace Examples.Movement
{
    public class ProjectileMovement : MonoBehaviour
    {
        [SerializeField]
        private bool enableSimulation = true;
        
        [SerializeField]
        private Vector3 velocity;

        [SerializeField]
        private float initialSpeed = 5;
        
        [SerializeField]
        private float maxSpeed;
        
        [SerializeField]
        private bool enableGravity;

        [SerializeField]
        private Vector3 gravity = new Vector3(0, -9.8f, 0);

        [SerializeField]
        private float gravityScale = 1;
        
        [SerializeField]
        private bool isHomingProjectile;

        [SerializeField]
        private float homingAccelerationMagnitude;

        [SerializeField]
        private Transform homingTargetComponent;

        [SerializeField]
        private Vector3 homingTargetPosition;

        private Transform cachedTransform;

        private void Awake()
        {
            cachedTransform = transform;
        }

        private void Start()
        {
            if (velocity.sqrMagnitude > 0)
            {
                if (initialSpeed > 0)
                {
                    velocity = velocity.normalized * initialSpeed;
                }
            }
        }

        private void Update()
        {
            if (!enableSimulation)
            {
                return;
            }
            
            var oldVelocity = velocity;
            
            var deltaTime = Time.deltaTime;
            ComputeVelocity(deltaTime);
            
            var delta = ComputeMoveDelta(oldVelocity, deltaTime);

            cachedTransform.position += delta;
        }

        private Vector3 ComputeMoveDelta(Vector3 oldVelocty, float deltaTime)
        {
            return oldVelocty * deltaTime + (velocity - oldVelocty) * (0.5f * deltaTime);
        }

        private void ComputeVelocity(float deltaTime)
        {
            var acceleration = Vector3.zero;
            acceleration += GetGravity();

            if (isHomingProjectile)
            {
                acceleration += ComputeHomingAcceleration(deltaTime);
            }

            velocity += acceleration * deltaTime;
            LimitVelocity();
        }

        private Vector3 ComputeHomingAcceleration(float deltaTime)
        {
            Vector3 homingNormal;
            if (homingTargetComponent != null)
            {
                homingNormal = (homingTargetComponent.position - cachedTransform.position).normalized;
            }
            else
            {
                homingNormal = (homingTargetPosition - cachedTransform.position).normalized;
            }

            return homingNormal * homingAccelerationMagnitude;
        }

        private void LimitVelocity()
        {
            if (maxSpeed > 0)
            {
                velocity = Vector3.ClampMagnitude(velocity, maxSpeed);
            }
        }

        public Vector3 GetGravity()
        {
            if (enableGravity)
            {
                return gravity * gravityScale;
            }
            
            return Vector3.zero;
        }
    }
}
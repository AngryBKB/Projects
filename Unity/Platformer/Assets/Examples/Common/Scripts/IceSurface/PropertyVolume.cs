using UnityEngine;

namespace Platformer.Example
{
    public class PropertyVolume : Volume
    {
        [SerializeField, Min(0)]
        private float maxSpeed;
        
        [SerializeField, Min(0)]
        private float maxAcceleration;
        
        [SerializeField, Min(0)]
        private float deceleration;
        
        [SerializeField, Min(0)]
        private float friction;
        
        private float savedMaxSpeed;
        private float savedMaxAcceleration;
        private float savedDeceleration;
        private float savedFriction;
        
        protected override void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out CharacterMovement movement))
            {
                savedMaxSpeed = movement.GetMaxWalkSpeed();
                savedMaxAcceleration = movement.GetMaxAcceleration();
                savedDeceleration = movement.GetWalkingDeceleration();
                savedFriction = movement.GetGroundFriction();

                movement.SetMaxWalkSpeed(maxSpeed);
                movement.SetMaxAcceleration(maxAcceleration);
                movement.SetWalkingDeceleration(deceleration);
                movement.SetGroundFriction(friction);
            }
        }
    
        protected override void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent(out CharacterMovement movement))
            {
                movement.SetMaxWalkSpeed(savedMaxSpeed);
                movement.SetMaxAcceleration(savedMaxAcceleration);
                movement.SetWalkingDeceleration(savedDeceleration);
                movement.SetGroundFriction(savedFriction);
            }
        }
    }
}

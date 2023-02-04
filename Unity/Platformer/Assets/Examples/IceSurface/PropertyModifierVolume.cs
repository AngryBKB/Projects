using UnityEngine;

namespace Platformer.Example
{
    public class PropertyModifierVolume : Volume
    {
        [SerializeField]
        private float maxSpeed;
        
        [SerializeField]
        private float maxAcceleration;
        
        [SerializeField]
        private float deceleration;
        
        [SerializeField]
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

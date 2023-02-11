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
                savedMaxSpeed = movement.MaxWalkSpeed;
                savedMaxAcceleration = movement.MaxAcceleration;
                savedDeceleration = movement.WalkingDeceleration;
                savedFriction = movement.GroundFriction;

                movement.MaxWalkSpeed = maxSpeed;
                movement.MaxAcceleration = maxAcceleration;
                movement.WalkingDeceleration = deceleration;
                movement.GroundFriction = friction;

            }
        }
    
        protected override void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent(out CharacterMovement movement))
            {
                movement.MaxWalkSpeed = savedMaxSpeed;
                movement.MaxAcceleration = savedMaxAcceleration;
                movement.WalkingDeceleration = savedDeceleration;
                movement.GroundFriction = savedFriction;
            }
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace Platformer.Example
{
    public class PropertyVolume : Volume
    {
        [SerializeField]
        private PropertyFields propertyFields = new PropertyFields()
        {
            maxSpeed = 7.5f,
            maxAcceleration = 4,
            deceleration = 1,
            friction = 0.2f
        };

        private readonly Dictionary<CharacterMovement, PropertyFields> savedPropertyFields = new Dictionary<CharacterMovement, PropertyFields>();

        protected override void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out CharacterMovement movement))
            {
                var fields = new PropertyFields()
                {
                    maxSpeed = movement.GetMaxWalkSpeed(),
                    maxAcceleration = movement.GetMaxAcceleration(),
                    deceleration = movement.GetWalkingDeceleration(),
                    friction = movement.GetGroundFriction()
                };

                savedPropertyFields[movement] = fields;
                
                movement.SetMaxWalkSpeed(propertyFields.maxSpeed);
                movement.SetMaxAcceleration(propertyFields.maxAcceleration);
                movement.SetWalkingDeceleration(propertyFields.deceleration);
                movement.SetGroundFriction(propertyFields.friction);
            }
        }
    
        protected override void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent(out CharacterMovement movement) && savedPropertyFields.TryGetValue(movement, out var fields))
            {
                movement.SetMaxWalkSpeed(fields.maxSpeed);
                movement.SetMaxAcceleration(fields.maxAcceleration);
                movement.SetWalkingDeceleration(fields.deceleration);
                movement.SetGroundFriction(fields.friction);

                savedPropertyFields.Remove(movement);
            }
        }
    }
}

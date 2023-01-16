// using UnityEngine;
//
// public class WaterZone : PhysicsVolume
// {
//     [SerializeField]
//     private MovementMode movementModeOnLeaveZone = MovementMode.Falling;
//     
//     protected override void OnTriggerEnter(Collider other)
//     {
//         base.OnTriggerEnter(other);
//         var movement = other.GetComponent<CharacterMovement>();
//         if (movement)
//         {
//             movement.SetMovementMode(MovementMode.Swimming);
//         }
//     }
//
//     protected override void OnTriggerExit(Collider other)
//     {
//         base.OnTriggerExit(other);
//         var movement = other.GetComponent<CharacterMovement>();
//         if (movement)
//         {
//             movement.SetMovementMode(movementModeOnLeaveZone);
//         }
//     }
//
//     public MovementMode GetMovementModeOnLeaveZone()
//     {
//         return movementModeOnLeaveZone;
//     }
// }
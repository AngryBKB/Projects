using UnityEngine;

public class WaterZone : PhysicsZone
{
    [SerializeField]
    private MovementMode movementModeOnLeaveZone = MovementMode.Falling;
    
    protected override void OnTriggerEnter(Collider other)
    {
        var movement = other.GetComponent<CharacterMovement>();
        if (movement)
        {
            movement.SetMovementMode(MovementMode.Swimming);
        }
    }

    protected override void OnTriggerExit(Collider other)
    {
        var movement = other.GetComponent<CharacterMovement>();
        if (movement)
        {
            movement.SetMovementMode(movementModeOnLeaveZone);
        }
    }

    public MovementMode GetMovementmodeOnLeaveZone()
    {
        return movementModeOnLeaveZone;
    }
}
using UnityEngine;

public class WaterArea : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        var movement = other.GetComponent<CharacterMovement>();
        if (movement)
        {
            movement.SetMovementMode(MovementMode.Swimming);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        var movement = other.GetComponent<CharacterMovement>();
        if (movement)
        {
            movement.SetMovementMode(MovementMode.Falling);
        }
    }
}
using UnityEngine;

public class Character : MonoBehaviour
{
    private CharacterMovement movement;
    private bool pressedJump;
    private Vector3 movementInput;

    private void Awake()
    {
        movement = GetComponent<CharacterMovement>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            pressedJump = true;
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            pressedJump = false;
        }

        var horizontal = Input.GetAxis("Horizontal");
        AddMovementInput(transform.right, horizontal);
        
        var vertical = Input.GetAxis("Vertical");
        AddMovementInput(transform.forward, vertical);
    }

    private void FixedUpdate()
    {
        CheckJumpInput();
        ConsumeMovementInput();
    }

    private void Jump()
    {
        movement.DoJump();
    }

    private void StopJumping()
    {
        
    }

    private void AddMovementInput(Vector3 direction, float value)
    {
        movementInput += direction * value;
    }

    private void CheckJumpInput()
    {
        if (pressedJump)
        {
            if (movement.GetMovementMode() == MovementMode.Walking)
            {
                Jump();
            }
            
            pressedJump = false;
        }
    }

    private void ConsumeMovementInput()
    {
        movement.AddMovement(movementInput);
        movementInput = Vector3.zero;
    }
}
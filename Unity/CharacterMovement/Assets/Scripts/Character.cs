using UnityEngine;

public class Character : MonoBehaviour
{
    [SerializeField]
    private bool overrideInput;
    [SerializeField]
    private Vector3 overrideInputVaue;
    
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

        movementInput.x = Input.GetAxis("Horizontal");
        movementInput.y = Input.GetAxis("RiseAndFall");
        movementInput.z = Input.GetAxis("Vertical");
        if (overrideInput)
        {
            movementInput = overrideInputVaue;
        }
        
        movement.SetMovementInput(movementInput);
    }

    private void FixedUpdate()
    {
        CheckJumpInput();
    }

    private void Jump()
    {
        movement.DoJump();
    }

    private void StopJumping()
    {
        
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
}
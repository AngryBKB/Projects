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

        var horizontal = Input.GetAxis("Horizontal");
        AddMovementInput(Vector3.right, horizontal);
        
        var vertical = Input.GetAxis("Vertical");
        AddMovementInput(Vector3.forward, vertical);

        var q = Input.GetKey(KeyCode.Q);
        AddMovementInput(Vector3.up, q ? 1 : 0);
        
        var e = Input.GetKey(KeyCode.E);
        AddMovementInput(Vector3.down, e ? 1 : 0);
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
        if (overrideInput)
        {
            movementInput = overrideInputVaue;
        }
        
        movement.AddMovementInput(movementInput);
        movementInput = Vector3.zero;
    }
}
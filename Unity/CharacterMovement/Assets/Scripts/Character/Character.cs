using UnityEngine;

[DefaultExecutionOrder(-101)]
[DisallowMultipleComponent]
[RequireComponent(typeof(CharacterMovement))]
public class Character : Pawn
{
    [SerializeField]
    private float sprintSpeed = 12;

    [SerializeField]
    private bool overrideInput;

    [SerializeField]
    private Vector2 overrideInputValue;

    private Transform cachedTransform;
    protected CharacterMovement movement;
    private Gravity gravity;
    private FollowCameraController cameraController;
    private bool pressedJump;
    private bool releasedJump;
    private Transform model;
    private float savedMaxWalkSpeed;

    private void Awake()
    {
        cachedTransform = transform;
        movement = GetComponent<CharacterMovement>();
        gravity = GetComponent<Gravity>();
        model = transform.Find("Model");
        cameraController = FindObjectOfType<FollowCameraController>();
        cameraController.SetTarget(model.Find("FollowTarget"));
        movement.OnMovementModeChangeEvent += OnMovementModeChangeEvent;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            pressedJump = true;
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            releasedJump = true;
        }

        var horizontal = Input.GetAxis("Horizontal");
        var vertical = Input.GetAxis("Vertical");

        Vector3 movementValue;
        if (cameraController != null && cameraController.enabled)
        {
            var up = cachedTransform.up;
            // var cameraTransform = cameraController.transform;
            // var forward = Vector3.ProjectOnPlane(cameraTransform.forward, up).normalized;
            // var right = Vector3.ProjectOnPlane(cameraTransform.right, up).normalized;
            movementValue = cameraController.GetForwardDirection(up) * vertical + cameraController.GetRightDirection(up) * horizontal;
            movement.SetControllerRotation(cameraController.transform.rotation);
        }
        else
        {
            movementValue = new Vector3(horizontal, 0, vertical); //cachedTransform.forward * vertical + cachedTransform.right * horizontal;
        }
        
        if (overrideInput)
        {
            movementValue = new Vector3(overrideInputValue.x, 0, overrideInputValue.y);
        }
        
        //inputValue.y = Input.GetAxis("RiseAndFall");
        movementValue = Vector3.ClampMagnitude(movementValue, 1);
        movement.SetMovementInput(movementValue);

        if (Input.GetKeyDown(KeyCode.M))
        {
            SwitchScale();
        }

        if (Input.GetKeyDown(KeyCode.Z))
        {
            if (movement.IsCrouching())
            {
                movement.UnCrouch();
            }
            else
            {
                movement.Crouch();
            }
        }

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            savedMaxWalkSpeed = movement.GetMaxWalkSpeed();
            movement.SetMaxWalkSpeed(sprintSpeed);
        }
        else if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            movement.SetMaxWalkSpeed(savedMaxWalkSpeed);
        }
    }

    private void FixedUpdate()
    {
        if (gravity != null)
        {
            var g = gravity.GetGravity(movement.GetPosition());
            movement.SetGravity(g);
        }
        
        CheckJumpInput();
    }

    private void CheckJumpInput()
    {
        if (pressedJump)
        {
            movement.Jump();
            pressedJump = false;
        }
        
        if (releasedJump)
        {
            movement.StopJumping();
            releasedJump = false;
        }
    }

    private void SwitchScale()
    {
        var targetScale = 1f;
        if (Mathf.Approximately(model.localScale.x, 1))
        {
            targetScale = 0.1f;
        }

        model.transform.localScale = new Vector3(targetScale, targetScale, targetScale);
        if (Mathf.Approximately(targetScale, 1))
        {
            movement.SetCapsuleDimensions(0.5f, 2);
        }
        else
        {
            movement.SetCapsuleDimensions(0.05f, 0.2f);
        }
        
        cameraController.SetFollowScale(targetScale);
    }

    private static void OnMovementModeChangeEvent(MovementMode newMovementMode, MovementMode oldMovementMode)
    {
        //Debug.LogError(nowMovementMode + "   " + oldMovementMode);
    }

    private void OnDestroy()
    {
        movement.OnMovementModeChangeEvent -= OnMovementModeChangeEvent;
    }
}
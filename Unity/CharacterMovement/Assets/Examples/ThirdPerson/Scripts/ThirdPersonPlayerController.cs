using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonPlayerController : PlayerController
{
    [SerializeField]
    private float turnSpeed = 20;
    
    [SerializeField]
    private float turnRateSpeed = 200;

    [SerializeField]
    private float minVerticalAngle = -30;
    
    [SerializeField]
    private float maxVerticalAngle = 70;

    [SerializeField]
    private bool inverseVertical;
    
    [SerializeField]
    private bool overrideInput;

    [SerializeField]
    private Vector2 overrideInputValue;
    
    private ThirdPersonCharacter character;
    private Transform cachedTransform;
    private InputAction movementAction;
    private InputAction turnAction;
    private InputAction turnRateAction;
    
    private Vector3 previousLerpCharacterUp;

    protected override void Awake()
    {
        base.Awake();
        cachedTransform = transform;
        previousLerpCharacterUp = Vector3.up;
    }
    
    public override void Possess(Pawn inPawn)
    {
        base.Possess(inPawn);
        character = inPawn as ThirdPersonCharacter;
        playerCamera.SetFollowAndTarget(character.GetFollow());
    }

    protected override void SetupInputComponent()
    {
        base.SetupInputComponent();
        movementAction = playerInput.FindAction("Movement");
        turnAction = playerInput.FindAction("Turn");
        turnRateAction = playerInput.FindAction("TurnRate");
        playerInput.BindAction("Jump", InputEvent.Pressed, JumpAction);
        playerInput.BindAction("Jump", InputEvent.Released, StopJumpAction);
        playerInput.BindAction("Crouch", InputEvent.Pressed, CrouchAction);
        playerInput.BindAction("Sprint", InputEvent.Pressed, SprintAction);
        playerInput.BindAction("Sprint", InputEvent.Released, StopSprintAction);
    }

    protected override void Update()
    {
        base.Update();
        UpdateMovementInput();
        UpdateTurnInput();
        SyncRotation();
    }

    private void UpdateMovementInput()
    {
        var inputValue = movementAction.ReadValue<Vector2>();
        var rotation = GetRotationInput();
        var movementValue = rotation * Vector3.forward * inputValue.y + rotation * Vector3.right * inputValue.x;
        if (overrideInput)
        {
            movementValue = new Vector3(overrideInputValue.x, 0, overrideInputValue.y);
        }
        
        character.SetMovementInput(movementValue);
    }

    private void UpdateTurnInput()
    {
        var targetUp = -character.GetGravity().normalized;
        if (previousLerpCharacterUp != targetUp)
        {
            var upDelta = Quaternion.FromToRotation(previousLerpCharacterUp, targetUp);
            previousLerpCharacterUp = targetUp;
            AddRotationInput(upDelta);
        }
    
        
        var value = turnAction.ReadValue<Vector2>();
        var speed = turnSpeed;

        if (MathLibrary.IsZero(value))
        {
            value = turnRateAction.ReadValue<Vector2>();
            speed = turnRateSpeed;
        }
        
        if (inverseVertical)
        {
            value.y *= -1;
        }

        speed *= Time.unscaledDeltaTime;
        if (!MathLibrary.IsZero(value.x))
        {
            AddYawInput(targetUp, value.x * speed, Space.World);
        }

        if (!MathLibrary.IsZero(value.y))
        {
            var angle = 90 - Vector3.Angle(GetRotationInput() * Vector3.forward, targetUp);
            var pitchAngle = Mathf.Clamp(value.y * speed, angle + minVerticalAngle, angle + maxVerticalAngle);
            AddPitchInput(pitchAngle);
        }
        
        character.SetFollowRotation(GetRotationInput());
    }

    private void JumpAction(InputAction.CallbackContext context)
    {
        character.Jump();
    }

    private void StopJumpAction(InputAction.CallbackContext context)
    {
        character.StopJumping();
    }

    private void CrouchAction(InputAction.CallbackContext context)
    {
        if (character.GetCharacterMovement().IsCrouching())
        {
            character.GetCharacterMovement().UnCrouch();
        }
        else
        {
            character.GetCharacterMovement().Crouch();
        }
    }

    private void SprintAction(InputAction.CallbackContext context)
    {
        character.Sprint();
    }
    
    private void StopSprintAction(InputAction.CallbackContext context)
    {
        character.StopSprint();
    }
}
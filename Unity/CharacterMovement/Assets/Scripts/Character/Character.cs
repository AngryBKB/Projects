using UnityEngine;

[DefaultExecutionOrder(-101)]
[DisallowMultipleComponent]
[RequireComponent(typeof(CharacterMovement))]
public class Character : Pawn
{
    [Header("Jumping/Falling Settings")]
    [SerializeField, Min(0)]
    private float jumpEarlyReleaseGravityModifier = 2;

    [SerializeField]
    private float jumpInputBufferDuration = 0.15f;
    
    [SerializeField]
    private float coyoteTime = 0.1f;

    private float jumpStartTime;
    private float jumpStartInputBufferTime;
    private float lastGroundedTime;

    protected CharacterMovement characterMovement;

    protected virtual void Awake()
    {
        characterMovement = GetComponent<CharacterMovement>();
        characterMovement.onMovementModeChangedEvent += OnMovementModeChangeEvent;
        characterMovement.onCrouchStateChangedEvent += OnCrouchStateChangeEvent;
    }

    protected virtual void Update()
    {
        
    }

    protected virtual void FixedUpdate()
    {
        if (characterMovement.IsOnStableGround())
        {
            lastGroundedTime = Time.time;
        }
    }

    public void Jump()
    {
        var success = characterMovement.Jump();
        if (success)
        {
            jumpStartTime = Time.time;
        }
        else
        {
            jumpStartInputBufferTime = Time.time;
        }
    }

    public void StopJumping()
    {
        if (characterMovement.IsFallingUp())
        {
            var deltaVelocity = characterMovement.GetGravity() * (jumpEarlyReleaseGravityModifier * Time.deltaTime);
            characterMovement.AddVelocity(deltaVelocity);
        }
    }
    
    protected virtual void OnMovementModeChangeEvent(MovementMode newMovementMode, MovementMode oldMovementMode)
    {
        if (newMovementMode == MovementMode.Walking && oldMovementMode != MovementMode.Walking)
        {
            if (jumpStartInputBufferTime > 0 && Time.time - jumpStartInputBufferTime <= jumpInputBufferDuration)
            {
                Jump();
            }
        }
    }
    
    protected virtual void OnCrouchStateChangeEvent(bool isCrouching, float height)
    {
        
    }

    protected override void OnPhysicsVolumeChange()
    {
        base.OnPhysicsVolumeChange();
        characterMovement.SetPhysicsVolume(physicsVolume);
    }

    public CharacterMovement GetCharacterMovement()
    {
        return characterMovement;
    }

    protected virtual void OnDestroy()
    {
        characterMovement.onMovementModeChangedEvent -= OnMovementModeChangeEvent;
        characterMovement.onCrouchStateChangedEvent -= OnCrouchStateChangeEvent;
    }
}
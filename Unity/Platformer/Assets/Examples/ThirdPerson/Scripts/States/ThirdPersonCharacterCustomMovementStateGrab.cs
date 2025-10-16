namespace Platformer.Example.ThirdPerson
{
    public partial class ThirdPersonCharacterMovement
    {
        public class ThirdPersonCharacterCustomMovementStateGrab : ThirdPersonCharacterCustomMovementState
        {
            private Grabable grabable;

            public ThirdPersonCharacterCustomMovementStateGrab(ThirdPersonCharacterMovement movement) : base(movement)
            {
                
            }

            public override bool HasInteractable()
            {
                return true;
            }
            
            public override void SetInteractable(IInteractable interactable)
            {
                grabable = (Grabable)interactable;
            }
            
            public override void ClearInteractable()
            {
                ((IInteractor)characterMovement.pawn).CancelInteract(grabable);
            }

            public override void Enter()
            {
                characterMovement.SetUseGravity(false);
                characterMovement.StopMovement();
                characterMovement.SetPlatform(grabable.platform);
                characterMovement.SetCustomMovementMode(CustomMovementMode.Grab);
            }

            public override void UpdateRotation(float deltaTime)
            {
            }

            public override void CustomMovement(float deltaTime)
            {
            }

            public override void Exit(bool resetMovementState)
            {
                characterMovement.SetUseGravity(true);
                characterMovement.SetPlatform(null);

                if (resetMovementState)
                {
                    characterMovement.SetMovementMode(MovementMode.Falling);
                }
            }
        }
    }
}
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

            public override void Enter()
            {
                grabable = (Grabable)((IInteractor)characterMovement.pawn).GetCurrentInteractable();

                characterMovement.SetUseGravity(false);
                characterMovement.StopMovement();
                characterMovement.SetPlatform(grabable.platform);
                characterMovement.SetCustomMovementMode(CustomMovementMode.Grab);
            }

            public override void Exit(bool resetMovementMode)
            {
                characterMovement.SetUseGravity(true);
                characterMovement.SetPlatform(null);

                if (resetMovementMode)
                {
                    characterMovement.SetMovementMode(MovementMode.Falling);
                }
            }
        }
    }
}
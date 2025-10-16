namespace Platformer.Example.ThirdPerson
{
    public partial class ThirdPersonCharacterMovement
    {
        public abstract class ThirdPersonCharacterCustomMovementState : IThirdPersonCharacterCustomMovementState
        {
            protected readonly ThirdPersonCharacterMovement characterMovement;

            public ThirdPersonCharacterCustomMovementState(ThirdPersonCharacterMovement movement)
            {
                characterMovement = movement;
            }

            public virtual bool CanEnter()
            {
                return true;
            }

            public virtual void Enter()
            {
            }

            public virtual void UpdateRotation(float deltaTime)
            {
            }

            public virtual void CustomMovement(float deltaTime)
            {
            }

            public virtual void Exit(bool resetMovementState)
            {
            }
        }
    }
}
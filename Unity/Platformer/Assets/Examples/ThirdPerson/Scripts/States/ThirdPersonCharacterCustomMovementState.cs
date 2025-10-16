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
            
            public virtual bool HasInteractable()
            {
                return false;
            }
            
            public virtual void SetInteractable(IInteractable interactable)
            {
                
            }

            public virtual void ClearInteractable()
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
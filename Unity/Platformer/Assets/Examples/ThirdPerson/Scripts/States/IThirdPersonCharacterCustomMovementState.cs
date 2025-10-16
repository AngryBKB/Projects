namespace Platformer.Example.ThirdPerson
{
    public partial class ThirdPersonCharacterMovement
    {
        public interface IThirdPersonCharacterCustomMovementState
        {
            bool CanEnter();
            void Enter();
            bool HasInteractable();
            void SetInteractable(IInteractable interactable);
            void ClearInteractable();
            void UpdateRotation(float deltaTime);
            void CustomMovement(float deltaTime);
            void Exit(bool resetMovementState);
        }
    }
}
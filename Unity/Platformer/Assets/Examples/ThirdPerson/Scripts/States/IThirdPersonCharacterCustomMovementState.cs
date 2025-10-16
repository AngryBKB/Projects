namespace Platformer.Example.ThirdPerson
{
    public partial class ThirdPersonCharacterMovement
    {
        public interface IThirdPersonCharacterCustomMovementState
        {
            bool CanEnter();
            void Enter();
            void UpdateRotation(float deltaTime);
            void CustomMovement(float deltaTime);
            void Exit(bool resetMovementState);
        }
    }
}
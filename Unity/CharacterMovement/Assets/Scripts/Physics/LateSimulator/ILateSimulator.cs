public interface ILateSimulator : IPriority
{
    void LateSimulate(float deltaTime);
}
namespace Platformer
{
    public interface ISimulator : IPriority
    {
        void Simulate(float deltaTime);
    }
}

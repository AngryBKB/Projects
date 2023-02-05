namespace Platformer
{
    public interface ISimulator : IPriority
    {
        public bool enabled { get; }
        void Simulate(float deltaTime);
    }
}
